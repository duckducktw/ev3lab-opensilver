using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class GrowableNodeGlyphsViewModel<T> : ElementBoundsViewModel where T : Node, IViewVerticalGrowNode
{
	private bool _dataTypeChanged;

	private bool _terminalCollectionChanged;

	private bool _modelChanged;

	private Func<List<Terminal>> _terminalsToWatchForTypeChanges;

	public T Model => (T)Element;

	public GrowableNodeGlyphsViewModel(T element, Func<List<Terminal>> terminalsToWatchForTypeChanges)
		: base(element)
	{
		_terminalsToWatchForTypeChanges = terminalsToWatchForTypeChanges;
		AddListeners(element);
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		base.Rebind(oldElement, newElement);
		if (!object.ReferenceEquals(oldElement, newElement))
		{
			RemoveListeners(oldElement);
			AddListeners(newElement);
			NotifyTerminalCollectionChanged();
			NotifyDataTypeChanged();
			NotifyModelChanged();
		}
	}

	protected override void UserModificationComplete()
	{
		base.UserModificationComplete();
		if (_terminalCollectionChanged)
		{
			NotifyTerminalCollectionChanged();
		}
		if (_dataTypeChanged)
		{
			NotifyDataTypeChanged();
		}
		if (_modelChanged)
		{
			NotifyModelChanged();
		}
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "DataType")
		{
			_dataTypeChanged = true;
			NeedUserModificationComplete();
		}
		if (propertyName == "Model")
		{
			_modelChanged = true;
			NeedUserModificationComplete();
		}
	}

	protected override void ViewElementCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		base.ViewElementCollectionChanged(sender, e);
		if (!(sender is IParentChildCollection<Terminal>))
		{
			return;
		}
		if (e.OldItems != null)
		{
			foreach (Terminal oldItem in e.OldItems)
			{
				PropertyChangedEventManager.RemoveListener(oldItem, this, "DataType");
			}
		}
		if (e.NewItems != null)
		{
			foreach (Terminal newItem in e.NewItems)
			{
				PropertyChangedEventManager.AddListener(newItem, this, "DataType");
			}
		}
		_terminalCollectionChanged = true;
		NeedUserModificationComplete();
	}

	private void NotifyTerminalCollectionChanged()
	{
		_terminalCollectionChanged = false;
		NotifyPropertyChanged("TerminalsCount");
	}

	private void NotifyDataTypeChanged()
	{
		_dataTypeChanged = false;
		NotifyPropertyChanged("TerminalDataType");
	}

	private void NotifyModelChanged()
	{
		_modelChanged = false;
		NotifyPropertyChanged("Model");
	}

	private void AddListeners(Element element)
	{
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(((Connectable)element).Terminals, this);
		foreach (Terminal item in _terminalsToWatchForTypeChanges())
		{
			PropertyChangedEventManager.AddListener(item, this, "DataType");
		}
	}

	private void RemoveListeners(Element element)
	{
		foreach (Terminal item in _terminalsToWatchForTypeChanges())
		{
			PropertyChangedEventManager.RemoveListener(item, this, "DataType");
		}
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(((Connectable)element).Terminals, this);
	}
}
