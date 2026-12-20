using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class DataItemBindingObservableView : INotifyCollectionChanged, IEnumerable<DataItemDPBinding>, IEnumerable, INotifyPropertyChanged
{
	private DataItem _dataItem;

	public int Count
	{
		get
		{
			if (_dataItem.VirtualInstrument == null)
			{
				return 0;
			}
			return _dataItem.VirtualInstrument.BindingManager.GetBoundControls(_dataItem).Count();
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event NotifyCollectionChangedEventHandler CollectionChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public DataItemBindingObservableView(DataItem dataItem)
	{
		_dataItem = dataItem;
		_dataItem.PropertyChanged += _dataItem_PropertyChanged;
	}

	private void _dataItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "DPBindingsView" && CollectionChanged != null)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
			OnCountChanged();
		}
	}

	public IEnumerator<DataItemDPBinding> GetEnumerator()
	{
		if (_dataItem.VirtualInstrument == null)
		{
			return Enumerable.Empty<DataItemDPBinding>().GetEnumerator();
		}
		return _dataItem.DPBindings().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (_dataItem.VirtualInstrument == null)
		{
			return Enumerable.Empty<DataItemDPBinding>().GetEnumerator();
		}
		return _dataItem.DPBindings().GetEnumerator();
	}

	public override string ToString()
	{
		string result = string.Empty;
		if (_dataItem.VirtualInstrument != null)
		{
			result = string.Join("\n", from dp in _dataItem.DPBindings()
				select dp.ToString());
		}
		return result;
	}

	private void OnCountChanged()
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs("Count"));
		}
	}
}
