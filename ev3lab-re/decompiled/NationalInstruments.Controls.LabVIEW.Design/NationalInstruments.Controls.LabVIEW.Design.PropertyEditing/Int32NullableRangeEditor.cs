using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Minimum", Type = typeof(Int32NullableNumericTextBox))]
[TemplatePart(Name = "PART_Maximum", Type = typeof(Int32NullableNumericTextBox))]
public class Int32NullableRangeEditor : NullableRangeEditor<int>
{
	public Int32NullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(Int32NullableRangeEditor);
	}
}
