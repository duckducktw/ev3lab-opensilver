using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.Core.Platform.Restricted;

public static class KeyboardHelpers
{
	private static WeakReference _lastRootedFocusedControl;

	internal static ModifierKeys? StubModifierKeys { get; set; }

	internal static PlatformID? StubPlatform { get; set; }

	private static ModifierKeys CurrentModifierKeys
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (!StubModifierKeys.HasValue)
			{
				return Keyboard.Modifiers;
			}
			return StubModifierKeys.Value;
		}
	}

	private static PlatformID CurrentPlatform
	{
		get
		{
			if (!StubPlatform.HasValue)
			{
				return Environment.OSVersion.Platform;
			}
			return StubPlatform.Value;
		}
	}

	public static Control LastRootedFocusedControl
	{
		get
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected Obj, but got Unknown
			if (_lastRootedFocusedControl != null && _lastRootedFocusedControl.IsAlive && VisualTreeWalker.FindUltimateAncestor((DependencyObject)_lastRootedFocusedControl.Target) == Application.Current.RootVisual)
			{
				return (Control)_lastRootedFocusedControl.Target;
			}
			return (Control)Application.Current.RootVisual;
		}
	}

	public static object FocusedElement
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected Obj, but got Unknown
			object focusedElement = FocusManager.GetFocusedElement();
			if ((_lastRootedFocusedControl == null || focusedElement != _lastRootedFocusedControl.Target) && focusedElement is Control && VisualTreeWalker.FindUltimateAncestor((DependencyObject)(Control)focusedElement) == Application.Current.RootVisual)
			{
				_lastRootedFocusedControl = new WeakReference(focusedElement);
			}
			return focusedElement;
		}
	}

	public static UIElement FocusedUIElementOrAppRootIfNull
	{
		get
		{
			object focusedElement = FocusedElement;
			UIElement val = (UIElement)((focusedElement is UIElement) ? focusedElement : null);
			if (val == null)
			{
				val = Application.Current.RootVisual;
			}
			return val;
		}
	}

	public static bool IsAppleKeyDown()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		return (((int)CurrentModifierKeys) & 8) > 0;
	}

	public static bool IsCtrlKeyDown()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		return (((int)CurrentModifierKeys) & 2) > 0;
	}

	public static bool IsShiftKeyDown()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		return (((int)CurrentModifierKeys) & 4) > 0;
	}

	public static bool IsAltKeyDown()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		return (((int)CurrentModifierKeys) & 1) > 0;
	}

	public static bool IsWindowsKeyDown()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		return (((int)CurrentModifierKeys) & 8) > 0;
	}

	public static bool IsOptionKeyDown()
	{
		if (CurrentPlatform == PlatformID.MacOSX)
		{
			return IsAltKeyDown();
		}
		return IsAltKeyDown();
	}

	public static bool IsExtendKeyDown()
	{
		if (CurrentPlatform == PlatformID.MacOSX)
		{
			return IsAppleKeyDown();
		}
		return IsCtrlKeyDown();
	}

	public static bool IsCommandKeyDown()
	{
		if (CurrentPlatform == PlatformID.MacOSX)
		{
			return IsAppleKeyDown();
		}
		return IsAltKeyDown();
	}

	public static bool IsJustCtrlKeyDown()
	{
		if (IsCtrlKeyDown() && !IsShiftKeyDown() && !IsAppleKeyDown() && !IsAltKeyDown())
		{
			return !IsWindowsKeyDown();
		}
		return false;
	}

	public static bool IsJustShiftKeyDown()
	{
		if (IsShiftKeyDown() && !IsCtrlKeyDown() && !IsAppleKeyDown() && !IsAltKeyDown())
		{
			return !IsWindowsKeyDown();
		}
		return false;
	}

	public static bool IsJustOptionKeyDown()
	{
		if (IsAltKeyDown() && !IsShiftKeyDown() && !IsAppleKeyDown() && !IsWindowsKeyDown())
		{
			return !IsCtrlKeyDown();
		}
		return false;
	}

	public static bool IsJustExtendKeyDown()
	{
		if (CurrentPlatform == PlatformID.MacOSX)
		{
			if (IsAppleKeyDown() && !IsCtrlKeyDown() && !IsShiftKeyDown())
			{
				return !IsAltKeyDown();
			}
			return false;
		}
		return IsJustCtrlKeyDown();
	}

	public static void Focus(FrameworkElement element)
	{
	}
}
