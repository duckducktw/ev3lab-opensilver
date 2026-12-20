using NationalInstruments.Controls.Primitives;
using NationalInstruments.Core;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public sealed class LVValueFormatter : GeneralValueFormatter
{
	private static ScalarConverter _converter;

	public override TData Parse<TData>(string value, ValuePresenterArgs args)
	{
		args.GuardParam("args").NotNull();
		if (_converter == null)
		{
			_converter = new ScalarConverter();
		}
		object obj = _converter.ConvertData(value, args.Culture, typeof(TData), InlineConverterModes.InterpretNumericIdentifiers | InlineConverterModes.AllowFloatingPointForIntegers);
		if (obj != null)
		{
			return (TData)obj;
		}
		return default;
	}

	public override string ToString()
	{
		return "LV:" + Format;
	}
}
