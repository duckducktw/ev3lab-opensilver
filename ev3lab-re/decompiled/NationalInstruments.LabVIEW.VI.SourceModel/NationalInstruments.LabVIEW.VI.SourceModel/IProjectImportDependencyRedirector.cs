using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public interface IProjectImportDependencyRedirector
{
	void RedirectConfiguredValue(ConfigurableMethodTerminal configurableMethodTerminal);

	string GetRedirectedDependency(string dependencyName);

	QualifiedName GetRedirectedDependency(QualifiedName dependencyName);
}
