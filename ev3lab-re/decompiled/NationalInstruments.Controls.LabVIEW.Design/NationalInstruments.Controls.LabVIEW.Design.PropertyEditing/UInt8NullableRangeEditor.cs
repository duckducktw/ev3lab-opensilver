using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Minimum", Type = typeof(UInt8NullableNumericTextBox))]
[TemplatePart(Name = "PART_Maximum", Type = typeof(UInt8NullableNumericTextBox))]
public class UInt8NullableRangeEditor : NullableRangeEditor<byte>
{
	public UInt8NullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(UInt8NullableRangeEditor);
	}
}
