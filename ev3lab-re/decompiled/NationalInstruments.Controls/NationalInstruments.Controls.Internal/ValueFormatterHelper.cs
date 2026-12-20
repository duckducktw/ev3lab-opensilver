using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.Controls.Internal;

internal static class ValueFormatterHelper
{
	internal static UIElement Visualize(string formattedValue, UIElement existingVisual, Brush background, Brush foreground, FontFamily fontFamily, double? fontSize, FontStretch? fontStretch, FontStyle? fontStyle, FontWeight? fontWeight)
	{
		ExtractElements(existingVisual, out var textBlock, out var border);
		textBlock.Text = formattedValue;
		if (existingVisual == null)
		{
			SetNonNullValue(textBlock, TextBlock.ForegroundProperty, foreground);
			SetNonNullValue(textBlock, TextBlock.FontFamilyProperty, fontFamily);
			SetNonNullValue(textBlock, TextBlock.FontSizeProperty, fontSize);
			SetNonNullValue(textBlock, TextBlock.FontStretchProperty, fontStretch);
			SetNonNullValue(textBlock, TextBlock.FontStyleProperty, fontStyle);
			SetNonNullValue(textBlock, TextBlock.FontWeightProperty, fontWeight);
		}
		return SetBackground(textBlock, border, background);
	}

	private static void SetNonNullValue(TextBlock element, DependencyProperty property, object value)
	{
		if (value != null)
		{
			((DependencyObject)element).SetValue(property, value);
		}
		else
		{
			((DependencyObject)element).ClearValue(property);
		}
	}

	private static void ExtractElements(UIElement existingVisual, out TextBlock textBlock, out Border border)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		border = null;
		textBlock = (TextBlock)(object)((existingVisual is TextBlock) ? existingVisual : null);
		if (textBlock == null)
		{
			border = (Border)(object)((existingVisual is Border) ? existingVisual : null);
			if (border != null)
			{
				UIElement child = border.Child;
				textBlock = (TextBlock)(object)((child is TextBlock) ? child : null);
			}
		}
		if (textBlock == null)
		{
			textBlock = new TextBlock();
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "border", Justification = "TODO")]
	private static UIElement SetBackground(TextBlock textBlock, Border border, Brush background)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (background == null)
		{
			return (UIElement)(object)textBlock;
		}
		Border val = border ?? new Border();
		val.Background = background;
		val.Child = (UIElement)(object)textBlock;
		return (UIElement)(object)val;
	}
}
