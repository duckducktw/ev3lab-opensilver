using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleRichTextControlWrapper : UserControl
{


	public SimpleRichTextControl Control => (SimpleRichTextControl)(object)((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)[0];

	public SimpleRichTextControlWrapper(bool editMode)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		InitializeComponent();
		SimpleRichTextControl simpleRichTextControl = new SimpleRichTextControl();
		simpleRichTextControl.Initialize(2);
		simpleRichTextControl.SetMode(editMode);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Add((UIElement)(object)simpleRichTextControl);
		((FrameworkElement)this).Loaded += SimpleRichTextControlWrapper_Loaded;
	}

	private void SimpleRichTextControlWrapper_Loaded(object sender, RoutedEventArgs e)
	{
		Control.UpdateDataTableRichText();
	}

}
