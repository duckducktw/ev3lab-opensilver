using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.ProjectExplorer.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ProjectDataItem : Content
{
	private QualifiedName _qualifiedName;

	internal QualifiedName QualifiedName
	{
		get
		{
			return _qualifiedName;
		}
		set
		{
			if (_qualifiedName != null && ProjectDataManager.DataItemMap.ContainsKey(_qualifiedName))
			{
				ProjectDataManager.DataItemMap.Remove(_qualifiedName);
			}
			_qualifiedName = value;
			ProjectDataManager.DataItemMap.Add(_qualifiedName, this);
		}
	}

	internal ProjectDataManager ProjectDataManager { get; set; }

	public ContainerSortType SortType { get; internal set; }

	internal ProjectDataItem(QualifiedName itemName, ProjectDataManager dataManager, ProjectDataItem parent)
	{
		ProjectDataManager = dataManager;
		QualifiedName = itemName;
		parent?.Children.Add(this);
	}

	internal void RemoveItem()
	{
		foreach (ProjectDataItem item in GetSelfAndDescendantsBreadthFirst(null).OfType<ProjectDataItem>())
		{
			ProjectDataManager.DataItemMap.Remove(item.QualifiedName);
		}
		Remove();
	}
}
