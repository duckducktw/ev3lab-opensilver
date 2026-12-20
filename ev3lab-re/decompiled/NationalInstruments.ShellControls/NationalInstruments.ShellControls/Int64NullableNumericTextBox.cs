using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class Int64NullableNumericTextBox : NullableNumericTextBox<long>
{
	public Int64NullableNumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int64NullableNumericTextBox);
	}

	public new long Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new long? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<long> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
