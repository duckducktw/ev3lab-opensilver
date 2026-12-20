using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.X3VI.Design.View;

[Export]
[PartMetadata("ForRootCatalog", null)]
public class X3ThemeLoader
{
	[Import]
	public X3LanguageProvider X3LanguageProvider { get; set; }

	public void LoadTheme(bool wingdings)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected Obj, but got Unknown
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Expected Obj, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Invalid comparison between Unknown and I4
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Expected Obj, but got Unknown
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Expected Obj, but got Unknown
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Expected Obj, but got Unknown
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Expected Obj, but got Unknown
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Expected Obj, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected Obj, but got Unknown
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected Obj, but got Unknown
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Expected Obj, but got Unknown
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Expected Obj, but got Unknown
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Expected Obj, but got Unknown
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Expected Obj, but got Unknown
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Expected Obj, but got Unknown
		if ((int)X3LanguageProvider.FlowDirection == 1)
		{
			Application.Current.Resources.Add("ApplicationFlowDirection", (object)(FlowDirection)1);
			Application.Current.Resources.Add("ApplicationFlowAlignment", (object)(HorizontalAlignment)2);
			Application.Current.Resources.Add("ApplicationFlowAlignmentInverse", (object)(HorizontalAlignment)0);
			Application.Current.Resources.Add("ApplicationComboBoxPadding", (object)new Thickness(14.0, 2.0, 6.0, 2.0));
			Application.Current.Resources.Add("ApplicationComboBoxPadding2", (object)new Thickness(14.0, 0.0, 6.0, 0.0));
			Application.Current.Resources.Add("ApplicationComboBoxPadding3", (object)new Thickness(14.0, 1.0, 6.0, 1.0));
		}
		else
		{
			Application.Current.Resources.Add("ApplicationFlowDirection", (object)(FlowDirection)0);
			Application.Current.Resources.Add("ApplicationFlowAlignment", (object)(HorizontalAlignment)0);
			Application.Current.Resources.Add("ApplicationFlowAlignmentInverse", (object)(HorizontalAlignment)2);
			Application.Current.Resources.Add("ApplicationComboBoxPadding", (object)new Thickness(6.0, 2.0, 14.0, 2.0));
			Application.Current.Resources.Add("ApplicationComboBoxPadding2", (object)new Thickness(6.0, 0.0, 14.0, 0.0));
			Application.Current.Resources.Add("ApplicationComboBoxPadding3", (object)new Thickness(6.0, 1.0, 14.0, 1.0));
		}
		ResourceDictionary val = ResourceHelpers.LoadDictionary(typeof(X3ThemeLoader).Assembly, "View/Themes/ShellChrome.xaml");
		Application.Current.Resources.MergedDictionaries.Add(val);
		ResourceDictionary val2 = ResourceHelpers.LoadDictionary(typeof(X3ThemeLoader).Assembly, "View/Themes/X3Theme.xaml");
		string primaryFontFamilyString = "Verdana";
		string primaryFontFamilyString2 = "Arial";
		if (wingdings)
		{
			primaryFontFamilyString = "Wingdings";
			primaryFontFamilyString2 = "Wingdings";
		}
		string fontFamilyStringWithFallbacks = X3LanguageProvider.GetFontFamilyStringWithFallbacks(primaryFontFamilyString);
		string fontFamilyStringWithFallbacks2 = X3LanguageProvider.GetFontFamilyStringWithFallbacks(primaryFontFamilyString2);
		((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)"BaseStyle"]).Setters).Add((SetterBase)new Setter(Control.FontFamilyProperty, (object)new FontFamily(fontFamilyStringWithFallbacks)));
		if ((int)X3LanguageProvider.FlowDirection == 1)
		{
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(TextBlock)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)1));
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(TextBox)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)1));
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(RichTextBlock)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)1));
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(RichTextBox)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)1));
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(ToolTip)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)1));
		}
		else
		{
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(TextBlock)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)0));
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(TextBox)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)0));
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(RichTextBlock)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)0));
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(RichTextBox)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)0));
			((PresentationFrameworkCollection<SetterBase>)(object)((Style)val2[(object)typeof(ToolTip)]).Setters).Add((SetterBase)new Setter(FrameworkElement.FlowDirectionProperty, (object)(FlowDirection)0));
		}
		Application.Current.Resources.MergedDictionaries.Add(val2);
		Application.Current.Resources.Add("ApplicationFontFamily", (object)new FontFamily(fontFamilyStringWithFallbacks));
		Application.Current.Resources.Add("GraphCursorsFontFamily", (object)new FontFamily(fontFamilyStringWithFallbacks2));
	}
}
