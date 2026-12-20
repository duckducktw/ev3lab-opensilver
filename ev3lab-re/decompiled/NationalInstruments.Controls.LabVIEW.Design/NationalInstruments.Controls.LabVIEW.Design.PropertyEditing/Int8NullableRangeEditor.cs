using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Maximum", Type = typeof(Int8NullableNumericTextBox))]
[TemplatePart(Name = "PART_Minimum", Type = typeof(Int8NullableNumericTextBox))]
public class Int8NullableRangeEditor : NullableRangeEditor<sbyte>
{
	public Int8NullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(Int8NullableRangeEditor);
	}
}
