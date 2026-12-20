using System;
using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[CLSCompliant(false)]
public class UInt64BitSwitchNumeric : BitSwitchNumeric<ulong>
{
	[Category("Value")]
	[TypeConverter(typeof(PrimitiveConverter<ulong>))]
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

	[TypeConverter(typeof(PrimitiveConverter<ulong>))]
	[Category("Behavior")]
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

	[TypeConverter(typeof(PrimitiveConverter<ulong>))]
	[Category("Appearance")]
	public sealed override ulong HiddenBitsMask
	{
		get
		{
			return base.HiddenBitsMask;
		}
		set
		{
			base.HiddenBitsMask = value;
		}
	}

	public UInt64BitSwitchNumeric()
	{
		base.DefaultStyleKey = typeof(UInt64BitSwitchNumeric);
	}
}
