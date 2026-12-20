using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.Model.Block;

[Export]
public class LoopNamesProvider
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public IEnumerable<string> Names
	{
		get
		{
			IEnumerable<Element> source = DocumentManager.ActiveProject.GetDescendantsBreadthFirst(null).Where((Element t) =>
			{
				if (t is SourceFileReference)
				{
					SourceFileReference sourceFileReference = (SourceFileReference)t;
					if (sourceFileReference.Definition != null && sourceFileReference.OverridingModelDefinitionType == "X3VIDocument")
					{
						return true;
					}
				}
				return false;
			});
			IEnumerable<string> source2 = source.SelectMany((Element t) =>
			{
				IEnumerable<Element> source3 = from u in ((VirtualInstrument)((SourceFileReference)t).Definition).BlockDiagram.GetDescendantsBreadthFirst(null)
					where u is ConfigurableWhileLoop
					select u;
				return source3.Select((Element u) => ((ConfigurableWhileLoop)u).InterruptName);
			});
			List<string> list = source2.Distinct().ToList();
			list.Sort();
			return list;
		}
	}
}
