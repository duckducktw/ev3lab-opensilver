using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class EntangledPropertyDataItemConflict : DataItemBindingsConflictUserMessage
{
	public IDataType PropertyType { get; private set; }

	public EntangledPropertyDataItemConflict(QualifiedName controlName, string propertyName, IDataType propertyType)
		: base(0, controlName, propertyName)
	{
		PropertyType = propertyType;
	}

	public override string ToString()
	{
		return "The property, " + PropertyName + ", of control, " + ControlName.ToString() + ", has a type, " + PropertyType.ToString() + ", incompatible with this data item's other bindings.";
	}
}
