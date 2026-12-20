using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.ProjectExplorer.ProjectFolder;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer.Modeling;

public class ProjectExplorerItem : INotifyPropertyChanged, IWeakEventListener, IProjectItemInfo, IProjectDragDropSupport, IProjectCopyPasteSupport, IProjectItemOverlaySupport
{
	private const string DragDropDataFormatString = "ProjectItem";

	private const string DropInsertionIndexDataFormatString = "ProjectExplorerItemInsertionIndex";

	private Envoy _projectItem;

	private bool _listening;

	private bool _hidden;

	private bool _isSelected;

	private bool _expanded;

	private double _opacity = 1.0;

	private bool _isInCutState;

	internal static string ClipboardTextPrefix = "ProjectItem:";

	private CollectionViewSource _collectionViewSource;

	public ProjectManager ProjectManager { get; internal set; }

	internal ProjectDataItem DataItem { get; set; }

	internal ObservableCollection<ProjectExplorerItem> ProjectItemChildren { get; set; }

	internal ProjectExplorerItem Parent { get; set; }

	public QualifiedName QualifiedName => DataItem.QualifiedName;

	public ITransactionManager TransactionManager => DataItem.TransactionManager;

	internal Envoy Envoy
	{
		get
		{
			if (_projectItem == null)
			{
				ResolveProjectItem();
			}
			return _projectItem;
		}
	}

	public bool IsDirty { get; internal set; }

	internal virtual ITransactionManager TransactionManagerForDirty
	{
		get
		{
			if (Envoy is SourceFileReference && Envoy.Definition != null)
			{
				return Envoy.Definition.TransactionManager;
			}
			return null;
		}
	}

	public string DisplayName
	{
		get
		{
			IProjectItemInfo itemInfoService = GetItemInfoService();
			string text = ((itemInfoService == null) ? DataItem.QualifiedName.Leaf : itemInfoService.DisplayName);
			if (IsDirty)
			{
				text += " *";
			}
			return text;
		}
	}

	public ImageSource Icon => GetItemInfoService()?.Icon;

	public bool Hidden
	{
		get
		{
			IProjectItemInfo itemInfoService = GetItemInfoService();
			if (itemInfoService != null)
			{
				_hidden = itemInfoService.Hidden;
			}
			return _hidden;
		}
		internal set
		{
			_hidden = value;
			OnPropertyChanged("Hidden");
		}
	}

	public string FullPath
	{
		get
		{
			IProjectItemInfo itemInfoService = GetItemInfoService();
			if (itemInfoService != null)
			{
				return itemInfoService.FullPath;
			}
			return string.Empty;
		}
	}

	public bool CanHaveChildren => GetItemInfoService()?.CanHaveChildren ?? false;

	public bool CanAddChildren => GetItemInfoService()?.CanAddChildren ?? false;

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public bool Expanded
	{
		get
		{
			return _expanded;
		}
		set
		{
			if (_expanded != value)
			{
				_expanded = value;
				OnPropertyChanged("Expanded");
			}
		}
	}

	public double Opacity
	{
		get
		{
			return _opacity;
		}
		set
		{
			_opacity = value;
		}
	}

	public ContainerSortType SortType
	{
		get
		{
			return DataItem.SortType;
		}
		internal set
		{
			DataItem.SortType = value;
		}
	}

	public ContainerSortType ActualSortType
	{
		get
		{
			if (SortType == ContainerSortType.SameAsParent && Parent != null)
			{
				return Parent.ActualSortType;
			}
			return SortType;
		}
	}

	public virtual string SortName => "_item:" + DataItem.QualifiedName;

	public bool IsInCutState
	{
		get
		{
			return _isInCutState;
		}
		set
		{
			if (_isInCutState != value)
			{
				_isInCutState = value;
				if (_isInCutState)
				{
					ProjectManager.ProjectItemCutStateList.Add(this);
					GrayOutItemControl(grayOut: true);
				}
				else
				{
					ProjectManager.ProjectItemCutStateList.Remove(this);
					GrayOutItemControl(grayOut: false);
				}
			}
		}
	}

