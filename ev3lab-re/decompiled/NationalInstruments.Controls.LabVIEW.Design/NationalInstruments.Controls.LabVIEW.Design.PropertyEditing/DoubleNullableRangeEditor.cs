using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_Minimum", Type = typeof(DoubleNullableNumericTextBox))]
[TemplatePart(Name = "PART_Maximum", Type = typeof(DoubleNullableNumericTextBox))]
public class DoubleNullableRangeEditor : NullableRangeEditor<double>
{
	public DoubleNullableRangeEditor()
	{
		base.DefaultStyleKey = typeof(DoubleNullableRangeEditor);
	}
}
