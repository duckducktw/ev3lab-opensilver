using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Controls.LabVIEW.Design.Adorners;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("System.Windows.Controls.ListBox")]
public class ListBoxModelElement : FrontPanelModelElement, IDesignerParent, IDesignerParentAdornerProvider, IProvidePropertyBindingBehavior
{
	private static readonly PropertyIdentifier _itemsSourceId = new PropertyIdentifier("ItemsSource");

	private static readonly PropertyIdentifier _contentId = new PropertyIdentifier("Content");

	private static readonly PropertyIdentifier _selectedIndexId = new PropertyIdentifier("SelectedIndex");

	private IPropertyTypeModerator _cachedModerator;

	public bool IsItemsSourceBound
	{
		get
		{
			if (GetFirstAncestorOfType<VirtualInstrument>() != null)
			{
				return this.BoundProperties().Any((DataItemBinding tuple) => tuple.Property == _itemsSourceId);
			}
			return false;
		}
	}

	public bool ForComboBoxAdorner { get; set; }

	private int ItemsCount
	{
		get
		{
			if (!IsItemsSourceBound)
			{
				return Children.Count;
			}
			string[] array = GetValueProperty(_itemsSourceId) as string[];
			return array.Length;
		}
	}

	public ReparentingStyle ReparentingStyle => ReparentingStyle.OnDrop;

	public bool ShowHighlightRect => false;

	public override bool ShowDefaultBindingEditor => false;

	public ListBoxModelElement()
	{
		ForComboBoxAdorner = false;
	}

