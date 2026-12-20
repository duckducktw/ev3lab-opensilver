using System.Collections.Generic;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.X3.X3VI.Design;

public class X3VIDocumentProjectInitializer : ProjectService, IInitializeProjectItem
{
	public InitializeProjectItemResult InitializeItem(ref string replacementModelDefinitionType, ref IList<string> addKeywords, ref IList<string> removeKeywords)
	{
		replacementModelDefinitionType = "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument";
		return InitializeProjectItemResult.DoDefaultInitialization;
	}

	public void FinalizeInitialization()
	{
	}

	public void InitializeProject()
	{
	}
}
