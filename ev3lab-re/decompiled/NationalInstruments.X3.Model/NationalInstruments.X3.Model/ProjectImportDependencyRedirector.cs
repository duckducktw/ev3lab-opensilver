using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.Model;

[Export]
[Export(typeof(IProjectImportDependencyRedirector))]
public class ProjectImportDependencyRedirector : IProjectImportDependencyRedirector
{
	private Dictionary<string, string> _redirectionDictionary = new Dictionary<string, string>();

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public void StartRedirectionForTheseDependencies(IEnumerable<string> dependencyNames)
	{
		foreach (string dependencyName in dependencyNames)
		{
			_redirectionDictionary[dependencyName] = DocumentManager.ActiveProject.GetUniqueStorageNameAvoidingReservedNames(dependencyName, _redirectionDictionary.Values);
		}
	}

	public void EndRedirectionForTheseDependencies(IEnumerable<string> dependencyNames)
	{
		foreach (string dependencyName in dependencyNames)
		{
			_redirectionDictionary.Remove(dependencyName);
		}
	}

	public string GetExternalFileDependencyForTerminal(ConfigurableMethodTerminal configurableMethodTerminal)
	{
		ConfigurableMethodCall configurableMethodCall = configurableMethodTerminal.ConfigurableMethodCall;
		if ((configurableMethodCall.BlockInfoForDFIR.TerminalHasDirective(configurableMethodTerminal.Identifier, X3TerminalCompilerDirective.ExternalFileSoundDependency) || configurableMethodCall.BlockInfoForDFIR.TerminalHasDirective(configurableMethodTerminal.Identifier, X3TerminalCompilerDirective.ExternalFileImageDependency)) && configurableMethodTerminal.InMemoryConfiguredValue != WiredValue.Singleton && configurableMethodTerminal.InMemoryConfiguredValue is string)
		{
			bool flag = configurableMethodCall.BlockInfoForDFIR.TerminalHasDirective(configurableMethodTerminal.Identifier, X3TerminalCompilerDirective.ExternalFileSoundDependency);
			return (string)configurableMethodTerminal.InMemoryConfiguredValue + (flag ? ".rsf" : ".rgf");
		}
		return null;
	}

	public string GetRedirectedDependency(string dependencyName)
	{
		if (dependencyName != null && _redirectionDictionary.ContainsKey(dependencyName))
		{
			return _redirectionDictionary[dependencyName];
		}
		return dependencyName;
	}

	public QualifiedName GetRedirectedDependency(QualifiedName dependencyName)
	{
		if (!dependencyName.HasTail && dependencyName.Head != null && _redirectionDictionary.ContainsKey(dependencyName.Head))
		{
			return new QualifiedName(_redirectionDictionary[dependencyName.Head]);
		}
		return dependencyName;
	}

	public void RedirectConfiguredValue(ConfigurableMethodTerminal configurableMethodTerminal)
	{
		string externalFileDependencyForTerminal = GetExternalFileDependencyForTerminal(configurableMethodTerminal);
		if (externalFileDependencyForTerminal != null)
		{
			string redirectedDependency = GetRedirectedDependency(externalFileDependencyForTerminal);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(redirectedDependency);
			configurableMethodTerminal.InMemoryConfiguredValue = fileNameWithoutExtension;
		}
	}
}
