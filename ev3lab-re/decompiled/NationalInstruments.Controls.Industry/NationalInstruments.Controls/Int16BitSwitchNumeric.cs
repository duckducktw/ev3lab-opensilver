using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

public class Int16BitSwitchNumeric : BitSwitchNumeric<short>
{
	[TypeConverter(typeof(PrimitiveConverter<short>))]
	[Category("Value")]
	public sealed override short Value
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

	[TypeConverter(typeof(PrimitiveConverter<short>))]
	[Category("Behavior")]
	public sealed override short Interval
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

	[TypeConverter(typeof(PrimitiveConverter<short>))]
	[Category("Behavior")]
	public sealed override short Minimum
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
	[TypeConverter(typeof(PrimitiveConverter<short>))]
	public sealed override short Maximum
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
	[TypeConverter(typeof(PrimitiveConverter<short>))]
	public sealed override short HiddenBitsMask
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

	public Int16BitSwitchNumeric()
	{
		base.DefaultStyleKey = typeof(Int16BitSwitchNumeric);
	}
}
