using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class Int16NullableNumericTextBox : NullableNumericTextBox<short>
{
	public Int16NullableNumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int16NullableNumericTextBox);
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
