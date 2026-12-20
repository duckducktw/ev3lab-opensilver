using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public class ConnectToConnectorPaneCommand : BasePropertyCommand
{
	private ParameterCallDirection _callDirection;

	private XamlElement _element;

	private PropertyEntry _entry;

	public ConnectToConnectorPaneCommand(ParameterCallDirection callDirection)
	{
		callDirection.Verify(callDirection == ParameterCallDirection.Input || callDirection == ParameterCallDirection.Output, ExceptionGenerator.Argument, "callDirection");
		_callDirection = callDirection;
	}

	public override bool CanExecute(object parameter)
	{
		if (_element != null)
		{
			return _entry != null;
		}
		return false;
	}

	public override void Execute(object parameter)
	{
		ToggleOnConnnectorPane();
	}

	private void ToggleOnConnnectorPane()
	{
		using IActiveTransaction activeTransaction = _element.TransactionManager.BeginTransaction("setting to connector pane", TransactionPurpose.User);
		DataItem dataItem = _element.GetDataItemForBoundProperty(_element.PropertyIdentifierFromPropertyEntry(_entry));
		if (dataItem != null && (dataItem.CallDirection & _callDirection) != 0)
		{
			dataItem.CallDirection &= ~_callDirection;
		}
		else
		{
			if (dataItem == null)
			{
				dataItem = CreateDataItem();
			}
			dataItem.CallDirection |= _callDirection;
		}
		activeTransaction.Commit();
	}

	private DataItem CreateDataItem()
	{
		DataItem dataItem = new DataItem();
		string propertyName = _entry.PropertyName;
		PropertyIdentifier propertyIdentifier = _element.PropertyIdentifierFromPropertyEntry(_entry);
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(_element);
		string uniqueName = virtualInstrument.GetUniqueName(propertyName);
		dataItem.Name = new QualifiedName(uniqueName);
		IDataType dataType = _element.GetPropertyIDataType(propertyIdentifier);
		if (dataType == null)
		{
			dataType = BuiltinDataType.FromType(_entry.PropertyType);
		}
		dataItem.DataType = dataType;
		VirtualInstrument.GetVirtualInstrument(_element).DataItems.Add(dataItem);
		dataItem.SetDefaultValueFromProperty(_element, propertyIdentifier);
		_element.SetBinding(propertyIdentifier, dataItem);
		return dataItem;
	}

	public override void SetTarget(PropertyCommandTarget target)
	{
		_entry = target.Property.Parent;
		_element = target.InspectedObjects.First() as XamlElement;
		RaiseCanExecuteChanged();
	}
}
