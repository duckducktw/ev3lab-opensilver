using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class UInt64NullableRibbonNumericTextBox : NullableRibbonNumericTextBox<ulong>
{
	public UInt64NullableRibbonNumericTextBox()
	{
		base.DefaultStyleKey = typeof(UInt64NullableRibbonNumericTextBox);
	}

	public new ulong Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new ulong? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<ulong> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
