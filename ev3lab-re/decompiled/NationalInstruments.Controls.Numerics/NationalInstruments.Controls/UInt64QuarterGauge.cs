using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "Needed by LV.")]
[CLSCompliant(false)]
public class UInt64QuarterGauge : QuarterGauge<ulong>
{
	[TypeConverter(typeof(PrimitiveConverter<ulong>))]
	[Category("Value")]
	public sealed override ulong Value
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
	[TypeConverter(typeof(PrimitiveConverter<ulong>))]
	public sealed override ulong Interval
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
	[TypeConverter(typeof(PrimitiveConverter<ulong>))]
	public sealed override ulong Minimum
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
	[TypeConverter(typeof(PrimitiveConverter<ulong>))]
	public sealed override ulong Maximum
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

	public UInt64QuarterGauge()
	{
		base.DefaultStyleKey = typeof(UInt64QuarterGauge);
	}
}
