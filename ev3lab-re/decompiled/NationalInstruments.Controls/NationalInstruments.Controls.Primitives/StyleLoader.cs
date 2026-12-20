using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Resources;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public static class StyleLoader
{
	private const string XmlNamespacePrefix = "xmlns:ni";

	private const string XmlNamespaceAssembly = ";assembly=";

	public static readonly DependencyProperty StylePathProperty = DependencyProperty.RegisterAttached("StylePath", typeof(string), typeof(StyleLoader), new PropertyMetadata((PropertyChangedCallback)OnStylePathChanged));

	public static readonly DependencyProperty StyleKeyProperty = DependencyProperty.RegisterAttached("StyleKey", typeof(Type), typeof(StyleLoader), new PropertyMetadata((PropertyChangedCallback)null));

	private static readonly string _assemblyName = new AssemblyName(typeof(StyleLoader).Assembly.FullName).Name;

	private static readonly LazyMap<string, ResourceDictionary> _styleCache = new LazyMap<string, ResourceDictionary>(LoadResourceDictionary);

	public static string GetStylePath(DependencyObject element)
	{
		return (string)element.GetValue(StylePathProperty);
	}

	public static void SetStylePath(DependencyObject element, string value)
	{
		element.SetValue(StylePathProperty, (object)value);
	}

	public static Type GetStyleKey(DependencyObject element)
	{
		return (Type)element.GetValue(StyleKeyProperty);
	}

	public static void SetStyleKey(DependencyObject element, Type value)
	{
		element.SetValue(StyleKeyProperty, (object)value);
	}

	private static ResourceDictionary LoadResourceDictionary(string path)
	{
		Uri uri = new Uri(path, UriKind.Relative);
		StreamResourceInfo resourceStream = Application.GetResourceStream(uri).Result;
		using StreamReader streamReader = new StreamReader(resourceStream.Stream);
		string text = streamReader.ReadToEnd();
		for (int num = text.IndexOf("xmlns:ni", StringComparison.Ordinal); num > 0; num = text.IndexOf("xmlns:ni", num + 1, StringComparison.Ordinal))
		{
			int num2 = text.IndexOf('"', num);
			int num3 = text.IndexOf('"', num2 + 1);
			string text2 = text.Substring(num2 + 1, num3 - num2 - 1);
			if (!text2.Contains(";assembly="))
			{
				string text3 = text.Substring(0, num2 + 1);
				string text4 = text.Substring(num3);
				text = text3 + text2 + ";assembly=" + _assemblyName + text4;
			}
		}
		object value = XamlReader.Load(text);
		return value.AssertType<ResourceDictionary>(new string[0]);
	}

	private static void OnStylePathChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		Control val = sender.AssertType<Control>(new string[0]);
		string key = args.NewValue.AssertType<string>(new string[0]);
		Type type = GetStyleKey((DependencyObject)(object)val) ?? ((object)val).GetType();
		ResourceDictionary val2 = _styleCache[key];
		Style style = val2[(object)type].AssertType<Style>(new string[0]);
		((FrameworkElement)val).Style = style;
	}

	static StyleLoader()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
	}
}
