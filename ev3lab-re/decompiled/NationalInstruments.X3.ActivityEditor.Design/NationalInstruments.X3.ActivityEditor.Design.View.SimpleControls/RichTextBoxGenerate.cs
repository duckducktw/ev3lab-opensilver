using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Browser;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Xml;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[PartMetadata("ForRootCatalog", null)]
[Export]
public class RichTextBoxGenerate
{
	public const string SchemaUri = "http://www.ni.com/ActivityRichTextDocument.xsd";

	[Import]
	public X3LanguageProvider X3LanguageProvider { get; set; }

	public string Generate(BlockCollection blockCollection)
	{
		using MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = XmlWriter.Create(memoryStream);
		xmlWriter.WriteStartElement(RichTextXMLNames.RichTextDocument, "http://www.ni.com/ActivityRichTextDocument.xsd");
		VisitBlockCollection(xmlWriter, (IEnumerable<Block>)blockCollection);
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		memoryStream.Position = 0L;
		using StreamReader streamReader = new StreamReader(memoryStream);
		return streamReader.ReadToEnd();
	}

	public string CreateActivityCopyPasteXml(List<Block> blocks)
	{
		using MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings());
		xmlWriter.WriteStartElement(RichTextXMLNames.ActivityCopyPaste, "http://www.ni.com/ActivityRichTextDocument.xsd");
		VisitBlockCollection(xmlWriter, blocks);
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		memoryStream.Position = 0L;
		using StreamReader streamReader = new StreamReader(memoryStream);
		return streamReader.ReadToEnd();
	}

	private void VisitBlockCollection(XmlWriter XmlWriter, IEnumerable<Block> blockCollection)
	{
		FontState initialFontState = WriteInitialFontState(XmlWriter, blockCollection);
		foreach (Block item in blockCollection)
		{
			Paragraph val = (Paragraph)(object)((item is Paragraph) ? item : null);
			if (val != null)
			{
				VisitParagraph(XmlWriter, initialFontState, val);
			}
		}
	}

	private FontState WriteInitialFontState(XmlWriter XmlWriter, IEnumerable<Block> blockCollection)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		Dictionary<double, int> dictionary = new Dictionary<double, int>();
		dictionary.Add(12.0, 0);
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		dictionary2.Add(X3LanguageProvider.GetFontFamilyStringWithFallbacks("Verdana"), 0);
		foreach (Paragraph item in blockCollection)
		{
			Paragraph val = item;
			foreach (Inline item2 in (PresentationFrameworkCollection<Inline>)(object)val.Inlines)
			{
				if (!(item2 is Run))
				{
					continue;
				}
				double fontSize = ((TextElement)item2).FontSize;
				if (dictionary.ContainsKey(fontSize))
				{
					dictionary[fontSize]++;
				}
				else
				{
					dictionary.Add(fontSize, 1);
				}
				if (((TextElement)item2).FontFamily != null)
				{
					string source = ((TextElement)item2).FontFamily.Source;
					if (dictionary2.ContainsKey(source))
					{
						dictionary2[source]++;
					}
					else
					{
						dictionary2.Add(source, 1);
					}
				}
			}
		}
		FontState fontState = new FontState(X3LanguageProvider);
		double num = (fontState.FontSize = dictionary.Aggregate((KeyValuePair<double, int> a, KeyValuePair<double, int> b) => (a.Value <= b.Value) ? b : a).Key);
		XmlWriter.WriteAttributeString(RichTextXMLNames.FontSize, num.ToString(CultureInfo.InvariantCulture));
		XmlWriter.WriteAttributeString(value: X3LanguageProvider.GetPrimaryFontFamilyString(fontState.FontFamilySource = dictionary2.Aggregate((KeyValuePair<string, int> a, KeyValuePair<string, int> b) => (a.Value <= b.Value) ? b : a).Key), localName: RichTextXMLNames.FontFamily);
		return fontState;
	}

	private void VisitParagraph(XmlWriter XmlWriter, FontState initialFontState, Paragraph paragraph)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		XmlWriter.WriteStartElement(RichTextXMLNames.Paragraph);
		if ((int)((Block)paragraph).TextAlignment != 1)
		{
			XmlWriter.WriteAttributeString(RichTextXMLNames.Align, RichTextBoxHelper.TextAlignmentToString(((Block)paragraph).TextAlignment));
		}
		WriteInlines(XmlWriter, initialFontState, paragraph.Inlines, paragraph);
		XmlWriter.WriteEndElement();
	}

	private void WriteInlines(XmlWriter XmlWriter, FontState initialFontState, InlineCollection inlineCollection, Paragraph paragraph)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		FontState currentFontState = new FontState(initialFontState);
		List<string> list = new List<string>();
		foreach (Inline item in (PresentationFrameworkCollection<Inline>)(object)inlineCollection)
		{
			if (item is InlineUIContainer)
			{
				VisitInlineUIContainer(XmlWriter, (InlineUIContainer)item);
				continue;
			}
			if (item is LineBreak)
			{
				WriteLineBreak(XmlWriter);
				continue;
			}
			if (item is Hyperlink)
			{
				VisitHyperlink(XmlWriter, initialFontState, ref currentFontState, list, (Hyperlink)item);
				continue;
			}
			if (item is Run)
			{
				VisitRun(XmlWriter, initialFontState, ref currentFontState, list, (Run)item);
				continue;
			}
			throw new ArgumentException("Don't think anything can hit this... YET bum bum buhhhhh");
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			XmlWriter.WriteEndElement();
		}
	}

	private void VisitRun(XmlWriter XmlWriter, FontState initialFontState, ref FontState currentFontState, List<string> currentTags, Run run)
	{
		VisitInline(XmlWriter, initialFontState, ref currentFontState, currentTags, (Inline)(object)run);
	}

	private void VisitHyperlink(XmlWriter XmlWriter, FontState initialFontState, ref FontState currentFontState, List<string> currentTags, Hyperlink hyperlink)
	{
		VisitInline(XmlWriter, initialFontState, ref currentFontState, currentTags, (Inline)(object)hyperlink);
	}

	private void VisitInline(XmlWriter XmlWriter, FontState initialFontState, ref FontState currentFontState, List<string> currentTags, Inline inline)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Invalid comparison between Unknown and I4
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Invalid comparison between Unknown and I4
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		Run val = null;
		Hyperlink val2 = null;
		string text = null;
		if (inline is Run)
		{
			val = (Run)inline;
		}
		else if (inline is Hyperlink && ((PresentationFrameworkCollection<Inline>)(object)((Span)(Hyperlink)inline).Inlines)[0] is Run)
		{
			val2 = (Hyperlink)inline;
			val = (Run)((PresentationFrameworkCollection<Inline>)(object)((Span)val2).Inlines)[0];
		}
		if (val == null)
		{
			throw new ArgumentException("Must pass in a Run or a Hyperlink with a single run as child 0.");
		}
		if (val.Text == null)
		{
			throw new ArgumentException("Run.text must not be null.");
		}
		text = HttpUtility.HtmlEncode(val.Text);
		if (string.IsNullOrWhiteSpace(text))
		{
			text = text.Replace(" ", "&nbsp;");
			text = text.Replace("\t", "&nbsp;&nbsp;&nbsp;");
		}
		FontState fontState = FontState.CreateFontState(X3LanguageProvider, (Inline)(object)val);
		if (fontState != currentFontState)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			foreach (string currentTag in currentTags)
			{
				list.Insert(0, currentTag);
				list2.Add(currentTag);
			}
			if (fontState.FontSize != currentFontState.FontSize || fontState.Foreground != currentFontState.Foreground || fontState.FontFamilySource != currentFontState.FontFamilySource)
			{
				list2.Remove(RichTextXMLNames.Font);
				if (fontState.FontSize != initialFontState.FontSize || fontState.Foreground != initialFontState.Foreground || fontState.FontFamilySource != initialFontState.FontFamilySource)
				{
					list2.Add("NewFont");
				}
			}
			if (fontState.Bold != currentFontState.Bold)
			{
				if (fontState.Bold)
				{
					list2.Add(RichTextXMLNames.Bold);
				}
				else
				{
					list2.Remove(RichTextXMLNames.Bold);
				}
			}
			if (fontState.Italic != currentFontState.Italic)
			{
				if (fontState.Italic)
				{
					list2.Add(RichTextXMLNames.Italic);
				}
				else
				{
					list2.Remove(RichTextXMLNames.Italic);
				}
			}
			if (fontState.Underline != currentFontState.Underline)
			{
				if (fontState.Underline)
				{
					list2.Add(RichTextXMLNames.Underline);
				}
				else
				{
					list2.Remove(RichTextXMLNames.Underline);
				}
			}
			if (fontState.FlowDirection != currentFontState.FlowDirection)
			{
				if ((int)initialFontState.FlowDirection == 1)
				{
					if ((int)fontState.FlowDirection == 1)
					{
						list2.Remove(RichTextXMLNames.LTR);
					}
					else
					{
						list2.Add(RichTextXMLNames.LTR);
					}
				}
				else if ((int)fontState.FlowDirection == 0)
				{
					list2.Remove(RichTextXMLNames.RTL);
				}
				else
				{
					list2.Add(RichTextXMLNames.RTL);
				}
			}
			currentTags.Clear();
			foreach (string item in list2)
			{
				if (item == "NewFont")
				{
					currentTags.Add(RichTextXMLNames.Font);
				}
				else
				{
					currentTags.Add(item);
				}
			}
			List<string> list3 = new List<string>();
			for (int i = 0; i < list2.Count; i++)
			{
				int num = list.Count - i - 1;
				if (num < 0)
				{
					break;
				}
				if (list2[i] == list[num])
				{
					list3.Add(list2[i]);
				}
			}
			foreach (string item2 in list3)
			{
				list2.Remove(item2);
				list.Remove(item2);
			}
			foreach (string item3 in list)
			{
				_ = item3;
				XmlWriter.WriteEndElement();
			}
			foreach (string item4 in list2)
			{
				if (item4 == "NewFont")
				{
					XmlWriter.WriteStartElement(RichTextXMLNames.Font);
					if (fontState.FontSize != initialFontState.FontSize)
					{
						XmlWriter.WriteAttributeString(RichTextXMLNames.Size, ((TextElement)val).FontSize.ToString(CultureInfo.InvariantCulture));
					}
					if (fontState.FontFamilySource != initialFontState.FontFamilySource)
					{
						XmlWriter.WriteAttributeString(RichTextXMLNames.Face, X3LanguageProvider.GetPrimaryFontFamilyString(((TextElement)val).FontFamily.Source));
					}
					if (fontState.Foreground != initialFontState.Foreground)
					{
						XmlWriter.WriteAttributeString(RichTextXMLNames.Color, ColorHelper.ColorToWebHex(((SolidColorBrush)((TextElement)val).Foreground).Color));
					}
				}
				else
				{
					XmlWriter.WriteStartElement(item4);
				}
			}
		}
		if (val2 == null)
		{
			XmlWriter.WriteString(text);
		}
		else
		{
			XmlWriter.WriteStartElement(RichTextXMLNames.A);
			if (val2.CommandParameter != null && val2.CommandParameter is string)
			{
				XmlWriter.WriteAttributeString(RichTextXMLNames.Action, (string)val2.CommandParameter);
			}
			XmlWriter.WriteString(text);
			XmlWriter.WriteEndElement();
		}
		currentFontState = fontState;
	}

	private static void WriteLineBreak(XmlWriter XmlWriter)
	{
		XmlWriter.WriteStartElement(RichTextXMLNames.Br);
		XmlWriter.WriteEndElement();
	}

	private static void VisitInlineUIContainer(XmlWriter XmlWriter, InlineUIContainer inlineUIContainer)
	{
		VisitUIElement(XmlWriter, inlineUIContainer.Child);
	}

	private static void VisitUIElement(XmlWriter XmlWriter, UIElement UIElement)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		if (UIElement is AdornerParent && ((AdornerParent)(object)UIElement).AdornedElement is Button)
		{
			VisitButton(XmlWriter, (Button)((AdornerParent)(object)UIElement).AdornedElement);
			return;
		}
		if (UIElement is AdornerParent && ((AdornerParent)(object)UIElement).AdornedElement is Image)
		{
			VisitImage(XmlWriter, (Image)((AdornerParent)(object)UIElement).AdornedElement);
			return;
		}
		throw new ArgumentException("Only buttons, images(Image Grid) are allowed inside RichTextBox InlineUIContainers for now.");
	}

	private static void VisitImage(XmlWriter XmlWriter, Image image)
	{
		XmlWriter.WriteStartElement(RichTextXMLNames.Img);
		if (((FrameworkElement)image).Tag is string value)
		{
			XmlWriter.WriteAttributeString(RichTextXMLNames.Src, value);
		}
		if (((FrameworkElement)image).ActualWidth != 0.0 && ((FrameworkElement)image).ActualHeight != 0.0)
		{
			XmlWriter.WriteAttributeString(RichTextXMLNames.Width, ((FrameworkElement)image).ActualWidth.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteAttributeString(RichTextXMLNames.Height, ((FrameworkElement)image).ActualHeight.ToString(CultureInfo.InvariantCulture));
		}
		XmlWriter.WriteEndElement();
	}

	private static void VisitButton(XmlWriter XmlWriter, Button button)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (((ContentControl)button).Content is string)
		{
			XmlWriter.WriteStartElement(RichTextXMLNames.ButtonText);
			XmlWriter.WriteAttributeString(RichTextXMLNames.Content, ((ContentControl)button).Content.ToString());
			XmlWriter.WriteAttributeString(RichTextXMLNames.FontSize, ((Control)button).FontSize.ToString(CultureInfo.InvariantCulture));
		}
		else if (((ContentControl)button).Content is ScrollOverControl)
		{
			XmlWriter.WriteStartElement(RichTextXMLNames.ButtonImage);
			ScrollOverControl scrollOverControl = (ScrollOverControl)((ContentControl)button).Content;
			object tag = ((FrameworkElement)(Image)scrollOverControl.MainUIElement).Tag;
			if (tag is string)
			{
				XmlWriter.WriteAttributeString(RichTextXMLNames.Image, (string)tag);
			}
			if (scrollOverControl.ScrollOverUIElement is Image)
			{
				object tag2 = ((FrameworkElement)(Image)scrollOverControl.ScrollOverUIElement).Tag;
				if (tag2 is string)
				{
					XmlWriter.WriteAttributeString(RichTextXMLNames.ScrollOverImage, (string)tag2);
				}
			}
		}
		if (((FrameworkElement)button).ActualWidth != 0.0 && ((FrameworkElement)button).ActualHeight != 0.0)
		{
			XmlWriter.WriteAttributeString(RichTextXMLNames.Width, ((FrameworkElement)button).ActualWidth.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteAttributeString(RichTextXMLNames.Height, ((FrameworkElement)button).ActualHeight.ToString(CultureInfo.InvariantCulture));
		}
		if (((FrameworkElement)button).Tag != null)
		{
			XmlWriter.WriteAttributeString(RichTextXMLNames.Action, ((FrameworkElement)button).Tag.ToString());
		}
		XmlWriter.WriteEndElement();
	}
}
