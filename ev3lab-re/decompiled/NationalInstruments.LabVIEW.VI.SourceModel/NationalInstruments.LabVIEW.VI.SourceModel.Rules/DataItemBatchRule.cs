using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

public class DataItemBatchRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleProperties(transactions, context));
		list.Add(HandleParentChild(transactions, context));
		list.Add(HandleRemoval(transactions, context));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus HandleParentChild(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<DataItem> enumerable = transactions.ChildInsertChanges<DataItem, VirtualInstrument>();
		foreach (DataItem item in enumerable)
		{
			item.EnsureCallState();
		}
		return TransactionResultStatus.Success;
	}

	private TransactionResultStatus HandleRemoval(List<TransactionItem> transactions, TransactionContext context)
	{
		if (context.ParentTransaction.GetTag(DataItem.DontCleanupReferences) != null)
		{
			return TransactionResultStatus.Success;
		}
		VirtualInstrument virtualInstrument = GetVirtualInstrument(transactions);
		if (virtualInstrument != null)
		{
			foreach (TransactionItem transaction in transactions)
			{
				GenericCollectionTransactionItem<DataAccessor> genericCollectionTransactionItem = transaction as GenericCollectionTransactionItem<DataAccessor>;
				GenericCollectionTransactionItem<DataItemBinding> genericCollectionTransactionItem2 = transaction as GenericCollectionTransactionItem<DataItemBinding>;
				if (transaction.TargetElement is DataItem dataItem)
				{
					IEnumerable<DataItemDPBinding> source = from binding in virtualInstrument.BindingManager.GetBoundControls(dataItem)
						select new DataItemDPBinding(binding.ControlModel, binding.Property);
					if (genericCollectionTransactionItem != null && genericCollectionTransactionItem.ChangeType == CollectionChangeTypes.Remove && !dataItem.DataAccessors.Any() && !dataItem.IsSelfSustaining && !source.Any((DataItemDPBinding binding) => binding.IsDefaultProperty))
					{
						dataItem.Delete();
					}
				}
				if (genericCollectionTransactionItem2 != null && genericCollectionTransactionItem2.TargetElement is VirtualInstrument && genericCollectionTransactionItem2.ChangeType == CollectionChangeTypes.Remove)
				{
					DataItem dataItem2 = genericCollectionTransactionItem2.Item.DataItem;
					if (!virtualInstrument.BindingManager.GetBoundControls(dataItem2).Any() && !dataItem2.DataAccessors.Any() && !dataItem2.IsSelfSustaining)
					{
						dataItem2.Delete();
					}
					XamlElement controlModel = genericCollectionTransactionItem2.Item.ControlModel;
					DataItemDPBinding dataItemDPBinding = new DataItemDPBinding(genericCollectionTransactionItem2.Item.ControlModel, genericCollectionTransactionItem2.Item.Property);
					if (dataItemDPBinding.IsDefaultProperty && controlModel.State == ContentState.Attached && controlModel.GetDefaultPropertyDataItem() == null)
					{
						DataItemHelpers.TryMakeDefaultDataItem(genericCollectionTransactionItem2.Item.ControlModel);
					}
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private VirtualInstrument GetVirtualInstrument(List<TransactionItem> transactions)
	{
		VirtualInstrument virtualInstrument = null;
		foreach (TransactionItem transaction in transactions)
		{
			virtualInstrument = VirtualInstrument.GetVirtualInstrument(transaction.TargetElement as Element);
			if (virtualInstrument != null)
			{
				return virtualInstrument;
			}
			if (transaction is ParentChildTransactionItem parentChildTransactionItem)
			{
				virtualInstrument = VirtualInstrument.GetVirtualInstrument(parentChildTransactionItem.OldParent);
				if (virtualInstrument != null)
				{
					return virtualInstrument;
				}
			}
		}
		return virtualInstrument;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	private TransactionResultStatus HandleProperties(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<PropertyTransactionItem> enumerable = from t in transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is DataItem
			select t;
		TransactionResultStatus transactionResultStatus = TransactionResultStatus.Success;
		foreach (PropertyTransactionItem item in enumerable)
		{
			if (item.PropertyName == "Name")
			{
				transactionResultStatus = HandleDataItemNameChange(item);
			}
			else if (item.PropertyName == "DataType" && item.OldValue != null)
			{
				transactionResultStatus = HandleDataItemDataTypeChange(item);
			}
			else if (item.PropertyName == "CallIndex")
			{
				transactionResultStatus = HandleDataItemCallIndexChange(item);
			}
			else if (item.PropertyName == "CallDirection")
			{
				transactionResultStatus = HandleDataItemCallDirectionChange(item);
			}
			if (transactionResultStatus != TransactionResultStatus.Success)
			{
				return transactionResultStatus;
			}
		}
		return TransactionResultStatus.Success;
	}

	private TransactionResultStatus HandleDataItemCallDirectionChange(PropertyTransactionItem change)
	{
		DataItem dataItem = change.TargetElement as DataItem;
		if (dataItem.CallIndex == -1)
		{
			dataItem.EnsureCallState();
		}
		ResolveOverlappingDataItems(dataItem, dataItem.CallIndex);
		return TransactionResultStatus.Success;
	}

	private TransactionResultStatus HandleDataItemCallIndexChange(PropertyTransactionItem change)
	{
		int num = (int)change.NewValue;
		if (num > -1)
		{
			DataItem dataItem = change.TargetElement as DataItem;
			ResolveOverlappingDataItems(dataItem, num);
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ResolveOverlappingDataItems(DataItem dataItem, int newCallIndex)
	{
		_ = dataItem.VirtualInstrument;
		IEnumerable<DataItem> enumerable = dataItem.CallIndexConflicts();
		foreach (DataItem item in enumerable)
		{
			item.CallIndex = newCallIndex + 1;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus HandleDataItemNameChange(PropertyTransactionItem change)
	{
		DataItem dataItem = (DataItem)change.TargetElement;
		string text = QualifiedName.ToStringOrDefault((QualifiedName)change.OldValue);
		string text2 = QualifiedName.ToStringOrDefault((QualifiedName)change.NewValue);
		if (string.IsNullOrEmpty(text2))
		{
			return TransactionResultStatus.FatalError;
		}
		QualifiedName targetName = new QualifiedName(text2);
		bool flag = dataItem.VirtualInstrument.Resolve(targetName).Any((IQualifiedObject d) => d != dataItem);
		bool flag2 = dataItem.VirtualInstrument.FrontPanel.Resolve(targetName).OfType<XamlElement>().Any((XamlElement c) => !dataItem.DPBindings().Any((DataItemDPBinding x) => x.Control == c));
		if (flag || flag2)
		{
			text2 = new IQualifiedScope[2]
			{
				dataItem.VirtualInstrument,
				dataItem.VirtualInstrument.FrontPanel
			}.GetUniqueName(text2);
		}
		dataItem.Name = new QualifiedName(text2);
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(dataItem);
		if (virtualInstrument != null && virtualInstrument.FrontPanel != null)
		{
			if (string.IsNullOrEmpty(text) || !virtualInstrument.Resolve(new QualifiedName(text)).OfType<DataItem>().Any())
			{
				IEnumerable<DataItemBinding> boundControls = virtualInstrument.BindingManager.GetBoundControls(dataItem);
				if (boundControls.Count() == 1)
				{
					DataItemBinding dataItemBinding = boundControls.First();
					dataItemBinding.ControlModel.TryGetDefaultDependencyProperty(out var info);
					PropertyIdentifier propertyName = info.PropertyName;
					if (dataItemBinding.Property == propertyName)
					{
						dataItemBinding.ControlModel.Name = new QualifiedName(text2);
					}
				}
			}
			((Element)change.TargetElement).OnPropertyChanged("Usage");
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus HandleDataItemDataTypeChange(PropertyTransactionItem change)
	{
		DataItem dataItem = change.TargetElement as DataItem;
		List<KeyValuePair<XamlElement, Type>> list = new List<KeyValuePair<XamlElement, Type>>();
		foreach (DataItemDPBinding item in dataItem.DPBindings())
		{
			XamlElement control = item.Control;
			if (!(control is IProvidePropertyBindingBehavior providePropertyBindingBehavior))
			{
				continue;
			}
			IDataType dataType = change.NewValue as IDataType;
			IDataType propertyIDataType = control.GetPropertyIDataType(item.PropertyIdentifier);
			if (dataType != propertyIDataType)
			{
				Type controlTypeInCategory = providePropertyBindingBehavior.GetControlTypeInCategory(item.PropertyIdentifier, dataType);
				if ((object)control.ReflectedType != controlTypeInCategory)
				{
					list.Add(new KeyValuePair<XamlElement, Type>(control, controlTypeInCategory));
				}
			}
		}
		foreach (KeyValuePair<XamlElement, Type> item2 in list)
		{
			item2.Key.ReplaceWithType(item2.Value, null);
		}
		return TransactionResultStatus.Success;
	}
}
