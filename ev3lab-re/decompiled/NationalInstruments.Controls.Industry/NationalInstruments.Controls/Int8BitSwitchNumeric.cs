using System;
using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[CLSCompliant(false)]
public class Int8BitSwitchNumeric : BitSwitchNumeric<sbyte>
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

	[TypeConverter(typeof(PrimitiveConverter<sbyte>))]
	[Category("Behavior")]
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

	[Category("Appearance")]
	[TypeConverter(typeof(PrimitiveConverter<sbyte>))]
	public sealed override sbyte HiddenBitsMask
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

	public Int8BitSwitchNumeric()
	{
		base.DefaultStyleKey = typeof(Int8BitSwitchNumeric);
	}
}
