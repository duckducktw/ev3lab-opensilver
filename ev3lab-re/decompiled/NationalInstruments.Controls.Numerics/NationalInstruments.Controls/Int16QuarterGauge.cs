using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "Needed by LV.")]
public class Int16QuarterGauge : QuarterGauge<short>
{
	[TypeConverter(typeof(PrimitiveConverter<short>))]
	[Category("Value")]
	public sealed override short Value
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

	[TypeConverter(typeof(PrimitiveConverter<short>))]
	[Category("Behavior")]
	public sealed override short Interval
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

	[TypeConverter(typeof(PrimitiveConverter<short>))]
	[Category("Behavior")]
	public sealed override short Minimum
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<short>))]
	public sealed override short Maximum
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

	public Int16QuarterGauge()
	{
		base.DefaultStyleKey = typeof(Int16QuarterGauge);
	}
}
