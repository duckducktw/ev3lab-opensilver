using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace NationalInstruments.PropertyEditing.Design;

[TemplatePart(Name = "LayoutRoot", Type = typeof(Panel))]
public class TrimmingTextBlock : Control
{
	private TextBlock _textBlock;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty FontSourceProperty;

	public static readonly DependencyProperty TextAlignmentProperty;

	public static readonly DependencyProperty TextWrappingProperty;

	public static readonly DependencyProperty TextTrimmingProperty;

	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
		}
	}

	public FontSource FontSource
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (FontSource)((DependencyObject)this).GetValue(FontSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontSourceProperty, (object)value);
		}
	}

	public TextAlignment TextAlignment
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (TextAlignment)((DependencyObject)this).GetValue(TextAlignmentProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TextAlignmentProperty, (object)value);
		}
	}

	public TextWrapping TextWrapping
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (TextWrapping)((DependencyObject)this).GetValue(TextWrappingProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TextWrappingProperty, (object)value);
		}
	}

	public TextTrimming TextTrimming
	{
		get
		{
			return (TextTrimming)((DependencyObject)this).GetValue(TextTrimmingProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextTrimmingProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static TrimmingTextBlock()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(TrimmingTextBlock), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
		{
			if (sender is TrimmingTextBlock trimmingTextBlock)
			{
				((UIElement)trimmingTextBlock).InvalidateMeasure();
			}
		})));
		FontSourceProperty = DependencyProperty.Register("FontSource", typeof(FontSource), typeof(TrimmingTextBlock), new PropertyMetadata((object)null, (PropertyChangedCallback)OnTextRenderingPropertyChanged));
		TextWrappingProperty = DependencyProperty.Register("TextWrapping", typeof(TextWrapping), typeof(TrimmingTextBlock), new PropertyMetadata((object)(TextWrapping)1, (PropertyChangedCallback)OnTextRenderingPropertyChanged));
		TextTrimmingProperty = DependencyProperty.Register("TextTrimming", typeof(TextTrimming), typeof(TrimmingTextBlock), new PropertyMetadata((object)TextTrimming.None, (PropertyChangedCallback)OnTextRenderingPropertyChanged));
		TextAlignmentProperty = DependencyProperty.Register("TextAlignment", typeof(TextAlignment), typeof(TrimmingTextBlock), new PropertyMetadata((object)(TextAlignment)1, (PropertyChangedCallback)OnTextRenderingPropertyChanged));
	}

	public TrimmingTextBlock()
	{
		base.DefaultStyleKey = typeof(TrimmingTextBlock);
	}

	private void SetAlignment()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		if (_textBlock != null)
		{
			_textBlock.TextAlignment = TextAlignment;
			TextAlignment textAlignment = TextAlignment;
			switch ((int)textAlignment)
			{
			case 0:
				((FrameworkElement)_textBlock).HorizontalAlignment = (HorizontalAlignment)1;
				break;
			case 1:
				((FrameworkElement)_textBlock).HorizontalAlignment = (HorizontalAlignment)0;
				break;
			case 2:
				((FrameworkElement)_textBlock).HorizontalAlignment = (HorizontalAlignment)2;
				break;
			}
		}
	}

	private static void OnTextRenderingPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is TrimmingTextBlock trimmingTextBlock)
		{
			trimmingTextBlock.SetupTextBlock(trimmingTextBlock._textBlock);
			((UIElement)trimmingTextBlock).InvalidateMeasure();
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		SetupLayoutRoot();
	}

	private void SetupLayoutRoot()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		DependencyObject templateChild = base.GetTemplateChild("LayoutRoot");
		Panel val = (Panel)(object)((templateChild is Panel) ? templateChild : null);
		if (val != null)
		{
			_textBlock = new TextBlock();
			SetupTextBlock(_textBlock);
			((PresentationFrameworkCollection<UIElement>)(object)val.Children).Add((UIElement)(object)_textBlock);
			((UIElement)this).InvalidateMeasure();
		}
	}

	private void SetupTextBlock(TextBlock textBlock)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (textBlock != null)
		{
			textBlock.FontFamily = ((Control)this).FontFamily;
			textBlock.FontSize = ((Control)this).FontSize;
			textBlock.FontSource = FontSource;
			textBlock.FontStretch = ((Control)this).FontStretch;
			textBlock.FontWeight = ((Control)this).FontWeight;
			textBlock.Foreground = ((Control)this).Foreground;
			SetAlignment();
			textBlock.TextWrapping = TextWrapping;
		}
	}

	private void UpdateTextBlockText(double width)
	{
		if (_textBlock != null)
		{
			_textBlock.Text = CalculateText(Text, width);
		}
	}

	private string CalculateText(string originalText, double elementWidth)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (TextTrimming == TextTrimming.None)
		{
			return originalText;
		}
		if (double.IsInfinity(elementWidth))
		{
			return originalText;
		}
		TextBlock val = new TextBlock();
		SetupTextBlock(val);
		TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(originalText);
		string text = string.Empty;
		string text2 = string.Empty;
		while (textElementEnumerator.MoveNext())
		{
			text += textElementEnumerator.GetTextElement();
			val.Text = text + "...";
			if (((FrameworkElement)val).ActualWidth >= elementWidth)
			{
				break;
			}
			text2 = text;
		}
		if (textElementEnumerator.MoveNext())
		{
			return text2 + "...";
		}
		return originalText;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UpdateTextBlockText(availableSize.Width);
		return base.MeasureOverride(availableSize);
	}
}
