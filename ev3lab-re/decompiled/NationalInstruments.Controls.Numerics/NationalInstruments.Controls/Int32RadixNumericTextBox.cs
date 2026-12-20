using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

public class Int32RadixNumericTextBox : RadixNumericTextBox<int>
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<int>))]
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

	[TypeConverter(typeof(PrimitiveConverter<int>))]
	[Category("Behavior")]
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

	public Int32RadixNumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int32RadixNumericTextBox);
	}
}
