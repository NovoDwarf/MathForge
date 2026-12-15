# MathForge.Statistics

## Overview

Descriptive statistics for collections of doubles.

## Features

- Variance, standard deviation, median, range, skewness, and kurtosis.
- Covariance, correlation, and five-number summaries.

## Usage

```csharp
using System.Collections.Generic;
using MathForge;

IList<double> values = new List<double> { 1, 2, 3, 4, 5 };
var deviation = values.StandardDeviation();
var summary = FiveNumberSummary.Calculate(values);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
