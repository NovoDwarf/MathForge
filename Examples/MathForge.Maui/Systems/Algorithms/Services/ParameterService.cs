using System.ComponentModel.DataAnnotations;
using System.Reflection;
using LocalizationResourceManager.Maui;
using MathForge.Core.Attributes;
using MathForge.Core.Resources;
using MathForge.Maui.ViewModels.Common;
using Microsoft.Extensions.Logging;

namespace MathForge.Maui.Systems.Algorithms.Services;

public class ParameterService
{
    private readonly ILocalizationResourceManager _manager;
    private readonly ILogger<ParameterService> _logger;

    public ParameterService(ILogger<ParameterService> logger, ILocalizationResourceManager manager)
    {
        _logger = logger;
        _manager = manager;
    }

    public List<ParameterViewModel> GetParameters(object entity)
    {
        var parameters = new List<ParameterViewModel>();
        var entityType = entity.GetType();

        var props = entityType
            .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(p => p.GetCustomAttribute<EntityParameterAttribute>() != null);

        var fields = entityType
            .GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(f => f.GetCustomAttribute<EntityParameterAttribute>() != null);

        foreach (var member in props.Cast<MemberInfo>().Concat(fields))
        {
            var attr = member.GetCustomAttribute<EntityParameterAttribute>()!;
            var dataType = member is PropertyInfo property
                ? property.PropertyType
                : ((FieldInfo)member).FieldType;

            var vm = new ParameterViewModel
            {
                Name = Parameters_Resources.ResourceManager.GetString(attr.NameKey) ?? attr.NameKey,
                Description = Parameters_Resources.ResourceManager.GetString(attr.DescKey) ?? attr.DescKey,
                DataType = dataType,
                Value = member switch
                {
                    PropertyInfo valueProperty => FormatValue(valueProperty.GetValue(entity)),
                    FieldInfo field => FormatValue(field.GetValue(entity)),
                    _ => null
                }
            };

            var range = member.GetCustomAttribute<RangeAttribute>();

            if (range != null)
            {
                vm.Min = Convert.ToDouble(range.Minimum);
                vm.Max = Convert.ToDouble(range.Maximum);
            }

            parameters.Add(vm);
        }

        return parameters;
    }

    private static string FormatValue(object? value)
    {
        return value is double[] values
            ? string.Join("; ", values)
            : Convert.ToString(value, System.Globalization.CultureInfo.CurrentCulture) ?? string.Empty;
    }
}
