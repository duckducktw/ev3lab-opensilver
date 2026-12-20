using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class Int32NullableRibbonNumericTextBox : NullableRibbonNumericTextBox<int>
{
	public Int32NullableRibbonNumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int32NullableRibbonNumericTextBox);
	}

	public new int Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new int? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<int> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
