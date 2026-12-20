using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

[Export(typeof(ModelBatchRule))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ModelName", "VirtualInstrument")]
public class XamlElementBatchRule : ModelBatchRule
{
	private static string _labelBuddyIdentifier = "Label";

	private static readonly PropertyIdentifier _tabIndexIndentifier = new PropertyIdentifier("TabIndex");

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void DeleteLabelsFromDataTemplateChild(List<TransactionItem> transactions)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is XamlElement && t.NewParent is DataTemplateProxy
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			_ = (DataTemplateProxy)item.NewParent;
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)item.TargetElement;
			if (frontPanelModelElement.HasBuddy(_labelBuddyIdentifier))
			{
				Element buddyElement = frontPanelModelElement.GetBuddyElement(_labelBuddyIdentifier);
				frontPanelModelElement.RemoveBuddy(_labelBuddyIdentifier);
				buddyElement?.Remove();
			}
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		DeleteLabelsFromDataTemplateChild(transactions);
		List<ParentChildTransactionItem> list2 = (from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is XamlElement && t.AnyParent is FrontPanel
			select t).ToList();
		if (list2.Count == 2 && list2[0].TargetElement == list2[1].TargetElement && list2[0].NewParent == null && list2[1].OldParent == null)
		{
			return TransactionResultStatus.Success;
		}
		list2 = (from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is FrontPanelModelElement && t.AnyParent is XamlElement
			select t).ToList();
		Collection<ParentChildTransactionItem> collection = new Collection<ParentChildTransactionItem>();
		foreach (ParentChildTransactionItem item in list2)
		{
			bool isTopLevelPanel = false;
			if ((item.TargetElement as Element).GetFirstAncestorOfType<Icon>() != null)
			{
				continue;
			}
			if (IsOldOrNewParentTopLevelPanel(item))
			{
				isTopLevelPanel = true;
			}
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)item.TargetElement;
			if (item.ChangeType == ParentChildChangeType.Insert && !collection.Contains(item))
			{
				FrontPanelBindingExpressionVisitor.VisitXamlElement(frontPanelModelElement);
				frontPanelModelElement.GetSelfAndDescendantsBreadthFirst(null).OfType<FrontPanelModelElement>().ForEach((FrontPanelModelElement x) =>
				{
					x.SetupLabels();
				});
				if (context.ParentTransaction.GetTag("ParseTransaction") == null)
				{
					VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(frontPanelModelElement);
					if (virtualInstrument != null)
					{
						InitializeFrontPanelObject(frontPanelModelElement, Host, isTopLevelPanel);
					}
				}
			}
			else if (item.ChangeType == ParentChildChangeType.Move)
			{
				InitializeFrontPanelObject(frontPanelModelElement, Host, isTopLevelPanel: false);
			}
			else
			{
				if (item.ChangeType != ParentChildChangeType.Remove)
				{
					continue;
				}
				ParentChildTransactionItem parentChildTransactionItem = list2.Cast<TransactionItem>().FindInsertMatch(item);
				if (parentChildTransactionItem != null && item.TargetElement != parentChildTransactionItem.TargetElement)
				{
					collection.Add(parentChildTransactionItem);
					HandleFrontPanelItemReplaced((XamlElement)item.TargetElement, (XamlElement)parentChildTransactionItem.TargetElement);
					continue;
				}
				IEnumerable<ParentChildTransactionItem> source = list2.SkipWhile((ParentChildTransactionItem i) => i != item);
				ParentChildTransactionItem parentChildTransactionItem2 = source.OfType<ParentChildTransactionItem>().FirstOrDefault((ParentChildTransactionItem i) => i.ChangeType == ParentChildChangeType.Insert && i.NewChildIndex != item.OldChildIndex && i.NewParent == item.OldParent);
				if (parentChildTransactionItem2 != null)
				{
					continue;
				}
				VirtualInstrument virtualInstrument2 = VirtualInstrument.GetVirtualInstrument(item.OldParent);
				if (virtualInstrument2 == null)
				{
					continue;
				}
				List<FrontPanelModelElement> list3 = frontPanelModelElement.GetSelfAndDescendantsDepthFirst(null).OfType<FrontPanelModelElement>().ToList();
				foreach (FrontPanelModelElement item2 in list3)
				{
					RemoveProxy(item2, item.OldParent);
				}
			}
		}
		list.Add(EnsureLabelHasSameParent(transactions));
		EnsureGridChildLabelIsHidden(transactions);
		list.Add(HandleFrontPanelPropertyChanges(transactions, context));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool IsOldOrNewParentTopLevelPanel(ParentChildTransactionItem item)
	{
		if (!DoesChildGetLabel(item.NewParent))
		{
			return DoesChildGetLabel(item.OldParent);
		}
		return true;
	}

	private static bool DoesChildGetLabel(Element e)
	{
		if (e is FrontPanel)
		{
			return true;
		}
		PanelModelElement panelModelElement = e as PanelModelElement;
		while (panelModelElement != null)
		{
			if (panelModelElement.Parent is FrontPanel)
			{
				return true;
			}
			if (panelModelElement.Parent is ContentControlModelElement)
			{
				Element parent = panelModelElement.Parent.Parent;
				if (parent is FrontPanelModelElement)
				{
					if (parent.Parent is FrontPanel)
					{
						return true;
					}
					panelModelElement = parent.Parent as PanelModelElement;
				}
				panelModelElement = parent as PanelModelElement;
			}
			else if (panelModelElement.Parent is GrouperModelElement)
			{
				if (panelModelElement.Parent.Parent is FrontPanel)
				{
					return true;
				}
				panelModelElement = panelModelElement.Parent.Parent as PanelModelElement;
			}
			else
			{
				panelModelElement = panelModelElement.Parent as PanelModelElement;
			}
		}
		return false;
	}

	private static void EnsureGridChildLabelIsHidden(List<TransactionItem> transactions)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is FrontPanelModelElement && t.NewParent is XamlElement
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			XamlElement xamlElement = (XamlElement)item.NewParent;
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)item.TargetElement;
			FrontPanelModelElement frontPanelModelElement2 = (FrontPanelModelElement)frontPanelModelElement.GetBuddyElement(_labelBuddyIdentifier);
			if (frontPanelModelElement2 != null && (object)xamlElement.ReflectedType == typeof(Grid) && xamlElement != frontPanelModelElement2)
			{
				frontPanelModelElement2.SetBuddyElementVisible(visible: false);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static TransactionResultStatus EnsureLabelHasSameParent(List<TransactionItem> transactions)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is FrontPanelModelElement && t.NewParent is XamlElement
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			XamlElement xamlElement = (XamlElement)item.NewParent;
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)item.TargetElement;
			XamlElement xamlElement2 = (XamlElement)frontPanelModelElement.GetBuddyElement(_labelBuddyIdentifier);
			if (xamlElement2 == null || xamlElement.Children.Contains(xamlElement2) || xamlElement == xamlElement2)
			{
				continue;
			}
			if (!typeof(ContentControl).IsAssignableFrom(xamlElement.ReflectedType) && !typeof(ItemsControl).IsAssignableFrom(xamlElement.ReflectedType))
			{
				xamlElement2.Remove();
				if (xamlElement is GrouperModelElement)
				{
					GroupingHelpers.AddElementToGroup((FrontPanelModelElement)xamlElement, xamlElement2);
				}
				else
				{
					xamlElement.Children.Add(xamlElement2);
				}
			}
			else
			{
				xamlElement2.Delete();
				frontPanelModelElement.RemoveBuddy("Label");
			}
		}
		foreach (ParentChildTransactionItem item2 in enumerable)
		{
			_ = (XamlElement)item2.NewParent;
			FrontPanelModelElement frontPanelModelElement2 = (FrontPanelModelElement)item2.TargetElement;
			if (frontPanelModelElement2 is TextBlockModelElement && item2.ChangeType == ParentChildChangeType.Move)
			{
				Element owner = ((TextBlockModelElement)frontPanelModelElement2).GetOwnerElement();
				if (owner != null && !enumerable.Any((ParentChildTransactionItem x) => x.TargetElement == owner))
				{
					return TransactionResultStatus.FatalError;
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	public static void InitializeFrontPanelObject(FrontPanelModelElement frontPanelProxy, ICompositionHost host, bool isTopLevelPanel)
	{
		if (frontPanelProxy == null)
		{
			return;
		}
		XamlElement xamlElement = frontPanelProxy.Parent as XamlElement;
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(frontPanelProxy);
		if (virtualInstrument == null)
		{
			return;
		}
		DataTemplateProxy dataTemplateProxy = xamlElement as DataTemplateProxy;
		if (dataTemplateProxy != null)
		{
			return;
		}
		bool flag = string.IsNullOrEmpty(QualifiedName.ToStringOrDefault(frontPanelProxy.Name));
		if (!flag)
		{
			IQualifiedScope frontPanel = virtualInstrument.FrontPanel;
			IQualifiedScope qualifiedScope = virtualInstrument;
			IEnumerable<FrontPanelModelElement> source = frontPanel.Resolve(frontPanelProxy.Name).OfType<FrontPanelModelElement>();
			IEnumerable<IQualifiedObject> source2 = qualifiedScope.Resolve(frontPanelProxy.Name);
			if (source.Count() > 1 || source2.Count() > 1)
			{
				Dictionary<IQualifiedScope, Func<string, string>> dictionary = new Dictionary<IQualifiedScope, Func<string, string>>();
				Func<string, string> value = (string str) => str;
				dictionary.Add(qualifiedScope, value);
				dictionary.Add(frontPanel, value);
				frontPanelProxy.Name = new QualifiedName(MergeNameResolver.GetMultiScopeUniqueName(frontPanelProxy.Name.ToString(), dictionary));
			}
		}
		else
		{
			virtualInstrument.GiveXamlElementUniqueName(frontPanelProxy, virtualInstrument.FrontPanel);
		}
		if ((object)frontPanelProxy.ReflectedType == typeof(TextBlock))
		{
			return;
		}
		IDesignerFrontPanelControl designerFrontPanelControl = frontPanelProxy;
		if (typeof(FrameworkElement).IsAssignableFrom(frontPanelProxy.ReflectedType))
		{
			if ((designerFrontPanelControl == null || designerFrontPanelControl.DropDefaultTerminal) && !frontPanelProxy.BoundProperties().Any() && (flag || !virtualInstrument.DataItems.Any((DataItem dataItem) => dataItem.Name == frontPanelProxy.Name)))
			{
				DataItemHelpers.TryMakeDefaultDataItem(frontPanelProxy);
			}
			if (!frontPanelProxy.HasBuddy(_labelBuddyIdentifier))
			{
				if (isTopLevelPanel)
				{
					FrontPanelModelElement item = (FrontPanelModelElement)host.CompositionContainer.GetExportedValue<XamlElementFactory>().FromType(typeof(TextBlock), !frontPanelProxy.IsPureModel, new object[0]);
					if (frontPanelProxy.Name != null)
					{
						bool isVisible = true;
						IPathHelper pathHelper = frontPanelProxy;
						if (pathHelper != null)
						{
							isVisible = pathHelper.ShowLabel;
						}
						FrontPanelModelElementHelper.CreateLabelProxy(frontPanelProxy, item, frontPanelProxy.Name.ToString(), isVisible);
					}
				}
			}
			else
			{
				TextBlockModelElement textBlockModelElement = frontPanelProxy.GetBuddyElement(_labelBuddyIdentifier) as TextBlockModelElement;
				if (textBlockModelElement.Text != frontPanelProxy.Name.ToString())
				{
					textBlockModelElement.Text = frontPanelProxy.Name.ToString();
				}
			}
		}
		if (!frontPanelProxy.PropertyExists(_tabIndexIndentifier))
		{
			return;
		}
		bool flag2 = true;
		if (frontPanelProxy is ISuppressTabStopRibbonContent)
		{
			bool hideTabStop = (frontPanelProxy as ISuppressTabStopRibbonContent).HideTabStop;
			flag2 = !hideTabStop;
			if (hideTabStop)
			{
				frontPanelProxy.SetValueProperty(new PropertyIdentifier("IsTabStop"), false);
			}
		}
		if (!flag2)
		{
			return;
		}
		int num = int.MinValue;
		foreach (FrontPanelModelElement child in frontPanelProxy.Parent.Children)
		{
			int num2 = 0;
			if (child.IsValuePropertySet(_tabIndexIndentifier))
			{
				num2 = (int)child.GetValueProperty(_tabIndexIndentifier);
			}
			if (num2 > num)
			{
				num = num2;
			}
		}
		int num3 = ((num != int.MaxValue) ? (num + 1) : num);
		frontPanelProxy.SetValueProperty(_tabIndexIndentifier, num3);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus OnXamlNameChanged(FrontPanelModelElement xamlElement, string oldName, string newName)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(xamlElement);
		if (virtualInstrument != null)
		{
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)xamlElement.GetOwnerElement();
			if (frontPanelModelElement != null && !string.IsNullOrEmpty(oldName))
			{
				frontPanelModelElement.RemoveBuddy(_labelBuddyIdentifier);
				frontPanelModelElement.AddBuddyElement(xamlElement, _labelBuddyIdentifier);
			}
			FrontPanelModelElementHelper.UpdateAllEventRefs(xamlElement, oldName, newName);
			FrontPanelModelElementHelper.UpdateAllAnimationRefs(xamlElement, oldName, newName);
			ICollection<Element> buddyElementList = xamlElement.GetBuddyElementList();
			foreach (Element item in buddyElementList)
			{
				(item as FrontPanelModelElement).SetOwnerElement(xamlElement);
			}
			FrontPanel frontPanel = xamlElement.GetLogicalAncestors().OfType<FrontPanel>().FirstOrDefault();
			if (frontPanel != null)
			{
				foreach (XamlElement item2 in frontPanel.GetDescendantsDepthFirst(null).OfType<XamlElement>())
				{
					item2.UpdateElementNameBindings(oldName, newName);
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus OnNameChanged(FrontPanelModelElement xamlElement, string oldDisplayName, string newDisplayName)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(xamlElement);
		if (virtualInstrument != null)
		{
			IList<DataItem> dataItems = virtualInstrument.DataItems;
			foreach (DataItem item in dataItems)
			{
				DataItemDPBinding dataItemDPBinding = item.DPBindings().FirstOrDefault();
				if (item.DPBindings().Count() == 1 && dataItemDPBinding.Control == xamlElement)
				{
					string text = item.MakeDefaultName();
					string text2 = QualifiedName.ToStringOrDefault(item.Name);
					if (text2 != text && text2.StartsWith(oldDisplayName, StringComparison.CurrentCultureIgnoreCase))
					{
						item.Name = new QualifiedName(text);
					}
				}
			}
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)xamlElement.GetBuddyElement(_labelBuddyIdentifier);
			if (frontPanelModelElement != null)
			{
				string text3 = (string)frontPanelModelElement.GetValueProperty(new PropertyIdentifier("Text", null));
				if (text3 != newDisplayName)
				{
					frontPanelModelElement.SetValueProperty(new PropertyIdentifier("Text", null), newDisplayName);
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private TransactionResultStatus HandleFrontPanelPropertyChanges(List<TransactionItem> transactions, TransactionContext context)
	{
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<TransactionItem> enumerable = transactions.Where((TransactionItem t) => t.TargetElement is FrontPanelModelElement);
		foreach (TransactionItem item in enumerable)
		{
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)item.TargetElement;
			PropertyExpressionTransactionItem xamlElementPropertyChange = item as PropertyExpressionTransactionItem;
			PropertyTransactionItem propertyTransactionItem = item as PropertyTransactionItem;
			if (xamlElementPropertyChange != null)
			{
				VirtualInstrument.GetVirtualInstrument(frontPanelModelElement);
				if (xamlElementPropertyChange.NewValue is MarkupExtension)
				{
					continue;
				}
				if (frontPanelModelElement.GetFirstAncestorOfType<FrontPanel>() != null)
				{
					IEnumerable<DataItemBinding> enumerable2 = from pair in frontPanelModelElement.BoundProperties()
						where pair.Property == xamlElementPropertyChange.Property
						select pair;
					foreach (DataItemBinding item2 in enumerable2)
					{
						DataItem dataItem = item2.DataItem;
						if (dataItem != null)
						{
							try
							{
								dataItem.CurrentValue = xamlElementPropertyChange.NewValue;
							}
							catch (ArgumentException)
							{
							}
						}
					}
				}
				if (xamlElementPropertyChange.Property.FullName == "AnimationProperties.Animations")
				{
					FrontPanelModelElement frontPanelModelElement2 = (FrontPanelModelElement)frontPanelModelElement.GetBuddyElement(_labelBuddyIdentifier);
					if (frontPanelModelElement2 != null && frontPanelModelElement2.GetBuddyElementLocked())
					{
						FrontPanelModelElementHelper.SetLabelAnimations(frontPanelModelElement, frontPanelModelElement2);
					}
				}
				else if (xamlElementPropertyChange.Property.FullName == "Opacity")
				{
					FrontPanelModelElement frontPanelModelElement3 = (FrontPanelModelElement)frontPanelModelElement.GetBuddyElement("Label");
					if (frontPanelModelElement3 != null)
					{
						object newValue = xamlElementPropertyChange.NewValue;
						frontPanelModelElement3.SetValueProperty(new PropertyIdentifier("Opacity"), (newValue != null) ? ((double)newValue) : 1.0);
					}
				}
				else if (xamlElementPropertyChange.Property.FullName == "Text")
				{
					FrontPanelModelElement frontPanelModelElement4 = (FrontPanelModelElement)frontPanelModelElement.GetOwnerElement();
					string text = (string)xamlElementPropertyChange.NewValue;
					if (frontPanelModelElement4 != null)
					{
						if (string.IsNullOrEmpty(text))
						{
							return TransactionResultStatus.FatalError;
						}
						frontPanelModelElement4.Name = new QualifiedName(text);
					}
				}
				else
				{
					if ((!(xamlElementPropertyChange.Property.FullName == "Canvas.Left") && !(xamlElementPropertyChange.Property.FullName == "Canvas.Top")) || !(xamlElementPropertyChange.OldValue is double) || !(xamlElementPropertyChange.NewValue is double))
					{
						continue;
					}
					PropertyIdentifier propertyIdentifier = PropertyIdentifier.CanvasLeft;
					if (xamlElementPropertyChange.Property.FullName == "Canvas.Top")
					{
						propertyIdentifier = PropertyIdentifier.CanvasTop;
					}
					double num = 0.0;
					if (xamlElementPropertyChange.OldValue != null && !double.IsNaN((double)xamlElementPropertyChange.OldValue))
					{
						num = (double)xamlElementPropertyChange.OldValue;
					}
					double num2 = (double)xamlElementPropertyChange.NewValue;
					if (num2 == num)
					{
						continue;
					}
					if (frontPanelModelElement.HasBuddy(_labelBuddyIdentifier))
					{
						FrontPanelModelElement frontPanelModelElement5 = (FrontPanelModelElement)frontPanelModelElement.GetBuddyElement(_labelBuddyIdentifier);
						XamlElement xamlElement = (XamlElement)frontPanelModelElement5.Parent;
						if (frontPanelModelElement5 != null && xamlElement != null && xamlElement.Parent != null && !(xamlElement.Parent is GrouperModelElement))
						{
							Point buddyElementOffset = frontPanelModelElement5.GetBuddyElementOffset();
							double num3 = buddyElementOffset.X;
							if (xamlElementPropertyChange.Property.FullName == "Canvas.Top")
							{
								num3 = buddyElementOffset.Y;
							}
							double num4 = num2 + num3;
							double num5 = (double)frontPanelModelElement5.GetValueProperty(propertyIdentifier);
							if (num5 != num4)
							{
								frontPanelModelElement5.SetValueProperty(propertyIdentifier, num2 + num3);
							}
						}
					}
					FrontPanelModelElement controlXamlElement = (FrontPanelModelElement)frontPanelModelElement.GetOwnerElement();
					if (controlXamlElement == null || xamlElementPropertyChange.OldValue == null || double.IsNaN((double)xamlElementPropertyChange.OldValue) || (from c in enumerable.OfType<PropertyExpressionTransactionItem>()
						where c.TargetElement == controlXamlElement && c.Property == xamlElementPropertyChange.Property
						select c).FirstOrDefault() != null)
					{
						continue;
					}
					bool buddyElementLocked = frontPanelModelElement.GetBuddyElementLocked();
					Point buddyElementOffset2 = frontPanelModelElement.GetBuddyElementOffset();
					if (buddyElementLocked)
					{
						double num6 = buddyElementOffset2.X;
						if (xamlElementPropertyChange.Property.FullName == "Canvas.Top")
						{
							num6 = buddyElementOffset2.Y;
						}
						controlXamlElement.SetValueProperty(propertyIdentifier, num2 - num6);
						continue;
					}
					if (xamlElementPropertyChange.Property.FullName == "Canvas.Left")
					{
						double num7 = (controlXamlElement.IsValuePropertySet(PropertyIdentifier.CanvasLeft) ? ((double)controlXamlElement.GetValueProperty(PropertyIdentifier.CanvasLeft)) : 0.0);
						buddyElementOffset2.X = num2 - num7;
					}
					else
					{
						double num8 = (controlXamlElement.IsValuePropertySet(PropertyIdentifier.CanvasTop) ? ((double)controlXamlElement.GetValueProperty(PropertyIdentifier.CanvasTop)) : 0.0);
						buddyElementOffset2.Y = num2 - num8;
					}
					frontPanelModelElement.SetBuddyElementOffset(buddyElementOffset2);
				}
			}
			else if (propertyTransactionItem != null)
			{
				if (propertyTransactionItem.PropertyName == "Name" && (propertyTransactionItem.OldValue is QualifiedName || propertyTransactionItem.NewValue is QualifiedName))
				{
					string oldDisplayName = QualifiedName.ToStringOrDefault((QualifiedName)propertyTransactionItem.OldValue);
					string newDisplayName = QualifiedName.ToStringOrDefault((QualifiedName)propertyTransactionItem.NewValue);
					OnNameChanged(frontPanelModelElement, oldDisplayName, newDisplayName);
				}
				else if (propertyTransactionItem.PropertyName == "XamlName")
				{
					string oldName = (string)propertyTransactionItem.OldValue;
					string newName = (string)propertyTransactionItem.NewValue;
					OnXamlNameChanged(frontPanelModelElement, oldName, newName);
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void RemoveProxy(XamlElement xamlElement, Element oldParent)
	{
		if (!(xamlElement is FrontPanelModelElement frontPanelModelElement))
		{
			return;
		}
		if (frontPanelModelElement.GetOwnerElement() != null && frontPanelModelElement.GetOwnerElement().Parent != null && frontPanelModelElement.GetOwnerElement().Parent == oldParent)
		{
			oldParent.Children.Add(frontPanelModelElement);
			frontPanelModelElement.SetBuddyElementVisible(visible: false);
			return;
		}
		List<Element> list = new List<Element>();
		list.AddRange(frontPanelModelElement.GetBuddyElementList());
		foreach (Element item in list)
		{
			item.Delete();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void HandleFrontPanelItemReplaced(XamlElement replaced, XamlElement replacement)
	{
		FrontPanelModelElement frontPanelModelElement = replaced as FrontPanelModelElement;
		FrontPanelModelElement frontPanelModelElement2 = replacement as FrontPanelModelElement;
		if (frontPanelModelElement != null && frontPanelModelElement2 != null && frontPanelModelElement.HasBuddy(_labelBuddyIdentifier))
		{
			FrontPanelModelElement frontPanelModelElement3 = frontPanelModelElement.GetBuddyElement(_labelBuddyIdentifier) as FrontPanelModelElement;
			frontPanelModelElement.RemoveBuddy(_labelBuddyIdentifier);
			frontPanelModelElement2.AddBuddyElement(frontPanelModelElement3, _labelBuddyIdentifier);
			frontPanelModelElement3.SetOwnerElement(frontPanelModelElement2);
		}
	}
}
