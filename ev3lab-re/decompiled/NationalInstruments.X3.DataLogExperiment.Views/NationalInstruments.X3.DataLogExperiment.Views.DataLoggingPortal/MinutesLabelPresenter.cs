using System;
using NationalInstruments.Controls;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class MinutesLabelPresenter : GeneralValueFormatter
{
	protected override string FormatCore<TData>(TData value, ValuePresenterArgs args)
	{
		if ((object)typeof(TData) != typeof(double))
		{
			return base.FormatCore(value, args);
		}
		double? num = value as double?;
		double value2 = 0.0;
		if (num.HasValue)
		{
			value2 = num.Value;
			value2 = Math.Round(value2 / 60.0, 3);
		}
		return base.FormatCore(value2, args);
	}

	public override bool TryParse<TData>(string value, ValuePresenterArgs args, out TData parsedValue)
	{
		if ((object)typeof(TData) != typeof(double))
		{
			return base.TryParse<TData>(value, args, out parsedValue);
		}
		if (ConfiguredValueUtilities.TryParseUserValueString(value, BuiltinDataType.Double, out var value2))
		{
			parsedValue = (TData)(object)((double)value2 * 60.0);
			return true;
		}
		parsedValue = (TData)(object)double.NaN;
		return false;
	}
}
