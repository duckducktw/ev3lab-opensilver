using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class UInt8NullableNumericTextBox : NullableNumericTextBox<byte>
{
	public UInt8NullableNumericTextBox()
	{
		base.DefaultStyleKey = typeof(UInt8NullableNumericTextBox);
	}

	public new byte Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new byte? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<byte> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
