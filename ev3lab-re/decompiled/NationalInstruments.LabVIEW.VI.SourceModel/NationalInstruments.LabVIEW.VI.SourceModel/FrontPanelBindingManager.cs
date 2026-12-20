using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class FrontPanelBindingManager
{
	private VirtualInstrument _vi;

	private ObservableCollection<DataItemBinding> _dataItemBindings = new ObservableCollection<DataItemBinding>();

	public FrontPanelBindingManager(VirtualInstrument panel)
	{
		_vi = panel;
	}

	public void SetBinding(XamlElement controlModel, PropertyIdentifier property, DataItem dataItem)
	{
		if (!_dataItemBindings.Any((DataItemBinding binding) => binding.DataItem == dataItem && binding.ControlModel == controlModel && binding.Property == property))
		{
			RemoveBinding(controlModel, property);
			if (dataItem.CurrentValue == null && dataItem.DefaultValue == null && (controlModel.IsValuePropertySet(property) || !controlModel.IsPureModel))
			{
				dataItem.SetDefaultValueFromProperty(controlModel, property);
			}
			bool flag = !_dataItemBindings.Any((DataItemBinding b) => b.DataItem == dataItem);
			DataItemBinding item = new DataItemBinding(dataItem, controlModel, property);
			_dataItemBindings.Add(item);
			_vi.TransactionRecruiter.EnlistCollectionItem(_vi, _dataItemBindings, CollectionChangeTypes.Add, item, TransactionHints.Semantic);
			dataItem.TransactionRecruiter.EnlistPropertyChanged(dataItem, "DPBindingsView");
			if (flag)
			{
				dataItem.TransactionRecruiter.EnlistPropertyChanged(dataItem, "Usage");
			}
			controlModel.TransactionRecruiter.EnlistPropertyChanged(controlModel, "Bindings");
			DataItemBindingExpression expression = new DataItemBindingExpression(controlModel, property, dataItem);
			controlModel.SetPropertyFromPropertyExpression(property, expression, useTransactions: true);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Cannot be sure what exception types will be thrown here.")]
	public void RemoveBinding(XamlElement controlModel, PropertyIdentifier property)
	{
		DataItemBinding dataItemBinding = _dataItemBindings.FirstOrDefault((DataItemBinding binding) => binding.ControlModel == controlModel && binding.Property == property);
		if (dataItemBinding != null)
		{
			_dataItemBindings.Remove(dataItemBinding);
			_vi.TransactionRecruiter.EnlistCollectionItem(_vi, _dataItemBindings, CollectionChangeTypes.Remove, dataItemBinding, TransactionHints.Semantic);
			DataItem dataItem = dataItemBinding.DataItem;
			dataItem.TransactionRecruiter.EnlistPropertyChanged(dataItem, "DPBindingsView");
			if (!_dataItemBindings.Any((DataItemBinding binding) => binding.DataItem == dataItem))
			{
				dataItem.TransactionRecruiter.EnlistPropertyChanged(dataItem, "Usage");
			}
			controlModel.ClearValueProperty(property, useTransactions: true);
		}
	}

	public void ClearBindings(XamlElement controlModel)
	{
		DataItemBinding[] array = _dataItemBindings.Where((DataItemBinding binding) => binding.ControlModel == controlModel).ToArray();
		DataItemBinding[] array2 = array;
		foreach (DataItemBinding dataItemBinding in array2)
		{
			RemoveBinding(controlModel, dataItemBinding.Property);
		}
	}

	public IEnumerable<DataItemBinding> GetBoundProperties(XamlElement controlModel)
	{
		return _dataItemBindings.Where((DataItemBinding binding) => binding.ControlModel == controlModel);
	}

	public IEnumerable<DataItemBinding> GetBoundControls(DataItem dataItem)
	{
		return _dataItemBindings.Where((DataItemBinding binding) => binding.DataItem == dataItem);
	}
}
