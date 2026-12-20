using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Maximum", Type = typeof(UInt64NullableNumericTextBox))]
[TemplatePart(Name = "PART_Minimum", Type = typeof(UInt64NullableNumericTextBox))]
public class UInt64NullableRangeEditor : NullableRangeEditor<ulong>
{
	public UInt64NullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(UInt64NullableRangeEditor);
	}
}
