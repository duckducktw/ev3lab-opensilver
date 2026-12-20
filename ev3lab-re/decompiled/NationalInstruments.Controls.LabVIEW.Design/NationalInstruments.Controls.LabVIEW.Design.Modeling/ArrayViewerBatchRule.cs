using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[Export(typeof(ModelBatchRule))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ModelName", "VirtualInstrument")]
public class ArrayViewerBatchRule : ModelBatchRule
{
	private static readonly PropertyIdentifier _arrayRankIdentifier = new PropertyIdentifier("ArrayRank");

	private static readonly PropertyIdentifier _actualRowsIdentifier = new PropertyIdentifier("ActualRows");

	private static readonly PropertyIdentifier _acutalColumnsIdentifier = new PropertyIdentifier("AcutalColumns");

	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		HandleTemplateVisualTreeRemoval(transactions);
		TransactionResultStatus transactionResultStatus = HandleTypeChanges(transactions, context);
		HandleTemplateUpdates(transactions);
		TransactionResultStatus transactionResultStatus2 = HandleElementValueChanges(transactions, context);
		return (transactionResultStatus == TransactionResultStatus.FatalError) ? transactionResultStatus : transactionResultStatus2;
	}

	private void HandleTemplateVisualTreeRemoval(List<TransactionItem> transactions)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is XamlElement && t.AnyParent is DataTemplateProxy
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			if (item.OldParent is DataTemplateProxy { OwningXamlElement: ArrayViewerProxy owningXamlElement } dataTemplateProxy && object.ReferenceEquals(owningXamlElement.ElementTemplateProxy, dataTemplateProxy))
			{
				owningXamlElement.RemoveElement();
			}
		}
	}

	private TransactionResultStatus HandleTypeChanges(List<TransactionItem> transactions, TransactionContext context)
	{
		TransactionResultStatus transactionResultStatus = TransactionResultStatus.Success;
		IEnumerable<PropertyTransactionItem> enumerable = from t in transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is XamlElement && context.ParentTransaction.GetTag("ParseTransaction") == null
			select t;
		foreach (PropertyTransactionItem item in enumerable)
		{
			XamlElement xamlElement = item.TargetElement as XamlElement;
			if (xamlElement.Parent is DataTemplateProxy { OwningXamlElement: ArrayViewerProxy owningXamlElement } dataTemplateProxy && object.ReferenceEquals(owningXamlElement.ElementTemplateProxy, dataTemplateProxy) && !xamlElement.IsPureModel)
			{
				PropertyIdentifier propertyIdentifier = xamlElement.PropertyBoundToValuePath();
				if (propertyIdentifier != null)
				{
					IDataType propertyIDataType = xamlElement.GetPropertyIDataType(propertyIdentifier);
					owningXamlElement.ElementType = propertyIDataType.CompiledType;
				}
			}
		}
		IEnumerable<PropertyTransactionItem> enumerable2 = from t in transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is DataItem
			select t;
		TransactionResultStatus transactionResultStatus2 = TransactionResultStatus.Success;
		foreach (PropertyTransactionItem item2 in enumerable2)
		{
			if (!(item2.PropertyName == "DataType") || item2.OldValue == null)
			{
				continue;
			}
			transactionResultStatus2 = HandleDataItemDataTypeChange(item2);
			if (transactionResultStatus2 != TransactionResultStatus.Success)
			{
				transactionResultStatus = transactionResultStatus2;
				if (transactionResultStatus == TransactionResultStatus.FatalError)
				{
					break;
				}
			}
		}
		return transactionResultStatus;
	}

	private TransactionResultStatus HandleDataItemDataTypeChange(PropertyTransactionItem change)
	{
		IDataType dataType = change.NewValue as IDataType;
		DataItem dataItem = change.TargetElement as DataItem;
		if (dataType.IsArray)
		{
			IDataType elementType = dataType.GetElementType();
			List<Tuple<ArrayViewerProxy, Type>> list = new List<Tuple<ArrayViewerProxy, Type>>();
			foreach (DataItemDPBinding item in dataItem.DPBindings())
			{
				if (item.Control is ArrayViewerProxy arrayViewerProxy && item.PropertyIdentifier.Name.Equals("Value"))
				{
					Type type = null;
					XamlElement elementVisual = arrayViewerProxy.ElementVisual;
					if (elementVisual != null && elementVisual is IProvidePropertyBindingBehavior providePropertyBindingBehavior && elementVisual.TryGetDefaultDependencyProperty(out var info))
					{
						string name = info.PropertyName.Name;
						PropertyIdentifier propertyName = new PropertyIdentifier(name);
						type = providePropertyBindingBehavior.GetControlTypeInCategory(propertyName, elementType);
					}
					if ((object)type != null && (object)elementVisual.ReflectedType != type)
					{
						list.Add(new Tuple<ArrayViewerProxy, Type>(arrayViewerProxy, type));
					}
					arrayViewerProxy.NumDimensions = dataType.GetArrayRank();
				}
			}
			foreach (Tuple<ArrayViewerProxy, Type> item2 in list)
			{
				item2.Item1.ReplaceElementWithType(item2.Item2);
			}
		}
		else
		{
			foreach (DataItemDPBinding item3 in dataItem.DPBindings())
			{
				if (item3.Control is ArrayViewerProxy && item3.PropertyIdentifier.Name.Equals("Value"))
				{
					return TransactionResultStatus.FatalError;
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	private void HandleTemplateUpdates(List<TransactionItem> transactions)
	{
		List<ArrayViewerProxy> list = new List<ArrayViewerProxy>();
		IEnumerable<PropertyTransactionItem> enumerable = from t in transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is DataTemplateProxy
			select t;
		foreach (PropertyTransactionItem item in enumerable)
		{
			PropertyTransactionItem propertyTransactionItem = item;
			if (propertyTransactionItem.TargetElement is DataTemplateProxy { OwningXamlElement: ArrayViewerProxy owningXamlElement } dataTemplateProxy && object.ReferenceEquals(owningXamlElement.ElementTemplateProxy, dataTemplateProxy))
			{
				list.Add(owningXamlElement);
			}
		}
		foreach (ArrayViewerProxy item2 in list.Distinct())
		{
			item2.RefreshElementTemplate();
		}
	}

	private TransactionResultStatus HandleElementValueChanges(List<TransactionItem> transactions, TransactionContext context)
	{
		TransactionResultStatus result = TransactionResultStatus.Success;
		PropertyExpressionSetTransactionItem[] array = (from t in transactions.OfType<PropertyExpressionSetTransactionItem>()
			where t.TargetElement is XamlElement && context.ParentTransaction.GetTag("ParseTransaction") == null
			select t).ToArray();
		PropertyExpressionSetTransactionItem[] array2 = array;
		foreach (PropertyExpressionSetTransactionItem propertyExpressionSetTransactionItem in array2)
		{
			XamlElement xamlElement = propertyExpressionSetTransactionItem.TargetElement as XamlElement;
			if (xamlElement.Parent is DataTemplateProxy { OwningXamlElement: ArrayViewerProxy owningXamlElement } dataTemplateProxy && object.ReferenceEquals(owningXamlElement.ElementTemplateProxy, dataTemplateProxy) && !xamlElement.IsPureModel)
			{
				string text = null;
				if (xamlElement.TryGetDefaultDependencyProperty(out var info))
				{
					text = info.PropertyName.Name;
				}
				if (propertyExpressionSetTransactionItem.Property.Name == text && (!(xamlElement.GetPropertyExpression(propertyExpressionSetTransactionItem.Property) is BindingExpression { BindingSource: null } bindingExpression) || bindingExpression.Path != "Value"))
				{
					owningXamlElement.RevertElementValueChange();
					result = TransactionResultStatus.FatalError;
				}
			}
		}
		return result;
	}
}
