using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interactivity;
using System.Windows.Media;

using EventTrigger = System.Windows.Interactivity.EventTrigger;
namespace Expression.Samples.Interactivity;

[DefaultTrigger(typeof(UIElement), typeof(EventTrigger), new object[] { "MouseLeftButtonDown" })]
[DefaultTrigger(typeof(ButtonBase), typeof(EventTrigger), new object[] { "Click" })]
public class ListBoxRemoveThisItem : TargetedTriggerAction<FrameworkElement>
{
	private ItemsControl ItemsControl
	{
		get
		{
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)Target);
			FrameworkElement val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
			while (val != null)
			{
				ItemsControl val2 = (ItemsControl)(object)((val is ItemsControl) ? val : null);
				if (val2 != null)
				{
					return val2;
				}
				DependencyObject parent2 = VisualTreeHelper.GetParent((DependencyObject)(object)val);
				val = (FrameworkElement)(object)((parent2 is FrameworkElement) ? parent2 : null);
			}
			return null;
		}
	}

	protected override void Invoke(object parameter)
	{
		ItemsControl itemsControl = ItemsControl;
		if (itemsControl != null && itemsControl.ItemsSource is IList list && list.Contains(Target.DataContext))
		{
			list.Remove(Target.DataContext);
		}
	}
}
