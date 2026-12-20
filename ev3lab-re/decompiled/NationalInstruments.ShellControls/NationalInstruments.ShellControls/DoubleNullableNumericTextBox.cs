using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class DoubleNullableNumericTextBox : NullableNumericTextBox<double>
{
	public DoubleNullableNumericTextBox()
	{
		base.DefaultStyleKey = typeof(DoubleNullableNumericTextBox);
	}

	public new double Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new double? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<double> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
