using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "Needed by LV.")]
[CLSCompliant(false)]
public class UInt32QuarterGauge : QuarterGauge<uint>
{
	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	[Category("Value")]
	public sealed override uint Value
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
	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	public sealed override uint Interval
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
	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	public sealed override uint Minimum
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

	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	[Category("Behavior")]
	public sealed override uint Maximum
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

	public UInt32QuarterGauge()
	{
		base.DefaultStyleKey = typeof(UInt32QuarterGauge);
	}
}
