using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class VirtualInstrumentEditor : ElementViewModel
{
	private ObservableCollection<DataItemEditor> _dataItems = new ObservableCollection<DataItemEditor>();

	public VirtualInstrument VirtualInstrument => (VirtualInstrument)Element;

	public ObservableCollection<DataItemEditor> DataItems => _dataItems;

	public VirtualInstrumentEditor(VirtualInstrument vi)
		: base(vi)
	{
		RecreateDataItems();
	}

	protected override void ViewElementCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		base.ViewElementCollectionChanged(sender, e);
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (DataItem item2 in e.NewItems.OfType<DataItem>())
			{
				if (item2.File != null)
				{
					int newStartingIndex = e.NewStartingIndex;
					if (newStartingIndex >= 0 && newStartingIndex <= _dataItems.Count)
					{
						_dataItems.Insert(newStartingIndex, new DataItemEditor(item2));
					}
					else
					{
						_dataItems.Add(new DataItemEditor(item2));
					}
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (DataItem item in e.OldItems.OfType<DataItem>())
			{
				ObservableCollection<DataItemEditor> dataItems = _dataItems;
				Func<DataItemEditor, bool> predicate = (DataItemEditor d) => d.Element == item;
				RemoveDataItem(dataItems.FirstOrDefault(predicate));
			}
			break;
		}
		}
	}

	private void RecreateDataItems()
	{
		ClearDataItems();
		foreach (DataItem dataItem in VirtualInstrument.DataItems)
		{
			_dataItems.Add(new DataItemEditor(dataItem));
		}
	}

	private void ClearDataItems()
	{
		_dataItems.Clear();
	}

	private void RemoveDataItem(DataItemEditor editor)
	{
		if (editor != null)
		{
			_dataItems.Remove(editor);
		}
	}
}
