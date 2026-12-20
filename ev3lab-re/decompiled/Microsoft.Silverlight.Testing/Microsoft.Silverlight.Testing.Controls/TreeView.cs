using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace Microsoft.Silverlight.Testing.Controls;

[TemplateVisualState(Name = "Pressed", GroupName = "CommonStates")]
[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(TreeViewItem))]
[TemplateVisualState(Name = "Normal", GroupName = "CommonStates")]
[TemplateVisualState(Name = "MouseOver", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Focused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Unfocused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Valid", GroupName = "ValidationStates")]
[TemplateVisualState(Name = "InvalidFocused", GroupName = "ValidationStates")]
[TemplateVisualState(Name = "InvalidUnfocused", GroupName = "ValidationStates")]
public class TreeView : ItemsControl, IUpdateVisualState
{
	private bool _allowWrite;

	private bool _ignorePropertyChange;

	public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(TreeView), new PropertyMetadata((object)null, (PropertyChangedCallback)OnSelectedItemPropertyChanged));

	public static readonly DependencyProperty SelectedValueProperty = DependencyProperty.Register("SelectedValue", typeof(object), typeof(TreeView), new PropertyMetadata((object)null, (PropertyChangedCallback)OnSelectedValuePropertyChanged));

	public static readonly DependencyProperty SelectedValuePathProperty = DependencyProperty.Register("SelectedValuePath", typeof(string), typeof(TreeView), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)OnSelectedValuePathPropertyChanged));

	public static readonly DependencyProperty ItemContainerStyleProperty = DependencyProperty.Register("ItemContainerStyle", typeof(Style), typeof(TreeView), new PropertyMetadata((object)null, (PropertyChangedCallback)OnItemContainerStylePropertyChanged));

	public object SelectedItem
	{
		get
		{
			return ((DependencyObject)this).GetValue(SelectedItemProperty);
		}
		private set
		{
			try
			{
				_allowWrite = true;
				((DependencyObject)this).SetValue(SelectedItemProperty, value);
			}
			finally
			{
				_allowWrite = false;
			}
		}
	}

	public object SelectedValue
	{
		get
		{
			return ((DependencyObject)this).GetValue(SelectedValueProperty);
		}
		private set
		{
			try
			{
				_allowWrite = true;
				((DependencyObject)this).SetValue(SelectedValueProperty, value);
			}
			finally
			{
				_allowWrite = false;
			}
		}
	}

	public string SelectedValuePath
	{
		get
		{
			return ((DependencyObject)this).GetValue(SelectedValuePathProperty) as string;
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedValuePathProperty, (object)value);
		}
	}

	public Style ItemContainerStyle
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(ItemContainerStyleProperty);
			return (Style)((value is Style) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemContainerStyleProperty, (object)value);
		}
	}

	internal TreeViewItem SelectedContainer { get; private set; }

	internal bool IsSelectedContainerHookedUp
	{
		get
		{
			if (SelectedContainer != null)
			{
				return SelectedContainer.ParentTreeView == this;
			}
			return false;
		}
	}

	internal bool IsSelectionChangeActive { get; set; }

	internal ItemsControlHelper ItemsControlHelper { get; private set; }

	internal InteractionHelper Interaction { get; private set; }

	internal static bool IsControlKeyDown
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			return (((int)Keyboard.Modifiers) & 2) == 2;
		}
	}

	internal static bool IsShiftKeyDown
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			return (((int)Keyboard.Modifiers) & 4) == 4;
		}
	}

	public event RoutedPropertyChangedEventHandler<object> SelectedItemChanged;

	private static void OnSelectedItemPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TreeView treeView = d as TreeView;
		if (treeView._ignorePropertyChange)
		{
			treeView._ignorePropertyChange = false;
			return;
		}
		if (!treeView._allowWrite)
		{
			treeView._ignorePropertyChange = true;
			((DependencyObject)treeView).SetValue(SelectedItemProperty, e.OldValue);
			throw new InvalidOperationException();
		}
		treeView.UpdateSelectedValue(e.NewValue);
	}

	private static void OnSelectedValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TreeView treeView = d as TreeView;
		if (treeView._ignorePropertyChange)
		{
			treeView._ignorePropertyChange = false;
		}
		else if (!treeView._allowWrite)
		{
			treeView._ignorePropertyChange = true;
			((DependencyObject)treeView).SetValue(SelectedValueProperty, e.OldValue);
			throw new InvalidOperationException();
		}
	}

	private static void OnSelectedValuePathPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TreeView treeView = d as TreeView;
		treeView.UpdateSelectedValue(treeView.SelectedItem);
	}

	private static void OnItemContainerStylePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TreeView treeView = d as TreeView;
		object newValue = e.NewValue;
		Style itemContainerStyle = (Style)((newValue is Style) ? newValue : null);
		treeView.ItemsControlHelper.UpdateItemContainerStyle(itemContainerStyle);
	}

	public TreeView()
	{
		base.DefaultStyleKey = typeof(TreeView);
		ItemsControlHelper = new ItemsControlHelper((ItemsControl)(object)this);
		Interaction = new InteractionHelper((Control)(object)this);
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return (AutomationPeer)(object)new TreeViewAutomationPeer(this);
	}

	public override void OnApplyTemplate()
	{
		ItemsControlHelper.OnApplyTemplate();
		Interaction.OnApplyTemplateBase();
		base.OnApplyTemplate();
	}

	void IUpdateVisualState.UpdateVisualState(bool useTransitions)
	{
		Interaction.UpdateVisualStateBase(useTransitions);
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new TreeViewItem();
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is TreeViewItem;
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		if (element is TreeViewItem treeViewItem)
		{
			treeViewItem.ParentItemsControl = (ItemsControl)(object)this;
		}
		ItemsControlHelper.PrepareContainerForItemOverride(element, ItemContainerStyle);
		HeaderedItemsControl.PreparePrepareHeaderedItemsControlContainerForItemOverride(element, item, (ItemsControl)(object)this, ItemContainerStyle);
		base.PrepareContainerForItemOverride(element, item);
	}

	protected override void ClearContainerForItemOverride(DependencyObject element, object item)
	{
		if (element is TreeViewItem treeViewItem)
		{
			treeViewItem.ParentItemsControl = null;
		}
		base.ClearContainerForItemOverride(element, item);
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		base.OnItemsChanged(e);
		if (e.NewItems != null)
		{
			foreach (TreeViewItem item in e.NewItems.OfType<TreeViewItem>())
			{
				item.ParentItemsControl = (ItemsControl)(object)this;
			}
		}
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Remove:
		case NotifyCollectionChangedAction.Reset:
			if (SelectedItem != null && !IsSelectedContainerHookedUp)
			{
				SelectFirstItem();
			}
			break;
		case NotifyCollectionChangedAction.Replace:
		{
			object selectedItem = SelectedItem;
			if (selectedItem != null && (e.OldItems == null || object.Equals(selectedItem, e.OldItems[0])))
			{
				ChangeSelection(selectedItem, SelectedContainer, selected: false);
			}
			break;
		}
		}
		if (e.OldItems == null)
		{
			return;
		}
		foreach (TreeViewItem item2 in e.OldItems.OfType<TreeViewItem>())
		{
			item2.ParentItemsControl = null;
		}
	}

	internal void CheckForSelectedDescendents(TreeViewItem item)
	{
		Stack<TreeViewItem> stack = new Stack<TreeViewItem>();
		stack.Push(item);
		while (stack.Count > 0)
		{
			TreeViewItem treeViewItem = stack.Pop();
			if (treeViewItem.IsSelected)
			{
				treeViewItem.IgnorePropertyChange = true;
				treeViewItem.IsSelected = false;
				ChangeSelection(treeViewItem, treeViewItem, selected: true);
				if (SelectedContainer.ParentItemsControl == null)
				{
					SelectedContainer.RequiresContainsSelectionUpdate = true;
				}
			}
			foreach (TreeViewItem item2 in ((IEnumerable)((ItemsControl)treeViewItem).Items).OfType<TreeViewItem>())
			{
				stack.Push(item2);
			}
		}
	}

	internal void PropagateKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected I4, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected I4, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		if (!Interaction.AllowKeyDown(e))
		{
			return;
		}
		base.OnKeyDown(e);
		if (e.Handled)
		{
			return;
		}
		if (IsControlKeyDown)
		{
			Key key = e.Key;
			switch ((int)key - 10)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
				if (HandleScrollKeys(e.Key))
				{
					e.Handled = true;
				}
				break;
			}
			return;
		}
		Key key2 = e.Key;
		switch ((int)key2 - 10)
		{
		case 0:
		case 1:
			if (SelectedContainer != null)
			{
				if (HandleScrollByPage((int)e.Key == 10))
				{
					e.Handled = true;
				}
			}
			else if (FocusFirstItem())
			{
				e.Handled = true;
			}
			break;
		case 3:
			if (FocusFirstItem())
			{
				e.Handled = true;
			}
			break;
		case 2:
			if (FocusLastItem())
			{
				e.Handled = true;
			}
			break;
		case 5:
		case 7:
			if (SelectedContainer == null && FocusFirstItem())
			{
				e.Handled = true;
			}
			break;
		case 4:
		case 6:
			break;
		}
	}

	private bool HandleScrollKeys(Key key)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected I4, but got Unknown
		ScrollViewer scrollHost = ItemsControlHelper.ScrollHost;
		if (scrollHost != null)
		{
			switch ((int)key - 10)
			{
			case 0:
				if (!NumericExtensions.IsGreaterThan(scrollHost.ExtentHeight, scrollHost.ViewportHeight))
				{
					scrollHost.PageLeft();
				}
				else
				{
					scrollHost.PageUp();
				}
				return true;
			case 1:
				if (!NumericExtensions.IsGreaterThan(scrollHost.ExtentHeight, scrollHost.ViewportHeight))
				{
					scrollHost.PageRight();
				}
				else
				{
					scrollHost.PageDown();
				}
				return true;
			case 3:
				scrollHost.ScrollToTop();
				return true;
			case 2:
				scrollHost.ScrollToBottom();
				return true;
			case 4:
				scrollHost.LineLeft();
				return true;
			case 6:
				scrollHost.LineRight();
				return true;
			case 5:
				scrollHost.LineUp();
				return true;
			case 7:
				scrollHost.LineDown();
				return true;
			}
		}
		return false;
	}

	private bool HandleScrollByPage(bool up)
	{
		ScrollViewer scrollHost = ItemsControlHelper.ScrollHost;
		if (scrollHost != null)
		{
			double viewportHeight = scrollHost.ViewportHeight;
			((FrameworkElement)(((object)SelectedContainer.HeaderElement) ?? ((object)SelectedContainer))).GetTopAndBottom((FrameworkElement)(object)scrollHost, out var top, out var bottom);
			TreeViewItem treeViewItem = null;
			TreeViewItem treeViewItem2 = SelectedContainer;
			ItemsControl val = SelectedContainer.ParentItemsControl;
			if (val != null)
			{
				if (up)
				{
					while ((object)val != this && val is TreeViewItem { ParentItemsControl: { } parentItemsControl } treeViewItem3)
					{
						treeViewItem2 = treeViewItem3;
						val = parentItemsControl;
					}
				}
				int num = val.ItemContainerGenerator.IndexFromContainer((DependencyObject)(object)treeViewItem2);
				int count = ((PresentationFrameworkCollection<object>)(object)val.Items).Count;
				while (val != null && treeViewItem2 != null)
				{
					if (((Control)treeViewItem2).IsEnabled)
					{
						if (treeViewItem2.HandleScrollByPage(up, scrollHost, viewportHeight, top, bottom, out var currentDelta))
						{
							return true;
						}
						if (NumericExtensions.IsGreaterThan(currentDelta, viewportHeight))
						{
							if (treeViewItem != SelectedContainer && treeViewItem != null)
							{
								break;
							}
							if (!up)
							{
								return SelectedContainer.HandleDownKey();
							}
							return SelectedContainer.HandleUpKey();
						}
						treeViewItem = treeViewItem2;
					}
					num += ((!up) ? 1 : (-1));
					if (0 <= num && num < count)
					{
						treeViewItem2 = val.ItemContainerGenerator.ContainerFromIndex(num) as TreeViewItem;
						continue;
					}
					if ((object)val == this)
					{
						treeViewItem2 = null;
						continue;
					}
					while (val != null)
					{
						TreeViewItem treeViewItem4 = val as TreeViewItem;
						val = treeViewItem4.ParentItemsControl;
						if (val != null)
						{
							count = ((PresentationFrameworkCollection<object>)(object)val.Items).Count;
							num = val.ItemContainerGenerator.IndexFromContainer((DependencyObject)(object)treeViewItem4) + ((!up) ? 1 : (-1));
							if (0 <= num && num < count)
							{
								treeViewItem2 = val.ItemContainerGenerator.ContainerFromIndex(num) as TreeViewItem;
								break;
							}
							if ((object)val == this)
							{
								treeViewItem2 = null;
								val = null;
							}
						}
					}
				}
			}
			if (treeViewItem != null)
			{
				if (up)
				{
					if (treeViewItem != SelectedContainer)
					{
						return ((Control)treeViewItem).Focus();
					}
				}
				else
				{
					treeViewItem.FocusInto();
				}
			}
		}
		return false;
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		if (Interaction.AllowKeyUp(e))
		{
			base.OnKeyUp(e);
		}
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		if (Interaction.AllowMouseEnter(e))
		{
			Interaction.OnMouseEnterBase();
			base.OnMouseEnter(e);
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		if (Interaction.AllowMouseLeave(e))
		{
			Interaction.OnMouseLeaveBase();
			base.OnMouseLeave(e);
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		if (Interaction.AllowMouseLeftButtonDown(e))
		{
			if (!e.Handled && HandleMouseButtonDown())
			{
				e.Handled = true;
			}
			Interaction.OnMouseLeftButtonDownBase();
			base.OnMouseLeftButtonDown(e);
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		if (Interaction.AllowMouseLeftButtonUp(e))
		{
			Interaction.OnMouseLeftButtonUpBase();
			base.OnMouseLeftButtonUp(e);
		}
	}

	internal bool HandleMouseButtonDown()
	{
		if (SelectedContainer != null)
		{
			if (SelectedContainer != FocusManager.GetFocusedElement())
			{
				((Control)SelectedContainer).Focus();
			}
			return true;
		}
		return false;
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		if (Interaction.AllowGotFocus(e))
		{
			Interaction.OnGotFocusBase();
			base.OnGotFocus(e);
		}
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		if (Interaction.AllowLostFocus(e))
		{
			Interaction.OnLostFocusBase();
			base.OnLostFocus(e);
		}
	}

	protected virtual void OnSelectedItemChanged(RoutedPropertyChangedEventArgs<object> e)
	{
		SelectedItemChanged?.Invoke((object)this, e);
	}

	internal void ChangeSelection(object itemOrContainer, TreeViewItem container, bool selected)
	{
		if (IsSelectionChangeActive)
		{
			return;
		}
		object obj = null;
		object obj2 = null;
		bool flag = false;
		TreeViewItem selectedContainer = SelectedContainer;
		IsSelectionChangeActive = true;
		try
		{
			if (selected && container != SelectedContainer)
			{
				obj = SelectedItem;
				if (SelectedContainer != null)
				{
					SelectedContainer.IsSelected = false;
					SelectedContainer.UpdateContainsSelection(selected: false);
				}
				obj2 = itemOrContainer;
				SelectedContainer = container;
				SelectedContainer.UpdateContainsSelection(selected: true);
				SelectedItem = itemOrContainer;
				UpdateSelectedValue(itemOrContainer);
				flag = true;
				ItemsControlHelper.ScrollIntoView((FrameworkElement)(((object)container.HeaderElement) ?? ((object)container)));
			}
			else if (!selected && container == SelectedContainer)
			{
				SelectedContainer.UpdateContainsSelection(selected: false);
				SelectedContainer = null;
				SelectedItem = null;
				SelectedValue = null;
				obj = itemOrContainer;
				flag = true;
			}
			container.IsSelected = selected;
		}
		finally
		{
			IsSelectionChangeActive = false;
		}
		if (!flag)
		{
			return;
		}
		if (SelectedContainer != null && AutomationPeer.ListenerExists((AutomationEvents)8))
		{
			AutomationPeer val = FrameworkElementAutomationPeer.CreatePeerForElement((UIElement)(object)SelectedContainer);
			if (val != null)
			{
				val.RaiseAutomationEvent((AutomationEvents)8);
			}
		}
		if (selectedContainer != null && AutomationPeer.ListenerExists((AutomationEvents)7))
		{
			AutomationPeer val2 = FrameworkElementAutomationPeer.CreatePeerForElement((UIElement)(object)selectedContainer);
			if (val2 != null)
			{
				val2.RaiseAutomationEvent((AutomationEvents)7);
			}
		}
		OnSelectedItemChanged(new RoutedPropertyChangedEventArgs<object>(obj, obj2));
	}

	private void UpdateSelectedValue(object item)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		if (item != null)
		{
			string selectedValuePath = SelectedValuePath;
			if (string.IsNullOrEmpty(selectedValuePath))
			{
				SelectedValue = item;
				return;
			}
			Binding val = new Binding(selectedValuePath);
			val.Source = item;
			Binding val2 = val;
			ContentControl val3 = new ContentControl();
			((FrameworkElement)val3).SetBinding(ContentControl.ContentProperty, val2);
			SelectedValue = val3.Content;
			((DependencyObject)val3).ClearValue(ContentControl.ContentProperty);
		}
		else
		{
			((DependencyObject)this).ClearValue(SelectedValueProperty);
		}
	}

	private void SelectFirstItem()
	{
		TreeViewItem treeViewItem = ((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(0) as TreeViewItem;
		bool flag = treeViewItem != null;
		if (!flag)
		{
			treeViewItem = SelectedContainer;
		}
		object itemOrContainer = (flag ? ((ItemsControl)this).ItemContainerGenerator.ItemFromContainer((DependencyObject)(object)treeViewItem) : SelectedItem);
		ChangeSelection(itemOrContainer, treeViewItem, flag);
	}

	private bool FocusFirstItem()
	{
		if (!(((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(0) is TreeViewItem treeViewItem))
		{
			return false;
		}
		if (!((Control)treeViewItem).IsEnabled || !((Control)treeViewItem).Focus())
		{
			return treeViewItem.FocusDown();
		}
		return true;
	}

	private bool FocusLastItem()
	{
		for (int num = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count - 1; num >= 0; num--)
		{
			if (((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(num) is TreeViewItem treeViewItem && ((Control)treeViewItem).IsEnabled)
			{
				return treeViewItem.FocusInto();
			}
		}
		return false;
	}

	static TreeView()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
	}
}
