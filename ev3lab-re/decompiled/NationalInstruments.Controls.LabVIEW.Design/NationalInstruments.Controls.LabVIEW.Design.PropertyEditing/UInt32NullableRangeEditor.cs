using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Maximum", Type = typeof(UInt32NullableNumericTextBox))]
[TemplatePart(Name = "PART_Minimum", Type = typeof(UInt32NullableNumericTextBox))]
public class UInt32NullableRangeEditor : NullableRangeEditor<uint>
{
	public UInt32NullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(UInt32NullableRangeEditor);
	}
}
