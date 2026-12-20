using System;
using System.Collections.Specialized;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Microsoft.Silverlight.Testing.Controls;

[TemplateVisualState(Name = "MouseOver", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Selected", GroupName = "SelectionStates")]
[TemplateVisualState(Name = "Unselected", GroupName = "SelectionStates")]
[TemplateVisualState(Name = "Unfocused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Pressed", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Collapsed", GroupName = "ExpansionStates")]
[TemplateVisualState(Name = "HasItems", GroupName = "HasItemsStates")]
[TemplateVisualState(Name = "NoItems", GroupName = "HasItemsStates")]
[TemplateVisualState(Name = "Normal", GroupName = "CommonStates")]
[TemplateVisualState(Name = "SelectedInactive", GroupName = "SelectionStates")]
[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(TreeViewItem))]
[TemplateVisualState(Name = "Focused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Expanded", GroupName = "ExpansionStates")]
[TemplatePart(Name = "ExpanderButton", Type = typeof(ToggleButton))]
[TemplatePart(Name = "Header", Type = typeof(FrameworkElement))]
public class TreeViewItem : HeaderedItemsControl, IUpdateVisualState
{
	private const string ExpanderButtonName = "ExpanderButton";

	private const string HeaderName = "Header";

	private ToggleButton _expanderButton;

	private FrameworkElement _headerElement;

	private VisualStateGroup _expansionStateGroup;

	private bool _allowWrite;

	public static readonly DependencyProperty HasItemsProperty = DependencyProperty.Register("HasItems", typeof(bool), typeof(TreeViewItem), new PropertyMetadata((object)false, (PropertyChangedCallback)OnHasItemsPropertyChanged));

	public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register("IsExpanded", typeof(bool), typeof(TreeViewItem), new PropertyMetadata((object)false, (PropertyChangedCallback)OnIsExpandedPropertyChanged));

	public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(TreeViewItem), new PropertyMetadata((object)false, (PropertyChangedCallback)OnIsSelectedPropertyChanged));

	public static readonly DependencyProperty IsSelectionActiveProperty = DependencyProperty.Register("IsSelectionActive", typeof(bool), typeof(TreeViewItem), new PropertyMetadata((object)false, (PropertyChangedCallback)OnIsSelectionActivePropertyChanged));

	private ItemsControl _parentItemsControl;

	private RoutedEventHandler m_Collapsed;

	private RoutedEventHandler m_Expanded;

	private RoutedEventHandler m_Selected;

	private RoutedEventHandler m_Unselected;

	private ToggleButton ExpanderButton
	{
		get
		{
			return _expanderButton;
		}
		set
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			if (_expanderButton != null)
			{
				((ButtonBase)_expanderButton).Click -= OnExpanderClick;
				((UIElement)_expanderButton).GotFocus -= OnExpanderGotFocus;
			}
			_expanderButton = value;
			if (_expanderButton != null)
			{
				_expanderButton.IsChecked = IsExpanded;
				((ButtonBase)_expanderButton).Click += OnExpanderClick;
				((UIElement)_expanderButton).GotFocus += OnExpanderGotFocus;
			}
		}
	}

	internal FrameworkElement HeaderElement
	{
		get
		{
			return _headerElement;
		}
		private set
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			if (_headerElement != null)
			{
				((UIElement)_headerElement).MouseLeftButtonDown -= OnHeaderMouseLeftButtonDown;
			}
			_headerElement = value;
			if (_headerElement != null)
			{
				((UIElement)_headerElement).MouseLeftButtonDown += OnHeaderMouseLeftButtonDown;
			}
		}
	}

	private VisualStateGroup ExpansionStateGroup
	{
		get
		{
			return _expansionStateGroup;
		}
		set
		{
			if (_expansionStateGroup != null)
			{
				_expansionStateGroup.CurrentStateChanged -= OnExpansionStateGroupStateChanged;
			}
			_expansionStateGroup = value;
			if (_expansionStateGroup != null)
			{
				_expansionStateGroup.CurrentStateChanged += OnExpansionStateGroupStateChanged;
			}
		}
	}

	internal bool IgnorePropertyChange { get; set; }

	public bool HasItems
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(HasItemsProperty);
		}
		private set
		{
			try
			{
				_allowWrite = true;
				((DependencyObject)this).SetValue(HasItemsProperty, (object)value);
			}
			finally
			{
				_allowWrite = false;
			}
		}
	}

	public bool IsExpanded
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsExpandedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsExpandedProperty, (object)value);
		}
	}

	public bool IsSelected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsSelectedProperty, (object)value);
		}
	}

	public bool IsSelectionActive
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSelectionActiveProperty);
		}
		private set
		{
			try
			{
				_allowWrite = true;
				((DependencyObject)this).SetValue(IsSelectionActiveProperty, (object)value);
			}
			finally
			{
				_allowWrite = false;
			}
		}
	}

	internal InteractionHelper Interaction { get; private set; }

	private bool ContainsSelection { get; set; }

	private bool CancelGotFocusBubble { get; set; }

	internal bool RequiresContainsSelectionUpdate { get; set; }

	internal bool UserInitiatedExpansion { get; set; }

	internal ItemsControl ParentItemsControl
	{
		get
		{
			return _parentItemsControl;
		}
		set
		{
			if (_parentItemsControl == value)
			{
				return;
			}
			_parentItemsControl = value;
			TreeView parentTreeView = ParentTreeView;
			if (parentTreeView != null)
			{
				if (RequiresContainsSelectionUpdate)
				{
					RequiresContainsSelectionUpdate = false;
					UpdateContainsSelection(selected: true);
				}
				parentTreeView.CheckForSelectedDescendents(this);
			}
		}
	}

	internal TreeViewItem ParentTreeViewItem => ParentItemsControl as TreeViewItem;

	internal TreeView ParentTreeView
	{
		get
		{
			for (TreeViewItem treeViewItem = this; treeViewItem != null; treeViewItem = treeViewItem.ParentTreeViewItem)
			{
				if (treeViewItem.ParentItemsControl is TreeView result)
				{
					return result;
				}
			}
			return null;
		}
	}

	private bool IsRoot => ParentItemsControl is TreeView;

	private bool CanExpandOnInput
	{
		get
		{
			if (HasItems)
			{
				return ((Control)this).IsEnabled;
			}
			return false;
		}
	}

	public event RoutedEventHandler Collapsed
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Collapsed;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Collapsed, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Collapsed;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Collapsed, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedEventHandler Expanded
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Expanded;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Expanded, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Expanded;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Expanded, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedEventHandler Selected
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Selected;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Selected, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Selected;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Selected, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedEventHandler Unselected
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Unselected;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Unselected, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Unselected;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Unselected, value2, val2);
			}
			while (val != val2);
		}
	}

	private static void OnHasItemsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TreeViewItem treeViewItem = d as TreeViewItem;
		if (treeViewItem.IgnorePropertyChange)
		{
			treeViewItem.IgnorePropertyChange = false;
			return;
		}
		if (!treeViewItem._allowWrite)
		{
			treeViewItem.IgnorePropertyChange = true;
			((DependencyObject)treeViewItem).SetValue(HasItemsProperty, e.OldValue);
			throw new InvalidOperationException();
		}
		treeViewItem.UpdateVisualState(useTransitions: true);
	}

	private static void OnIsExpandedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		TreeViewItem treeViewItem = d as TreeViewItem;
		bool flag = (bool)e.NewValue;
		if (FrameworkElementAutomationPeer.FromElement((UIElement)(object)treeViewItem) is TreeViewItemAutomationPeer treeViewItemAutomationPeer)
		{
			treeViewItemAutomationPeer.RaiseExpandCollapseAutomationEvent((bool)e.OldValue, flag);
		}
		RoutedEventArgs e2 = new RoutedEventArgs();
		if (flag)
		{
			treeViewItem.OnExpanded(e2);
		}
		else
		{
			treeViewItem.OnCollapsed(e2);
		}
		if (flag)
		{
			if (treeViewItem.ExpansionStateGroup == null && treeViewItem.UserInitiatedExpansion)
			{
				treeViewItem.UserInitiatedExpansion = false;
				treeViewItem.ParentTreeView?.ItemsControlHelper.ScrollIntoView((FrameworkElement)(object)treeViewItem);
			}
		}
		else if (treeViewItem.ContainsSelection)
		{
			((Control)treeViewItem).Focus();
		}
	}

	private static void OnIsSelectedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		TreeViewItem treeViewItem = d as TreeViewItem;
		bool flag = (bool)e.NewValue;
		if (treeViewItem.IgnorePropertyChange)
		{
			treeViewItem.IgnorePropertyChange = false;
			return;
		}
		treeViewItem.Select(flag);
		if (FrameworkElementAutomationPeer.FromElement((UIElement)(object)treeViewItem) is TreeViewItemAutomationPeer treeViewItemAutomationPeer)
		{
			treeViewItemAutomationPeer.RaiseAutomationIsSelectedChanged(flag);
		}
		RoutedEventArgs e2 = new RoutedEventArgs();
		if (flag)
		{
			treeViewItem.OnSelected(e2);
		}
		else
		{
			treeViewItem.OnUnselected(e2);
		}
	}

	private static void OnIsSelectionActivePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TreeViewItem treeViewItem = d as TreeViewItem;
		if (treeViewItem.IgnorePropertyChange)
		{
			treeViewItem.IgnorePropertyChange = false;
			return;
		}
		if (!treeViewItem._allowWrite)
		{
			treeViewItem.IgnorePropertyChange = true;
			((DependencyObject)treeViewItem).SetValue(IsSelectionActiveProperty, e.OldValue);
			throw new InvalidOperationException();
		}
		treeViewItem.UpdateVisualState(useTransitions: true);
	}

	public TreeViewItem()
	{
		base.DefaultStyleKey = typeof(TreeViewItem);
		Interaction = new InteractionHelper((Control)(object)this);
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return (AutomationPeer)(object)new TreeViewItemAutomationPeer(this);
	}

	public override void OnApplyTemplate()
	{
		ItemsControlHelper.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("ExpanderButton");
		ExpanderButton = (ToggleButton)(object)((templateChild is ToggleButton) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("Header");
		HeaderElement = (FrameworkElement)(object)((templateChild2 is FrameworkElement) ? templateChild2 : null);
		ExpansionStateGroup = VisualStates.TryGetVisualStateGroup((DependencyObject)(object)this, "ExpansionStates");
		Interaction.OnApplyTemplateBase();
		base.OnApplyTemplate();
	}

	private void OnExpansionStateGroupStateChanged(object sender, VisualStateChangedEventArgs e)
	{
		if (string.Compare(e.NewState.Name, "Expanded", StringComparison.OrdinalIgnoreCase) == 0)
		{
			BringIntoView();
		}
	}

	private void BringIntoView()
	{
		if (!UserInitiatedExpansion)
		{
			return;
		}
		UserInitiatedExpansion = false;
		TreeView parent = ParentTreeView;
		if (parent == null)
		{
			return;
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				parent.ItemsControlHelper.ScrollIntoView((FrameworkElement)(object)this);
			}));
		}));
	}

	void IUpdateVisualState.UpdateVisualState(bool useTransitions)
	{
		UpdateVisualState(useTransitions);
	}

	internal virtual void UpdateVisualState(bool useTransitions)
	{
		if (IsExpanded)
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "Expanded");
		}
		else
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "Collapsed");
		}
		if (HasItems)
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "HasItems");
		}
		else
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "NoItems");
		}
		if (IsSelected)
		{
			if (IsSelectionActive)
			{
				VisualStates.GoToState((Control)(object)this, useTransitions, "Selected");
			}
			else
			{
				VisualStates.GoToState((Control)(object)this, useTransitions, "SelectedInactive", "Selected");
			}
		}
		else
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "Unselected");
		}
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
		HasItems = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count > 0;
		if (e.NewItems != null)
		{
			foreach (TreeViewItem item in e.NewItems.OfType<TreeViewItem>())
			{
				item.ParentItemsControl = (ItemsControl)(object)this;
			}
		}
		TreeView treeView = null;
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Remove:
		case NotifyCollectionChangedAction.Reset:
			if (ContainsSelection)
			{
				treeView = ParentTreeView;
				if (treeView != null && !treeView.IsSelectedContainerHookedUp)
				{
					ContainsSelection = false;
					Select(selected: true);
				}
			}
			break;
		case NotifyCollectionChangedAction.Replace:
			if (!ContainsSelection)
			{
				break;
			}
			treeView = ParentTreeView;
			if (treeView != null)
			{
				object selectedItem = treeView.SelectedItem;
				if (selectedItem != null && (e.OldItems == null || object.Equals(selectedItem, e.OldItems[0])))
				{
					treeView.ChangeSelection(selectedItem, treeView.SelectedContainer, selected: false);
				}
			}
			break;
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

	private void RaiseEvent(RoutedEventHandler handler, RoutedEventArgs args)
	{
		if (handler != null)
		{
			handler.Invoke((object)this, args);
		}
	}

	protected virtual void OnExpanded(RoutedEventArgs e)
	{
		ToggleExpanded(this.m_Expanded, e);
	}

	protected virtual void OnCollapsed(RoutedEventArgs e)
	{
		ToggleExpanded(this.m_Collapsed, e);
	}

	private void ToggleExpanded(RoutedEventHandler handler, RoutedEventArgs args)
	{
		ToggleButton expanderButton = ExpanderButton;
		if (expanderButton != null)
		{
			expanderButton.IsChecked = IsExpanded;
		}
		UpdateVisualState(useTransitions: true);
		RaiseEvent(handler, args);
	}

	protected virtual void OnSelected(RoutedEventArgs e)
	{
		UpdateVisualState(useTransitions: true);
		RaiseEvent(this.m_Selected, e);
	}

	protected virtual void OnUnselected(RoutedEventArgs e)
	{
		UpdateVisualState(useTransitions: true);
		RaiseEvent(this.m_Unselected, e);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		TreeViewItem parentTreeViewItem = ParentTreeViewItem;
		if (parentTreeViewItem != null)
		{
			parentTreeViewItem.CancelGotFocusBubble = true;
		}
		try
		{
			if (Interaction.AllowGotFocus(e) && !CancelGotFocusBubble)
			{
				Select(selected: true);
				IsSelectionActive = true;
				UpdateVisualState(useTransitions: true);
				Interaction.OnGotFocusBase();
				base.OnGotFocus(e);
			}
		}
		finally
		{
			CancelGotFocusBubble = false;
		}
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		if (Interaction.AllowLostFocus(e))
		{
			Interaction.OnLostFocusBase();
			base.OnLostFocus(e);
		}
		IsSelectionActive = false;
		UpdateVisualState(useTransitions: true);
	}

	private void OnExpanderGotFocus(object sender, RoutedEventArgs e)
	{
		CancelGotFocusBubble = true;
		IsSelectionActive = true;
		UpdateVisualState(useTransitions: true);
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

	private void OnHeaderMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!Interaction.AllowMouseLeftButtonDown(e))
		{
			return;
		}
		if (!e.Handled && ((Control)this).IsEnabled)
		{
			if (((Control)this).Focus())
			{
				e.Handled = true;
			}
			if (Interaction.ClickCount % 2 == 0)
			{
				bool flag = !IsExpanded;
				UserInitiatedExpansion |= flag;
				IsExpanded = flag;
				e.Handled = true;
			}
		}
		Interaction.OnMouseLeftButtonDownBase();
		base.OnMouseLeftButtonDown(e);
	}

	private void OnExpanderClick(object sender, RoutedEventArgs e)
	{
		bool flag = !IsExpanded;
		UserInitiatedExpansion |= flag;
		IsExpanded = flag;
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		TreeView parentTreeView;
		if (!e.Handled && (parentTreeView = ParentTreeView) != null && parentTreeView.HandleMouseButtonDown())
		{
			e.Handled = true;
		}
		base.OnMouseLeftButtonDown(e);
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		if (Interaction.AllowMouseLeftButtonUp(e))
		{
			Interaction.OnMouseLeftButtonUpBase();
			base.OnMouseLeftButtonUp(e);
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected I4, but got Unknown
		base.OnKeyDown(e);
		if (Interaction.AllowKeyDown(e))
		{
			if (e.Handled)
			{
				return;
			}
			Key key = e.Key;
			switch ((int)key - 14)
			{
			default:
				switch ((int)key - 79)
				{
				case 0:
					if (CanExpandOnInput && !IsExpanded)
					{
						UserInitiatedExpansion = true;
						IsExpanded = true;
						e.Handled = true;
					}
					break;
				case 1:
					if (CanExpandOnInput && IsExpanded)
					{
						IsExpanded = false;
						e.Handled = true;
					}
					break;
				}
				break;
			case 0:
				if (!TreeView.IsControlKeyDown && CanExpandOnInput && IsExpanded)
				{
					if (FocusManager.GetFocusedElement() != this)
					{
						((Control)this).Focus();
					}
					else
					{
						IsExpanded = false;
					}
					e.Handled = true;
				}
				break;
			case 2:
				if (!TreeView.IsControlKeyDown && CanExpandOnInput)
				{
					if (!IsExpanded)
					{
						UserInitiatedExpansion = true;
						IsExpanded = true;
						e.Handled = true;
					}
					else if (HandleDownKey())
					{
						e.Handled = true;
					}
				}
				break;
			case 1:
				if (!TreeView.IsControlKeyDown && HandleUpKey())
				{
					e.Handled = true;
				}
				break;
			case 3:
				if (!TreeView.IsControlKeyDown && HandleDownKey())
				{
					e.Handled = true;
				}
				break;
			}
		}
		if (IsRoot)
		{
			ParentTreeView?.PropagateKeyDown(e);
		}
	}

	internal bool HandleDownKey()
	{
		if (AllowKeyHandleEvent())
		{
			return FocusDown();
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

	internal bool HandleUpKey()
	{
		if (AllowKeyHandleEvent())
		{
			ItemsControl val = FindPreviousFocusableItem();
			if (val != null)
			{
				if (val != ParentItemsControl || (object)val != ParentTreeView)
				{
					return ((Control)val).Focus();
				}
				return true;
			}
		}
		return false;
	}

	internal bool HandleScrollByPage(bool up, ScrollViewer scrollHost, double viewportHeight, double top, double bottom, out double currentDelta)
	{
		double closeEdge = 0.0;
		currentDelta = CalculateDelta(up, (FrameworkElement)(object)this, scrollHost, top, bottom, out closeEdge);
		if (NumericExtensions.IsGreaterThan(closeEdge, viewportHeight))
		{
			return false;
		}
		if (NumericExtensions.IsLessThanOrClose(currentDelta, viewportHeight))
		{
			return false;
		}
		bool flag = false;
		FrameworkElement headerElement = HeaderElement;
		if (headerElement != null)
		{
			double left = CalculateDelta(up, headerElement, scrollHost, top, bottom, out var _);
			if (NumericExtensions.IsLessThanOrClose(left, viewportHeight))
			{
				flag = true;
			}
		}
		TreeViewItem treeViewItem = null;
		int count = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count;
		bool flag2 = up && ContainsSelection;
		for (int i = (up ? (count - 1) : 0); 0 <= i && i < count; i += ((!up) ? 1 : (-1)))
		{
			if (!(((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(i) is TreeViewItem treeViewItem2) || !((Control)treeViewItem2).IsEnabled)
			{
				continue;
			}
			if (flag2)
			{
				if (treeViewItem2.IsSelected)
				{
					flag2 = false;
					continue;
				}
				if (!treeViewItem2.ContainsSelection)
				{
					continue;
				}
				flag2 = false;
			}
			if (treeViewItem2.HandleScrollByPage(up, scrollHost, viewportHeight, top, bottom, out var currentDelta2))
			{
				return true;
			}
			if (NumericExtensions.IsGreaterThan(currentDelta2, viewportHeight))
			{
				break;
			}
			treeViewItem = treeViewItem2;
		}
		if (treeViewItem != null)
		{
			if (up)
			{
				return ((Control)treeViewItem).Focus();
			}
			return treeViewItem.FocusInto();
		}
		if (flag)
		{
			return ((Control)this).Focus();
		}
		return false;
	}

	private static double CalculateDelta(bool up, FrameworkElement element, ScrollViewer scrollHost, double top, double bottom, out double closeEdge)
	{
		element.GetTopAndBottom((FrameworkElement)(object)scrollHost, out var top2, out var bottom2);
		if (up)
		{
			closeEdge = bottom - bottom2;
			return bottom - top2;
		}
		closeEdge = top2 - top;
		return bottom2 - top;
	}

	private void Select(bool selected)
	{
		TreeView parentTreeView = ParentTreeView;
		if (parentTreeView != null && !parentTreeView.IsSelectionChangeActive)
		{
			TreeViewItem parentTreeViewItem = ParentTreeViewItem;
			object itemOrContainer = ((parentTreeViewItem != null) ? ((ItemsControl)parentTreeViewItem).ItemContainerGenerator.ItemFromContainer((DependencyObject)(object)this) : ((ItemsControl)parentTreeView).ItemContainerGenerator.ItemFromContainer((DependencyObject)(object)this));
			parentTreeView.ChangeSelection(itemOrContainer, this, selected);
		}
	}

	internal void UpdateContainsSelection(bool selected)
	{
		for (TreeViewItem parentTreeViewItem = ParentTreeViewItem; parentTreeViewItem != null; parentTreeViewItem = parentTreeViewItem.ParentTreeViewItem)
		{
			parentTreeViewItem.ContainsSelection = selected;
		}
	}

	private bool AllowKeyHandleEvent()
	{
		return IsSelected;
	}

	internal bool FocusDown()
	{
		TreeViewItem treeViewItem = FindNextFocusableItem(recurse: true);
		if (treeViewItem != null)
		{
			return ((Control)treeViewItem).Focus();
		}
		return false;
	}

	internal bool FocusInto()
	{
		TreeViewItem treeViewItem = FindLastFocusableItem();
		if (treeViewItem != null)
		{
			return ((Control)treeViewItem).Focus();
		}
		return false;
	}

	private TreeViewItem FindNextFocusableItem(bool recurse)
	{
		if (recurse && IsExpanded && HasItems && ((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(0) is TreeViewItem treeViewItem)
		{
			if (!((Control)treeViewItem).IsEnabled)
			{
				return treeViewItem.FindNextFocusableItem(recurse: false);
			}
			return treeViewItem;
		}
		ItemsControl parentItemsControl = ParentItemsControl;
		if (parentItemsControl != null)
		{
			TreeViewItem treeViewItem2 = null;
			int num = parentItemsControl.ItemContainerGenerator.IndexFromContainer((DependencyObject)(object)this);
			int count = ((PresentationFrameworkCollection<object>)(object)parentItemsControl.Items).Count;
			while (num++ < count)
			{
				if (parentItemsControl.ItemContainerGenerator.ContainerFromIndex(num) is TreeViewItem treeViewItem3 && ((Control)treeViewItem3).IsEnabled)
				{
					return treeViewItem3;
				}
			}
			TreeViewItem parentTreeViewItem = ParentTreeViewItem;
			if (parentTreeViewItem != null)
			{
				return parentTreeViewItem.FindNextFocusableItem(recurse: false);
			}
		}
		return null;
	}

	private TreeViewItem FindLastFocusableItem()
	{
		TreeViewItem treeViewItem = this;
		TreeViewItem treeViewItem2 = null;
		int num = -1;
		while (treeViewItem != null)
		{
			if (((Control)treeViewItem).IsEnabled)
			{
				if (!treeViewItem.IsExpanded || !treeViewItem.HasItems)
				{
					return treeViewItem;
				}
				treeViewItem2 = treeViewItem;
				num = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)treeViewItem).Items).Count - 1;
			}
			else
			{
				if (num <= 0)
				{
					break;
				}
				num--;
			}
			treeViewItem = ((ItemsControl)treeViewItem2).ItemContainerGenerator.ContainerFromIndex(num) as TreeViewItem;
		}
		return treeViewItem2;
	}

	private ItemsControl FindPreviousFocusableItem()
	{
		ItemsControl parentItemsControl = ParentItemsControl;
		if (parentItemsControl == null)
		{
			return null;
		}
		int num = parentItemsControl.ItemContainerGenerator.IndexFromContainer((DependencyObject)(object)this);
		while (num-- > 0)
		{
			if (parentItemsControl.ItemContainerGenerator.ContainerFromIndex(num) is TreeViewItem treeViewItem && ((Control)treeViewItem).IsEnabled)
			{
				TreeViewItem treeViewItem2 = treeViewItem.FindLastFocusableItem();
				if (treeViewItem2 != null)
				{
					return (ItemsControl)(object)treeViewItem2;
				}
			}
		}
		return parentItemsControl;
	}

	static TreeViewItem()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
	}
}
