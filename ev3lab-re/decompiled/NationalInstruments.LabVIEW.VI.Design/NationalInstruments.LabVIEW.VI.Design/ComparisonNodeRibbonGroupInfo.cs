using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportProvideRibbonContent(typeof(ComparisonNode), null)]
public class ComparisonNodeRibbonGroupInfo : IProvideRibbonContent
{
	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		IEnumerable<ComparisonNode> models = elements.Select((IDesignerItem e) => e.Model).OfType<ComparisonNode>();
		return new Control[1] { (Control)new ComparisonNodeRibbonGroup(new ComparisonModeEditor(models)) };
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return null;
	}
}
