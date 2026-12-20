using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class CycleOfEntangledProperties : DataItemBindingsConflictUserMessage
{
	public CycleOfEntangledProperties(QualifiedName controlName, string propertyName)
		: base(0, controlName, propertyName)
	{
	}

	public override string ToString()
	{
		return "The property, " + PropertyName + ", of control, " + ControlName.ToString() + ", is involved in a cycle of related properties with incompatible types.";
	}
}
