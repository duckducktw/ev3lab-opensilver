using System;
using System.Collections.Specialized;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

public class SelectedItemHelper
{
	private ListModelElement _sourceList;

	private XamlElement _selectedItem;

	public XamlElement SelectedItem
	{
		get
		{
			return _selectedItem;
		}
		set
		{
			if (!object.ReferenceEquals(SelectedItem, value))
			{
				SelectedIndex = _sourceList.IndexOf(value);
				_selectedItem = value;
				RaiseSelectedItemChanged();
			}
		}
	}

	private int SelectedIndex { get; set; }

	public event EventHandler SelectedItemChanged;

	public SelectedItemHelper(ListModelElement sourceList)
	{
		_sourceList = sourceList;
		_sourceList.CollectionChanged += OnSourceCollectionChanged;
		ComputeSelectedItem(-1);
	}

	private void OnSourceCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		int proposedIndex = SelectedIndex;
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			if (e.NewStartingIndex <= SelectedIndex)
			{
				proposedIndex = e.NewItems.Count + e.NewStartingIndex;
			}
			break;
		case NotifyCollectionChangedAction.Remove:
		{
			_ = e.OldStartingIndex;
			int num = e.OldStartingIndex + e.OldItems.Count;
			if (num < SelectedIndex)
			{
				proposedIndex = SelectedIndex - e.OldItems.Count;
			}
			break;
		}
		}
		ComputeSelectedItem(proposedIndex);
	}

	private void ComputeSelectedItem(int proposedIndex)
	{
		if (_sourceList.Count == 0)
		{
			SelectedIndex = -1;
			SelectedItem = null;
		}
		else if (proposedIndex < 0)
		{
			SelectedIndex = 0;
			SelectedItem = _sourceList[0];
		}
		else if (proposedIndex >= _sourceList.Count)
		{
			SelectedIndex = _sourceList.Count - 1;
			SelectedItem = _sourceList[SelectedIndex];
		}
		else
		{
			SelectedIndex = proposedIndex;
			SelectedItem = _sourceList[SelectedIndex];
		}
	}

	private void RaiseSelectedItemChanged()
	{
		SelectedItemChanged?.Invoke(this, EventArgs.Empty);
	}
}
