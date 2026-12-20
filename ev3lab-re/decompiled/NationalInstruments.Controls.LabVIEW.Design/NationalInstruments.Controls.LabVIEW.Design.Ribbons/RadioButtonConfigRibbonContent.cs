using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(RadioButton))]
public class RadioButtonConfigRibbonContent : IProvideRibbonContent
{
	private RadioButtonConfigRibbonGroup _group;

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		IEnumerable<XamlElement> models = elements.Select((IDesignerItem element) => element.Model).OfType<XamlElement>();
		if (_group == null)
		{
			_group = new RadioButtonConfigRibbonGroup();
		}
		_group.Initialize(models);
		return new Control[1] { (Control)_group };
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
