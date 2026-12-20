using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interactivity;

using EventTrigger = System.Windows.Interactivity.EventTrigger;
namespace Expression.Samples.Interactivity;

[DefaultTrigger(typeof(UIElement), typeof(EventTrigger), new object[] { "MouseLeftButtonDown" })]
[DefaultTrigger(typeof(ButtonBase), typeof(EventTrigger), new object[] { "Click" })]
public class ListBoxAddOne : TargetedTriggerAction<ListBox>
{
	private Random random = new Random();

	protected override void Invoke(object parameter)
	{
		if (((ItemsControl)Target).ItemsSource is IList list)
		{
			int index = random.Next(list.Count);
			int index2 = random.Next(list.Count);
			list.Insert(index2, list[index]);
		}
	}
}
