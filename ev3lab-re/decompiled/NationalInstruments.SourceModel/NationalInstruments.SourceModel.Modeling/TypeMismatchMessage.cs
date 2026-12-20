namespace NationalInstruments.SourceModel.Modeling;

public class TypeMismatchMessage : Message
{
	public TypeMismatchMessage(Element reportingElement, MessageSeverity severity, string category, int code, params string[] arguments)
		: base(reportingElement, severity, category, code, arguments)
	{
	}
}
