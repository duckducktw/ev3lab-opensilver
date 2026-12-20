using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class Int8NullableRibbonNumericTextBox : NullableRibbonNumericTextBox<sbyte>
{
	public Int8NullableRibbonNumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int8NullableRibbonNumericTextBox);
	}

	public new sbyte Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new sbyte? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<sbyte> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
