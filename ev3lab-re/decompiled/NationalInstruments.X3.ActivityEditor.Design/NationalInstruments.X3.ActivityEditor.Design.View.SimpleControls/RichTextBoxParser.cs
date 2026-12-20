using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.IO;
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
public class RichTextBoxParser
{
	public const string SchemaUri = "http://www.ni.com/ActivityRichTextBox.xsd";

	[Import]
	public X3LanguageProvider X3LanguageProvider { get; set; }

	public List<Block> Parse(string xml)
	{
		return Parse(xml, ignoreWhitespace: false);
	}

	public List<Block> Parse(string xml, bool ignoreWhitespace)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("string 'xml' is null");
		}
		if (string.IsNullOrEmpty(xml))
		{
			throw new ArgumentException("string 'xml' is empty");
		}
		try
		{
			using StringReader input = new StringReader(xml);
			XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				IgnoreWhitespace = ignoreWhitespace
			});
			while (xmlReader.Read() && xmlReader.LocalName.ToUpperInvariant() != RichTextXMLNames.RichTextDocument.ToUpperInvariant())
			{
			}
			if (TryParseBlockCollection(xmlReader, out var blockCollection))
			{
				return blockCollection;
			}
			throw new ArgumentException("string 'xml' is not formatted correctly and cannot be parsed");
		}
		catch (Exception innerException)
		{
			throw new ArgumentException("string 'xml' is not formatted correctly, see inner exception", innerException);
		}
	}

	public List<Block> ParseCopyPasteXml(string xml)
	{
		if (string.IsNullOrEmpty(xml))
		{
			return null;
		}
		try
		{
			using StringReader input = new StringReader(xml);
			XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				IgnoreWhitespace = true,
				IgnoreComments = true
			});
			while (xmlReader.Read() && xmlReader.LocalName.ToUpperInvariant() != RichTextXMLNames.ActivityCopyPaste.ToUpperInvariant())
			{
			}
			if (TryParseBlockCollection(xmlReader, out var blockCollection))
			{
				return blockCollection;
			}
		}
		catch
		{
		}
		return null;
	}

	private void ParseInitialFontState(XmlReader XmlReader, out FontState initialFontState)
	{
		initialFontState = new FontState(X3LanguageProvider);
		if (!XmlReader.MoveToFirstAttribute())
		{
			return;
		}
		do
		{
			string text = XmlReader.LocalName.ToUpperInvariant();
			if (text == RichTextXMLNames.FontSize.ToUpperInvariant())
			{
				if (double.TryParse(XmlReader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
				{
					initialFontState.FontSize = result;
				}
			}
			else if (text == RichTextXMLNames.FontFamily.ToUpperInvariant())
			{
				string text2 = XmlReader.Value;
				if (text2 == "Portable User Interface")
				{
					text2 = "Verdana";
				}
				initialFontState.FontFamilySource = X3LanguageProvider.GetFontFamilyStringWithFallbacks(text2);
			}
		}
		while (XmlReader.MoveToNextAttribute());
		XmlReader.MoveToElement();
	}

	private bool TryParseBlockCollection(XmlReader XmlReader, out List<Block> blockCollection)
	{
		blockCollection = new List<Block>();
		ParseInitialFontState(XmlReader, out var initialFontState);
		if (!XmlReader.IsEmptyElement)
		{
			while (XmlReader.Read())
			{
				if (XmlReader.NodeType == XmlNodeType.EndElement)
				{
					if (!(XmlReader.LocalName.ToUpperInvariant() != RichTextXMLNames.RichTextDocument.ToUpperInvariant()) || !(XmlReader.LocalName.ToUpperInvariant() != RichTextXMLNames.ActivityCopyPaste.ToUpperInvariant()))
					{
						break;
					}
					throw new XmlException("unexpected tag: " + XmlReader.Name + " expected: " + RichTextXMLNames.RichTextDocument.ToUpperInvariant());
				}
				if (XmlReader.NodeType == XmlNodeType.Element)
				{
					if (XmlReader.LocalName.ToUpperInvariant() == RichTextXMLNames.Paragraph.ToUpperInvariant())
					{
						if (TryParseParagraph(XmlReader, initialFontState, out var paragraph))
						{
							blockCollection.Add((Block)(object)paragraph);
							continue;
						}
						return false;
					}
					return false;
				}
				return false;
			}
		}
		return true;
	}

	private bool TryParseParagraph(XmlReader XmlReader, FontState initialFontState, out Paragraph paragraph)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Paragraph val = new Paragraph();
		((Block)val).TextAlignment = (TextAlignment)1;
		paragraph = val;
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				if (XmlReader.LocalName.ToUpperInvariant() == RichTextXMLNames.Align.ToUpperInvariant())
				{
					((Block)paragraph).TextAlignment = RichTextBoxHelper.ConvertStringToTextAlignment(XmlReader.Value);
				}
			}
			while (XmlReader.MoveToNextAttribute());
			XmlReader.MoveToElement();
		}
		FontState currentFontState = new FontState(initialFontState);
		if (TryParseInlineCollection(XmlReader, initialFontState, currentFontState, out var inlines))
		{
			foreach (Inline item in inlines)
			{
				((PresentationFrameworkCollection<Inline>)(object)paragraph.Inlines).Add(item);
			}
			return true;
		}
		return false;
	}

	private bool TryParseInlineCollection(XmlReader XmlReader, FontState initialFontState, FontState currentFontState, out List<Inline> inlines)
	{
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Expected Obj, but got Unknown
		inlines = new List<Inline>();
		if (!XmlReader.IsEmptyElement)
		{
			while (XmlReader.Read())
			{
				if (XmlReader.NodeType == XmlNodeType.EndElement)
				{
					string text = XmlReader.LocalName.ToUpperInvariant();
					if (text == RichTextXMLNames.Font.ToUpperInvariant())
					{
						currentFontState.FontFamilySource = initialFontState.FontFamilySource;
						currentFontState.FontSize = initialFontState.FontSize;
						currentFontState.Foreground = initialFontState.Foreground;
						continue;
					}
					if (text == RichTextXMLNames.Bold.ToUpperInvariant())
					{
						currentFontState.Bold = false;
						continue;
					}
					if (text == RichTextXMLNames.Italic.ToUpperInvariant())
					{
						currentFontState.Italic = false;
						continue;
					}
					if (text == RichTextXMLNames.Underline.ToUpperInvariant())
					{
						currentFontState.Underline = false;
						continue;
					}
					if (text == RichTextXMLNames.RTL.ToUpperInvariant() || text == RichTextXMLNames.LTR.ToUpperInvariant())
					{
						currentFontState.FlowDirection = initialFontState.FlowDirection;
						continue;
					}
					if (text == RichTextXMLNames.Paragraph.ToUpperInvariant() || text == RichTextXMLNames.A.ToUpperInvariant())
					{
						break;
					}
					throw new XmlException("unknown tag: " + XmlReader.Name + " expected: P, ACTIVITYCOPYPASTE, or A, or B,I,U,FONT");
				}
				if (XmlReader.NodeType == XmlNodeType.Text || XmlReader.NodeType == XmlNodeType.Whitespace || XmlReader.NodeType == XmlNodeType.SignificantWhitespace)
				{
					List<Inline> obj = inlines;
					Run val = new Run();
					val.Text = HttpUtility.HtmlDecode(XmlReader.Value);
					((TextElement)val).FontSize = currentFontState.FontSize;
					((TextElement)val).FontFamily = new FontFamily(currentFontState.FontFamilySource);
					((TextElement)val).FontWeight = (currentFontState.Bold ? FontWeights.Bold : FontWeights.Normal);
					((TextElement)val).FontStyle = (currentFontState.Italic ? FontStyles.Italic : FontStyles.Normal);
					((Inline)val).TextDecorations = (currentFontState.Underline ? TextDecorations.Underline : null);
					((TextElement)val).Foreground = (Brush)(object)ColorHelper.ConvertStringToSolidColorBrush(currentFontState.Foreground);
					val.FlowDirection = currentFontState.FlowDirection;
					obj.Add((Inline)(object)val);
					continue;
				}
				if (XmlReader.NodeType == XmlNodeType.Element)
				{
					string text2 = XmlReader.LocalName.ToUpperInvariant();
					if (text2 == RichTextXMLNames.Font.ToUpperInvariant())
					{
						if (!XmlReader.MoveToFirstAttribute())
						{
							continue;
						}
						do
						{
							string text3 = XmlReader.LocalName.ToUpperInvariant();
							if (text3 == RichTextXMLNames.Size.ToUpperInvariant())
							{
								if (double.TryParse(XmlReader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
								{
									currentFontState.FontSize = result;
								}
							}
							else if (text3 == RichTextXMLNames.Face.ToUpperInvariant())
							{
								string text4 = XmlReader.Value;
								if (text4 == "Portable User Interface")
								{
									text4 = "Verdana";
								}
								currentFontState.FontFamilySource = X3LanguageProvider.GetFontFamilyStringWithFallbacks(text4);
							}
							else if (text3 == RichTextXMLNames.Color.ToUpperInvariant())
							{
								currentFontState.Foreground = XmlReader.Value;
							}
						}
						while (XmlReader.MoveToNextAttribute());
						XmlReader.MoveToElement();
					}
					else if (text2 == RichTextXMLNames.Bold.ToUpperInvariant())
					{
						currentFontState.Bold = true;
					}
					else if (text2 == RichTextXMLNames.Italic.ToUpperInvariant())
					{
						currentFontState.Italic = true;
					}
					else if (text2 == RichTextXMLNames.Underline.ToUpperInvariant())
					{
						currentFontState.Underline = true;
					}
					else if (text2 == RichTextXMLNames.LTR.ToUpperInvariant())
					{
						currentFontState.FlowDirection = (FlowDirection)0;
					}
					else if (text2 == RichTextXMLNames.RTL.ToUpperInvariant())
					{
						currentFontState.FlowDirection = (FlowDirection)1;
					}
					else if (text2 == RichTextXMLNames.Br.ToUpperInvariant())
					{
						inlines.Add((Inline)new LineBreak());
					}
					else if (text2 == RichTextXMLNames.ButtonText.ToUpperInvariant())
					{
						if (!TryParseTextButton(XmlReader, out var button))
						{
							return false;
						}
						inlines.Add((Inline)(object)RichTextBoxHelper.MakeInlineUIContainerAdorner((FrameworkElement)(object)button));
					}
					else if (text2 == RichTextXMLNames.ButtonImage.ToUpperInvariant())
					{
						if (!TryParseImageButton(XmlReader, out var button2))
						{
							return false;
						}
						inlines.Add((Inline)(object)RichTextBoxHelper.MakeInlineUIContainerAdorner((FrameworkElement)(object)button2));
					}
					else if (text2 == RichTextXMLNames.Img.ToUpperInvariant())
					{
						if (!TryParseImage(XmlReader, out var image))
						{
							return false;
						}
						inlines.Add((Inline)(object)RichTextBoxHelper.MakeInlineUIContainerAdorner((FrameworkElement)(object)image));
					}
					else
					{
						if (!(text2 == RichTextXMLNames.A.ToUpperInvariant()))
						{
							return false;
						}
						if (!TryParseHyperlink(XmlReader, initialFontState, currentFontState, out var hyperlink))
						{
							return false;
						}
						inlines.Add((Inline)(object)hyperlink);
					}
					continue;
				}
				return false;
			}
		}
		return true;
	}

	private static bool TryParseTextButton(XmlReader XmlReader, out Button button)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		button = new Button();
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				string text = XmlReader.LocalName.ToUpperInvariant();
				if (text == RichTextXMLNames.Content.ToUpperInvariant())
				{
					((ContentControl)button).Content = XmlReader.Value;
				}
				else if (text == RichTextXMLNames.FontSize.ToUpperInvariant())
				{
					if (int.TryParse(XmlReader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
					{
						((Control)button).FontSize = result;
					}
				}
				else if (text == RichTextXMLNames.Width.ToUpperInvariant())
				{
					if (double.TryParse(XmlReader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
					{
						((FrameworkElement)button).Width = result2;
					}
				}
				else if (text == RichTextXMLNames.Height.ToUpperInvariant())
				{
					if (double.TryParse(XmlReader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result3))
					{
						((FrameworkElement)button).Height = result3;
					}
				}
				else if (text == RichTextXMLNames.Tag.ToUpperInvariant())
				{
					((FrameworkElement)button).Tag = XmlReader.Value;
				}
				else if (text == RichTextXMLNames.Action.ToUpperInvariant())
				{
					((FrameworkElement)button).Tag = XmlReader.Value;
				}
			}
			while (XmlReader.MoveToNextAttribute());
			XmlReader.MoveToElement();
		}
		return true;
	}

	private static bool TryParseImageButton(XmlReader XmlReader, out Button button)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		button = new Button();
		ScrollOverControl scrollOverControl = new ScrollOverControl();
		((ContentControl)button).Content = scrollOverControl;
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				string text = XmlReader.LocalName.ToUpperInvariant();
				if (text == RichTextXMLNames.Image.ToUpperInvariant())
				{
					string value = XmlReader.Value;
					Image val = new Image();
					((FrameworkElement)val).Tag = value;
					scrollOverControl.MainUIElement = (FrameworkElement)(object)val;
				}
				else if (text == RichTextXMLNames.ScrollOverImage.ToUpperInvariant())
				{
					string value2 = XmlReader.Value;
					Image val2 = new Image();
					((FrameworkElement)val2).Tag = value2;
					scrollOverControl.ScrollOverUIElement = (FrameworkElement)(object)val2;
				}
				else if (text == RichTextXMLNames.Width.ToUpperInvariant())
				{
					if (double.TryParse(XmlReader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
					{
						((FrameworkElement)button).Width = result;
					}
				}
				else if (text == RichTextXMLNames.Height.ToUpperInvariant())
				{
					if (double.TryParse(XmlReader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
					{
						((FrameworkElement)button).Height = result2;
					}
				}
				else if (text == RichTextXMLNames.Tag.ToUpperInvariant())
				{
					((FrameworkElement)button).Tag = XmlReader.Value;
				}
				else if (text == RichTextXMLNames.Action.ToUpperInvariant())
				{
					((FrameworkElement)button).Tag = XmlReader.Value;
				}
			}
			while (XmlReader.MoveToNextAttribute());
			XmlReader.MoveToElement();
		}
		return true;
	}

	private static bool TryParseImage(XmlReader XmlReader, out Image image)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		image = new Image();
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				string text = XmlReader.LocalName.ToUpperInvariant();
				double result2;
				if (text == RichTextXMLNames.Src.ToUpperInvariant())
				{
					string value = XmlReader.Value;
					((FrameworkElement)image).Tag = value;
				}
				else if (text == RichTextXMLNames.Width.ToUpperInvariant())
				{
					if (double.TryParse(XmlReader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
					{
						((FrameworkElement)image).Width = result;
					}
				}
				else if (text == RichTextXMLNames.Height.ToUpperInvariant() && double.TryParse(XmlReader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out result2))
				{
					((FrameworkElement)image).Height = result2;
				}
			}
			while (XmlReader.MoveToNextAttribute());
			XmlReader.MoveToElement();
		}
		return true;
	}

	private bool TryParseHyperlink(XmlReader XmlReader, FontState initialFontState, FontState currentFontState, out Hyperlink hyperlink)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected Obj, but got Unknown
		hyperlink = new Hyperlink();
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				if (XmlReader.LocalName.ToUpperInvariant() == RichTextXMLNames.Href.ToUpperInvariant())
				{
					hyperlink.CommandParameter = "OpenWebsite:" + XmlReader.Value;
				}
				else if (XmlReader.LocalName.ToUpperInvariant() == RichTextXMLNames.Action.ToUpperInvariant())
				{
					hyperlink.CommandParameter = XmlReader.Value;
				}
			}
			while (XmlReader.MoveToNextAttribute());
			XmlReader.MoveToElement();
		}
		if (!XmlReader.IsEmptyElement)
		{
			if (!TryParseInlineCollection(XmlReader, initialFontState, currentFontState, out var inlines))
			{
				return false;
			}
			foreach (Inline item in inlines)
			{
				((PresentationFrameworkCollection<Inline>)(object)((Span)hyperlink).Inlines).Add(item);
			}
		}
		return true;
	}
}
