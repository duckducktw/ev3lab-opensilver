using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class FixableStackPanel : Panel
{
	public static readonly DependencyProperty IsFixedWidthProperty;

	public static readonly DependencyProperty IsFixedHeightProperty;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static FixableStackPanel()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		IsFixedWidthProperty = DependencyProperty.RegisterAttached("IsFixedWidth", typeof(bool), typeof(FixableStackPanel), new PropertyMetadata((object)false));
		IsFixedHeightProperty = DependencyProperty.RegisterAttached("IsFixedHeight", typeof(bool), typeof(FixableStackPanel), new PropertyMetadata((object)false));
	}

	public static bool GetIsFixedWidth(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (bool)((DependencyObject)element).GetValue(IsFixedWidthProperty);
	}

	public static void SetIsFixedWidth(UIElement element, bool value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(IsFixedWidthProperty, (object)value);
	}

	public static bool GetIsFixedHeight(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (bool)((DependencyObject)element).GetValue(IsFixedHeightProperty);
	}

	public static void SetIsFixedHeight(UIElement element, bool value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(IsFixedHeightProperty, (object)value);
	}
}
