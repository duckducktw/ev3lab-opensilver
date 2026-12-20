using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Maximum", Type = typeof(Int64NullableNumericTextBox))]
[TemplatePart(Name = "PART_Minimum", Type = typeof(Int64NullableNumericTextBox))]
public class Int64NullableRangeEditor : NullableRangeEditor<long>
{
	public Int64NullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(Int64NullableRangeEditor);
	}
}
