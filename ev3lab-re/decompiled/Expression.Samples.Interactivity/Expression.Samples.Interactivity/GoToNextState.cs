using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Interactivity;

using EventTrigger = System.Windows.Interactivity.EventTrigger;
namespace Expression.Samples.Interactivity;

[DefaultTrigger(typeof(UIElement), typeof(EventTrigger), new object[] { "MouseLeftButtonDown" })]
[DefaultTrigger(typeof(ButtonBase), typeof(EventTrigger), new object[] { "Click" })]
public class GoToNextState : GoToStateBase
{
	protected override void Invoke(object parameter)
	{
		int num = CurrentStateIndex + 1;
		if (num >= StateCount && Loop)
		{
			num = 0;
		}
		GoToState(num, UseTransitions);
	}
}
