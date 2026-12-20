using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class Int8NullableNumericTextBox : NullableNumericTextBox<sbyte>
{
	public Int8NullableNumericTextBox()
	{
		base.DefaultStyleKey = typeof(Int8NullableNumericTextBox);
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
