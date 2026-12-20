using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableNamedGlobalDatum
{
	public string Name { get; private set; }

	public string Value { get; private set; }

	public IDataType DataType { get; private set; }

	public ConfigurableNamedGlobalDatumKind Kind { get; private set; }

	public ConfigurableNamedGlobalDatum(string name, string value, IDataType dataType, ConfigurableNamedGlobalDatumKind kind)
	{
		Name = name;
		Value = value;
		DataType = dataType;
		Kind = kind;
	}
}