	public ImageSource TopLeftOverlay
	{
		get
		{
			if (Envoy != null)
			{
				IEnumerable<IProjectItemOverlaySupport> enumerable = Envoy.QueryService<IProjectItemOverlaySupport>();
				if (enumerable != null && enumerable.Count() > 0)
				{
					foreach (IProjectItemOverlaySupport item in enumerable)
					{
						if (item.TopLeftOverlay != null)
						{
							return item.TopLeftOverlay;
						}
					}
				}
			}
			return null;
		}
	}

	public ImageSource TopRightOverlay
	{
		get
		{
			if (Envoy != null)
			{
				IEnumerable<IProjectItemOverlaySupport> enumerable = Envoy.QueryService<IProjectItemOverlaySupport>();
				if (enumerable != null && enumerable.Count() > 0)
				{
					foreach (IProjectItemOverlaySupport item in enumerable)
					{
						if (item.TopRightOverlay != null)
						{
							return item.TopRightOverlay;
						}
					}
				}
			}
			return null;
		}
	}

	public ImageSource BottomLeftOverlay
	{
		get
		{
			if (Envoy != null)
			{
				IEnumerable<IProjectItemOverlaySupport> enumerable = Envoy.QueryService<IProjectItemOverlaySupport>();
				if (enumerable != null && enumerable.Count() > 0)
				{
					foreach (IProjectItemOverlaySupport item in enumerable)
					{
						if (item.BottomLeftOverlay != null)
						{
							return item.BottomLeftOverlay;
						}
					}
				}
			}
			return null;
		}
	}

	public ImageSource BottomRightOverlay
	{
		get
		{
			if (Envoy != null)
			{
				IEnumerable<IProjectItemOverlaySupport> enumerable = Envoy.QueryService<IProjectItemOverlaySupport>();
				if (enumerable != null && enumerable.Count() > 0)
				{
					foreach (IProjectItemOverlaySupport item in enumerable)
					{
						if (item.BottomRightOverlay != null)
						{
							return item.BottomRightOverlay;
						}
					}
				}
			}
			return null;
		}
	}

