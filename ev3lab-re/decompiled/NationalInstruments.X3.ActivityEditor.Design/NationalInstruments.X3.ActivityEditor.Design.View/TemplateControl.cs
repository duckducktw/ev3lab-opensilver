using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class TemplateControl : UserControl
{
	public static readonly DependencyProperty TemplateUniqueIDProperty = DependencyProperty.Register("TemplateUniqueID", typeof(string), typeof(TemplateControl), new PropertyMetadata((object)null, (PropertyChangedCallback)UpdateTemplate));



	[Import]
	public MEFAndSerializationHelper MEFAndSerializationHelper { get; set; }

	public string TemplateUniqueID
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TemplateUniqueIDProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TemplateUniqueIDProperty, (object)value);
		}
	}

	public static void UpdateTemplate(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		TemplateControl templateControl = (TemplateControl)(object)d;
		if (e.OldValue == e.NewValue)
		{
			return;
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)templateControl.LayoutRoot).Children).Clear();
		if (!(e.NewValue is string))
		{
			return;
		}
		if (templateControl.MEFAndSerializationHelper == null)
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)templateControl))
			{
				return;
			}
			DocumentEditSite.GetEditSite((DependencyObject)(object)templateControl).Host.CompositionContainer.SatisfyImportsOnce(templateControl);
		}
		ITemplateLayoutControl mEFObject = templateControl.MEFAndSerializationHelper.GetMEFObject<ITemplateLayoutControl>((string)e.NewValue);
		if (mEFObject != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)templateControl.LayoutRoot).Children).Add((UIElement)(UserControl)mEFObject);
		}
	}

	public TemplateControl()
	{
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	static TemplateControl()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
	}
}
