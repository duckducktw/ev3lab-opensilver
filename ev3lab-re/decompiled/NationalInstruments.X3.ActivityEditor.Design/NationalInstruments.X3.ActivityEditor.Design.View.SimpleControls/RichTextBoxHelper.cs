using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

internal static class RichTextBoxHelper
{
	public static List<Paragraph> GetParagraphsInSelection(RichTextBox richTextBox)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		List<Paragraph> list = new List<Paragraph>();
		foreach (Paragraph item in (PresentationFrameworkCollection<Block>)(object)richTextBox.Blocks)
		{
			Paragraph val = item;
			if (((TextElement)val).ContentStart.CompareTo(richTextBox.Selection.Start) >= 0 && ((TextElement)val).ContentEnd.CompareTo(richTextBox.Selection.End) <= 0)
			{
				list.Add(val);
			}
			else if (((TextElement)val).ContentStart.CompareTo(richTextBox.Selection.Start) <= 0 && ((TextElement)val).ContentEnd.CompareTo(richTextBox.Selection.Start) >= 0)
			{
				list.Add(val);
			}
			else if (((TextElement)val).ContentStart.CompareTo(richTextBox.Selection.End) <= 0 && ((TextElement)val).ContentEnd.CompareTo(richTextBox.Selection.End) >= 0)
			{
				list.Add(val);
			}
			else if (((TextElement)val).ContentStart.CompareTo(richTextBox.Selection.End) > 0)
			{
				break;
			}
		}
		return list;
	}

	internal static Run MakeCopy(this Run run)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Run val = new Run();
		val.Text = run.Text;
		((TextElement)val).FontSize = ((TextElement)run).FontSize;
		((TextElement)val).FontFamily = ((TextElement)run).FontFamily;
		((TextElement)val).Foreground = ((TextElement)run).Foreground;
		((TextElement)val).FontStretch = ((TextElement)run).FontStretch;
		((TextElement)val).FontWeight = ((TextElement)run).FontWeight;
		((TextElement)val).FontStyle = ((TextElement)run).FontStyle;
		((Inline)val).TextDecorations = ((Inline)run).TextDecorations;
		return val;
	}

	internal static Hyperlink MakeCopy(this Hyperlink hyperlink)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		Hyperlink val = new Hyperlink();
		val.CommandParameter = hyperlink.CommandParameter;
		Hyperlink val2 = val;
		((PresentationFrameworkCollection<Inline>)(object)((Span)val2).Inlines).Add((Inline)(object)((Run)((PresentationFrameworkCollection<Inline>)(object)((Span)hyperlink).Inlines)[0]).MakeCopy());
		return val2;
	}

	internal static InlineUIContainer MakeCopy(this InlineUIContainer inlineUIContainer)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		if (inlineUIContainer.Child is AdornerParent)
		{
			AdornerParent adornerParent = (AdornerParent)(object)inlineUIContainer.Child;
			if (adornerParent.AdornedElement is Button)
			{
				Button val = (Button)adornerParent.AdornedElement;
				if (((ContentControl)val).Content is string)
				{
					Button val2 = new Button();
					((ContentControl)val2).Content = ((ContentControl)val).Content;
					((FrameworkElement)val2).Width = ((FrameworkElement)val).Width;
					((FrameworkElement)val2).Height = ((FrameworkElement)val).Height;
					((FrameworkElement)val2).Tag = ((FrameworkElement)val).Tag;
					((Control)val2).FontSize = ((Control)val).FontSize;
					return MakeInlineUIContainerAdorner((FrameworkElement)(object)val2);
				}
				Button val3 = new Button();
				Image val4 = new Image();
				((FrameworkElement)val4).Tag = ((ScrollOverControl)((ContentControl)val).Content).MainUIElement.Tag;
				Image mainUIElement = val4;
				FrameworkElement scrollOverUIElement = null;
				if (((ScrollOverControl)((ContentControl)val).Content).ScrollOverUIElement != null)
				{
					Image val5 = new Image();
					((FrameworkElement)val5).Tag = ((ScrollOverControl)((ContentControl)val).Content).ScrollOverUIElement.Tag;
					scrollOverUIElement = (FrameworkElement)(object)val5;
				}
				((ContentControl)val3).Content = new ScrollOverControl((FrameworkElement)(object)mainUIElement, scrollOverUIElement);
				((FrameworkElement)val3).Width = ((FrameworkElement)val).Width;
				((FrameworkElement)val3).Height = ((FrameworkElement)val).Height;
				((FrameworkElement)val3).Tag = ((FrameworkElement)val).Tag;
				return MakeInlineUIContainerAdorner((FrameworkElement)(object)val3);
			}
			if (adornerParent.AdornedElement is Image)
			{
				Image val6 = (Image)adornerParent.AdornedElement;
				Image val7 = new Image();
				((FrameworkElement)val7).Tag = (string)((FrameworkElement)val6).Tag;
				val7.Source = val6.Source;
				((FrameworkElement)val7).Width = ((FrameworkElement)val6).Width;
				((FrameworkElement)val7).Height = ((FrameworkElement)val6).Height;
				((FrameworkElement)val7).HorizontalAlignment = ((FrameworkElement)val6).HorizontalAlignment;
				((FrameworkElement)val7).VerticalAlignment = ((FrameworkElement)val6).VerticalAlignment;
				return MakeInlineUIContainerAdorner((FrameworkElement)(object)val7);
			}
		}
		throw new ArgumentException("inlineUIContainer passed in is not an image or a button");
	}

	internal static InlineUIContainer MakeInlineUIContainerAdorner(FrameworkElement frameworkElement)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		AdornerParent adornerParent = new AdornerParent(frameworkElement);
		if (Helpers.IsMac && frameworkElement is Image)
		{
			((FrameworkElement)adornerParent).Margin = new Thickness(0.0, 0.0, -1.0, 0.0);
		}
		InlineUIContainer val = new InlineUIContainer();
		val.Child = (UIElement)(object)adornerParent;
		return val;
	}

	internal static InlineUIContainer CreateImageUIContainer(string imageFileName, MediaDictionary mediaDictionary, bool wideControl, double richTextBoxWidth)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Image val = new Image();
		((FrameworkElement)val).Tag = imageFileName;
		if (((FrameworkElement)val).Tag is string && mediaDictionary.FileKeyDictionary.ContainsKey((string)((FrameworkElement)val).Tag))
		{
			byte[] fileData = mediaDictionary.GetFileData((string)((FrameworkElement)val).Tag);
			if (fileData != null)
			{
				BitmapImage val2 = (BitmapImage)(object)(val.Source = (ImageSource)(object)ImageHelper.BitmapImageFromByteArray(fileData));
				if (wideControl)
				{
					((FrameworkElement)val).Width = ((BitmapSource)val2).PixelWidth;
					((FrameworkElement)val).Height = ((BitmapSource)val2).PixelHeight;
				}
				else
				{
					Size val4 = ImageHelper.EnsureImageMaxSize(val2, richTextBoxWidth - 24.0, double.PositiveInfinity);
					((FrameworkElement)val).Width = val4.Width;
					((FrameworkElement)val).Height = val4.Height;
				}
				((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
				((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)0;
			}
		}
		return MakeInlineUIContainerAdorner((FrameworkElement)(object)val);
	}

	internal static bool TrySetupInlineImageSource(Inline inline, MediaDictionary mediaDictionary)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		if (inline is InlineUIContainer && ((InlineUIContainer)inline).Child is AdornerParent && ((AdornerParent)(object)((InlineUIContainer)inline).Child).AdornedElement is Image)
		{
			Image val = (Image)((AdornerParent)(object)((InlineUIContainer)inline).Child).AdornedElement;
			if (val != null && ((FrameworkElement)val).Tag is string && mediaDictionary.FileKeyDictionary.ContainsKey((string)((FrameworkElement)val).Tag))
			{
				byte[] fileData = mediaDictionary.GetFileData((string)((FrameworkElement)val).Tag);
				if (fileData != null)
				{
					BitmapImage val2 = (BitmapImage)(object)(val.Source = (ImageSource)(object)ImageHelper.BitmapImageFromByteArray(fileData));
					if (((FrameworkElement)val).Width == 0.0 || double.IsNaN(((FrameworkElement)val).Width))
					{
						((FrameworkElement)val).Width = ((BitmapSource)val2).PixelWidth;
					}
					if (((FrameworkElement)val).Height == 0.0 || double.IsNaN(((FrameworkElement)val).Height))
					{
						((FrameworkElement)val).Height = ((BitmapSource)val2).PixelHeight;
					}
				}
				else
				{
					val.Source = (ImageSource)(object)ImageHelper.ImageNotFound;
				}
			}
			else
			{
				val.Source = (ImageSource)(object)ImageHelper.ImageNotFound;
			}
			return true;
		}
		return false;
	}

	internal static void TrySetupHyperlink(Inline inline, RoutedEventHandler hyperlinkClickHandler)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		if (inline is Hyperlink)
		{
			Hyperlink val = (Hyperlink)inline;
			val.MouseOverForeground = (Brush)(object)Brushes.Orange;
			val.MouseOverTextDecorations = null;
			val.Click += hyperlinkClickHandler;
		}
	}

	internal static void TrySetupButton(Inline inline, MediaDictionary mediaDictionary, RoutedEventHandler buttonClickHandler)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		if (!(inline is InlineUIContainer) || !(((InlineUIContainer)inline).Child is AdornerParent) || !(((AdornerParent)(object)((InlineUIContainer)inline).Child).AdornedElement is Button))
		{
			return;
		}
		Button val = (Button)((AdornerParent)(object)((InlineUIContainer)inline).Child).AdornedElement;
		((ButtonBase)val).Click += buttonClickHandler;
		if (!(((ContentControl)val).Content is ScrollOverControl))
		{
			return;
		}
		FrameworkElement mainUIElement = ((ScrollOverControl)((ContentControl)val).Content).MainUIElement;
		Image val2 = (Image)(object)((mainUIElement is Image) ? mainUIElement : null);
		FrameworkElement scrollOverUIElement = ((ScrollOverControl)((ContentControl)val).Content).ScrollOverUIElement;
		Image val3 = (Image)(object)((scrollOverUIElement is Image) ? scrollOverUIElement : null);
		bool flag = false;
		if (val2 != null && ((FrameworkElement)val2).Tag is string && mediaDictionary.FileKeyDictionary.ContainsKey((string)((FrameworkElement)val2).Tag))
		{
			byte[] fileData = mediaDictionary.GetFileData((string)((FrameworkElement)val2).Tag);
			if (fileData != null)
			{
				BitmapImage val4 = (BitmapImage)(object)(val2.Source = (ImageSource)(object)ImageHelper.BitmapImageFromByteArray(fileData));
				((FrameworkElement)val2).Width = ((((FrameworkElement)val).Width == 0.0 || double.IsNaN(((FrameworkElement)val).Width)) ? ((double)((BitmapSource)val4).PixelWidth) : (((FrameworkElement)val).Width - 6.0));
				((FrameworkElement)val2).Height = ((((FrameworkElement)val).Height == 0.0 || double.IsNaN(((FrameworkElement)val).Height)) ? ((double)((BitmapSource)val4).PixelHeight) : (((FrameworkElement)val).Height - 6.0));
				flag = true;
			}
		}
		if (!flag)
		{
			Image val6 = ImageHelper.MakeImageNotFoundImage();
			((FrameworkElement)val6).Width = ((((FrameworkElement)val).Width == 0.0 || double.IsNaN(((FrameworkElement)val).Width)) ? 20.0 : (((FrameworkElement)val).Width - 6.0));
			((FrameworkElement)val6).Height = ((((FrameworkElement)val).Height == 0.0 || double.IsNaN(((FrameworkElement)val).Height)) ? 20.0 : (((FrameworkElement)val).Height - 6.0));
			((ScrollOverControl)((ContentControl)val).Content).MainUIElement = (FrameworkElement)(object)val6;
		}
		if (val3 == null || !(((FrameworkElement)val3).Tag is string))
		{
			return;
		}
		bool flag2 = false;
		if (mediaDictionary.FileKeyDictionary.ContainsKey((string)((FrameworkElement)val3).Tag))
		{
			byte[] fileData2 = mediaDictionary.GetFileData((string)((FrameworkElement)val3).Tag);
			if (fileData2 != null)
			{
				BitmapImage val7 = (BitmapImage)(object)(val3.Source = (ImageSource)(object)ImageHelper.BitmapImageFromByteArray(fileData2));
				((FrameworkElement)val3).Width = ((((FrameworkElement)val).Width == 0.0 || double.IsNaN(((FrameworkElement)val).Width)) ? ((double)((BitmapSource)val7).PixelWidth) : (((FrameworkElement)val).Width - 6.0));
				((FrameworkElement)val3).Height = ((((FrameworkElement)val).Height == 0.0 || double.IsNaN(((FrameworkElement)val).Height)) ? ((double)((BitmapSource)val7).PixelHeight) : (((FrameworkElement)val).Height - 6.0));
				flag2 = true;
			}
		}
		if (!flag2)
		{
			Image val9 = ImageHelper.MakeImageNotFoundImage();
			((FrameworkElement)val9).Width = ((((FrameworkElement)val).Width == 0.0 || double.IsNaN(((FrameworkElement)val).Width)) ? 20.0 : (((FrameworkElement)val).Width - 6.0));
			((FrameworkElement)val9).Height = ((((FrameworkElement)val).Height == 0.0 || double.IsNaN(((FrameworkElement)val).Height)) ? 20.0 : (((FrameworkElement)val).Height - 6.0));
			((ScrollOverControl)((ContentControl)val).Content).ScrollOverUIElement = (FrameworkElement)(object)val9;
		}
	}

	internal static FontStretch ConvertStringToFontStretch(string fontStretchString)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		return fontStretchString.ToUpperInvariant() switch
		{
			"ULTRACONDENSED" => FontStretches.UltraCondensed, 
			"EXTRACONDENSED" => FontStretches.ExtraCondensed, 
			"CONDENSED" => FontStretches.Condensed, 
			"SEMICONDENSED" => FontStretches.SemiCondensed, 
			"SEMIEXPANDED" => FontStretches.SemiExpanded, 
			"EXPANDED" => FontStretches.Expanded, 
			"EXTRAEXPANDED" => FontStretches.ExtraExpanded, 
			"ULTRAEXPANDED" => FontStretches.UltraExpanded, 
			_ => FontStretches.Normal, 
		};
	}

	internal static FontWeight ConvertStringToFontWeight(string fontWeightString)
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		return fontWeightString.ToUpperInvariant() switch
		{
			"THIN" => FontWeights.Thin, 
			"EXTRALIGHT" => FontWeights.ExtraLight, 
			"LIGHT" => FontWeights.Light, 
			"MEDIUM" => FontWeights.Medium, 
			"SEMIBOLD" => FontWeights.SemiBold, 
			"BOLD" => FontWeights.Bold, 
			"EXTRABOLD" => FontWeights.ExtraBold, 
			"BLACK" => FontWeights.Black, 
			"EXTRABLACK" => FontWeights.ExtraBlack, 
			_ => FontWeights.Normal, 
		};
	}

	internal static string TextAlignmentToString(TextAlignment ta)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Enum.GetName(typeof(TextAlignment), ta).ToUpperInvariant();
	}

	internal static TextAlignment ConvertStringToTextAlignment(string textAlignment)
	{
		return textAlignment.ToUpperInvariant() switch
		{
			"LEFT" => (TextAlignment)1, 
			"CENTER" => (TextAlignment)0, 
			"RIGHT" => (TextAlignment)2, 
			"JUSTIFY" => (TextAlignment)3, 
			_ => (TextAlignment)1, 
		};
	}
}