	public ICollectionView Children
	{
		get
		{
			if (_collectionViewSource == null)
			{
				CreateCollectionView();
			}
			return _collectionViewSource.View;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	internal ProjectExplorerItem(ProjectDataItem dataItem, ProjectManager projectManager)
	{
		ProjectItemChildren = new ObservableCollection<ProjectExplorerItem>();
		DataItem = dataItem;
		ProjectManager = projectManager;
		projectManager.DataItemMap.Add(dataItem, this);
		if (dataItem.Parent is ProjectDataItem)
		{
			Parent = ProjectManager.DataItemMap[dataItem.Parent as ProjectDataItem];
			Parent.ProjectItemChildren.Add(this);
		}
		else if (dataItem.Parent is ProjectDataManager)
		{
			projectManager.Roots.Add(this);
		}
		ResolveProjectItem();
	}

	internal Envoy ResolveProjectItem()
	{
		if (_projectItem == null && ProjectManager.AssociatedProject != null)
		{
			IQualifiedObject qualifiedObject = ProjectManager.AssociatedProject.Resolve(DataItem.QualifiedName).FirstOrDefault();
			if (qualifiedObject != null)
			{
				_projectItem = qualifiedObject as Envoy;
				if (_projectItem != null)
				{
					Init();
				}
			}
		}
		return null;
	}

	internal bool IsAssociatedWithThisProjectItem(Envoy projectItem)
	{
		return object.ReferenceEquals(_projectItem, projectItem);
	}

	private void StartListener()
	{
		if (!_listening && _projectItem != null)
		{
			_listening = true;
			PropertyChangedEventManager.AddListener(_projectItem, this, string.Empty);
			if (TransactionManagerForDirty != null)
			{
				PropertyChangedEventManager.AddListener((INotifyPropertyChanged)TransactionManagerForDirty, this, string.Empty);
			}
		}
	}

	private void Init()
	{
		StartListener();
	}

	private void Uninit()
	{
		if (_listening && _projectItem != null)
		{
			PropertyChangedEventManager.RemoveListener(_projectItem, this, string.Empty);
			if (TransactionManagerForDirty != null)
			{
				PropertyChangedEventManager.RemoveListener((INotifyPropertyChanged)TransactionManagerForDirty, this, string.Empty);
			}
			_listening = false;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public string GetMergeScriptData()
	{
		if (_projectItem != null)
		{
			List<Envoy> list = new List<Envoy>();
			for (Element parent = Envoy.Parent; parent != null; parent = parent.Parent)
			{
				if (parent is Envoy item)
				{
					list.Add(item);
				}
			}
			IProvideMergeScriptDataForChildren provideMergeScriptDataForChildren = null;
			foreach (Envoy item2 in list)
			{
				IEnumerable<IProvideMergeScriptDataForChildren> enumerable = item2.QueryService<IProvideMergeScriptDataForChildren>();
				if (enumerable != null && enumerable.Count() > 0)
				{
					provideMergeScriptDataForChildren = enumerable.First();
					break;
				}
			}
			if (provideMergeScriptDataForChildren != null)
			{
				return provideMergeScriptDataForChildren.GetMergeScriptDataForItem(Envoy);
			}
			IEnumerable<IProvideMergeScriptData> enumerable2 = Envoy.QueryService<IProvideMergeScriptData>();
			if (enumerable2 != null && enumerable2.Count() > 0)
			{
				IProvideMergeScriptData provideMergeScriptData = enumerable2.First();
				return provideMergeScriptData.MergeScriptData;
			}
		}
		return string.Empty;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is ITransactionManager)
			{
				OnTransactionManagerPropertyChanged(sender, (PropertyChangedEventArgs)e);
				return true;
			}
			if (sender is Envoy)
			{
				OnEnvoyPropertyChanged(this, (PropertyChangedEventArgs)e);
				return true;
			}
		}
		return false;
	}

	private void OnEnvoyPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name")
		{
			if (Envoy != null && !DataItem.QualifiedName.Equals(Envoy.Name))
			{
				DataItem.QualifiedName = Envoy.Name;
				OnPropertyChanged("DisplayName");
				if (Parent != null)
				{
					Parent.RefreshCollectionView();
				}
			}
		}
		else if (e.PropertyName == "StoragePath")
		{
			OnPropertyChanged("FullPath");
		}
		else if (e.PropertyName == "ReferencedFile")
		{
			if (Envoy is SourceFileReference { ReferencedFileLoaded: not false } sourceFileReference)
			{
				PropertyChangedEventManager.AddListener((INotifyPropertyChanged)sourceFileReference.ReferencedFile.TransactionManager, this, string.Empty);
			}
			OnPropertyChanged("DisplayName");
		}
	}

	private void OnTransactionManagerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsDirty" && TransactionManagerForDirty != null)
		{
			IsDirty = TransactionManagerForDirty.IsDirty;
			OnPropertyChanged("DisplayName");
		}
	}

	internal IProjectDragDropSupport GetDragDropService()
	{
		if (Envoy != null)
		{
			return Envoy.QueryService<IProjectDragDropSupport>().FirstOrDefault();
		}
		return null;
	}

	internal IProjectCopyPasteSupport GetCopyPasteService()
	{
		if (Envoy != null)
		{
			return Envoy.QueryService<IProjectCopyPasteSupport>().FirstOrDefault();
		}
		return null;
	}

	internal IProjectItemInfo GetItemInfoService()
	{
		if (Envoy != null)
		{
			return Envoy.QueryService<IProjectItemInfo>().FirstOrDefault();
		}
		return null;
	}

	public bool CanRename()
	{
		return GetItemInfoService()?.CanRename() ?? false;
	}

	public void OnRename(string name)
	{
		GetItemInfoService()?.OnRename(name);
	}

	public void OnExpanded(bool isExpanded)
	{
		GetItemInfoService()?.OnExpanded(isExpanded);
	}

	public void EditDocument()
	{
		IProjectItemInfo itemInfoService = GetItemInfoService();
		itemInfoService.EditDocument();
	}

	public void ExpandAll(bool expand)
	{
		Expanded = expand;
		foreach (ProjectExplorerItem projectItemChild in ProjectItemChildren)
		{
			projectItemChild.ExpandAll(expand);
		}
	}

