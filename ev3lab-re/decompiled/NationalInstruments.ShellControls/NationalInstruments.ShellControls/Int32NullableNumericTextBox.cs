using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class Int32NullableNumericTextBox : NullableNumericTextBox<int>
{
	public Int32NullableNumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int32NullableNumericTextBox);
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
