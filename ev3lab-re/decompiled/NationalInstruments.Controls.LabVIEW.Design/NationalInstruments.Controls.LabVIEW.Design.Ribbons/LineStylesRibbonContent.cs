using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(Shape))]
public class LineStylesRibbonContent : IProvideRibbonContent
{
	private LineStylesRibbonGroup _group;

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		if (_group == null)
		{
			_group = new LineStylesRibbonGroup();
		}
		_group.InitializeFromElements(elements.Select((IDesignerItem item) => item.View));
		return new Control[1] { (Control)_group };
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
