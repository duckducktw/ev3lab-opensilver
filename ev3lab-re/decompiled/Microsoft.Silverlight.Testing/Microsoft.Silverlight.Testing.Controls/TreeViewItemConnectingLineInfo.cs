using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Shapes;

namespace Microsoft.Silverlight.Testing.Controls;

internal class TreeViewItemConnectingLineInfo
{
	public TreeViewItem Item { get; private set; }

	public Line VerticalConnectingLine { get; set; }

	public Line HorizontalConnectingLine { get; set; }

	public ToggleButton ExpanderButton { get; set; }

	public FrameworkElement Header { get; set; }

	public TreeViewItemConnectingLineInfo(TreeViewItem item)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		RoutedEventHandler val = null;
		RoutedEventHandler val2 = null;
		ItemsChangedEventHandler val3 = null;

		Item = item;
		EventHandler eventHandler = (object s, EventArgs e) =>
		{
			PositionConnectingLines();
		};
		((FrameworkElement)item).LayoutUpdated += eventHandler;
		if (val == null)
		{
			val = (object s, RoutedEventArgs e) =>
			{
				PositionConnectingLines();
			};
		}
		item.Expanded += val;
		if (val2 == null)
		{
			val2 = (object s, RoutedEventArgs e) =>
			{
				PositionConnectingLines();
			};
		}
		item.Collapsed += val2;
		ItemContainerGenerator itemContainerGenerator = ((ItemsControl)item).ItemContainerGenerator;
		if (val3 == null)
		{
			val3 = (object s, ItemsChangedEventArgs e) =>
			{
				PositionConnectingLines();
			};
		}
		itemContainerGenerator.ItemsChanged += val3;
	}

	private void PositionConnectingLines()
	{
		PositionVerticalConnectingLine();
	}

	private void PositionVerticalConnectingLine()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (VerticalConnectingLine == null)
		{
			return;
		}
		if (!Item.IsExpanded || ((PresentationFrameworkCollection<object>)(object)((ItemsControl)Item).Items).Count <= 0)
		{
			((UIElement)VerticalConnectingLine).Visibility = (Visibility)1;
			return;
		}
		if (!(((ItemsControl)Item).ItemContainerGenerator.ContainerFromIndex(((PresentationFrameworkCollection<object>)(object)((ItemsControl)Item).Items).Count - 1) is TreeViewItem treeViewItem))
		{
			((UIElement)VerticalConnectingLine).Visibility = (Visibility)1;
			return;
		}
		TreeViewItemConnectingLineInfo connectingLineInfo = TreeViewConnectingLines.GetConnectingLineInfo(treeViewItem);
		FrameworkElement val = (FrameworkElement)(treeViewItem.HasItems ? ((object)connectingLineInfo.ExpanderButton) : ((object)connectingLineInfo.HorizontalConnectingLine));
		if (val != null)
		{
			Rect? boundsRelativeTo = val.GetBoundsRelativeTo((UIElement)(object)VerticalConnectingLine);
			if (!boundsRelativeTo.HasValue)
			{
				return;
			}
			Rect value = boundsRelativeTo.Value;
			double num = value.Y;
			if (!treeViewItem.HasItems)
			{
				num += connectingLineInfo.HorizontalConnectingLine.Y1;
			}
			VerticalConnectingLine.Y2 = num;
		}
		((UIElement)VerticalConnectingLine).Visibility = (Visibility)0;
	}
}
