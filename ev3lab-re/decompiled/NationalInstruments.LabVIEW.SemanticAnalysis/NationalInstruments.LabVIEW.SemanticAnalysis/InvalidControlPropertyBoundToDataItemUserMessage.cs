using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class InvalidControlPropertyBoundToDataItemUserMessage : DataItemBindingsConflictUserMessage
{
	public InvalidControlPropertyBoundToDataItemUserMessage(QualifiedName controlName, string propertyName)
		: base(0, controlName, propertyName)
	{
	}

	public override string ToString()
	{
		return "The property, " + PropertyName + ", of control, " + ControlName.ToString() + ", is an invalid property to bind to.  Either it does not exist or is not bindable.";
	}
}
