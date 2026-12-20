using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportMetadata("InitializedType", typeof(ControlModelElement))]
[Export(typeof(IXamlElementInitializer))]
public class ControlModelElementHelper : FrontPanelModelElementHelper
{
	[Import]
	public IAdaptableControlsRegistry Registry { get; set; }

	public override void Initialize(XamlElement xamlElement)
	{
		base.Initialize(xamlElement);
		if (xamlElement is ControlModelElement controlModelElement)
		{
			controlModelElement.Registry = Registry;
		}
	}
}
