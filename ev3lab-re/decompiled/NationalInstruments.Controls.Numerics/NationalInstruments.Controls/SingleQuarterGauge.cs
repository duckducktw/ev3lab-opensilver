using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "Needed by LV.")]
public class SingleQuarterGauge : QuarterGauge<float>
{
	[TypeConverter(typeof(PrimitiveConverter<float>))]
	[Category("Value")]
	public sealed override float Value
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

	[TypeConverter(typeof(PrimitiveConverter<float>))]
	[Category("Behavior")]
	public sealed override float Interval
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

	[TypeConverter(typeof(PrimitiveConverter<float>))]
	[Category("Behavior")]
	public sealed override float Minimum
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

	[TypeConverter(typeof(PrimitiveConverter<float>))]
	[Category("Behavior")]
	public sealed override float Maximum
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

	public SingleQuarterGauge()
	{
		base.DefaultStyleKey = typeof(SingleQuarterGauge);
	}
}
