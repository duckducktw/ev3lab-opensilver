using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportProvideRibbonContent(typeof(Wire), null)]
public class WireRibbonGroupInfo : IProvideRibbonContent
{
	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		if (elements.Count() == 1)
		{
			return new string[1] { "WireEditingContext" };
		}
		return null;
	}
}
