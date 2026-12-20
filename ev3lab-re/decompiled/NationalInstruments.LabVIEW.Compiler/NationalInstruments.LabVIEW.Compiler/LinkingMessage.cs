using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class LinkingMessage : Message
{
	public QualifiedName TargetName { get; private set; }

	public SourceFile TargetFile { get; private set; }

	public SourceFile ReportingFile { get; private set; }

	public override Element HintElement => TargetFile;

	internal LinkingMessage(Element reportingElement, MessageSeverity severity, string category, int code, SourceFile reportingFile, QualifiedName targetName, SourceFile targetFile, params string[] arguments)
		: base(reportingElement, severity, category, code, arguments)
	{
		TargetName = targetName;
		TargetFile = targetFile;
		ReportingFile = reportingFile;
	}
}
