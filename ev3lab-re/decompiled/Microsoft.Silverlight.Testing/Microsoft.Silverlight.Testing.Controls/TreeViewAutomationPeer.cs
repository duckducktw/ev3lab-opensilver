using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;

namespace Microsoft.Silverlight.Testing.Controls;

public class TreeViewAutomationPeer : FrameworkElementAutomationPeer, ISelectionProvider
{
	private TreeView OwnerTreeView => (TreeView)(object)((FrameworkElementAutomationPeer)this).Owner;

	bool ISelectionProvider.CanSelectMultiple => false;

	bool ISelectionProvider.IsSelectionRequired => false;

	public TreeViewAutomationPeer(TreeView owner)
		: base((FrameworkElement)(object)owner)
	{
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return (AutomationControlType)23;
	}

	protected override string GetClassNameCore()
	{
		return "TreeView";
	}

	public override object GetPattern(PatternInterface patternInterface)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)patternInterface == 1)
		{
			return this;
		}
		if ((int)patternInterface == 4)
		{
			ScrollViewer scrollHost = OwnerTreeView.ItemsControlHelper.ScrollHost;
			if (scrollHost != null)
			{
				AutomationPeer val = FrameworkElementAutomationPeer.CreatePeerForElement((UIElement)(object)scrollHost);
				IScrollProvider val2 = (IScrollProvider)(object)((val is IScrollProvider) ? val : null);
				if (val2 != null)
				{
					val.EventsSource = (AutomationPeer)(object)this;
					return val2;
				}
			}
		}
		return null;
	}

	protected override List<AutomationPeer> GetChildrenCore()
	{
		TreeView ownerTreeView = OwnerTreeView;
		ItemCollection items = ((ItemsControl)ownerTreeView).Items;
		if (((PresentationFrameworkCollection<object>)(object)items).Count <= 0)
		{
			return null;
		}
		List<AutomationPeer> list = new List<AutomationPeer>(((PresentationFrameworkCollection<object>)(object)items).Count);
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)items).Count; i++)
		{
			if (((ItemsControl)ownerTreeView).ItemContainerGenerator.ContainerFromIndex(i) is TreeViewItem treeViewItem)
			{
				list.Add(FrameworkElementAutomationPeer.FromElement((UIElement)(object)treeViewItem) ?? FrameworkElementAutomationPeer.CreatePeerForElement((UIElement)(object)treeViewItem));
			}
		}
		return list;
	}

	IRawElementProviderSimple[] ISelectionProvider.GetSelection()
	{
		IRawElementProviderSimple[] array = null;
		TreeViewItem selectedContainer = OwnerTreeView.SelectedContainer;
		if (selectedContainer != null)
		{
			AutomationPeer val = FrameworkElementAutomationPeer.FromElement((UIElement)(object)selectedContainer);
			if (val != null)
			{
				array = new IRawElementProviderSimple[1] { ProviderFromPeer(val) };
			}
		}
		return array ?? new IRawElementProviderSimple[0];
	}
}
