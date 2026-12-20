using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

public class Int16NumericTextBox : NumericTextBox<short>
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

	[TypeConverter(typeof(PrimitiveConverter<short>))]
	[Category("Behavior")]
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

	public Int16NumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int16NumericTextBox);
	}
}
