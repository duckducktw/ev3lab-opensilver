using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Maximum", Type = typeof(UInt16NullableNumericTextBox))]
[TemplatePart(Name = "PART_Minimum", Type = typeof(UInt16NullableNumericTextBox))]
public class UInt16NullableRangeEditor : NullableRangeEditor<ushort>
{
	public UInt16NullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(UInt16NullableRangeEditor);
	}
}
