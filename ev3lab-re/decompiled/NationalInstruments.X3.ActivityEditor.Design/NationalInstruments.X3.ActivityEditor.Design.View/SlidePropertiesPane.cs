using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class SlidePropertiesPane : UserControl, IPartImportsSatisfiedNotification
{
	private OnSlideChangedChildWindow _onSlideChangedChildWindow;

	public static readonly DependencyProperty CurrentSlideProperty = DependencyProperty.Register("CurrentSlide", typeof(Slide), typeof(SlidePropertiesPane), new PropertyMetadata((PropertyChangedCallback)CurrentSlideChanged));





	[ImportMany]
	public List<IOnSlideChange> OnSlideChangeCommands { get; set; }

	public SlidePropertiesPane()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SetBinding(CurrentSlideProperty, new Binding("CurrentSlide"));
		((FrameworkElement)this).Loaded += SlidePropertiesPane_FirstLoaded;
	}

	private void SlidePropertiesPane_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= SlidePropertiesPane_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	public void OnImportsSatisfied()
	{
		_onSlideChangedChildWindow = new OnSlideChangedChildWindow(OnSlideChangeCommands);
		_onSlideChangedChildWindow.OnSlideChangeChangedEvent += _onSlideChangedChildWindow_OnSlideChangeChangedEvent;
	}

	private static void CurrentSlideChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SlidePropertiesPane slidePropertiesPane = (SlidePropertiesPane)(object)d;
		if (!(e.NewValue is Slide slide))
		{
			((UIElement)slidePropertiesPane.LayoutRoot).Opacity = 0.0;
			return;
		}
		((UIElement)slidePropertiesPane.LayoutRoot).Opacity = 1.0;
		switch (slide.SlideProperties.GuidedHelpSize)
		{
		case GuidedHelpSize.Large:
			((Selector)slidePropertiesPane._sizeComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)slidePropertiesPane._sizeComboBox).Items).Where((object a) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return (string)((FrameworkElement)(ComboBoxItem)a).Tag == "Large";
			}).Single();
			break;
		case GuidedHelpSize.SmallHorizontal:
			((Selector)slidePropertiesPane._sizeComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)slidePropertiesPane._sizeComboBox).Items).Where((object a) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return (string)((FrameworkElement)(ComboBoxItem)a).Tag == "SmallHorizontal";
			}).Single();
			break;
		case GuidedHelpSize.SmallVertical:
			((Selector)slidePropertiesPane._sizeComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)slidePropertiesPane._sizeComboBox).Items).Where((object a) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return (string)((FrameworkElement)(ComboBoxItem)a).Tag == "SmallVertical";
			}).Single();
			break;
		case GuidedHelpSize.Full:
			((Selector)slidePropertiesPane._sizeComboBox).SelectedItem = ((IEnumerable<object>)((ItemsControl)slidePropertiesPane._sizeComboBox).Items).Where((object a) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return (string)((FrameworkElement)(ComboBoxItem)a).Tag == "Full";
			}).Single();
			break;
		}
	}

	private void _onSlideChangedChildWindow_OnSlideChangeChangedEvent(object sender, OnSlideChangeChangedEventArgs e)
	{
		if (!e.Canceled && ((FrameworkElement)this).DataContext is GuidedHelpViewModel guidedHelpViewModel)
		{
			guidedHelpViewModel.CurrentSlide.SlideProperties.OnSlideChangedCommand = e.Action;
		}
	}

	private void OnSlideChanged_Click(object sender, RoutedEventArgs e)
	{
		if (((FrameworkElement)this).DataContext is GuidedHelpViewModel guidedHelpViewModel && _onSlideChangedChildWindow != null)
		{
			_onSlideChangedChildWindow.Show();
			_onSlideChangedChildWindow.SetupInputs(guidedHelpViewModel.CurrentSlide.SlideProperties.OnSlideChangedCommand);
		}
	}

	private void SizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (e.AddedItems.Count == 1 && ((FrameworkElement)this).DataContext is GuidedHelpViewModel guidedHelpViewModel)
		{
			guidedHelpViewModel.CurrentSlide.SlideProperties.GuidedHelpSize = (GuidedHelpSize)Enum.Parse(typeof(GuidedHelpSize), (string)((FrameworkElement)(ComboBoxItem)e.AddedItems[0]).Tag, ignoreCase: true);
		}
	}

	[DebuggerNonUserCode]
	static SlidePropertiesPane()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
