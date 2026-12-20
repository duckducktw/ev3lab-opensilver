using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class UInt16NullableNumericTextBox : NullableNumericTextBox<ushort>
{
	public UInt16NullableNumericTextBox()
	{
		base.DefaultStyleKey = typeof(UInt16NullableNumericTextBox);
	}

	public new ushort Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new ushort? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<ushort> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
