using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

public class UInt8BitSwitchNumeric : BitSwitchNumeric<byte>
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<byte>))]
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<byte>))]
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

	[Category("Appearance")]
	[TypeConverter(typeof(PrimitiveConverter<byte>))]
	public sealed override byte HiddenBitsMask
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

	public UInt8BitSwitchNumeric()
	{
		base.DefaultStyleKey = typeof(UInt8BitSwitchNumeric);
	}
}
