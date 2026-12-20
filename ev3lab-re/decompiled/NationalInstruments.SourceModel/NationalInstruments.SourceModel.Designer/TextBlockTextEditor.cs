using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class TextBlockTextEditor : TextEditor
{
	protected TextBlock TextBlock
	{
		get
		{
			FrameworkElement adornedElement = AdornedElement;
			return (TextBlock)(object)((adornedElement is TextBlock) ? adornedElement : null);
		}
	}

	protected override string AdornedElementText => TextBlock.Text;

	public TextBlockTextEditor(ITextEditable textEditable, TextBlock adornedElement)
		: base(textEditable, (FrameworkElement)(object)adornedElement)
	{
	}

	public override void BeginEdit()
	{
		base.BeginEdit();
		AdornedElementForeground = TextBlock.Foreground;
		AdornedElementForegroundSet = ((DependencyObject)TextBlock).ReadLocalValue(TextBlock.ForegroundProperty) != DependencyProperty.UnsetValue;
		TextBlock.Foreground = (Brush)(object)Brushes.Transparent;
	}

	public override void FinishEdit()
	{
		base.FinishEdit();
		if (AdornedElementForegroundSet)
		{
			TextBlock.Foreground = AdornedElementForeground;
		}
		else
		{
			((DependencyObject)TextBlock).ClearValue(TextBlock.ForegroundProperty);
		}
	}

	public override void CustomizeTextBox(TextBox box)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)box).MinWidth = Math.Max(((FrameworkElement)TextBlock).ActualWidth, 30.0);
		((Control)box).FontSize = TextBlock.FontSize;
		((Control)box).FontFamily = TextBlock.FontFamily;
		box.TextAlignment = TextBlock.TextAlignment;
		box.TextWrapping = TextBlock.TextWrapping;
		((Control)box).Padding = TextBlock.Padding;
		((FrameworkElement)box).HorizontalAlignment = (HorizontalAlignment)3;
		((FrameworkElement)box).VerticalAlignment = (VerticalAlignment)3;
		base.CustomizeTextBox(box);
	}

	protected override string GetPropNameForElement()
	{
		return "Text";
	}

	protected override void ManuallySetText(string value)
	{
		TextBlock.Text = value;
	}
}
