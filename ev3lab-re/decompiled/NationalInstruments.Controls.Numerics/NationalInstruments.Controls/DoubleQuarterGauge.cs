using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "Needed by LV.")]
public class DoubleQuarterGauge : QuarterGauge<double>
{
	[TypeConverter(typeof(PrimitiveConverter<double>))]
	[Category("Value")]
	public sealed override double Value
	{
		get
		{
			return base.Value;
		}
		set
		{
			base.Value = value;
		}
	}

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<double>))]
	public sealed override double Interval
	{
		get
		{
			return base.Interval;
		}
		set
		{
			base.Interval = value;
		}
	}

	[TypeConverter(typeof(PrimitiveConverter<double>))]
	[Category("Behavior")]
	public sealed override double Minimum
	{
		get
		{
			return base.Minimum;
		}
		set
		{
			base.Minimum = value;
		}
	}

	[TypeConverter(typeof(PrimitiveConverter<double>))]
	[Category("Behavior")]
	public sealed override double Maximum
	{
		get
		{
			return base.Maximum;
		}
		set
		{
			base.Maximum = value;
		}
	}

	public DoubleQuarterGauge()
	{
		base.DefaultStyleKey = typeof(DoubleQuarterGauge);
	}
}
