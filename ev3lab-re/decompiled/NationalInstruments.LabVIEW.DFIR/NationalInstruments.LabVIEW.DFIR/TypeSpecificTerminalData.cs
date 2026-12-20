using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class TypeSpecificTerminalData
{
	public string Name { get; private set; }

	public int ConnectorPaneIndex { get; private set; }

	public int InPlaceIndex { get; private set; }

	public bool Input { get; private set; }

	public bool Recommended { get; private set; }

	public bool Required { get; private set; }

	public bool Overridable { get; private set; }

	public bool SizeStomp { get; private set; }

	public bool CopyRequired { get; private set; }

	public bool NoInPlaceWrite { get; private set; }

	public IDataType DefaultDataType { get; private set; }

	public TypeSpecificTerminalData(string name, int connectorPaneIndex, int inPlaceIndex, bool input, bool recommended, bool required, bool overridable, bool sizeStomp, bool copyRequired, bool noInPlaceWrite, IDataType defaultDataType)
	{
		Name = name;
		ConnectorPaneIndex = connectorPaneIndex;
		InPlaceIndex = inPlaceIndex;
		Input = input;
		Recommended = recommended;
		Required = required;
		Overridable = overridable;
		SizeStomp = sizeStomp;
		CopyRequired = copyRequired;
		NoInPlaceWrite = noInPlaceWrite;
		DefaultDataType = defaultDataType;
	}
}
