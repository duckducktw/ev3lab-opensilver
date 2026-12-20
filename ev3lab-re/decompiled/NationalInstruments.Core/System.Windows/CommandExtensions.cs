using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;

namespace System.Windows;

public static class CommandExtensions
{
	public static CommandBindingCollection GetCommandBindings(this UIElement element)
	{
		object obj = ((DependencyObject)element).GetValue(NiCommandCompat.CommandBindingsProperty);
		if (obj == null)
		{
			obj = new CommandBindingCollection();
			((DependencyObject)element).SetValue(NiCommandCompat.CommandBindingsProperty, obj);
			NiCommandCompat.AddExecutedTarget(element);
		}
		return (CommandBindingCollection)obj;
	}

	public static InputBindingCollection GetInputBindings(this UIElement element)
	{
		object obj = ((DependencyObject)element).GetValue(NiCommandCompat.InputBindingsProperty);
		if (obj == null)
		{
			obj = new InputBindingCollection();
			((DependencyObject)element).SetValue(NiCommandCompat.InputBindingsProperty, obj);
			NiCommandCompat.AddInputBindingTarget(element);
		}
		return (InputBindingCollection)obj;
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
		if ((int)Keyboard.Modifiers == 0 || (int)Keyboard.Modifiers == 4)
		{
			if (!textBox.AcceptsReturn && (int)textBox.TextWrapping != 2 && (int)Keyboard.Modifiers == 0 && ((int)e.Key == 15 || (int)e.Key == 17 || (int)e.Key == 3 || (int)e.Key == 8))
			{
				return false;
			}
			return true;
		}
		if ((((int)Keyboard.Modifiers) & 1) > 0)
		{
			return false;
		}
		if ((((int)Keyboard.Modifiers) & 8) > 0 || (((int)Keyboard.Modifiers) & 2) > 0 || (((int)Keyboard.Modifiers) & 8) > 0)
		{
			Key[] source = new Key[16]
			{
				(Key)30,
				(Key)32,
				(Key)53,
				(Key)51,
				Key.Left,
				Key.Right,
				Key.Up,
				Key.Down,
				(Key)18,
				(Key)13,
				(Key)19,
				(Key)1,
				(Key)12,
				Key.PageUp,
				Key.PageDown,
				(Key)2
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
