using System.Collections.Generic;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(LVArc))]
public class ArcStylesRibbonContent : IProvideRibbonContent
{
	private ArcStylesRibbonGroup _lineStylesGroup;

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		if (_lineStylesGroup == null)
		{
			_lineStylesGroup = new ArcStylesRibbonGroup();
		}
		_lineStylesGroup.InitializeFromElements(elements);
		return new Control[1] { (Control)_lineStylesGroup };
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
