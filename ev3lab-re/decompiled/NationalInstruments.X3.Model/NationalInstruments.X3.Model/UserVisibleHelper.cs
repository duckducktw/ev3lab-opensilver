using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.Model;

[Export]
public class UserVisibleHelper
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public bool IsDataloggingAndDataloggingNotAllowed(Envoy envoy)
	{
		if (envoy is SourceFileReference)
		{
			if (!ConfigTokens.EducationVersion || !ConfigTokens.DataloggingVersion)
			{
				return ((SourceFileReference)envoy).DocumentTypeIdentifier == "NationalInstruments.X3.DataLogExperiment.DataServices.DataLogExperiment";
			}
			return false;
		}
		return false;
	}

	public IEnumerable<SourceFileReference> GetSourceFileReferencesToShow(bool showHiddenStuff)
	{
		return DocumentManager.ActiveProject.GetDescendantsDepthFirst(null).OfType<SourceFileReference>().Where((SourceFileReference t) =>
		{
			if (IsDataloggingAndDataloggingNotAllowed(t))
			{
				return false;
			}
			if (!t.Name.ToString().EndsWith(".ev3p") && !t.Name.ToString().EndsWith(".ev3e"))
			{
				return false;
			}
			if (t.Parent is EmbeddedProjectReference)
			{
				EmbeddedProjectReference embeddedProjectReference = (EmbeddedProjectReference)t.Parent;
				if (embeddedProjectReference.Definition is FolderLoaderDefinition)
				{
					return false;
				}
			}
			if (showHiddenStuff)
			{
				return true;
			}
			return (ConfigTokens.TeacherVersion || !X3DocumentSettings.IsEnvoyTeacherOnlyFile(t)) && !X3DocumentSettings.IsEnvoyHiddenDependency(t);
		});
	}
}
