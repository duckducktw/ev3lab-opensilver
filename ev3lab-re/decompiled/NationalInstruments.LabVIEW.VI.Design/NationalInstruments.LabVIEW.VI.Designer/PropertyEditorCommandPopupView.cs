using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public class PropertyEditorCommandPopupView : INotifyPropertyChanged, IWeakEventListener
{
	private IEnumerable<IPropertyEdit> _sources;

	private PropertyEntry _propertyEntry;

	private ConnectToConnectorPaneCommandView _inputCommand = new ConnectToConnectorPaneCommandView(ParameterCallDirection.Input);

	private ConnectToConnectorPaneCommandView _outputCommand = new ConnectToConnectorPaneCommandView(ParameterCallDirection.Output);

	private SetToAutoCommandView _setToAutoCommand = new SetToAutoCommandView();

	private AccessFromDiagramCommandView _accessFromDiagram = new AccessFromDiagramCommandView();

	private DataItem _sourceItem;

	private XamlElement _observedElement;

	public BindingState BindingState
	{
		get
		{
			if (SourceItem != null)
			{
				if ((SourceItem.CallDirection & ParameterCallDirection.Passthrough) == ParameterCallDirection.Input)
				{
					return BindingState.Input;
				}
				if ((SourceItem.CallDirection & ParameterCallDirection.Passthrough) == ParameterCallDirection.Output)
				{
					return BindingState.Output;
				}
				if ((SourceItem.CallDirection & ParameterCallDirection.Passthrough) == ParameterCallDirection.Passthrough)
				{
					return BindingState.InputOutput;
				}
				return BindingState.Bound;
			}
			return BindingState.Unbound;
		}
	}

	public IEnumerable<IPropertyEdit> Sources
	{
		get
		{
			return _sources ?? Enumerable.Empty<IPropertyEdit>();
		}
		set
		{
			_sources = value;
			ConnectToModel();
			RaisePropertyChanged("Sources");
			RaisePropertyChanged("BindingState");
		}
	}

	public PropertyEntry PropertyEntry
	{
		get
		{
			return _propertyEntry;
		}
		set
		{
			_propertyEntry = value;
			ConnectToModel();
			RaisePropertyChanged("PropertyEntry");
			RaisePropertyChanged("BindingState");
		}
	}

	private ConnectToConnectorPaneCommandView SetAsInputCommand => _inputCommand;

	private ConnectToConnectorPaneCommandView SetAsOutputCommand => _outputCommand;

	private SetToAutoCommandView SetToAutoCommand => _setToAutoCommand;

	private AccessFromDiagramCommandView AccessFromDiagram => _accessFromDiagram;

	public IEnumerable<IPropertyCommandView> Commands
	{
		get
		{
			yield return SetToAutoCommand;
			yield return AccessFromDiagram;
			yield return SetAsInputCommand;
			yield return SetAsOutputCommand;
		}
	}

	private IEnumerable<XamlElement> FrontPanelSources => Sources.OfType<XamlElement>();

	private XamlElement ObservedElement
	{
		get
		{
			return _observedElement;
		}
		set
		{
			if (!object.ReferenceEquals(_observedElement, value))
			{
				if (_observedElement != null)
				{
					PropertyChangedEventManager.RemoveListener(_observedElement, this, "Bindings");
				}
				_observedElement = value;
				if (_observedElement != null)
				{
					PropertyChangedEventManager.AddListener(_observedElement, this, "Bindings");
				}
			}
		}
	}

	private DataItem SourceItem
	{
		get
		{
			return _sourceItem;
		}
		set
		{
			if (!object.ReferenceEquals(_sourceItem, value))
			{
				if (_sourceItem != null)
				{
					PropertyChangedEventManager.RemoveListener(_sourceItem, this, "CallDirection");
				}
				_sourceItem = value;
				if (_sourceItem != null)
				{
					PropertyChangedEventManager.AddListener(_sourceItem, this, "CallDirection");
				}
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "Bindings")
			{
				ConnectToDataItem();
			}
			RaisePropertyChanged("BindingState");
			return true;
		}
		return false;
	}

	private void ConnectToModel()
	{
		if (FrontPanelSources.Count() != 1)
		{
			ObservedElement = null;
			return;
		}
		ObservedElement = FrontPanelSources.First();
		ConnectToDataItem();
	}

	private void ConnectToDataItem()
	{
		if (ObservedElement != null)
		{
			SourceItem = ObservedElement.GetDataItemForBoundProperty(ObservedElement.PropertyIdentifierFromPropertyEntry(_propertyEntry));
		}
		else
		{
			SourceItem = null;
		}
	}
}
