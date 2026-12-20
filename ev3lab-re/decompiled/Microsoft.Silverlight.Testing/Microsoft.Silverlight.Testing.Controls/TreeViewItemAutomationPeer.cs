using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;

namespace Microsoft.Silverlight.Testing.Controls;

public class TreeViewItemAutomationPeer : FrameworkElementAutomationPeer, IExpandCollapseProvider, ISelectionItemProvider, IScrollItemProvider
{
	private TreeViewItem OwnerTreeViewItem => (TreeViewItem)(object)((FrameworkElementAutomationPeer)this).Owner;

	ExpandCollapseState IExpandCollapseProvider.ExpandCollapseState
	{
		get
		{
			TreeViewItem ownerTreeViewItem = OwnerTreeViewItem;
			if (ownerTreeViewItem.HasItems)
			{
				if (ownerTreeViewItem.IsExpanded)
				{
					return (ExpandCollapseState)1;
				}
				return (ExpandCollapseState)0;
			}
			return (ExpandCollapseState)3;
		}
	}

	bool ISelectionItemProvider.IsSelected => OwnerTreeViewItem.IsSelected;

	IRawElementProviderSimple ISelectionItemProvider.SelectionContainer
	{
		get
		{
			ItemsControl parentItemsControl = OwnerTreeViewItem.ParentItemsControl;
			if (parentItemsControl != null)
			{
				AutomationPeer val = FrameworkElementAutomationPeer.FromElement((UIElement)(object)parentItemsControl);
				if (val != null)
				{
					return ProviderFromPeer(val);
				}
			}
			return null;
		}
	}

	public TreeViewItemAutomationPeer(TreeViewItem owner)
		: base((FrameworkElement)(object)owner)
	{
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return (AutomationControlType)24;
	}

	protected override string GetClassNameCore()
	{
		return "TreeViewItem";
	}

	public override object GetPattern(PatternInterface patternInterface)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)patternInterface == 6 || (int)patternInterface == 11 || (int)patternInterface == 5)
		{
			return this;
		}
		return null;
	}

	internal void RaiseAutomationIsSelectedChanged(bool isSelected)
	{
		((AutomationPeer)this).RaisePropertyChangedEvent(SelectionItemPatternIdentifiers.IsSelectedProperty, (object)(!isSelected), (object)isSelected);
	}

	internal void RaiseExpandCollapseAutomationEvent(bool oldValue, bool newValue)
	{
		((AutomationPeer)this).RaisePropertyChangedEvent(ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty, (object)(ExpandCollapseState)(oldValue ? 1 : 0), (object)(ExpandCollapseState)(newValue ? 1 : 0));
	}

	void IExpandCollapseProvider.Expand()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (!((AutomationPeer)this).IsEnabled())
		{
			throw new ElementNotEnabledException();
		}
		TreeViewItem ownerTreeViewItem = OwnerTreeViewItem;
		if (!ownerTreeViewItem.HasItems)
		{
			throw new InvalidOperationException();
		}
		ownerTreeViewItem.IsExpanded = true;
	}

	void IExpandCollapseProvider.Collapse()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (!((AutomationPeer)this).IsEnabled())
		{
			throw new ElementNotEnabledException();
		}
		TreeViewItem ownerTreeViewItem = OwnerTreeViewItem;
		if (!ownerTreeViewItem.HasItems)
		{
			throw new InvalidOperationException();
		}
		ownerTreeViewItem.IsExpanded = false;
	}

	void ISelectionItemProvider.AddToSelection()
	{
		TreeViewItem ownerTreeViewItem = OwnerTreeViewItem;
		TreeView parentTreeView = ownerTreeViewItem.ParentTreeView;
		if (parentTreeView == null || (parentTreeView.SelectedItem != null && (object)parentTreeView.SelectedContainer != ((FrameworkElementAutomationPeer)this).Owner))
		{
			throw new InvalidOperationException();
		}
		ownerTreeViewItem.IsSelected = true;
	}

	void ISelectionItemProvider.Select()
	{
		OwnerTreeViewItem.IsSelected = true;
	}

	void ISelectionItemProvider.RemoveFromSelection()
	{
		OwnerTreeViewItem.IsSelected = false;
	}

	void IScrollItemProvider.ScrollIntoView()
	{
		TreeViewItem ownerTreeViewItem = OwnerTreeViewItem;
		ownerTreeViewItem.ParentTreeView?.ItemsControlHelper.ScrollIntoView((FrameworkElement)(object)ownerTreeViewItem);
	}
}
