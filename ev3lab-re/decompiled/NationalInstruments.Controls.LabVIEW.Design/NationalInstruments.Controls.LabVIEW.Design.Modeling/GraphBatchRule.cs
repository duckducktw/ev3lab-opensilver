using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(ModelBatchRule))]
[ExportMetadata("ModelName", "VirtualInstrument")]
public class GraphBatchRule : ModelBatchRule
{
	private static readonly PropertyIdentifier _canvasTopPropIdentifier = new PropertyIdentifier("Top", typeof(Canvas));

	private static readonly PropertyIdentifier _canvasLeftPropIdentifier = new PropertyIdentifier("Left", typeof(Canvas));

	private static readonly PropertyIdentifier _heightPropIdentifier = new PropertyIdentifier("ActualHeight");

	private static readonly PropertyIdentifier _widthPropIdentifier = new PropertyIdentifier("ActualWidth");

	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		List<PropertyTransactionItem> propertyTransactions = transactions.OfType<PropertyTransactionItem>().ToList();
		List<ParentChildTransactionItem> list2 = (from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is XamlElement && t.AnyParent is FrontPanel
			select t).ToList();
		IEnumerable<ParentChildTransactionItem> source = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.ChangeType == ParentChildChangeType.Remove
			select t;
		IEnumerable<ParentChildTransactionItem> source2 = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.ChangeType == ParentChildChangeType.Insert
			select t;
		if (list2.Count == 2 && list2[0].TargetElement == list2[1].TargetElement && list2[0].NewParent == null && list2[1].OldParent == null)
		{
			return TransactionResultStatus.Success;
		}
		if (source.Count() > 0 && source2.Count() == 0)
		{
			list.Add(HandleGraphDeletion(transactions, context));
		}
		else
		{
			list.Add(HandleGraphMoveResize(propertyTransactions, context));
		}
		list.Add(HandleGraphParentChange(transactions));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	private TransactionResultStatus HandleGraphParentChange(List<TransactionItem> transactions)
	{
		IEnumerable<TransactionItem> source = transactions.Where((TransactionItem t) => t.TargetElement is GraphModelElement);
		if (source.Any())
		{
			PropertyTransactionItem propertyTransactionItem = (from t in source.OfType<PropertyTransactionItem>()
				where t.PropertyName == "Canvas.Left"
				select t).FirstOrDefault();
			PropertyTransactionItem propertyTransactionItem2 = (from t in source.OfType<PropertyTransactionItem>()
				where t.PropertyName == "Canvas.Top"
				select t).FirstOrDefault();
			foreach (ParentChildTransactionItem item in source.OfType<ParentChildTransactionItem>())
			{
				GraphModelElement graphModelElement = item.TargetElement as GraphModelElement;
				if (graphModelElement.Parent == null || item.ChangeType != ParentChildChangeType.Move)
				{
					continue;
				}
				IEnumerable<XamlElement> graphLegends = GetGraphLegends(graphModelElement, item);
				foreach (XamlElement legend in graphLegends)
				{
					IEnumerable<PropertyTransactionItem> source2 = transactions.OfType<PropertyTransactionItem>();
					Func<PropertyTransactionItem, bool> predicate = (PropertyTransactionItem t) => t.PropertyName == "Canvas.Left" && object.ReferenceEquals(t.TargetElement, legend);
					PropertyTransactionItem propertyTransactionItem3 = source2.Where(predicate).FirstOrDefault();
					PropertyTransactionItem propertyTransactionItem4 = (from t in transactions.OfType<PropertyTransactionItem>()
						where t.PropertyName == "Canvas.Top" && object.ReferenceEquals(t.TargetElement, legend)
						select t).FirstOrDefault();
					if (propertyTransactionItem3 != null && propertyTransactionItem != null)
					{
						double num = (double)propertyTransactionItem3.OldValue - (double)propertyTransactionItem.OldValue;
						legend.SetValueProperty(_canvasLeftPropIdentifier, (double)propertyTransactionItem.NewValue + num);
					}
					if (propertyTransactionItem4 != null && propertyTransactionItem2 != null)
					{
						double num2 = (double)propertyTransactionItem4.OldValue - (double)propertyTransactionItem2.OldValue;
						legend.SetValueProperty(_canvasTopPropIdentifier, (double)propertyTransactionItem2.NewValue + num2);
					}
					if (!graphModelElement.Parent.Children.Contains(legend))
					{
						graphModelElement.Parent.Children.Add(legend);
					}
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	private TransactionResultStatus HandleGraphDeletion(List<TransactionItem> transactions, TransactionContext context)
	{
		foreach (TransactionItem transaction in transactions)
		{
			ParentChildTransactionItem parentChildTransactionItem = transaction as ParentChildTransactionItem;
			if (transaction.TargetElement is GraphModelElement graphModel && parentChildTransactionItem != null && parentChildTransactionItem.ChangeType == ParentChildChangeType.Remove)
			{
				RemoveLegend(graphModel, transaction);
			}
		}
		return TransactionResultStatus.Success;
	}

	private void RemoveLegend(GraphModelElement graphModel, TransactionItem item)
	{
		VirtualInstrument virtualInstrument = GetVirtualInstrument(item);
		FrontPanel frontPanel = virtualInstrument.FrontPanel;
		List<Element> list = new List<Element>();
		foreach (XamlElement graphLegend in GetGraphLegends(graphModel, item))
		{
			list.Add(graphLegend);
		}
		foreach (Element item2 in list)
		{
			virtualInstrument.BindingManager.ClearBindings((XamlElement)item2);
			frontPanel.Children.Remove(item2);
		}
	}

	private TransactionResultStatus HandleGraphMoveResize(List<PropertyTransactionItem> propertyTransactions, TransactionContext context)
	{
		if (propertyTransactions.Count == 0)
		{
			return TransactionResultStatus.Success;
		}
		MoveLegends(propertyTransactions);
		return TransactionResultStatus.Success;
	}

	private void MoveLegends(List<PropertyTransactionItem> allTransactions)
	{
		IEnumerable<IGrouping<Element, PropertyTransactionItem>> enumerable = from t in allTransactions
			where t.TargetElement is GraphModelElement
			group t by t.TargetElement as Element;
		VirtualInstrument virtualInstrument = null;
		FrontPanel frontPanel = null;
		if (enumerable.Count() <= 0)
		{
			return;
		}
		IGrouping<Element, PropertyTransactionItem> grouping = enumerable.FirstOrDefault();
		if (grouping != null && grouping.Count() > 0)
		{
			virtualInstrument = GetVirtualInstrument(grouping.FirstOrDefault());
			if (virtualInstrument != null)
			{
				frontPanel = virtualInstrument.FrontPanel;
			}
		}
		if (frontPanel == null)
		{
			return;
		}
		foreach (IGrouping<Element, PropertyTransactionItem> item in enumerable)
		{
			PropertyTransactionItem propertyTransactionItem = item.Where((PropertyTransactionItem t) => t.PropertyName == "Canvas.Left").FirstOrDefault();
			PropertyTransactionItem propertyTransactionItem2 = item.Where((PropertyTransactionItem t) => t.PropertyName == "Canvas.Top").FirstOrDefault();
			PropertyTransactionItem propertyTransactionItem3 = item.Where((PropertyTransactionItem t) => t.PropertyName == "Width").FirstOrDefault();
			PropertyTransactionItem propertyTransactionItem4 = item.Where((PropertyTransactionItem t) => t.PropertyName == "Height").FirstOrDefault();
			GraphModelElement graphModelElement = (GraphModelElement)item.Key;
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			if (propertyTransactionItem != null)
			{
				num = (double)propertyTransactionItem.NewValue - (double)propertyTransactionItem.OldValue;
			}
			if (propertyTransactionItem2 != null)
			{
				num2 = (double)propertyTransactionItem2.NewValue - (double)propertyTransactionItem2.OldValue;
			}
			if (propertyTransactionItem3 != null)
			{
				num3 = (double)propertyTransactionItem3.NewValue - (double)propertyTransactionItem3.OldValue;
			}
			if (propertyTransactionItem4 != null)
			{
				num4 = (double)propertyTransactionItem4.NewValue - (double)propertyTransactionItem4.OldValue;
			}
			if (double.IsNaN(num) || double.IsInfinity(num) || double.IsNaN(num2) || double.IsInfinity(num2) || double.IsNaN(num3) || double.IsInfinity(num3) || double.IsNaN(num4) || double.IsInfinity(num4))
			{
				continue;
			}
			foreach (Element item2 in frontPanel.GetDescendantsBreadthFirst(null))
			{
				XamlElement possibleLegendModel = item2 as XamlElement;
				if (possibleLegendModel == null)
				{
					continue;
				}
				MarkupExtensionExpression markupExtensionExpression = possibleLegendModel.GetPropertyExpression(new PropertyIdentifier("ItemsSource")) as MarkupExtensionExpression;
				if (markupExtensionExpression == null)
				{
					markupExtensionExpression = possibleLegendModel.GetPropertyExpression(new PropertyIdentifier("Graph")) as MarkupExtensionExpression;
				}
				if (markupExtensionExpression == null)
				{
					markupExtensionExpression = possibleLegendModel.GetPropertyExpression(new PropertyIdentifier("CursorsSource")) as MarkupExtensionExpression;
				}
				if (markupExtensionExpression == null)
				{
					continue;
				}
				MarkupExtension expression = markupExtensionExpression.Expression;
				if (!((string)expression.Properties["ElementName"] == graphModelElement.XamlName))
				{
					continue;
				}
				PropertyTransactionItem propertyTransactionItem5 = allTransactions.OfType<PropertyTransactionItem>().FirstOrDefault((PropertyTransactionItem item) => object.ReferenceEquals(item.TargetElement, possibleLegendModel) && (item.PropertyName == "Canvas.Top" || item.PropertyName == "Canvas.Left"));
				if (propertyTransactionItem5 != null)
				{
					continue;
				}
				if (num4 == 0.0 && num3 == 0.0)
				{
					if (num2 != 0.0)
					{
						double num5 = (double)possibleLegendModel.GetValueProperty(_canvasTopPropIdentifier);
						possibleLegendModel.SetValueProperty(_canvasTopPropIdentifier, num5 + num2);
					}
					if (num != 0.0)
					{
						double num6 = (double)possibleLegendModel.GetValueProperty(_canvasLeftPropIdentifier);
						possibleLegendModel.SetValueProperty(_canvasLeftPropIdentifier, num6 + num);
					}
					continue;
				}
				if (num4 != 0.0)
				{
					double num7 = (double)possibleLegendModel.GetValueProperty(_canvasTopPropIdentifier);
					double num8 = (double)possibleLegendModel.GetValueProperty(_heightPropIdentifier);
					double num9 = (double)graphModelElement.GetValueProperty(_canvasTopPropIdentifier);
					_ = (double)graphModelElement.GetValueProperty(_heightPropIdentifier);
					if (num2 != 0.0)
					{
						if (num7 + num8 / 2.0 < (double)propertyTransactionItem2.OldValue + (double)propertyTransactionItem4.OldValue / 2.0)
						{
							possibleLegendModel.SetValueProperty(_canvasTopPropIdentifier, num7 + num2);
						}
					}
					else if (num7 + num8 / 2.0 > num9 + (double)propertyTransactionItem4.OldValue / 2.0)
					{
						possibleLegendModel.SetValueProperty(_canvasTopPropIdentifier, num7 + num4);
					}
				}
				if (num3 == 0.0)
				{
					continue;
				}
				double num10 = (double)possibleLegendModel.GetValueProperty(_canvasLeftPropIdentifier);
				double num11 = (double)possibleLegendModel.GetValueProperty(_widthPropIdentifier);
				double num12 = (double)graphModelElement.GetValueProperty(_canvasLeftPropIdentifier);
				_ = (double)graphModelElement.GetValueProperty(_widthPropIdentifier);
				if (num != 0.0)
				{
					if (num10 + num11 / 2.0 < (double)propertyTransactionItem.OldValue + (double)propertyTransactionItem3.OldValue / 2.0)
					{
						possibleLegendModel.SetValueProperty(_canvasLeftPropIdentifier, num10 + num);
					}
				}
				else if (num10 + num11 / 2.0 > num12 + (double)propertyTransactionItem3.OldValue / 2.0)
				{
					possibleLegendModel.SetValueProperty(_canvasLeftPropIdentifier, num10 + num3);
				}
			}
		}
	}

	private static IEnumerable<XamlElement> GetGraphLegends(GraphModelElement graphModel, TransactionItem item)
	{
		VirtualInstrument virtualInstrument = GetVirtualInstrument(item);
		List<XamlElement> list = new List<XamlElement>();
		foreach (Element item2 in virtualInstrument.FrontPanel.GetDescendantsBreadthFirst(null))
		{
			if (!(item2 is XamlElement xamlElement))
			{
				continue;
			}
			MarkupExtensionExpression markupExtensionExpression = xamlElement.GetPropertyExpression(new PropertyIdentifier("ItemsSource")) as MarkupExtensionExpression;
			if (markupExtensionExpression == null)
			{
				markupExtensionExpression = xamlElement.GetPropertyExpression(new PropertyIdentifier("Graph")) as MarkupExtensionExpression;
			}
			if (markupExtensionExpression == null)
			{
				markupExtensionExpression = xamlElement.GetPropertyExpression(new PropertyIdentifier("CursorsSource")) as MarkupExtensionExpression;
			}
			if (markupExtensionExpression != null)
			{
				MarkupExtension expression = markupExtensionExpression.Expression;
				if ((string)expression.Properties["ElementName"] == graphModel.XamlName)
				{
					list.Add(xamlElement);
				}
			}
		}
		return list;
	}

	private static VirtualInstrument GetVirtualInstrument(TransactionItem transaction)
	{
		VirtualInstrument virtualInstrument = null;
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
		return virtualInstrument;
	}
}
