using System.Collections.Generic;
using System.Windows.Controls.Primitives;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("System.Windows.Controls.ComboBoxItem")]
public class ComboBoxItemModelElement : ContentControlModelElement
{
	private ComboBoxModelElement ComboBox => Parent as ComboBoxModelElement;

	protected override void FinishInitializing()
	{
		base.FinishInitializing();
		SetValueProperty(PropertyIdentifier.MinHeight, 14);
	}

	public override void OnPropertyChanged(string propertyName)
	{
		if (propertyName == "Content" && ComboBox != null && ((Selector)ComboBox.ComboBox).SelectedItem == ProxiedObject)
		{
			((Selector)ComboBox.ComboBox).SelectedItem = null;
			((Selector)ComboBox.ComboBox).SelectedItem = ProxiedObject;
		}
		base.OnPropertyChanged(propertyName);
	}

	public override void RemoveChildren(IEnumerable<ReparentingInformation> info)
	{
		base.RemoveChildren(info);
		Remove();
	}
}
