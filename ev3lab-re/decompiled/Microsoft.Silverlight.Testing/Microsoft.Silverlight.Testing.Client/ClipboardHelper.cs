using System;
using System.Reflection;
using System.Windows;

namespace Microsoft.Silverlight.Testing.Client;

internal static class ClipboardHelper
{
	private static readonly object[] EmptyObjectArray = new object[0];

	private static MethodInfo _setText;

	private static MethodInfo _getText;

	private static MethodInfo _containsText;

	private static bool? _clipboardFeatureSupported = null;

	public static bool IsClipboardFeatureSupported
	{
		get
		{
			if (!_clipboardFeatureSupported.HasValue)
			{
				PrepareClipboardInstance();
			}
			return _clipboardFeatureSupported.Value;
		}
	}

	public static void SetText(string text)
	{
		RequireClipboardFeature();
		if ((object)_setText != null)
		{
			_setText.Invoke(null, new object[1] { text });
		}
	}

	public static string GetText()
	{
		RequireClipboardFeature();
		return _getText.Invoke(null, EmptyObjectArray) as string;
	}

	public static bool ContainsText()
	{
		RequireClipboardFeature();
		return (bool)_containsText.Invoke(null, EmptyObjectArray);
	}

	private static void RequireClipboardFeature()
	{
		PrepareClipboardInstance();
		if (_clipboardFeatureSupported == false)
		{
			throw new InvalidOperationException("The Clipboard feature is not available. Please upgrade your Silverlight.");
		}
	}

	private static void PrepareClipboardInstance()
	{
		if (_clipboardFeatureSupported == false)
		{
			return;
		}
		Assembly assembly = typeof(UIElement).Assembly;
		Type type = assembly.GetType("System.Windows.Clipboard", throwOnError: false);
		if ((object)type != null)
		{
			_setText = type.GetMethod("SetText");
			_getText = type.GetMethod("GetText");
			_containsText = type.GetMethod("ContainsText");
			if ((object)_setText != null && (object)_getText != null && (object)_containsText != null)
			{
				_clipboardFeatureSupported = true;
			}
		}
	}
}
