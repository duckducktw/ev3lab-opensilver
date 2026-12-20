using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interactivity;

namespace NationalInstruments.ShellControls;

public class MouseScrollWheelBehavior : Behavior<Control>
{
	private IScrollProvider ScrollProvider { get; set; }

	protected override void OnAttached()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		base.OnAttached();
		AutomationPeer val = FrameworkElementAutomationPeer.FromElement((UIElement)(object)AssociatedObject);
		if (val == null)
		{
			val = FrameworkElementAutomationPeer.CreatePeerForElement((UIElement)(object)AssociatedObject);
		}
		object pattern = val.GetPattern((PatternInterface)4);
		ScrollProvider = (IScrollProvider)((pattern is IScrollProvider) ? pattern : null);
		if (ScrollProvider != null)
		{
			((UIElement)AssociatedObject).MouseWheel += OnMouseWheel;
		}
	}

	protected override void OnDetaching()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		if (ScrollProvider != null)
		{
			((UIElement)AssociatedObject).MouseWheel -= OnMouseWheel;
			ScrollProvider = null;
		}
		base.OnDetaching();
	}

	private void OnMouseWheel(object sender, MouseWheelEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ScrollAmount val = (ScrollAmount)((Math.Sign(e.Delta) >= 0) ? 1 : 4);
		if (ScrollProvider != null)
		{
			bool flag = (((int)Keyboard.Modifiers) & 4) == 4;
			if (ScrollProvider.VerticallyScrollable && !flag)
			{
				ScrollProvider.Scroll((ScrollAmount)2, val);
			}
			else if (ScrollProvider.HorizontallyScrollable && flag)
			{
				ScrollProvider.Scroll(val, (ScrollAmount)2);
			}
		}
	}
}
