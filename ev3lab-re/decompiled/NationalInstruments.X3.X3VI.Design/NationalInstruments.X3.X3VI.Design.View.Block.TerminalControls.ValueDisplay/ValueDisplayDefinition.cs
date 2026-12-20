using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayDefinition
{
	public DefinitionType DefinitionType { get; private set; }

	public bool ThisOrSubDefinitionSpecifiesTerminalName
	{
		get
		{
			if (string.IsNullOrEmpty(TerminalName))
			{
				return Entries.Where((ValueDisplayEntry t) => t.SubDefinition != null && t.SubDefinition.ThisOrSubDefinitionSpecifiesTerminalName).Any();
			}
			return true;
		}
	}

	public string TerminalName { get; private set; }

	public string PathToDefinition { get; private set; }

	private string ImageNameBase { get; set; }

	public List<ValueDisplayEntry> Entries { get; private set; }

	public ValueDisplayDefinition(DefinitionType definitionType, string pathToDefinition, string imageNameBase, string terminalName)
	{
		DefinitionType = definitionType;
		PathToDefinition = pathToDefinition;
		if (imageNameBase != null)
		{
			ImageNameBase = imageNameBase;
		}
		else if (!string.IsNullOrEmpty(pathToDefinition))
		{
			ImageNameBase = Path.GetFileNameWithoutExtension(pathToDefinition);
		}
		TerminalName = terminalName;
		Entries = new List<ValueDisplayEntry>();
	}

	private string GetImagePath(string suffix)
	{
		if (ImageNameBase == null || string.IsNullOrEmpty(PathToDefinition) || suffix == null)
		{
			return null;
		}
		string text = Path.Combine(Path.GetDirectoryName(PathToDefinition), ImageNameBase);
		return text + suffix + ".png";
	}

	public string GetImagePath(ValueDisplayEntry entry)
	{
		if (entry is ValueDisplayStatic)
		{
			return PathToDefinition;
		}
		return GetImagePath(entry.ImageSuffix);
	}

	public ValueDisplayEntry FindFirstEntryMatch(string configuredValue, bool wired)
	{
		return Entries.Where((ValueDisplayEntry t) => (wired ? t.CanMatchWired : t.CanMatchUnwired) && t.Contains(configuredValue)).FirstOrDefault();
	}
}
