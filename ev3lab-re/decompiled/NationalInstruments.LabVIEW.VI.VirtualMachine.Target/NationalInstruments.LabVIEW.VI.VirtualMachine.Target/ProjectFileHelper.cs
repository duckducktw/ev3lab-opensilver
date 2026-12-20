using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using NationalInstruments.ExternalFileSupport.Modeling;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class ProjectFileHelper
{
	public IDocumentManager DocumentManager { get; private set; }

	public ProjectFileHelper(IDocumentManager documentManager)
	{
		DocumentManager = documentManager;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private DefinitionReference FindEnvoyInProject(string filename)
	{
		return (from element in DocumentManager.ActiveProject.GetDescendantsBreadthFirst(null)
			where element is Envoy && ((Envoy)element).Name.ToString() == Path.GetFileName(filename) && element is DefinitionReference && ((DefinitionReference)element).Definition is ExternalFileType
			select element).FirstOrDefault() as DefinitionReference;
	}

	private ExternalFileType FindFileInProject(string filename)
	{
		DefinitionReference definitionReference = FindEnvoyInProject(filename);
		if (definitionReference != null)
		{
			return (ExternalFileType)definitionReference.Definition;
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filenames", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEnumerable<string> GetFilenamesInProject()
	{
		return (from element in DocumentManager.ActiveProject.GetDescendantsBreadthFirst(null)
			where element is Envoy
			select ((Envoy)element).Name.ToString()).ToList();
	}

	public MemoryStream ReadFileFromProject(string relativeFilePath)
	{
		return FindFileInProject(Path.GetFileName(relativeFilePath))?.GetReadableStream();
	}
}
