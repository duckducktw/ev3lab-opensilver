using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

public interface IInitializeProjectItem
{
	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "2#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "0#", Justification = "TODO")]
	InitializeProjectItemResult InitializeItem(ref string replacementModelDefinitionType, ref IList<string> addKeywords, ref IList<string> removeKeywords);

	void FinalizeInitialization();

	void InitializeProject();
}
