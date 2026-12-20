using System.Collections.Generic;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportProvideRibbonContent(typeof(Literal), null)]
public class LiteralRibbonGroupInfo : IProvideRibbonContent
{
	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ConstantEditingContext" };
	}
}
