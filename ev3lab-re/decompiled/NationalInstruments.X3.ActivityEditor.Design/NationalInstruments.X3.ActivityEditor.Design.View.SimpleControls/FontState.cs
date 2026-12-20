using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

internal class FontState
{
	public double FontSize { get; set; }

	public string FontFamilySource { get; set; }

	public string Foreground { get; set; }

	public bool Bold { get; set; }

	public bool Italic { get; set; }

	public bool Underline { get; set; }

	public FlowDirection FlowDirection
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FontState(FontState fs)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		FontSize = fs.FontSize;
		FontFamilySource = fs.FontFamilySource;
		Foreground = fs.Foreground;
		Bold = fs.Bold;
		Italic = fs.Italic;
		Underline = fs.Underline;
		FlowDirection = fs.FlowDirection;
	}

	public FontState(X3LanguageProvider x3LanguageProvider)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		FontSize = 12.0;
		FontFamilySource = x3LanguageProvider.GetFontFamilyStringWithFallbacks("Verdana");
		Color black = Colors.Black;
		Foreground = black.ToString((IFormatProvider)CultureInfo.InvariantCulture);
		Bold = false;
		Italic = false;
		Underline = false;
		FlowDirection = x3LanguageProvider.FlowDirection;
	}

	public static bool operator !=(FontState x, FontState y)
	{
		return !(x == y);
	}

	public static bool operator ==(FontState x, FontState y)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (object.ReferenceEquals(x, y))
		{
			return true;
		}
		if ((object)x == null || (object)y == null)
		{
			return false;
		}
		if (x.FontSize == y.FontSize && x.FontFamilySource == y.FontFamilySource && x.Foreground == y.Foreground && x.Bold == y.Bold && x.Italic == y.Italic && x.Underline == y.Underline && x.FlowDirection == y.FlowDirection)
		{
			return true;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		return this == obj as FontState;
	}

	public bool Equals(FontState rhs)
	{
		return this == rhs;
	}

	public override int GetHashCode()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		int num = 17;
		num = num * 11 + FontSize.GetHashCode();
		num = num * 11 + FontFamilySource.GetHashCode();
		num = num * 11 + Foreground.GetHashCode();
		num = num * 11 + Bold.GetHashCode();
		num = num * 11 + Italic.GetHashCode();
		num = num * 11 + Underline.GetHashCode();
		return num * 11 + ((object)FlowDirection).GetHashCode();
	}

	internal static FontState CreateFontState(X3LanguageProvider x3LanguageProvider, Inline inline)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		FontState fontState = new FontState(x3LanguageProvider);
		fontState.FontSize = ((TextElement)inline).FontSize;
		if (((TextElement)inline).FontFamily != null)
		{
			fontState.FontFamilySource = ((TextElement)inline).FontFamily.Source;
		}
		if (((TextElement)inline).Foreground is SolidColorBrush)
		{
			Color color = ((SolidColorBrush)((TextElement)inline).Foreground).Color;
			fontState.Foreground = color.ToString((IFormatProvider)CultureInfo.InvariantCulture);
		}
		_ = ((TextElement)inline).FontWeight;
		fontState.Bold = ((TextElement)inline).FontWeight == FontWeights.Bold;
		_ = ((TextElement)inline).FontStyle;
		fontState.Italic = ((TextElement)inline).FontStyle == FontStyles.Italic;
		if (inline.TextDecorations != null)
		{
			fontState.Underline = inline.TextDecorations == TextDecorations.Underline;
		}
		if (inline is Run)
		{
			fontState.FlowDirection = ((Run)inline).FlowDirection;
		}
		return fontState;
	}

	internal static FontState CreateFontState(X3LanguageProvider x3LanguageProvider, RichTextBox RichTextBox)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		FontState fontState = new FontState(x3LanguageProvider);
		fontState.FontSize = ((Control)RichTextBox).FontSize;
		if (((Control)RichTextBox).FontFamily != null)
		{
			fontState.FontFamilySource = ((Control)RichTextBox).FontFamily.Source;
		}
		if (((Control)RichTextBox).Foreground is SolidColorBrush)
		{
			Color color = ((SolidColorBrush)((Control)RichTextBox).Foreground).Color;
			fontState.Foreground = color.ToString((IFormatProvider)CultureInfo.InvariantCulture);
		}
		_ = ((Control)RichTextBox).FontWeight;
		fontState.Bold = ((Control)RichTextBox).FontWeight == FontWeights.Bold;
		_ = ((Control)RichTextBox).FontStyle;
		fontState.Italic = ((Control)RichTextBox).FontStyle == FontStyles.Italic;
		fontState.Underline = false;
		X3Log.DebugLog.Assert(x3LanguageProvider.FlowDirection == ((FrameworkElement)RichTextBox).FlowDirection, "Flow directions don't match?!?!");
		fontState.FlowDirection = ((FrameworkElement)RichTextBox).FlowDirection;
		return fontState;
	}
}
