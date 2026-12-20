using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(ListBox))]
public class LVListBoxRibbonContent : IProvideRibbonContent
{
	private ListBoxConfigRibbonGroup _group;

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		if (_group == null)
		{
			_group = new ListBoxConfigRibbonGroup();
		}
		_group.Initialize(elements.Select((IDesignerItem item) => item.Model).OfType<XamlElement>());
		return new Control[1] { (Control)_group };
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
