using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

public class UInt32NullableNumericTextBox : NullableNumericTextBox<uint>
{
	public UInt32NullableNumericTextBox()
	{
		base.DefaultStyleKey = typeof(UInt32NullableNumericTextBox);
	}

	public new uint Interval
	{
		get { return base.Interval; }
		set { base.Interval = value; }
	}

	public new uint? Value
	{
		get { return base.Value; }
		set { base.Value = value; }
	}

	public new global::NationalInstruments.Controls.Range<uint> Range
	{
		get { return base.Range; }
		set { base.Range = value; }
	}

}
