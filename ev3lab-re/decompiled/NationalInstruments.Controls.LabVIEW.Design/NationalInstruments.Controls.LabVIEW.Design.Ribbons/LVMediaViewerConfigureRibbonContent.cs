using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(LVMediaViewer))]
public class LVMediaViewerConfigureRibbonContent : IProvideRibbonContent
{
	private LVMediaViewerConfigureRibbonGroup _group;

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		IEnumerable<LVMediaViewer> enumerable = elements.Select((IDesignerItem item) => item.View).OfType<LVMediaViewer>();
		if (enumerable.Count() != 0)
		{
			if (_group == null)
			{
				_group = new LVMediaViewerConfigureRibbonGroup(enumerable);
			}
			else
			{
				_group.InitializeFromElements(enumerable);
			}
			return new Control[1] { (Control)_group };
		}
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
