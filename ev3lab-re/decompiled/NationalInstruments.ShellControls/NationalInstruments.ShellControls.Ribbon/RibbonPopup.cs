using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Divelements.SandRibbon;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonPopup : Divelements.SandRibbon.RibbonPopup
{
	private Control _previousControlFocused;

	public UIElement Child
	{
		get
		{
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count == 1)
			{
				DependencyObject val = ((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(0);
				return (UIElement)(object)((val is UIElement) ? val : null);
			}
			return null;
		}
		set
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Clear();
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)value);
		}
	}

	public RibbonPopup()
	{
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(Divelements.SandRibbon.RibbonPopup));
		object focusedElement = FocusManager.GetFocusedElement();
		_previousControlFocused = (Control)((focusedElement is Control) ? focusedElement : null);
	}

	public void Close()
	{
		_previousControlFocused.Focus();
	}
}
