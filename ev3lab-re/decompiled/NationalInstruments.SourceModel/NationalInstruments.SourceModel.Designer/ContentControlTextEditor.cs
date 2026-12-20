using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class ContentControlTextEditor : TextEditor
{
	protected override string AdornedElementText
	{
		get
		{
			if (Control.Content != null && Control.Content is string)
			{
				return Control.Content as string;
			}
			return string.Empty;
		}
	}

	protected ContentControl Control
	{
		get
		{
			FrameworkElement adornedElement = AdornedElement;
			return (ContentControl)(object)((adornedElement is ContentControl) ? adornedElement : null);
		}
	}

	public ContentControlTextEditor(ITextEditable textEditable, ContentControl adornedElement)
		: base(textEditable, (FrameworkElement)(object)adornedElement)
	{
	}

	public override void BeginEdit()
	{
		base.BeginEdit();
		AdornedElementForeground = ((Control)Control).Foreground;
		AdornedElementForegroundSet = ((DependencyObject)Control).ReadLocalValue(System.Windows.Controls.Control.ForegroundProperty) != DependencyProperty.UnsetValue;
		((Control)Control).Foreground = (Brush)(object)Brushes.Transparent;
	}

	public override void FinishEdit()
	{
		base.FinishEdit();
		if (AdornedElementForegroundSet)
		{
			((Control)Control).Foreground = AdornedElementForeground;
		}
		else
		{
			((DependencyObject)Control).ClearValue(System.Windows.Controls.Control.ForegroundProperty);
		}
	}

	public override void CustomizeTextBox(TextBox box)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		((Control)box).FontSize = ((Control)Control).FontSize;
		((Control)box).FontFamily = ((Control)Control).FontFamily;
		((FrameworkElement)box).MinWidth = 14.0;
		((FrameworkElement)box).HorizontalAlignment = ((Control)Control).HorizontalContentAlignment;
		((FrameworkElement)box).VerticalAlignment = ((Control)Control).VerticalContentAlignment;
		base.CustomizeTextBox(box);
	}

	protected override string GetPropNameForElement()
	{
		return "Content";
	}

	protected override void ManuallySetText(string value)
	{
		Control.Content = value;
	}
}
