using System;
using System.Globalization;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class NumericTextBoxOperations<TData, TOperations> : INumericTextBoxOperations<TData> where TOperations : struct, IOpComparison<TData>, IOpFormat<TData>
{
	private static readonly TOperations _ops = default;

	private static readonly bool _supportsInfinity = _ops is IOpInfinity<TData>;

	public bool IsDefined(TData value)
	{
		return _ops.IsDefined(value);
	}

	public string ToString(TData value, string format, IFormatProvider formatProvider)
	{
		return _ops.ToString(value, format, formatProvider);
	}

	public TData ParseFormattedValue(string input)
	{
		if (_supportsInfinity && !_ops.TryParse(input, null, null, out var _))
		{
			if (input.OrdinalEndsWith("Inf"))
			{
				string text = input.Substring(0, input.Length - "Inf".Length);
				if (text.OrdinalEqual("+"))
				{
					text = string.Empty;
				}
				input = text + "Infinity";
			}
			else if (input.OrdinalEqual("NaN"))
			{
				input = "NaN";
			}
		}
		return _ops.Parse(input, null, CultureInfo.CurrentCulture);
	}
}
