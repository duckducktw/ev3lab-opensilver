using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.Util;

internal static class xa4ad26c01345312a
{
	public static bool xd882b4e118d5eb7d(FrameworkElement x4bbc2c453c470189, int xa31d62329281258b)
	{
		Grid val = xcb272c1fc1afcab6();
		if (val != null)
		{
			Grid.SetColumnSpan(x4bbc2c453c470189, Math.Max(((PresentationFrameworkCollection<ColumnDefinition>)(object)val.ColumnDefinitions).Count, 1));
			Grid.SetRowSpan(x4bbc2c453c470189, Math.Max(((PresentationFrameworkCollection<RowDefinition>)(object)val.RowDefinitions).Count, 1));
			Canvas.SetZIndex((UIElement)(object)x4bbc2c453c470189, xa31d62329281258b);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)x4bbc2c453c470189);
			((UIElement)val).UpdateLayout();
			return true;
		}
		return false;
	}

	public static Grid xcb272c1fc1afcab6()
	{
		UIElement rootVisual = Application.Current.RootVisual;
		Grid val = (Grid)(object)((rootVisual is Grid) ? rootVisual : null);
		if (val != null)
		{
			return val;
		}
		UIElement rootVisual2 = Application.Current.RootVisual;
		UserControl val2 = (UserControl)(object)((rootVisual2 is UserControl) ? rootVisual2 : null);
		if (val2 != null && VisualTreeHelper.GetChildrenCount((DependencyObject)(object)val2) > 0)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)val2, 0);
			val = (Grid)(object)((child is Grid) ? child : null);
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}
}
