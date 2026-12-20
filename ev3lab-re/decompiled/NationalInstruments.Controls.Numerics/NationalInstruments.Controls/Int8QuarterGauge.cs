using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "Needed by LV.")]
[CLSCompliant(false)]
public class Int8QuarterGauge : QuarterGauge<sbyte>
{
	[Category("Value")]
	[TypeConverter(typeof(PrimitiveConverter<sbyte>))]
	public sealed override sbyte Value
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

	[TypeConverter(typeof(PrimitiveConverter<sbyte>))]
	[Category("Behavior")]
	public sealed override sbyte Interval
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<sbyte>))]
	public sealed override sbyte Minimum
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

	[TypeConverter(typeof(PrimitiveConverter<sbyte>))]
	[Category("Behavior")]
	public sealed override sbyte Maximum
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

	public Int8QuarterGauge()
	{
		base.DefaultStyleKey = typeof(Int8QuarterGauge);
	}
}
