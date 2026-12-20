using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.LVRadioButton")]
public class RadioButtonModelElement : ContentControlModelElement
{
	public override void CustomizeTextBox(TextBox box)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		base.CustomizeTextBox(box);
		((FrameworkElement)box).Margin = new Thickness(15.0, 0.0, 0.0, 0.0);
	}
}
