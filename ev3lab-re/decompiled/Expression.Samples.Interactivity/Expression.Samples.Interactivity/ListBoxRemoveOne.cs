using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interactivity;

using EventTrigger = System.Windows.Interactivity.EventTrigger;
namespace Expression.Samples.Interactivity;

[DefaultTrigger(typeof(ButtonBase), typeof(EventTrigger), new object[] { "Click" })]
[DefaultTrigger(typeof(UIElement), typeof(EventTrigger), new object[] { "MouseLeftButtonDown" })]
public class ListBoxRemoveOne : TargetedTriggerAction<ListBox>
{
	private Random random = new Random();

	protected override void Invoke(object parameter)
	{
		if (((ItemsControl)Target).ItemsSource is IList list)
		{
			list.RemoveAt(random.Next(list.Count));
		}
	}
}
