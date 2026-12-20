using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class UInt8NullableRibbonNumericTextBox : NullableRibbonNumericTextBox<byte>
{
	public UInt8NullableRibbonNumericTextBox()
	{
		base.DefaultStyleKey = typeof(UInt8NullableRibbonNumericTextBox);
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
