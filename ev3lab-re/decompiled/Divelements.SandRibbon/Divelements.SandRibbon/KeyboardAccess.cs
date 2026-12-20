using System;
using System.ComponentModel;
using System.Windows;

namespace Divelements.SandRibbon;

public class KeyboardAccess
{
	public static readonly DependencyProperty KeysProperty;

	private static KeyboardAccess x3bd62873fafa6252;

	public static KeyboardAccess Current
	{
		get
		{
			if (x3bd62873fafa6252 == null)
			{
				x3bd62873fafa6252 = new KeyboardAccess();
			}
			return x3bd62873fafa6252;
		}
	}

	internal event EventHandler xb3a6fca5568b7d71;

	static KeyboardAccess()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		KeysProperty = DependencyProperty.RegisterAttached("Keys", typeof(string), typeof(KeyboardAccess), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x649b628ab90c5600));
	}

	private KeyboardAccess()
	{
	}

	private static void x649b628ab90c5600(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
	}

	public static void SetKeys(UIElement element, string value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(KeysProperty, (object)value);
	}

	[Category("Common Properties")]
	public static string GetKeys(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (string)((DependencyObject)element).GetValue(KeysProperty);
	}
}
