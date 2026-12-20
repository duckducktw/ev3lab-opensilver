using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public class ModelParserResult
{
	public bool RequiresRules { get; set; }

	public bool RequiresDirtying { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<WireDescription> WireDescriptions { get; private set; }

	public Element RootElement { get; set; }

	public ExtendedSourceFileData ExtendedData { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Message> Messages { get; private set; }

	public bool HasErrors => Messages.Any((Message m) => m.Severity == MessageSeverity.Error);

	public ModelParserResult()
	{
		WireDescriptions = new List<WireDescription>();
		Messages = new List<Message>();
		ExtendedData = new ExtendedSourceFileData();
		RequiresRules = false;
	}

	public void Merge(ModelParserResult other)
	{
		foreach (WireDescription wireDescription in other.WireDescriptions)
		{
			WireDescriptions.Add(wireDescription);
		}
		foreach (Message message in other.Messages)
		{
			Messages.Add(message);
		}
		ExtendedData.Merge(other.ExtendedData);
		RequiresDirtying |= other.RequiresDirtying;
	}

	public void DiscardParseTransactionItems()
	{
		RootElement.TransactionRecruiter.Items.Clear();
	}
}
