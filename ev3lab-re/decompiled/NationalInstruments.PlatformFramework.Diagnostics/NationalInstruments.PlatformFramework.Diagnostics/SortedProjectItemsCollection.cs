using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public class SortedProjectItemsCollection : ObservableCollection<ProjectItemViewModel>, IWeakEventListener
{
	private IDocumentManager _projectManager;

	public IDocumentManager ProjectManager
	{
		get
		{
			return _projectManager;
		}
		set
		{
			value.VerifyArgumentIsNotNull("value");
			_projectManager = value;
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(_projectManager.ActiveProject.ProjectItems, this);
			Clear();
			Envoy[] array = _projectManager.ActiveProject.ProjectItems.ToArray();
			Array.Sort(array, (Envoy x, Envoy y) => string.Compare(x.Name.Leaf, y.Name.Leaf, StringComparison.CurrentCulture));
			ProjectItemViewModel[] array2 = new ProjectItemViewModel[array.Length];
			for (int num = 0; num < array2.Length; num++)
			{
				array2[num] = new ProjectItemViewModel(array[num]);
				PropertyChangedEventManager.AddListener(array[num], this, string.Empty);
			}
			this.AddRange(array2);
		}
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (Envoy item in e.OldItems)
			{
				Predicate<ProjectItemViewModel> match = (ProjectItemViewModel x) => x.ItemData.Equals(item);
				Remove(this.Find(match));
			}
		}
		if (e.NewItems == null)
		{
			return;
		}
		foreach (Envoy newItem in e.NewItems)
		{
			PropertyChangedEventManager.AddListener(newItem, this, string.Empty);
			InsertItemSorted(new ProjectItemViewModel(newItem));
		}
	}

	private void OnNameChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name")
		{
			ProjectItemViewModel projectItemViewModel = this.Find((ProjectItemViewModel x) => x.ItemData.Equals(sender));
			Remove(projectItemViewModel);
			InsertItemSorted(projectItemViewModel);
		}
	}

	private void InsertItemSorted(ProjectItemViewModel model)
	{
		int num = 0;
		int num2 = Count;
		while (num < num2)
		{
			int num3 = (num + num2) / 2;
			if (string.Compare(model.Name.Leaf, base[num3].Name.Leaf, StringComparison.CurrentCulture) >= 0)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3;
			}
		}
		int index = num2;
		base.InsertItem(index, model);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			OnNameChanged(sender, (PropertyChangedEventArgs)e);
			return true;
		}
		if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			OnCollectionChanged(sender, (NotifyCollectionChangedEventArgs)e);
			return true;
		}
		return false;
	}
}