	private void CreateCollectionView()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (_collectionViewSource == null)
		{
			_collectionViewSource = new CollectionViewSource();
			_collectionViewSource.Source = ProjectItemChildren;
			UpdateSort();
		}
	}

	private void RefreshCollectionView()
	{
		if (_collectionViewSource != null && ((Collection<SortDescription>)(object)_collectionViewSource.SortDescriptions).Count != 0)
		{
			_collectionViewSource.View.Refresh();
		}
	}

	public int IndexOfItem(ProjectExplorerItem childItem)
	{
		if (_collectionViewSource != null && ActualSortType != ContainerSortType.Custom)
		{
			return ((IEnumerable)_collectionViewSource.View).Cast<ProjectExplorerItem>().ToList().IndexOf(childItem);
		}
		return ProjectItemChildren.IndexOf(childItem);
	}

	public void Refresh()
	{
		OnPropertyChanged("Hidden");
		OnPropertyChanged("DisplayName");
		OnPropertyChanged("Icon");
		OnPropertyChanged("TopLeftOverlay");
		OnPropertyChanged("TopRightOverlay");
		OnPropertyChanged("BottomLeftOverlay");
		OnPropertyChanged("BottomRightOverlay");
	}

	public void UpdateSortType(ContainerSortType sortType)
	{
		if (SortType != sortType)
		{
			SortType = sortType;
			UpdateSort();
			if (ProjectManager.ProjectDataManager.TransactionManager != null)
			{
				ProjectManager.ProjectDataManager.TransactionManager.DefaultDirtyState = true;
			}
		}
	}

	private void UpdateSort()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (_collectionViewSource == null)
		{
			return;
		}
		if (ActualSortType == ContainerSortType.ByName)
		{
			((Collection<SortDescription>)(object)_collectionViewSource.SortDescriptions).Add(new SortDescription("SortName", ListSortDirection.Ascending));
		}
		else if (ActualSortType == ContainerSortType.Custom)
		{
			SortChildren();
			((Collection<SortDescription>)(object)_collectionViewSource.SortDescriptions).Clear();
		}
		foreach (ProjectExplorerItem projectItemChild in ProjectItemChildren)
		{
			if (projectItemChild.SortType == ContainerSortType.SameAsParent)
			{
				projectItemChild.UpdateSort();
			}
		}
	}

	private void SortChildren()
	{
		if (_collectionViewSource == null || ((Collection<SortDescription>)(object)_collectionViewSource.SortDescriptions).Count == 0)
		{
			return;
		}
		List<ProjectExplorerItem> list = new List<ProjectExplorerItem>();
		foreach (ProjectExplorerItem item in (IEnumerable)_collectionViewSource.View)
		{
			list.Add(item);
		}
		ProjectItemChildren.Clear();
		foreach (ProjectExplorerItem item2 in list)
		{
			ProjectItemChildren.Add(item2);
		}
	}

	public NationalInstruments.Core.Platform.Restricted.IDataObject CreateDragDropData()
	{
		NationalInstruments.Core.Platform.Restricted.IDataObject dataObject = new NationalInstruments.Core.Platform.Restricted.DataObject("ProjectItem", this);
		AddMergeScriptData(dataObject);
		return dataObject;
	}

	internal void AddMergeScriptData(NationalInstruments.Core.Platform.Restricted.IDataObject data)
	{
		string mergeScriptData = GetMergeScriptData();
		if (!string.IsNullOrEmpty(mergeScriptData))
		{
			data.SetData("System.String", mergeScriptData);
		}
	}

	public static void AddDropInsertionIndexData(NationalInstruments.Core.Platform.Restricted.IDataObject dropData, int insertionIndex)
	{
		dropData.SetData("ProjectExplorerItemInsertionIndex", insertionIndex);
	}

	public static ProjectExplorerItem GetDragDropData(NationalInstruments.Core.Platform.Restricted.IDataObject data)
	{
		return data.GetData("ProjectItem") as ProjectExplorerItem;
	}

	public static int GetDropInsertionIndexData(NationalInstruments.Core.Platform.Restricted.IDataObject data)
	{
		return (int)data.GetData("ProjectExplorerItemInsertionIndex");
	}

	private void GrayOutItemControl(bool grayOut)
	{
		if (grayOut)
		{
			Opacity = 0.5;
		}
		else
		{
			Opacity = 1.0;
		}
		OnPropertyChanged("Opacity");
	}

	public void SetClipboardText()
	{
		PlatformClipboard.SetText(ClipboardTextPrefix + DataItem.QualifiedName.ToString());
	}

	internal void CopyItemHierarchy(ProjectExplorerItem projectItem)
	{
		SourceFileReference sourceFileReference = projectItem.Envoy as SourceFileReference;
		ProjectFolderData projectFolderData = projectItem.Envoy.Definition as ProjectFolderData;
		if (sourceFileReference == null && projectFolderData == null)
		{
			return;
		}
		Envoy envoy = null;
		if (sourceFileReference != null)
		{
			envoy = Envoy.Project.AddNewSourceFileReference(sourceFileReference.DocumentTypeIdentifier, sourceFileReference.Name);
		}
		else
		{
			envoy = Envoy.Project.AddNewEmbeddedProjectReference("NationalInstruments.ProjectExplorer.ProjectFolder.ProjectFolderData", projectFolderData.Name);
			(envoy.Definition as ProjectFolderData).Init(ProjectFolderContainerType.Folder);
		}
		List<ProjectExplorerItem> list = new List<ProjectExplorerItem>();
		foreach (ProjectExplorerItem projectItemChild in projectItem.ProjectItemChildren)
		{
			list.Add(projectItemChild);
		}
		ProjectExplorerItem projectExplorerItem = ProjectManager.CreateProjectItem(envoy, null);
		foreach (ProjectExplorerItem item in list)
		{
			IProjectCopyPasteSupport copyPasteService = item.GetCopyPasteService();
			if (copyPasteService != null)
			{
				projectExplorerItem.CopyItemHierarchy(item);
			}
		}
		Move(projectExplorerItem, Expanded);
	}

	public bool CanDrag()
	{
		return GetDragDropService()?.CanDrag() ?? false;
	}

	public void OnDrag(NationalInstruments.Core.Platform.Restricted.IDataObject dragData)
	{
		GetDragDropService()?.OnDrag(dragData);
	}

	public bool CanDrop(NationalInstruments.Core.Platform.Restricted.IDataObject dropItemData)
	{
		IProjectDragDropSupport dragDropService = GetDragDropService();
		if (dragDropService != null)
		{
			ProjectExplorerItem dragDropData = GetDragDropData(dropItemData);
			if (dragDropData != null && dragDropData.GetDragDropService() != null)
			{
				return dragDropService.CanDrop(dropItemData);
			}
		}
		return false;
	}

	public void OnDrop(NationalInstruments.Core.Platform.Restricted.IDataObject dropItemData)
	{
		GetDragDropService()?.OnDrop(dropItemData);
	}

	public bool CanCopy()
	{
		IProjectCopyPasteSupport copyPasteService = GetCopyPasteService();
		if (copyPasteService != null && !ProjectManager.DisableCutCopyPasteSupport)
		{
			return copyPasteService.CanCopy();
		}
		return false;
	}

	public void OnCopy()
	{
		IProjectCopyPasteSupport copyPasteService = GetCopyPasteService();
		if (copyPasteService != null && !ProjectManager.DisableCutCopyPasteSupport)
		{
			copyPasteService.OnCopy();
		}
	}

	public bool CanCut()
	{
		IProjectCopyPasteSupport copyPasteService = GetCopyPasteService();
		if (copyPasteService != null && !ProjectManager.DisableCutCopyPasteSupport)
		{
			return copyPasteService.CanCut();
		}
		return false;
	}

	public void OnCut()
	{
		IProjectCopyPasteSupport copyPasteService = GetCopyPasteService();
		if (copyPasteService != null && !ProjectManager.DisableCutCopyPasteSupport)
		{
			copyPasteService.OnCut();
		}
	}

	public bool CanPaste()
	{
		IProjectCopyPasteSupport copyPasteService = GetCopyPasteService();
		if (copyPasteService != null && !ProjectManager.DisableCutCopyPasteSupport)
		{
			return copyPasteService.CanPaste();
		}
		return false;
	}

	public void OnPaste()
	{
		IProjectCopyPasteSupport copyPasteService = GetCopyPasteService();
		if (copyPasteService != null && !ProjectManager.DisableCutCopyPasteSupport)
		{
			copyPasteService.OnPaste();
		}
	}

	public void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChangedEventArgs e = new PropertyChangedEventArgs(name);
			PropertyChanged(this, e);
		}
	}

	public bool IsChildOf(ProjectExplorerItem parentItem)
	{
		return object.ReferenceEquals(Parent, parentItem);
	}

	public bool IsDescendantOf(ProjectExplorerItem parentItem)
	{
		return (from item in parentItem.DataItem.GetDescendantsBreadthFirst(null).OfType<ProjectDataItem>()
			where object.ReferenceEquals(item, DataItem)
			select item).Count() != 0;
	}

	public void Delete(bool prompt)
	{
		if (Envoy != null)
		{
			SourceFileReference sourceFileReference = Envoy as SourceFileReference;
			Document document = null;
			if (sourceFileReference != null && sourceFileReference.ReferencedFileLoaded)
			{
				document = ProjectManager.ProjectDataManager.DocumentManager.ActiveProject.GetDocument(sourceFileReference.ReferencedFile);
			}
			document?.Delete(prompt, null, null);
		}
	}

	public void Remove()
	{
		RemoveInternal(removeFromProject: true);
	}

	internal void RemoveInternal(bool removeFromProject)
	{
		if (Parent != null)
		{
			List<Envoy> list = null;
			if (removeFromProject)
			{
				list = new List<Envoy>();
			}
			Parent.ProjectItemChildren.Remove(this);
			foreach (ProjectDataItem item in DataItem.GetSelfAndDescendantsBreadthFirst(null).OfType<ProjectDataItem>())
			{
				if (removeFromProject)
				{
					Envoy envoy = ProjectManager.DataItemMap[item].Envoy;
					if (envoy != null)
					{
						list.Add(envoy);
					}
				}
				ProjectManager.DataItemMap[item].Parent = null;
				ProjectManager.DataItemMap[item].Uninit();
				ProjectManager.DataItemMap.Remove(item);
			}
			IActiveTransaction activeTransaction = null;
			if (TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction)
			{
				activeTransaction = TransactionManager.BeginTransaction("Remove data item", TransactionPurpose.User);
			}
			DataItem.RemoveItem();
			activeTransaction?.Commit();
			if (list == null || list.Count <= 0)
			{
				return;
			}
			{
				foreach (Envoy item2 in list)
				{
					RemoveItemFromProject(item2);
				}
				return;
			}
		}
		throw new InvalidOperationException("Cannot call Remove() on the root item");
	}

	private void RemoveItemFromProject(Envoy item)
	{
		SourceFileReference sourceFileRef = item as SourceFileReference;
		Document document = null;
		if (sourceFileRef != null && sourceFileRef.ReferencedFileLoaded)
		{
			document = ProjectManager.ProjectDataManager.DocumentManager.ActiveProject.GetDocument(sourceFileRef.ReferencedFile);
		}
		if (document != null)
		{
			ProjectManager.ProjectDataManager.DocumentManager.CloseDocument(document, promptToSave: true, (bool success) =>
			{
				if (success)
				{
					sourceFileRef.RemoveFromProject();
				}
			});
		}
		else
		{
			item.RemoveFromProject();
		}
	}

	public void Move(ProjectExplorerItem itemToMove, bool expand)
	{
		InsertItem(-1, itemToMove, expand);
	}

	public void InsertItem(int insertionIndex, ProjectExplorerItem childItem, bool expand)
	{
		int num = insertionIndex;
		if (num == -1 || num >= ProjectItemChildren.Count)
		{
			num = ((!childItem.IsChildOf(this)) ? ProjectItemChildren.Count : (ProjectItemChildren.Count - 1));
		}
		if (childItem.IsChildOf(this) && IndexOfItem(childItem) == num)
		{
			return;
		}
		ContainerSortType actualSortType = childItem.ActualSortType;
		if (ActualSortType != ContainerSortType.Custom && insertionIndex != -1)
		{
			SortChildren();
			SortType = ContainerSortType.Custom;
			UpdateSort();
		}
		if (!childItem.IsChildOf(this))
		{
			DataItem.Children.Add(childItem.DataItem);
			if (childItem.Parent != null)
			{
				childItem.Parent.ProjectItemChildren.Remove(childItem);
			}
			childItem.Parent = this;
		}
		else
		{
			ProjectItemChildren.Remove(childItem);
		}
		ProjectItemChildren.Insert(num, childItem);
		if (expand != Expanded)
		{
			Expanded = expand;
		}
		if (actualSortType != childItem.ActualSortType)
		{
			childItem.UpdateSort();
		}
	}
}
