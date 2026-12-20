using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.ViewModel;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class ActivityEditorAddDeleteBar : UserControl
{


	public ActivityEditorAddDeleteBar()
	{
		InitializeComponent();
	}

	private void _deleteButton_Click(object sender, RoutedEventArgs e)
	{
		((GuidedHelpViewModel)((FrameworkElement)this).DataContext).DeleteCurrentSlide();
	}

	private void _moveUpButton_Click(object sender, RoutedEventArgs e)
	{
		((GuidedHelpViewModel)((FrameworkElement)this).DataContext).MoveCurrentSlidePrevious();
	}

	private void _moveDownButton_Click(object sender, RoutedEventArgs e)
	{
		((GuidedHelpViewModel)((FrameworkElement)this).DataContext).MoveCurrentSlideNext();
	}

}
