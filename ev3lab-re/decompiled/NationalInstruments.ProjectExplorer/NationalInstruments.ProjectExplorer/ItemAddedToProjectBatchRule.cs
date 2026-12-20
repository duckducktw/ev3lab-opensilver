using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.ProjectExplorer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ItemAddedToProjectBatchRule : ModelBatchRule
{
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		foreach (TransactionItem transaction in transactions)
		{
			if (!(transaction is ParentChildTransactionItem { TargetElement: Envoy targetElement } parentChildTransactionItem))
			{
				continue;
			}
			switch (parentChildTransactionItem.ChangeType)
			{
			case ParentChildChangeType.Insert:
			{
				ProjectManager projectManager2 = targetElement.Project.GetProjectManager();
				if (projectManager2 == null)
				{
					break;
				}
				IProjectItemInfo projectItemInfo = targetElement.QueryService<IProjectItemInfo>().FirstOrDefault();
				if (!(targetElement.DocumentTypeIdentifier != "NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager") || projectItemInfo == null || projectManager2.ProjectDataManager.DataItemMap.ContainsKey(targetElement.Name))
				{
					break;
				}
				if (projectManager2.ProjectDataManager.RegisteredExtensionsMap.Count != 0)
				{
					string fileExtensionForItem = targetElement.GetFileExtensionForItem();
					if (projectManager2.ProjectDataManager.RegisteredExtensionsMap.ContainsKey(fileExtensionForItem))
					{
						ProjectExplorerItem projectExplorerItem3 = projectManager2.DataItemMap[projectManager2.ProjectDataManager.RegisteredExtensionsMap[fileExtensionForItem]];
						projectManager2.CreateProjectItem(targetElement, projectExplorerItem3);
						projectExplorerItem3.Expanded = true;
					}
					else
					{
						projectManager2.CreateProjectItem(targetElement, projectManager2.Root);
						projectManager2.Root.Expanded = true;
					}
				}
				else
				{
					Envoy envoy = targetElement.Parent as Envoy;
					ProjectExplorerItem projectExplorerItem4 = projectManager2.FindProjectItem(envoy);
					if (envoy != null && projectExplorerItem4 != null)
					{
						projectManager2.CreateProjectItem(targetElement, projectExplorerItem4);
						projectExplorerItem4.Expanded = true;
					}
					else
					{
						projectManager2.CreateProjectItem(targetElement, projectManager2.Root);
						projectManager2.Root.Expanded = true;
					}
				}
				break;
			}
			case ParentChildChangeType.Remove:
			{
				Envoy envoy2 = parentChildTransactionItem.OldParent as Envoy;
				ProjectManager projectManager3 = envoy2.Project.GetProjectManager();
				if (projectManager3 != null)
				{
					ProjectExplorerItem projectExplorerItem5 = projectManager3.FindProjectItem(targetElement);
					if (projectExplorerItem5 != null && projectExplorerItem5.IsAssociatedWithThisProjectItem(targetElement))
					{
						projectExplorerItem5.RemoveInternal(removeFromProject: false);
					}
				}
				break;
			}
			case ParentChildChangeType.Move:
			{
				ProjectManager projectManager = targetElement.Project.GetProjectManager();
				if (projectManager == null || object.ReferenceEquals(parentChildTransactionItem.OldParent, parentChildTransactionItem.NewParent))
				{
					break;
				}
				ProjectExplorerItem projectExplorerItem = projectManager.FindProjectItem(targetElement);
				if (projectExplorerItem != null)
				{
					Envoy projectItem = targetElement.Parent as Envoy;
					ProjectExplorerItem projectExplorerItem2 = projectManager.FindProjectItem(projectItem);
					if (projectExplorerItem2 == null)
					{
						projectExplorerItem2 = projectManager.Root;
					}
					bool flag = true;
					if (projectExplorerItem.IsChildOf(projectExplorerItem2))
					{
						flag = false;
					}
					if (projectManager.ProjectDataManager.RegisteredExtensionsMap.Count != 0)
					{
						flag = !projectManager.ProjectDataManager.RegisteredExtensionsMap.ContainsKey(targetElement.GetFileExtensionForItem());
					}
					if (flag)
					{
						projectExplorerItem2.Move(projectExplorerItem, expand: false);
					}
				}
				break;
			}
			}
		}
		return TransactionResultStatus.Success;
	}
}
