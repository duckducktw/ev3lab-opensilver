using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

public class Int64BitSwitchNumeric : BitSwitchNumeric<long>
{
	[Category("Value")]
	[TypeConverter(typeof(PrimitiveConverter<long>))]
	public sealed override long Value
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

	[TypeConverter(typeof(PrimitiveConverter<long>))]
	[Category("Behavior")]
	public sealed override long Interval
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
	[TypeConverter(typeof(PrimitiveConverter<long>))]
	public sealed override long Minimum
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
	[TypeConverter(typeof(PrimitiveConverter<long>))]
	public sealed override long Maximum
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

	[TypeConverter(typeof(PrimitiveConverter<long>))]
	[Category("Appearance")]
	public sealed override long HiddenBitsMask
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

	public Int64BitSwitchNumeric()
	{
		base.DefaultStyleKey = typeof(Int64BitSwitchNumeric);
	}
}
