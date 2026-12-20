using System.Windows;

namespace System.Windows;


public static class NiCommandCompat
{
	public static readonly DependencyProperty CommandBindingsProperty = DependencyProperty.RegisterAttached("CommandBindings", typeof(System.Windows.Input.CommandBindingCollection), typeof(NiCommandCompat), null);

	public static int IgnoreInvalidateRequeryCount;

	public static System.Windows.UIElement OverridingTarget { get; set; }

	public static void AddRootVisualHandlers(System.Windows.UIElement element)
	{
	}

	private sealed class DummyDisposable : System.IDisposable { public void Dispose() { } }

	public static System.IDisposable BeginIgnoreInvalidateRequery() => new DummyDisposable();

	public static readonly DependencyProperty InputBindingsProperty = DependencyProperty.RegisterAttached("InputBindings", typeof(System.Windows.Input.InputBindingCollection), typeof(NiCommandCompat), null);

	internal static void AddExecutedTarget(UIElement element)
	{
	}

	internal static void AddInputBindingTarget(UIElement element)
	{
	}
}
