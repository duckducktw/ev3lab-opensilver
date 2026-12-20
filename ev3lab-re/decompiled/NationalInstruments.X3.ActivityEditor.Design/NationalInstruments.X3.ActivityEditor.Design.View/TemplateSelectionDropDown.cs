using System;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class TemplateSelectionDropDown : UserControl
{


	[Import]
	public MEFAndSerializationHelper MEFAndSerializationHelper { get; set; }

	[ImportMany]
	public ObservableCollection<ITemplateContainer> LargeContainerList { get; set; }

	public GuidedHelpViewModel ViewModel => ((FrameworkElement)this).DataContext as GuidedHelpViewModel;

	public TemplateSelectionDropDown()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += TemplateSelectionDropDown_FirstLoaded;
	}

	private void TemplateSelectionDropDown_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= TemplateSelectionDropDown_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			((ItemsControl)_templateListBox).ItemsSource = LargeContainerList;
			((Selector)_templateListBox).SelectionChanged += _templateListBox_SelectionChanged;
		}
	}

	public void Show()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		((Selector)_templateListBox).SelectedIndex = -1;
		((UIElement)this).Visibility = (Visibility)0;
		UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_CloseDropDown), true);
	}

	public void Hide()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		((UIElement)this).Visibility = (Visibility)1;
		UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_CloseDropDown));
	}

	private void OnAnyLeftClick_CloseDropDown(object sender, MouseButtonEventArgs e)
	{
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		UIElement visualAboveTarget = PlatformSupport.GetVisualAboveTarget((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		if (visualAboveTarget != null && !((DependencyObject)(object)this).IsAncestorOf((DependencyObject)(object)visualAboveTarget))
		{
			Hide();
		}
	}

	private void _templateListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count <= 0)
		{
			return;
		}
		Slide slide = new Slide();
		slide.SlideProperties.GuidedHelpSize = GuidedHelpSize.Large;
		TemplateData templateData = ((AbstractContainer)e.AddedItems[0]).CreateTemplate(MEFAndSerializationHelper);
		if (templateData != null)
		{
			slide.TemplateData = templateData;
			if (!ViewModel.TeacherMode)
			{
				AddTeacherSlide(slide);
			}
			ViewModel.InsertSlide(slide);
			Hide();
		}
	}

	private void AddTeacherSlide(Slide slide)
	{
		Slide slide2 = new Slide();
		slide2.SlideProperties.GuidedHelpSize = GuidedHelpSize.Large;
		TemplateData mEFObject = MEFAndSerializationHelper.GetMEFObject<TemplateData>("Full");
		mEFObject.InitializeParts();
		slide2.TemplateData = mEFObject;
		slide.ChildrenSlides.Add(slide2);
	}

}
