using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(LVProgressBar))]
public class LVProgressBarRibbonContent : IProvideRibbonContent
{
	private LVProgressBarConfigureRibbonGroup _group;

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		if (_group == null)
		{
			_group = new LVProgressBarConfigureRibbonGroup(elements.Select((IDesignerItem item) => item.View));
		}
		else
		{
			_group.InitializeFromElements(elements.Select((IDesignerItem item) => item.View));
		}
		return new Control[1] { (Control)_group };
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
