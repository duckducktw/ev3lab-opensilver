using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer.Modeling;

[ModelDefinitionType("NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager")]
[Export(typeof(ProjectManager))]
[Export(typeof(Definition))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class ProjectDataManager : Definition, IModel
{
	public const string ModelDefinitionTypeString = "NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager";

	internal const string ProjectExplorerQualifiedName = "ProjectExplorer";

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	internal Dictionary<QualifiedName, ProjectDataItem> DataItemMap { get; set; }

	internal ProjectRootDataItem Root => Children.OfType<ProjectRootDataItem>().First();

	internal Project AssociatedProject
	{
		get
		{
			if (File != null)
			{
				return File.MainDefinition as Project;
			}
			return null;
		}
	}

	internal Dictionary<string, ProjectDataItem> RegisteredExtensionsMap { get; set; }

	internal ProjectManager ProjectManager { get; set; }

	public IList<ModelBatchRule> ModelBatchRules
	{
		get
		{
			List<ModelBatchRule> list = new List<ModelBatchRule>();
			list.Add(new ItemAddedToProjectBatchRule());
			return list;
		}
	}

	public string ModelName => "Project Explorer";

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public IWiringBehavior WiringBehavior => null;

	public IWiringBehavior DefaultWiringBehavior => null;

	public ProjectDataManager()
	{
		DataItemMap = new Dictionary<QualifiedName, ProjectDataItem>();
		RegisteredExtensionsMap = new Dictionary<string, ProjectDataItem>();
	}

	internal void Init(ProjectRootDataItem root)
	{
		if (root == null)
		{
			root = new ProjectRootDataItem(Name, this);
			foreach (Element child in AssociatedProject.DefaultTarget.Children)
			{
				if (child is Envoy envoy && envoy.DocumentTypeIdentifier != "NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager")
				{
					IProjectItemInfo projectItemInfo = envoy.QueryService<IProjectItemInfo>().FirstOrDefault();
					if (projectItemInfo != null)
					{
						CreateDataItem(envoy, root);
					}
				}
			}
		}
		ProjectManager = new ProjectManager(this);
	}

	internal ProjectDataItem CreateDataItem(Envoy item, ProjectDataItem parent)
	{
		ProjectDataItem projectDataItem = null;
		if (item.DocumentTypeIdentifier.Equals("NationalInstruments.ProjectExplorer.ProjectFolder.ProjectFolderData"))
		{
			return new ProjectFolderDataItem(item.Name, this, parent);
		}
		return new ProjectDataItem(item.Name, this, parent);
	}

	public IModelGenerator CreateGenerator()
	{
		return Host.CreateInstance<ProjectDataManagerGenerator>();
	}
}
