using System.Windows;
using System.Windows.Input;
using Microsoft.Silverlight.Testing.Controls;

namespace Microsoft.Silverlight.Testing.Client;

public class ResultsTreeViewItem : TreeViewItem
{
	protected override DependencyObject GetContainerForItemOverride()
	{
		return ResultsTreeView.GetSharedContainer();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 9)
		{
			bool? flag = (bool?)((DependencyObject)this).GetValue(TreeViewExtensions.IsCheckedProperty);
			((DependencyObject)this).SetValue(TreeViewExtensions.IsCheckedProperty, (object)(!flag.HasValue || !flag.Value));
			e.Handled = true;
		}
		base.OnKeyDown(e);
	}
}
