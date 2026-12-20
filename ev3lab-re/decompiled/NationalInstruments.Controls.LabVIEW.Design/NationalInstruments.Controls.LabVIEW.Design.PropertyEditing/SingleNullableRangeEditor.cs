using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Minimum", Type = typeof(SingleNullableNumericTextBox))]
[TemplatePart(Name = "PART_Maximum", Type = typeof(SingleNullableNumericTextBox))]
public class SingleNullableRangeEditor : NullableRangeEditor<float>
{
	public SingleNullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(SingleNullableRangeEditor);
	}
}
