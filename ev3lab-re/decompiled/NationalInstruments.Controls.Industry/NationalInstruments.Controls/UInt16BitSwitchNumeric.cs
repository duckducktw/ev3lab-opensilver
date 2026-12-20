using System;
using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[CLSCompliant(false)]
public class UInt16BitSwitchNumeric : BitSwitchNumeric<ushort>
{
	[TypeConverter(typeof(PrimitiveConverter<ushort>))]
	[Category("Value")]
	public sealed override ushort Value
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

	[TypeConverter(typeof(PrimitiveConverter<ushort>))]
	[Category("Behavior")]
	public sealed override ushort Interval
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
	[TypeConverter(typeof(PrimitiveConverter<ushort>))]
	public sealed override ushort Minimum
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

	[TypeConverter(typeof(PrimitiveConverter<ushort>))]
	[Category("Behavior")]
	public sealed override ushort Maximum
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

	[Category("Appearance")]
	[TypeConverter(typeof(PrimitiveConverter<ushort>))]
	public sealed override ushort HiddenBitsMask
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

	public UInt16BitSwitchNumeric()
	{
		base.DefaultStyleKey = typeof(UInt16BitSwitchNumeric);
	}
}
