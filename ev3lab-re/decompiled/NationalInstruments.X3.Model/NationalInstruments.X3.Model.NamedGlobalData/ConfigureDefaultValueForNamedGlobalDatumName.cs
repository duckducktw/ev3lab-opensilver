using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.X3.Model.NamedGlobalData;

[Export(typeof(IConfigureTerminalsForX3))]
public class ConfigureDefaultValueForNamedGlobalDatumName : IConfigureTerminalsForX3
{
	[Import]
	public NamedGlobalDataModelProvider NamedGlobalDataModelProvider { get; set; }

	public void Configure(ConfigurableMethodCall configurableMethodCall)
	{
		if (!configurableMethodCall.IsUserVisibleGlobal)
		{
			return;
		}
		X3Type x3Type = X3DataTypeHelper.GetX3TypeFromDataType(configurableMethodCall.GlobalDataType);
		NamedGlobalDatumKind kind = (configurableMethodCall.IsConstantGlobal ? NamedGlobalDatumKind.Constant : NamedGlobalDatumKind.Variable);
		ConfigurableMethodTerminal globalNameTerminal = configurableMethodCall.GlobalNameTerminal;
		if (globalNameTerminal != null && globalNameTerminal.InMemoryConfiguredValue is string)
		{
			string variableName = (string)globalNameTerminal.InMemoryConfiguredValue;
			if (NamedGlobalDataModelProvider.Model.Data.Where((NamedGlobalDatum t) => t.DatumKind == kind && t.DatumType == x3Type && t.Name == variableName).Any())
			{
				return;
			}
		}
		NamedGlobalDatum namedGlobalDatum = NamedGlobalDataModelProvider.Model.Data.Where((NamedGlobalDatum t) => t.DatumKind == kind && t.DatumType == x3Type).FirstOrDefault();
		if (namedGlobalDatum != null)
		{
			if (globalNameTerminal != null)
			{
				globalNameTerminal.InMemoryConfiguredValue = namedGlobalDatum.Name;
			}
		}
		else if (globalNameTerminal != null)
		{
			globalNameTerminal.InMemoryConfiguredValue = string.Empty;
		}
	}
}
