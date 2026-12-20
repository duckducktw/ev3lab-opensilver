using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Interactivity;

using EventTrigger = System.Windows.Interactivity.EventTrigger;
namespace Expression.Samples.Interactivity;

[DefaultTrigger(typeof(ButtonBase), typeof(EventTrigger), new object[] { "Click" })]
[DefaultTrigger(typeof(UIElement), typeof(EventTrigger), new object[] { "MouseLeftButtonDown" })]
public class GoToPreviousState : GoToStateBase
{
	protected override void Invoke(object parameter)
	{
		int num = CurrentStateIndex - 1;
		if (num < 0 && Loop)
		{
			num = StateCount - 1;
		}
		GoToState(num, UseTransitions);
	}
}
