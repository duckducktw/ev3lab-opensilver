using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.ProjectExplorer.ProjectFolder;

[ModelDefinitionType("NationalInstruments.ProjectExplorer.ProjectFolder.ProjectFolderData")]
[Export(typeof(Definition))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(ProjectFolderData))]
public class ProjectFolderData : Definition, IModel
{
	public const string ModelDefinitionTypeString = "NationalInstruments.ProjectExplorer.ProjectFolder.ProjectFolderData";

	[Import]
	public ICompositionHost Host { get; set; }

	public ProjectFolderContainerType FolderType { get; private set; }

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "Project Folder Data";

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public IWiringBehavior WiringBehavior => null;

	public IWiringBehavior DefaultWiringBehavior => null;

	public void Init(ProjectFolderContainerType containerType)
	{
		FolderType = containerType;
	}

	public IModelGenerator CreateGenerator()
	{
		return Host.CreateInstance<ProjectFolderItemGenerator>();
	}
}
