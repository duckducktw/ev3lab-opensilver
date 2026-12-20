using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.GuidedHelpFramework.ViewModel;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class SlideViewNavigation : UserControl
{


	public GuidedHelpViewModel ViewModel => (GuidedHelpViewModel)((FrameworkElement)this).DataContext;

	public SlideViewNavigation()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += SlideViewNavigation_Loaded;
	}

	private void SlideViewNavigation_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= SlideViewNavigation_Loaded;
	}

	private void Previous_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.GoToPreviousSlide();
	}

	private void Next_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.GoToNextSlide();
	}

	private void Student_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.TeacherMode = false;
	}

	private void Teacher_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.TeacherMode = true;
	}

	private void SlideIndexTextBox_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			((Control)_focusableButton).Focus();
		}
	}

}
