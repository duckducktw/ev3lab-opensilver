using System;
using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[CLSCompliant(false)]
public class UInt32BitSwitchNumeric : BitSwitchNumeric<uint>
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

	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	[Category("Behavior")]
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<uint>))]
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

	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	[Category("Appearance")]
	public sealed override uint HiddenBitsMask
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

	public UInt32BitSwitchNumeric()
	{
		base.DefaultStyleKey = typeof(UInt32BitSwitchNumeric);
	}
}
