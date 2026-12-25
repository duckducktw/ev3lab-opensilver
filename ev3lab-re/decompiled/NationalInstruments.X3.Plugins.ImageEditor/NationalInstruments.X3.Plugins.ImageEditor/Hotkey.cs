using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class Hotkey : FrameworkElement
{
	public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(Hotkey), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(Hotkey), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("Key", typeof(Key), typeof(Hotkey), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty ModifiersProperty = DependencyProperty.Register("Modifiers", typeof(string), typeof(Hotkey), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)ModifiersChanged));

	public static readonly DependencyProperty NeedsModifierProperty = DependencyProperty.Register("NeedsModifier", typeof(bool), typeof(Hotkey), new PropertyMetadata((object)true));

	private static Dictionary<string, ModifierKeys> modifierMap = new Dictionary<string, ModifierKeys>
	{
		{
			"Control",
			ModifierKeys.Control
		},
		{
			"Alt",
			ModifierKeys.Alt
		},
		{
			"Apple",
			ModifierKeys.Apple
		},
		{
			"None",
			ModifierKeys.None
		},
		{
			"Shift",
			ModifierKeys.Shift
		},
		{
			"Windows",
			ModifierKeys.Windows
		}
	};

	public static readonly DependencyProperty KeysProperty = DependencyProperty.RegisterAttached("Keys", typeof(ObservableCollection<Hotkey>), typeof(Hotkey), new PropertyMetadata((PropertyChangedCallback)KeysChanged));

	public ICommand Command
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(CommandProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CommandProperty, (object)value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return ((DependencyObject)this).GetValue(CommandParameterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CommandParameterProperty, value);
		}
	}

	public Key Key
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Key)((DependencyObject)this).GetValue(KeyProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(KeyProperty, (object)value);
		}
	}

	public ModifierKeys ActualModifiers
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public string Modifiers
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ModifiersProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ModifiersProperty, (object)value);
		}
	}

	public bool NeedsModifier
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(NeedsModifierProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NeedsModifierProperty, (object)value);
		}
	}

	private static void KeysChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		UIElement val = (UIElement)d;
		val.AddHandler(UIElement.KeyDownEvent, (Delegate)new KeyEventHandler(AttachedElementKeyDown), true);
	}

	private static void ModifiersChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Hotkey hotkey = (Hotkey)(object)d;
		string[] array = (e.NewValue as string).Split(new char[2] { '+', '|' });
		ModifierKeys val = (ModifierKeys)0;
		string[] array2 = array;
		foreach (string text in array2)
		{
			val = (ModifierKeys)((!(text == "Control") || Environment.OSVersion.Platform != PlatformID.MacOSX) ? (val | modifierMap[text.Trim()]) : (val | modifierMap["Apple"]));
		}
		hotkey.ActualModifiers = val;
	}

	private static void AttachedElementKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Hotkey> enumerable = (IEnumerable<Hotkey>)((DependencyObject)sender).GetValue(KeysProperty);
		foreach (Hotkey item in enumerable)
		{
			if (e.Key == item.Key && Keyboard.Modifiers.HasAllFlags(item.ActualModifiers) && item.Command != null && item.Command.CanExecute(item.CommandParameter))
			{
				item.Command.Execute(item.CommandParameter);
			}
		}
	}

	public static ObservableCollection<Hotkey> GetKeys(DependencyObject obj)
	{
		return (ObservableCollection<Hotkey>)obj.GetValue(KeysProperty);
	}

	public static void SetKeys(DependencyObject obj, ObservableCollection<Hotkey> value)
	{
		obj.SetValue(KeysProperty, (object)value);
	}

	static Hotkey()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
	}
}
