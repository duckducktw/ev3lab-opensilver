using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.Shell.Restricted;

public partial class DocumentNameEditorVisual : Grid
{
	private X3ThinTextBox _text;

	internal X3ThinTextBox ThinTextBox => _text;





	public DocumentNameEditorVisual(TextBlock source, string initialText)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		X3ThinTextBox x3ThinTextBox = new X3ThinTextBox();
		((Control)x3ThinTextBox).Background = (Brush)(object)Brushes.Transparent;
		((Control)x3ThinTextBox).Foreground = (Brush)(object)Brushes.Transparent;
		((Control)x3ThinTextBox).BorderThickness = new Thickness(0.0);
		_text = x3ThinTextBox;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_stackPanel).Children).Add((UIElement)(object)_text);
		Initialize(source, initialText);
	}

	internal void Initialize(TextBlock source, string initialText)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		((TextBox)_text).Text = initialText;
		((TextBox)_text).TextAlignment = source.TextAlignment;
		((TextBox)_text).TextWrapping = source.TextWrapping;
		((Control)_text).Padding = source.Padding;
		Binding val = new Binding("FontSize");
		val.Source = source;
		((FrameworkElement)_text).SetBinding(Control.FontSizeProperty, val);
		Binding val2 = new Binding("FontFamily");
		val2.Source = source;
		((FrameworkElement)_text).SetBinding(Control.FontFamilyProperty, val2);
		Binding val3 = new Binding("FontStretch");
		val3.Source = source;
		((FrameworkElement)_text).SetBinding(Control.FontStretchProperty, val3);
		Binding val4 = new Binding("FontStyle");
		val4.Source = source;
		((FrameworkElement)_text).SetBinding(Control.FontStyleProperty, val4);
		Binding val5 = new Binding("FontWeight");
		val5.Source = source;
		((FrameworkElement)_text).SetBinding(Control.FontWeightProperty, val5);
	}

}
