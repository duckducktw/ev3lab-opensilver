using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model.NamedGlobalData;

[Export(typeof(IConfigurableNamedGlobalDataProvider))]
public class ConfigurableNamedGlobalDataProvider : IConfigurableNamedGlobalDataProvider
{
	[Import]
	public NamedGlobalDataModelProvider NamedGlobalDataModelProvider { get; set; }

	public IEnumerable<ConfigurableNamedGlobalDatum> Data
	{
		get
		{
			List<ConfigurableNamedGlobalDatum> list = new List<ConfigurableNamedGlobalDatum>();
			TypeFilteredCollection<NamedGlobalDatum, Element> data = NamedGlobalDataModelProvider.Model.Data;
			foreach (NamedGlobalDatum item2 in data)
			{
				IDataType dataTypeFromX3Type = X3DataTypeHelper.GetDataTypeFromX3Type(item2.DatumType);
				ConfigurableNamedGlobalDatumKind kind = ((item2.DatumKind != NamedGlobalDatumKind.Variable) ? ConfigurableNamedGlobalDatumKind.Constant : ConfigurableNamedGlobalDatumKind.Variable);
				ConfigurableNamedGlobalDatum item = new ConfigurableNamedGlobalDatum(item2.Name, item2.Value, dataTypeFromX3Type, kind);
				list.Add(item);
			}
			return list;
		}
	}
}
