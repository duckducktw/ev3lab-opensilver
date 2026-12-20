using System.Collections.Generic;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

namespace NationalInstruments.X3.CompilerAutomatedTest;

public class NameAndSymbolInfo
{
	public string Name { get; private set; }

	public SymbolInfo SymbolInfo { get; private set; }

	public NameAndSymbolInfo(DataItem dataItem, Dictionary<string, SymbolInfo> offsetDictionary)
	{
		Name = dataItem.Name.ToString();
		SymbolInfo = offsetDictionary[Name];
	}
}
