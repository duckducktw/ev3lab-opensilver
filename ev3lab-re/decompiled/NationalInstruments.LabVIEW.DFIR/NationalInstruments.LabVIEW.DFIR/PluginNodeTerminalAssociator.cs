using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Associator", Justification = "TODO")]
public class PluginNodeTerminalAssociator
{
	private string[] _pluginTerminalNames;

	private Dictionary<string, List<Terminal>> _nameToScriptedTerminalListMap;

	private Dictionary<string, string> _outputNameToInputNameListMap;

	internal PluginNodeTerminalAssociator(string[] plugInTerminalNames)
	{
		_pluginTerminalNames = plugInTerminalNames;
		_outputNameToInputNameListMap = new Dictionary<string, string>();
		_nameToScriptedTerminalListMap = new Dictionary<string, List<Terminal>>();
		foreach (string key in plugInTerminalNames)
		{
			_outputNameToInputNameListMap[key] = null;
			_nameToScriptedTerminalListMap[key] = new List<Terminal>();
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Terminal> GetAssociatedTerminalsByName(string pluginTerminalName)
	{
		return _nameToScriptedTerminalListMap[pluginTerminalName];
	}

	public string GetAssociatedInputFromOutputTerminalName(string pluginOutputTerminalName)
	{
		return _outputNameToInputNameListMap[pluginOutputTerminalName];
	}

	public void AssociateTerminalByName(string pluginTerminalName, Terminal scriptedTerminal)
	{
		_nameToScriptedTerminalListMap[pluginTerminalName].Add(scriptedTerminal);
	}

	public void AssociateTerminalByIndex(int pluginTerminalIndex, Terminal scriptedTerminal)
	{
		_nameToScriptedTerminalListMap[_pluginTerminalNames[pluginTerminalIndex]].Add(scriptedTerminal);
	}

	public void AssociateInputWithOutputTerminalByName(string inputPluginTerminalName, string outputPluginTerminalName)
	{
		_outputNameToInputNameListMap[outputPluginTerminalName] = inputPluginTerminalName;
	}

	public void AssociateInputWithOutputTerminalByIndex(int inputPluginTerminalIndex, int outputPluginTerminalIndex)
	{
		_outputNameToInputNameListMap[_pluginTerminalNames[outputPluginTerminalIndex]] = _pluginTerminalNames[inputPluginTerminalIndex];
	}
}
