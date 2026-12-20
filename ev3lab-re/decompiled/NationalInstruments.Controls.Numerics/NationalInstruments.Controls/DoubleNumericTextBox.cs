using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

public class DoubleNumericTextBox : NumericTextBox<double>
{
	[TypeConverter(typeof(PrimitiveConverter<double>))]
	[Category("Value")]
	public sealed override double Value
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

	[TypeConverter(typeof(PrimitiveConverter<double>))]
	[Category("Behavior")]
	public sealed override double Interval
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

	[TypeConverter(typeof(PrimitiveConverter<double>))]
	[Category("Behavior")]
	public sealed override double Minimum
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

	[TypeConverter(typeof(PrimitiveConverter<double>))]
	[Category("Behavior")]
	public sealed override double Maximum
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

	public DoubleNumericTextBox()
	{
		base.DefaultStyleKey = typeof(DoubleNumericTextBox);
	}
}