	public override void SetValueProperty(PropertyIdentifier propIdent, object value, bool useTransactions)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		if (propIdent.Name == "ItemsSource" && Children.Count > 0)
		{
			Children.Clear();
			foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
			{
				ListBox val = (ListBox)proxiedEntry.ProxiedElement;
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).Clear();
			}
		}
		base.SetValueProperty(propIdent, value, useTransactions);
	}

	protected void OnBindingAdded(PropertyIdentifier boundProperty, BindingPath path)
	{
		if (Children.Count == 0 || !(boundProperty.Name == "ItemsSource"))
		{
			return;
		}
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
		DataItem dataItem = null;
		if (virtualInstrument != null)
		{
			dataItem = virtualInstrument.GetDataItem(path.LogicalPath);
		}
		if (dataItem == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (XamlElement child in Children)
		{
			if (child.IsValuePropertySet(_contentId))
			{
				object valueProperty = child.GetValueProperty(_contentId);
				if (valueProperty is string)
				{
					list.Add(valueProperty as string);
				}
			}
		}
		DataItem dataItem2 = dataItem;
		object defaultValue = (dataItem.CurrentValue = list.ToArray());
		dataItem2.DefaultValue = defaultValue;
	}

	protected void OnBindingRemoved(PropertyIdentifier boundProperty, BindingPath oldPath)
	{
		if (!(boundProperty.Name == _itemsSourceId.Name) || !IsValuePropertySet(_itemsSourceId))
		{
			return;
		}
		string[] array = GetValueProperty(_itemsSourceId) as string[];
		SetValueProperty(_itemsSourceId, null);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				ListBoxItemModelElement listBoxItemModelElement = CreateNewListBoxItem(select: false, i);
				listBoxItemModelElement.SetValueProperty(_contentId, array[i]);
			}
		}
	}

	protected override void FinishInitializing()
	{
		base.FinishInitializing();
	}

	public void MoveUp(int selItemIndex)
	{
		int count = Children.Count;
		if (selItemIndex > 0 && selItemIndex < count)
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Move combobox item up", TransactionPurpose.User))
			{
				Element item = Children[selItemIndex];
				Children.RemoveAt(selItemIndex);
				Children.Insert(selItemIndex - 1, item);
				SetValueProperty(_selectedIndexId, selItemIndex - 1);
				activeTransaction.Commit();
			}
		}
	}

	public void MoveDown(int selItemIndex)
	{
		int num = Children.Count - 1;
		if (selItemIndex >= 0 && selItemIndex < num)
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Move combobox item down", TransactionPurpose.User))
			{
				Element item = Children[selItemIndex];
				Children.RemoveAt(selItemIndex);
				Children.Insert(selItemIndex + 1, item);
				SetValueProperty(_selectedIndexId, selItemIndex + 1);
				activeTransaction.Commit();
			}
		}
	}

	public bool Add(int selItemIndex)
	{
		if (IsItemsSourceBound)
		{
			return false;
		}
		PropertyIdentifier propertyIdentifier = new PropertyIdentifier("Content");
		string text = "ListItem";
		string text2 = text;
		bool flag = true;
		int num = 0;
		while (flag)
		{
			text2 = text + num;
			flag = false;
			foreach (XamlElement child in Children)
			{
				if (child is ContentControlModelElement)
				{
					object valueProperty = child.GetValueProperty(propertyIdentifier);
					if (valueProperty is string && string.CompareOrdinal(valueProperty as string, text2) == 0)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				num++;
			}
		}
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Add item", TransactionPurpose.User))
		{
			ListBoxItemModelElement listBoxItemModelElement = CreateNewListBoxItem(select: true, (selItemIndex >= 0) ? (selItemIndex + 1) : 0);
			listBoxItemModelElement.SetValueProperty(propertyIdentifier, text2);
			activeTransaction.Commit();
		}
		return true;
	}

	public bool Remove(int selItemIndex)
	{
		bool result = false;
		int count = Children.Count;
		if (selItemIndex >= 0 && selItemIndex < count)
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Remove item", TransactionPurpose.User))
			{
				Element element = Children[selItemIndex];
				element.Delete();
				if (count > 1)
				{
					SetValueProperty(_selectedIndexId, (selItemIndex < count - 1) ? selItemIndex : (selItemIndex - 1));
				}
				activeTransaction.Commit();
			}
			result = true;
		}
		return result;
	}

	public void SelectNext()
	{
		int num = (int)GetValueProperty(_selectedIndexId);
		int itemsCount = ItemsCount;
		if (itemsCount == 0)
		{
			return;
		}
		num = ((num <= itemsCount - 2) ? (num + 1) : 0);
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Select next", TransactionPurpose.User);
		SetValueProperty(_selectedIndexId, num);
		activeTransaction.Commit();
	}

	public void SelectPrev()
	{
		int num = (int)GetValueProperty(_selectedIndexId);
		int itemsCount = ItemsCount;
		if (itemsCount == 0)
		{
			return;
		}
		num = ((num <= 0) ? (itemsCount - 1) : (num - 1));
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Select prev", TransactionPurpose.User);
		SetValueProperty(_selectedIndexId, num);
		activeTransaction.Commit();
	}

	private ListBoxItemModelElement CreateNewListBoxItem(bool select, int index)
	{
		XamlElementFactory exportedValue = Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		ListBoxItemModelElement listBoxItemModelElement = exportedValue.FromType(typeof(ListBoxItem), new object[0]) as ListBoxItemModelElement;
		Children.Insert(index, listBoxItemModelElement);
		if (select)
		{
			SetValueProperty(new PropertyIdentifier("SelectedItem"), listBoxItemModelElement.ProxiedObject);
		}
		return listBoxItemModelElement;
	}

	public void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (infos.Count() == 0)
		{
			return;
		}
		ReparentingInformation reparentingInformation = infos.First();
		int num = IndexFromPosition(reparentingInformation.NewPoint, reparentingInformation.EditControl);
		if (num == -1)
		{
			num = Children.Count;
		}
		foreach (ReparentingInformation info in infos)
		{
			if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)info.VisualObject) is FrontPanelModelElement item)
			{
				Children.Insert(num, item);
			}
		}
	}

	public bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (!infos.Any())
		{
			return false;
		}
		if (infos.Any((ReparentingInformation info) => !(info.Element is XamlElement)))
		{
			return false;
		}
		if (infos.Count() == 1 && ((FrontPanelModelElement)infos.First().Element).GetOwnerElement() != null)
		{
			return false;
		}
		if (IsItemsSourceBound)
		{
			return false;
		}
		return FrontPanelModelElement.IsDroppable((XamlElement)infos.First().Element);
	}

	public bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (infos.Any((ReparentingInformation info) => info.Element is ListBoxItemModelElement))
		{
			return false;
		}
		return true;
	}

	public void FinishPlacement(IEnumerable<ReparentingInformation> infos)
	{
	}

	public void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		foreach (ReparentingInformation info in infos)
		{
			XamlElement xamlElement = info.Element as XamlElement;
			xamlElement.Remove();
			Children.Remove(xamlElement);
		}
	}

	public void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
	}

	internal int IndexFromPosition(UIPosition pos, DesignerEditControl editControl)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		ListBox val = (ListBox)this.GetProxiedObject(editControl);
		FrameworkElement val2 = ItemFromPosition(pos, editControl);
		if (val2 != null)
		{
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val2);
			FrameworkElement val3 = editControl.TryGetVisualForModel(modelForVisual);
			return ((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).IndexOf((object)val3);
		}
		return -1;
	}

	internal FrameworkElement ItemFromPosition(UIPosition pos, DesignerEditControl editControl)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		ListBox val = (ListBox)this.GetProxiedObject(editControl);
		Point position = pos.GetPosition((UIElement)(object)val);
		UIHelpers.GetVisualBoundingRect((FrameworkElement)(object)val, (FrameworkElement)(object)val);
		FrameworkElement result = null;
		foreach (FrameworkElementModel item in Children.OfType<FrameworkElementModel>())
		{
			FrameworkElement proxiedObject = item.GetProxiedObject(editControl);
			if (proxiedObject != null && (int)((UIElement)proxiedObject).Visibility == 0)
			{
				Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(proxiedObject, (FrameworkElement)(object)val);
				if (visualBoundingRect.Bottom > position.Y)
				{
					result = proxiedObject;
					break;
				}
			}
		}
		return result;
	}

	public override bool CanEditText(FrameworkElement source)
	{
		if (IsItemsSourceBound)
		{
			return false;
		}
		FrameworkElement toTest = source;
		object proxiedObject = ProxiedObject;
		if (UIHelpers.GetParentOfType<ListBoxItem>((DependencyObject)(object)toTest, (DependencyObject)((proxiedObject is DependencyObject) ? proxiedObject : null)) != null)
		{
			return false;
		}
		return ProxiedObjects.Any((object visual) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected Obj, but got Unknown
			return visual == source || (((DependencyObject)(FrameworkElement)visual).IsAncestorOf((DependencyObject)(object)source) && VisualTreeWalker.FindAncestorOfType<ScrollBar>((DependencyObject)(object)source) == null);
		});
	}

	public override FrameworkElement EditText(FrameworkElement source)
	{
		if (IsItemsSourceBound)
		{
			return null;
		}
		foreach (ListBoxItemModelElement item in Children.OfType<ListBoxItemModelElement>())
		{
			if (item.CanEditText(source))
			{
				return item.EditText(source);
			}
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)source);
		IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Create new list box item.", TransactionPurpose.NonUser);
		ListBoxItemModelElement listBoxItemModelElement = CreateNewListBoxItem(select: false, Children.Count);
		activeTransaction.Commit();
		FrameworkElement proxiedObject = this.GetProxiedObject(designer);
		ListBox val = (ListBox)(object)((proxiedObject is ListBox) ? proxiedObject : null);
		val.ScrollIntoView(listBoxItemModelElement.ProxiedObject);
		((UIElement)designer).UpdateLayout();
		object proxiedObject2 = listBoxItemModelElement.ProxiedObject;
		return (FrameworkElement)((proxiedObject2 is FrameworkElement) ? proxiedObject2 : null);
	}

	public override FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (navigate == TextEditorNavigation.StartEditFromKey)
		{
			return base.EditText(source, navigate);
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)source);
		XamlElement xamlElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)source) as XamlElement;
		ListBoxItemModelElement listBoxItemModelElement = xamlElement as ListBoxItemModelElement;
		int num = -1;
		ListBoxItemModelElement listBoxItemModelElement2 = null;
		if (listBoxItemModelElement != null)
		{
			num = Children.IndexOf(listBoxItemModelElement);
		}
		switch (navigate)
		{
		case TextEditorNavigation.EditDown:
			num = Math.Min(num + 1, Children.Count - 1);
			break;
		case TextEditorNavigation.EditUp:
			num = Math.Max(num - 1, 0);
			break;
		case TextEditorNavigation.InsertBelow:
		{
			IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Create new list box item.", TransactionPurpose.NonUser);
			listBoxItemModelElement2 = CreateNewListBoxItem(select: false, num + 1);
			activeTransaction.Commit();
			((ListBox)ProxiedObject).ScrollIntoView(listBoxItemModelElement2.ProxiedObject);
			break;
		}
		}
		if (listBoxItemModelElement2 == null && num != -1)
		{
			listBoxItemModelElement2 = Children[num] as ListBoxItemModelElement;
		}
		if (listBoxItemModelElement2 != null)
		{
			FrameworkElement proxiedObject = this.GetProxiedObject(designer);
			ListBox val = (ListBox)(object)((proxiedObject is ListBox) ? proxiedObject : null);
			val.ScrollIntoView(listBoxItemModelElement2.ProxiedObject);
			((UIElement)designer).UpdateLayout();
			ListBoxItemModelElement listBoxItemModelElement3 = listBoxItemModelElement2;
			object proxiedObject2 = listBoxItemModelElement2.ProxiedObject;
			return listBoxItemModelElement3.EditText((FrameworkElement)((proxiedObject2 is FrameworkElement) ? proxiedObject2 : null));
		}
		return null;
	}

	public override string GetText(FrameworkElement source)
	{
		throw new NotImplementedException();
	}

	public override void SetText(FrameworkElement source, string value)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<Adorner> GetBoundsChangeAdorners(IEnumerable<ReparentingInformation> infos)
	{
		return null;
	}

	public IEnumerable<Adorner> GetDragOverAdorners(IEnumerable<ReparentingInformation> infos)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		List<Adorner> list = new List<Adorner>();
		FrameworkElement proxiedObject = this.GetProxiedObject(infos.First().EditControl);
		ListBox val = (ListBox)(object)((proxiedObject is ListBox) ? proxiedObject : null);
		list.Add(new HighlightAdorner((UIElement)(object)val, (Brush)new SolidColorBrush(MovementHelper.HighlightParentColor)));
		ListBoxDragLineAdorner item = new ListBoxDragLineAdorner(val);
		list.Add(item);
		return list;
	}

	public IPropertyTypeModerator CreateModerator()
	{
		if (_cachedModerator == null)
		{
			_cachedModerator = new SelectorPropertyTypeModerator();
		}
		return _cachedModerator;
	}

	public Type GetControlTypeInCategory(PropertyIdentifier propertyName, IDataType propertyType)
	{
		return ReflectedType;
	}
}
