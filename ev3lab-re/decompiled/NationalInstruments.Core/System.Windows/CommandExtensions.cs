using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;

namespace System.Windows;

public static class CommandExtensions
{
	public static CommandBindingCollection GetCommandBindings(this UIElement element)
	{
		// OpenSilver port: delegate to OpenSilver's real UIElement.CommandBindings so CommandManager routes commands
		return element.CommandBindings;
	}

	public static InputBindingCollection GetInputBindings(this UIElement element)
	{
		// OpenSilver port: delegate to OpenSilver's real UIElement.InputBindings so keyboard shortcuts work
		return element.InputBindings;
	}

	public static bool CanProcessKeyEvent(this TextBox textBox, KeyEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		if (Keyboard.Modifiers == ModifierKeys.None || Keyboard.Modifiers == ModifierKeys.Shift)
		{
			if (!textBox.AcceptsReturn && textBox.TextWrapping != TextWrapping.Wrap && Keyboard.Modifiers == ModifierKeys.None && (e.Key == System.Windows.Input.Key.Up || e.Key == System.Windows.Input.Key.Down || e.Key == System.Windows.Input.Key.Enter || e.Key == System.Windows.Input.Key.Escape))
			{
				return false;
			}
			return true;
		}
		if ((Keyboard.Modifiers & ModifierKeys.Alt) != 0)
		{
			return false;
		}
		if ((Keyboard.Modifiers & ModifierKeys.Windows) != 0 || (Keyboard.Modifiers & ModifierKeys.Control) != 0)
		{
			Key[] source = new Key[16]
			{
				Key.A,
				Key.C,
				Key.X,
				Key.V,
				Key.Left,
				Key.Right,
				Key.Up,
				Key.Down,
				Key.Insert,
				Key.Home,
				Key.Delete,
				Key.Back,
				Key.End,
				Key.PageUp,
				Key.PageDown,
				Key.Tab
			};
			if (Enumerable.Contains(source, e.Key))
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
