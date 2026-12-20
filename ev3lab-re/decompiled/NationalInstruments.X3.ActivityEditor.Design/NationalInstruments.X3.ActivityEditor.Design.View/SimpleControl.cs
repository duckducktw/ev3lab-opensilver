using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class SimpleControl : UserControl
{
	private bool _editMode;

	private string _uniqueID;

	private GuidedHelpSize _guidedHelpSize;

	public static readonly DependencyProperty SimpleControlUniqueIDProperty = DependencyProperty.Register("SimpleControlUniqueID", typeof(string), typeof(SimpleControl), new PropertyMetadata((object)null, (PropertyChangedCallback)OnUpdateTemplate));

	public static readonly DependencyProperty GuidedHelpSizeProperty = DependencyProperty.Register("GuidedHelpSize", typeof(GuidedHelpSize), typeof(SimpleControl), new PropertyMetadata((object)GuidedHelpSize.Large, (PropertyChangedCallback)OnGuidedHelpSizeChanged));




	public double LargeTemplateWidth { get; set; }

	public double LargeTemplateHeight { get; set; }

	public int TemplateDataIndex { get; set; }

	[Import]
	public MEFAndSerializationHelper MEFAndSerializationHelper { get; set; }

	public string SimpleControlUniqueID
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(SimpleControlUniqueIDProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SimpleControlUniqueIDProperty, (object)value);
		}
	}

	public GuidedHelpSize GuidedHelpSize
	{
		get
		{
			return (GuidedHelpSize)((DependencyObject)this).GetValue(GuidedHelpSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GuidedHelpSizeProperty, (object)value);
		}
	}

	public static void OnUpdateTemplate(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SimpleControl simpleControl = (SimpleControl)(object)dependencyObject;
		simpleControl.UpdateTemplate(dependencyObject, e);
	}

	public void UpdateTemplate(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)this).DataContext == null)
		{
			return;
		}
		_editMode = false;
		if (VisualTreeWalker.FindAncestorOrSelfDataContextOfType<FakeViewModelForThumbnail>((FrameworkElement)(object)this) != null)
		{
			_editMode = true;
		}
		else
		{
			ActivityEditorSlideView activityEditorSlideView = VisualTreeWalker.FindAncestorOfType<ActivityEditorSlideView>((DependencyObject)(object)this);
			if (activityEditorSlideView != null)
			{
				_editMode = true;
			}
		}
		if (e.OldValue == e.NewValue)
		{
			return;
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)ControlGrid).Children).Clear();
		if (!(e.NewValue is string))
		{
			return;
		}
		_uniqueID = (string)e.NewValue;
		if (MEFAndSerializationHelper == null)
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				return;
			}
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
		FrameworkElement val = (FrameworkElement)MEFAndSerializationHelper.GetMEFObject<ISimpleControl>(_uniqueID);
		if (val == null)
		{
			return;
		}
		if (_uniqueID != "Empty" && _uniqueID != "RichTextTitle" && ((PresentationFrameworkCollection<UIElement>)(object)((Panel)ControlGrid).Children).Count == 0 && ((UserControl)val).Content is Grid)
		{
			IMediaSimpleData mediaSimpleData = ((Slide)((FrameworkElement)this).DataContext).TemplateData.TemplateParts[TemplateDataIndex] as IMediaSimpleData;
			if (_editMode || (mediaSimpleData != null && mediaSimpleData.CreatedByMediaControl && mediaSimpleData.UserEditable))
			{
				RevertToEmptyOrMediaControlButton revertToEmptyOrMediaControlButton = new RevertToEmptyOrMediaControlButton();
				((FrameworkElement)revertToEmptyOrMediaControlButton).HorizontalAlignment = (HorizontalAlignment)Application.Current.Resources[(object)"ApplicationFlowAlignmentInverse"];
				((FrameworkElement)revertToEmptyOrMediaControlButton).VerticalAlignment = (VerticalAlignment)0;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)(Grid)((UserControl)val).Content).Children).Add((UIElement)(object)revertToEmptyOrMediaControlButton);
			}
		}
		val.SetBinding(FrameworkElement.DataContextProperty, new Binding("TemplateData.TemplateParts[" + TemplateDataIndex + "]"));
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)ControlGrid).Children).Add((UIElement)(object)val);
		((ISimpleControl)val).SetMode(_editMode);
		RefreshViewbox();
	}

	public static void OnGuidedHelpSizeChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		SimpleControl simpleControl = (SimpleControl)(object)dependencyObject;
		simpleControl._guidedHelpSize = (GuidedHelpSize)e.NewValue;
		simpleControl.RefreshViewbox();
	}

	private void RefreshViewbox()
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		if (!_editMode && _guidedHelpSize == GuidedHelpSize.Full && (_uniqueID == "RichText" || _uniqueID == "RichTextTitle"))
		{
			if (!(((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)[0] is Viewbox))
			{
				Grid val = (Grid)((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)[0];
				((FrameworkElement)val).Width = LargeTemplateWidth;
				((FrameworkElement)val).Height = LargeTemplateHeight;
				((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
				((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)0;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Clear();
				Viewbox val2 = new Viewbox();
				val2.Child = (UIElement)(object)val;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Add((UIElement)(object)val2);
			}
			X3Log.DebugLog.Assert(((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)[0] is Viewbox && ((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Count == 1, "Warning: ! LayoutRoot.Children[0] is Viewbox && LayoutRoot.Children.Count == 1");
		}
		else if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)[0] is Viewbox)
		{
			Viewbox val3 = (Viewbox)((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)[0];
			Grid val4 = (Grid)val3.Child;
			((FrameworkElement)val4).Width = double.NaN;
			((FrameworkElement)val4).Height = double.NaN;
			((FrameworkElement)val4).HorizontalAlignment = (HorizontalAlignment)3;
			((FrameworkElement)val4).VerticalAlignment = (VerticalAlignment)3;
			val3.Child = null;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Clear();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Add((UIElement)(object)val4);
		}
	}

	public SimpleControl()
	{
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	static SimpleControl()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
	}
}
