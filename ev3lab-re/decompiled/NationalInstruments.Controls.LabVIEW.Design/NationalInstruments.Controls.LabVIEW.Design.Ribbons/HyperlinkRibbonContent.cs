using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(LVHyperlinkControl))]
public class HyperlinkRibbonContent : IProvideRibbonContent
{
	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		IEnumerable<XamlElement> elements2 = elements.Select((IDesignerItem element) => element.Model).OfType<XamlElement>();
		HyperlinkRibbonGroupDataModel dataContext = new HyperlinkRibbonGroupDataModel(elements2);
		HyperlinkRibbonGroup hyperlinkRibbonGroup = new HyperlinkRibbonGroup();
		((FrameworkElement)hyperlinkRibbonGroup).DataContext = dataContext;
		return new Control[1] { (Control)hyperlinkRibbonGroup };
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
