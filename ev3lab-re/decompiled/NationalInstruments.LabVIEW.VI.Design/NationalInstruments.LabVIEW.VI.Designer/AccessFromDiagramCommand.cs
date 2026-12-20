using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public class AccessFromDiagramCommand : BasePropertyCommand
{
	private XamlElement _element;

	private PropertyEntry _entry;

	public override void SetTarget(PropertyCommandTarget target)
	{
		_entry = target.Property.Parent;
		_element = target.InspectedObjects.First() as XamlElement;
		RaiseCanExecuteChanged();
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
		ToggleAccessFromDiagram();
	}

	private void ToggleAccessFromDiagram()
	{
		using IActiveTransaction activeTransaction = _element.TransactionManager.BeginTransaction("setting to connector pane", TransactionPurpose.User);
		PropertyIdentifier propertyIdentifier = _element.PropertyIdentifierFromPropertyEntry(_entry);
		DataItem dataItemForBoundProperty = _element.GetDataItemForBoundProperty(propertyIdentifier);
		if (dataItemForBoundProperty == null)
		{
			CreateDataItem();
		}
		else if (dataItemForBoundProperty.SingleBinding != null)
		{
			dataItemForBoundProperty.DeleteTerminalsOnly();
		}
		else
		{
			_element.RemoveBinding(propertyIdentifier);
			string text = dataItemForBoundProperty.MakeDefaultName();
			if (QualifiedName.ToStringOrDefault(dataItemForBoundProperty.Name) != text)
			{
				text = dataItemForBoundProperty.VirtualInstrument.GetUniqueName(text);
				dataItemForBoundProperty.Name = new QualifiedName(text);
			}
		}
		activeTransaction.Commit();
	}

	private void CreateDataItem()
	{
		DataItem dataItem = new DataItem();
		PropertyIdentifier propertyIdentifier = _element.PropertyIdentifierFromPropertyEntry(_entry);
		dataItem.UpdateDataItemProperties(_element, propertyIdentifier);
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(_element);
		virtualInstrument.DataItems.Add(dataItem);
		dataItem.SetDefaultValueFromProperty(_element, propertyIdentifier);
		dataItem.DefaultTerminalDirection = Direction.Input;
		_element.SetBinding(propertyIdentifier, dataItem);
		string text = dataItem.MakeDefaultName();
		if (QualifiedName.ToStringOrDefault(dataItem.Name) != text)
		{
			text = virtualInstrument.GetUniqueName(text);
			dataItem.Name = new QualifiedName(text);
		}
	}
}
