using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(NIButton))]
public class ButtonConfigRibbonContent : IProvideRibbonContent
{
	private ButtonConfigRibbonGroup _group;

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		IEnumerable<XamlElement> elements2 = elements.Select((IDesignerItem element) => element.Model).OfType<XamlElement>();
		ButtonDataModel dataContext = new ButtonDataModel(elements2);
		if (_group == null)
		{
			_group = new ButtonConfigRibbonGroup();
		}
		((FrameworkElement)_group).DataContext = dataContext;
		return new Control[1] { (Control)_group };
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
