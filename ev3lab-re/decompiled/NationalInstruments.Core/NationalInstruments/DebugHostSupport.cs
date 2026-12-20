using System;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments;

public static class DebugHostSupport
{
	public static readonly DependencyProperty DebugHostProperty;

	internal static IDebugHostProvider DebugHostProvider { get; set; }

	static DebugHostSupport()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		DebugHostProperty = DependencyProperty.RegisterAttached("DebugHost", typeof(IDebugHost), typeof(DebugHostSupport), new PropertyMetadata((PropertyChangedCallback)null));
		DebugHostProvider = new DefaultDebugHostProvider();
	}

	public static void SetDebugHost(DependencyObject dependencyObject, IDebugHost host)
	{
		dependencyObject.SetValue(DebugHostProperty, (object)host);
	}

	public static IDebugHost GetDebugHost(DependencyObject dependencyObject)
	{
		if (dependencyObject == null)
		{
			return null;
		}
		return dependencyObject.GetPseudoInheritedValue(DebugHostProperty) as IDebugHost;
	}

	private static IDebugHost GetDebugHost()
	{
		return DebugHostProvider.DebugHost;
	}

	public static void LogMessage(string message)
	{
		GetDebugHost()?.LogMessage(message);
	}

	public static void DisplayDebugAssert(string message, Action<DebugAssertResult> displayComplete)
	{
		IDebugHost debugHost = GetDebugHost();
		if (debugHost != null)
		{
			debugHost.DisplayDebugAssert(message, displayComplete);
		}
		else
		{
			displayComplete?.Invoke(DebugAssertResult.Continue);
		}
	}
}
