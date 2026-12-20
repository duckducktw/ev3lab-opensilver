using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class PropertyConflictsWithDataItemType : DataItemBindingsConflictUserMessage
{
	public IDataType DataItemType { get; private set; }

	public bool Buffered { get; private set; }

	public PropertyConflictsWithDataItemType(QualifiedName controlName, string propertyName, IDataType dataItemType, bool buffered)
		: base(0, controlName, propertyName)
	{
		DataItemType = dataItemType;
		Buffered = buffered;
	}

	public override string ToString()
	{
		return "The property, " + PropertyName + ", of control, " + ControlName.ToString() + ", does not accept the data item type of " + (Buffered ? "buffered " : string.Empty) + DataItemType.ToString();
	}
}
