using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

public class Int32BitSwitchNumeric : BitSwitchNumeric<int>
{
	[Category("Value")]
	[TypeConverter(typeof(PrimitiveConverter<int>))]
	public sealed override int Value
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

	[TypeConverter(typeof(PrimitiveConverter<int>))]
	[Category("Behavior")]
	public sealed override int Interval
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
	[TypeConverter(typeof(PrimitiveConverter<int>))]
	public sealed override int Minimum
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

	[TypeConverter(typeof(PrimitiveConverter<int>))]
	[Category("Behavior")]
	public sealed override int Maximum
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

	[TypeConverter(typeof(PrimitiveConverter<int>))]
	[Category("Appearance")]
	public sealed override int HiddenBitsMask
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

	public Int32BitSwitchNumeric()
	{
		base.DefaultStyleKey = typeof(Int32BitSwitchNumeric);
	}
}
