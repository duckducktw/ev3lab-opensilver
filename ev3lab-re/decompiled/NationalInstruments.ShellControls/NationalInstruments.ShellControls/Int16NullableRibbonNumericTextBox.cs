using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class Int16NullableRibbonNumericTextBox : NullableRibbonNumericTextBox<short>
{
	public Int16NullableRibbonNumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int16NullableRibbonNumericTextBox);
	}

	public new short Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new short? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<short> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
