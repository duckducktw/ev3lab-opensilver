using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "Needed by LV.")]
public class UInt8QuarterGauge : QuarterGauge<byte>
{
	[Category("Value")]
	[TypeConverter(typeof(PrimitiveConverter<byte>))]
	public sealed override byte Value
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

	[TypeConverter(typeof(PrimitiveConverter<byte>))]
	[Category("Behavior")]
	public sealed override byte Interval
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

	[TypeConverter(typeof(PrimitiveConverter<byte>))]
	[Category("Behavior")]
	public sealed override byte Minimum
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
	[TypeConverter(typeof(PrimitiveConverter<byte>))]
	public sealed override byte Maximum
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

	public UInt8QuarterGauge()
	{
		base.DefaultStyleKey = typeof(UInt8QuarterGauge);
	}
}
