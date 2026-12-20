using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class SelectorTextEditor : TextEditor
{
	protected Selector Selector
	{
		get
		{
			FrameworkElement adornedElement = AdornedElement;
			return (Selector)(object)((adornedElement is Selector) ? adornedElement : null);
		}
	}

	protected override string AdornedElementText
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			if (Selector.SelectedItem is ContentControl && ((ContentControl)Selector.SelectedItem).Content is string)
			{
				return ((ContentControl)Selector.SelectedItem).Content as string;
			}
			return string.Empty;
		}
	}

	public SelectorTextEditor(ITextEditable textEditable, Selector adornedElement)
		: base(textEditable, (FrameworkElement)(object)adornedElement)
	{
	}

	public override void BeginEdit()
	{
		base.BeginEdit();
		AdornedElementForeground = ((Control)Selector).Foreground;
		AdornedElementForegroundSet = ((DependencyObject)Selector).ReadLocalValue(System.Windows.Controls.Control.ForegroundProperty) != DependencyProperty.UnsetValue;
		((Control)Selector).Foreground = (Brush)(object)Brushes.Transparent;
	}

	public override void FinishEdit()
	{
		base.FinishEdit();
		if (AdornedElementForegroundSet)
		{
			((Control)Selector).Foreground = AdornedElementForeground;
		}
		else
		{
			((DependencyObject)Selector).ClearValue(System.Windows.Controls.Control.ForegroundProperty);
		}
	}

	public override void CustomizeTextBox(TextBox box)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)box).MinWidth = Math.Max(((FrameworkElement)Selector).ActualWidth, 30.0);
		((Control)box).FontSize = ((Control)Selector).FontSize;
		((Control)box).FontFamily = ((Control)Selector).FontFamily;
		((FrameworkElement)box).VerticalAlignment = ((FrameworkElement)Selector).VerticalAlignment;
		base.CustomizeTextBox(box);
	}

	protected override string GetPropNameForElement()
	{
		return "SelectedItemText";
	}

	protected override void ManuallySetText(string value)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (Selector.SelectedItem is ContentControl)
		{
			((ContentControl)Selector.SelectedItem).Content = value;
		}
	}
}
