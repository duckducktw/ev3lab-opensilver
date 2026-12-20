using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.Core;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class CasePickerView : UserControl
{
	private DependencyPropertyWithDynamicSourceListener _horizontalOffsetListener;

	private DependencyPropertyWithDynamicSourceListener _viewportWidthListener;

	private DependencyPropertyWithDynamicSourceListener _extentWidthListener;






	public CasePickerViewModel ViewModel => ((FrameworkElement)this).DataContext as CasePickerViewModel;

	private double ScrollButtonDelta => _scrollViewer.ViewportWidth / 2.0;

	public CasePickerView()
	{
		InitializeComponent();
		DependencyProperty horizontalOffsetProperty = ScrollViewer.HorizontalOffsetProperty;
		ScrollViewer scrollViewer = _scrollViewer;
		Action changeAction = () =>
		{
			Refresh();
		};
		_horizontalOffsetListener = new DependencyPropertyWithDynamicSourceListener(horizontalOffsetProperty, (DependencyObject)(object)scrollViewer, changeAction);
		_viewportWidthListener = new DependencyPropertyWithDynamicSourceListener(ScrollViewer.ViewportWidthProperty, (DependencyObject)(object)_scrollViewer, () =>
		{
			Refresh();
		});
		_extentWidthListener = new DependencyPropertyWithDynamicSourceListener(ScrollViewer.ExtentWidthProperty, (DependencyObject)(object)_scrollViewer, () =>
		{
			Refresh();
		});
		Refresh();
	}

	private void Refresh()
	{
		((UIElement)_scrollLeftArrow).Visibility = (_scrollViewer.HorizontalOffset == 0.0 ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)_scrollRightArrow).Visibility = (!(_scrollViewer.HorizontalOffset + _scrollViewer.ViewportWidth < _scrollViewer.ExtentWidth) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void AddButton_Activate(object sender, ActivateEventArgs e)
	{
		ViewModel.AddDiagram();
	}

	private void _scrollLeftArrow_Activate(object sender, ActivateEventArgs e)
	{
		_scrollViewer.ScrollToHorizontalOffset(_scrollViewer.HorizontalOffset - ScrollButtonDelta);
	}

	private void _scrollRightArrow_Activate(object sender, ActivateEventArgs e)
	{
		_scrollViewer.ScrollToHorizontalOffset(_scrollViewer.HorizontalOffset + ScrollButtonDelta);
	}

}
