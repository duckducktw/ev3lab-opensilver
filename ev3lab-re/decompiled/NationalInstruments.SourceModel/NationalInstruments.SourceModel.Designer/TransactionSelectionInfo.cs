using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class TransactionSelectionInfo
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Element> SelectedModelElements { get; private set; }

	public ElementSelection ElementSelection { get; set; }

	public TransactionSelectionInfo()
	{
		SelectedModelElements = new List<Element>();
	}
}
