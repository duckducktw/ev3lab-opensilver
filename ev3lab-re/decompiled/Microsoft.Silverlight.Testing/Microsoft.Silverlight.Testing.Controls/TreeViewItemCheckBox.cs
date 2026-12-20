using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Microsoft.Silverlight.Testing.Controls;

[TemplateVisualState(Name = "Valid", GroupName = "ValidationStates")]
[TemplateVisualState(Name = "Checked", GroupName = "CheckStates")]
[TemplateVisualState(Name = "InvalidUnfocused", GroupName = "ValidationStates")]
[TemplateVisualState(Name = "Unchecked", GroupName = "CheckStates")]
[TemplateVisualState(Name = "InvalidFocused", GroupName = "ValidationStates")]
[TemplateVisualState(Name = "Unfocused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Focused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Indeterminate", GroupName = "CheckStates")]
[TemplateVisualState(Name = "Normal", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Pressed", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplateVisualState(Name = "MouseOver", GroupName = "CommonStates")]
public sealed class TreeViewItemCheckBox : CheckBox
{
	private TreeViewItem _parent;

	private TreeViewItem ParentTreeViewItem
	{
		get
		{
			if (_parent == null)
			{
				AssociateParentTreeViewItem();
			}
			return _parent;
		}
	}

	public TreeViewItemCheckBox()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		RoutedEventHandler val = null;

		if (val == null)
		{
			val = (object s, RoutedEventArgs e) =>
			{
				AssociateParentTreeViewItem();
			};
		}
		((FrameworkElement)this).Loaded += val;
		((ToggleButton)this).Checked += OnIsCheckedChanged;
		((ToggleButton)this).Unchecked += OnIsCheckedChanged;
		((ToggleButton)this).Indeterminate += OnIsCheckedChanged;
	}

	private void AssociateParentTreeViewItem()
	{
		_parent = TreeViewExtensions.GetParentItemsControl((DependencyObject)(object)this) as TreeViewItem;
		if (_parent != null)
		{
			TreeViewExtensions.SetAssociatedCheckBox(_parent, this);
		}
	}

	private void OnIsCheckedChanged(object sender, RoutedEventArgs e)
	{
		ParentTreeViewItem?.SetIsChecked(((ToggleButton)this).IsChecked);
	}
}
