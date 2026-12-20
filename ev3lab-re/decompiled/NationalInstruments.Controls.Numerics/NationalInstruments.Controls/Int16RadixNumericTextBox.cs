using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

public class Int16RadixNumericTextBox : RadixNumericTextBox<short>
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<short>))]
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<short>))]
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

	public Int16RadixNumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int16RadixNumericTextBox);
	}
}
