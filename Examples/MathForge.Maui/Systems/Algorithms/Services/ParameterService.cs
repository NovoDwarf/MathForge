using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Runtime.ExceptionServices;
using MathForge.Core;
using MathForge.Core.Resources;
using MathForge.Maui.ViewModels.Common;

namespace MathForge.Maui.Systems.Algorithms.Services;

public class ParameterService
{
    public List<ParameterViewModel> GetParameters(MathEntity entity)
    {
        if (GetEditableConstructor(entity.GetType()) is not { } editable)
            return [];

        var parameters = editable.Constructor.GetParameters();
        var result = new List<ParameterViewModel>(parameters.Length);
        for (var index = 0; index < parameters.Length; index++)
        {
            var parameter = parameters[index];
            var property = editable.Properties[index];
            var name = property.Name;
            var inputType = GetInputType(parameter.ParameterType)!;
            var value = property.GetValue(entity);

            var viewModel = new ParameterViewModel
            {
                Name = Parameters_Resources.ResourceManager.GetString("Param_" + name + "_Name") ?? name,
                Description = Parameters_Resources.ResourceManager.GetString("Param_" + name + "_Desc") ?? string.Empty,
                DataType = inputType,
                Value = inputType.IsArray
                    ? string.Join("; ", ((IEnumerable)value!).Cast<object?>().Select(FormatScalar))
                    : FormatScalar(value)
            };

            if ((parameter.GetCustomAttribute<RangeAttribute>() ?? property.GetCustomAttribute<RangeAttribute>()) is { } range)
            {
                viewModel.Min = Convert.ToDouble(range.Minimum);
                viewModel.Max = Convert.ToDouble(range.Maximum);
            }

            result.Add(viewModel);
        }

        return result;
    }

    public MathEntity Create(MathEntity entity, IReadOnlyList<ParameterViewModel> parameters)
    {
        if (parameters.Count == 0)
            return entity;

        if (GetEditableConstructor(entity.GetType()) is not { } editable)
            throw new InvalidOperationException("This entity does not expose editable constructor parameters.");

        var constructorParameters = editable.Constructor.GetParameters();
        if (parameters.Count != constructorParameters.Length)
            throw new ArgumentException("All constructor parameters are required.", nameof(parameters));

        var arguments = new object?[parameters.Count];
        for (var index = 0; index < arguments.Length; index++)
        {
            var inputType = GetInputType(constructorParameters[index].ParameterType)!;
            var text = FormatScalar(parameters[index].Value);
            if (!inputType.IsArray)
            {
                arguments[index] = Convert.ChangeType(text, inputType, CultureInfo.CurrentCulture);
                continue;
            }

            var elementType = inputType.GetElementType()!;
            var values = text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var array = Array.CreateInstance(elementType, values.Length);
            for (var valueIndex = 0; valueIndex < values.Length; valueIndex++)
                array.SetValue(Convert.ChangeType(values[valueIndex], elementType, CultureInfo.CurrentCulture), valueIndex);
            arguments[index] = array;
        }

        try
        {
            return (MathEntity)editable.Constructor.Invoke(arguments);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }

    private static (ConstructorInfo Constructor, PropertyInfo[] Properties)? GetEditableConstructor(Type type)
    {
        var constructors = type.GetConstructors();
        if (constructors.Length == 0)
            return null;

        var properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.GetMethod?.IsPublic == true && property.GetIndexParameters().Length == 0)
            .ToArray();

        // Shorter overloads can supply defaults for parameters of the current entity that are not shown.
        // Never reconstruct from a partial set when its complete configuration cannot be edited.
        var parameterCount = constructors.Max(constructor => constructor.GetParameters().Length);
        if (parameterCount == 0)
            return null;

        foreach (var constructor in constructors
                     .Where(constructor => constructor.GetParameters().Length == parameterCount)
                     .OrderBy(constructor => constructor.ToString(), StringComparer.Ordinal))
        {
            var parameters = constructor.GetParameters();
            var matches = new PropertyInfo[parameters.Length];
            for (var index = 0; index < parameters.Length; index++)
            {
                var parameter = parameters[index];
                if (GetInputType(parameter.ParameterType) is null)
                    break;

                var matchingProperties = properties.Where(property =>
                    string.Equals(property.Name, parameter.Name, StringComparison.OrdinalIgnoreCase) &&
                    parameter.ParameterType.IsAssignableFrom(property.PropertyType)).ToArray();
                if (matchingProperties.Length != 1)
                    break;

                matches[index] = matchingProperties[0];
            }

            if (matches.All(property => property is not null))
                return (constructor, matches);
        }

        return null;
    }

    private static Type? GetInputType(Type type)
    {
        if (IsNumeric(type))
            return type;

        var elementType = type.IsSZArray
            ? type.GetElementType()
            : type.IsGenericType && type.GetGenericArguments().Length == 1
                ? type.GetGenericArguments()[0]
                : null;

        if (elementType is null || !IsNumeric(elementType))
            return null;

        var arrayType = elementType.MakeArrayType();
        return type.IsAssignableFrom(arrayType) ? arrayType : null;
    }

    private static bool IsNumeric(Type type) =>
        !type.IsEnum && Type.GetTypeCode(type) is TypeCode.SByte or TypeCode.Byte or TypeCode.Int16 or
            TypeCode.UInt16 or TypeCode.Int32 or TypeCode.UInt32 or TypeCode.Int64 or TypeCode.UInt64 or
            TypeCode.Single or TypeCode.Double or TypeCode.Decimal;

    private static string FormatScalar(object? value) =>
        Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
}
