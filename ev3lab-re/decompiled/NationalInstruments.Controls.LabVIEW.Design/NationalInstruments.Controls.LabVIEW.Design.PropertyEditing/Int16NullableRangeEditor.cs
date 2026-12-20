using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Minimum", Type = typeof(Int16NullableNumericTextBox))]
[TemplatePart(Name = "PART_Maximum", Type = typeof(Int16NullableNumericTextBox))]
public class Int16NullableRangeEditor : NullableRangeEditor<short>
{
	public Int16NullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(Int16NullableRangeEditor);
	}
}
