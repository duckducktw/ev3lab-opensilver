using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class SingleNullableRibbonNumericTextBox : NullableRibbonNumericTextBox<float>
{
	public SingleNullableRibbonNumericTextBox()
	{
		base.DefaultStyleKey = typeof(SingleNullableRibbonNumericTextBox);
	}

	public new float Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new float? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<float> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
