using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Client;

public partial class MobileTestPage : UserControl, ITestPage, IMobileTestPage
{
	public Panel TestPanel => (Panel)(object)TestStage;

	private SlideManager _slides;

	private UnitTestHarness _harness;

	private DispatcherTimer _delayedInitializationTimer;

	private DataManager _model;












	public UnitTestHarness UnitTestHarness => _harness;

	public MobileTestPage()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		_slides = new SlideManager();
		DispatcherTimer val = new DispatcherTimer();
		val.Interval = TimeSpan.FromMilliseconds(10.0);
		_delayedInitializationTimer = val;
		_delayedInitializationTimer.Tick += OnDelayedInitializationTick;
		_delayedInitializationTimer.Start();
	}

	public MobileTestPage(UnitTestHarness harness)
		: this()
	{
		harness.TestPage = this;
		_harness = harness;
	}

	private void OnDelayedInitializationTick(object sender, EventArgs e)
	{
		if (_harness != null && _harness.Settings != null)
		{
			_delayedInitializationTimer.Stop();
			_delayedInitializationTimer.Tick -= OnDelayedInitializationTick;
			_delayedInitializationTimer = null;
			if (Application.Current != null && Application.Current.Host != null && Application.Current.Host.Source != null && Application.Current.Host.Source.Query != null && Application.Current.Host.Source.Query.Contains("test_run"))
			{
				StartTestRun();
				return;
			}
			MobileStartup mobileStartup = ((_harness.Settings == null) ? new MobileStartup() : new MobileStartup(_harness.Settings.TagExpression));
			CreateAndInsertSlide("Tag Expressions", mobileStartup);
			mobileStartup.Complete += OnTagExpressionSelected;
		}
	}

	private Slide CreateAndInsertSlide(string header, object content)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		Slide slide = new Slide();
		((ContentControl)slide).Content = content;
		ContentControl val = new ContentControl();
		val.Content = header;
		((FrameworkElement)val).Style = (Style)((FrameworkElement)this).Resources[(object)"TextHeaderContent"];
		slide.Header = val;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)Slides).Children).Add((UIElement)(object)slide);
		_slides.InsertFirst(slide);
		return slide;
	}

	protected virtual void OnTagExpressionSelected(object sender, TagExpressionEventArgs e)
	{
		if (sender is TagEditor tagEditor)
		{
			tagEditor.Complete -= OnTagExpressionSelected;
		}
		if (_harness != null)
		{
			if (e != null && _harness.Settings != null)
			{
				_harness.Settings.TagExpression = e.TagExpression;
			}
			StartTestRun();
		}
	}

	private void StartTestRun()
	{
		if (!(((FrameworkElement)this).DataContext is TestRunData))
		{
			_model = DataManager.Create(_harness);
			_model.Hook();
			((FrameworkElement)this).DataContext = _model.Data;
			_slides.Add(SlideTestsRunning);
			_slides.MoveTo(SlideTestsRunning);
			_harness.TestHarnessCompleted += OnTestHarnessCompleted;
		}
		_harness.Run();
		((UIElement)RunOverview).Visibility = (Visibility)0;
	}

	private void OnTestHarnessCompleted(object sender, TestHarnessCompletedEventArgs e)
	{
		_slides.Add(SlideTestAssemblies);
		_slides.MoveTo(SlideTestAssemblies);
		_slides.Add(SlideTestClasses);
		_slides.Add(SlideTestMethods);
		_slides.Add(SlideTestMethodDetails);
		if (_model.Data.TestAssemblies.Count > 0)
		{
			((FrameworkElement)SlideTestClasses).DataContext = _model.Data.TestAssemblies[0];
			if (_model.Data.TestAssemblies.Count == 1)
			{
				_slides.MoveTo(SlideTestClasses);
			}
		}
	}

	private void OnMoveBackToTestAssembliesClick(object sender, RoutedEventArgs e)
	{
		_slides.MoveTo(SlideTestAssemblies);
	}

	private void OnMoveBackToTestClassesClick(object sender, RoutedEventArgs e)
	{
		_slides.MoveTo(SlideTestClasses);
	}

	private void OnMoveBackToTestMethodsClick(object sender, RoutedEventArgs e)
	{
		_slides.MoveTo(SlideTestMethods);
	}

	private void OnTestAssemblySelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ListBox val = (ListBox)sender;
		object selectedItem = ((Selector)val).SelectedItem;
		if (selectedItem != null)
		{
			((Selector)val).SelectedItem = null;
			((FrameworkElement)SlideTestClasses).DataContext = selectedItem;
			_slides.MoveTo(SlideTestClasses);
		}
	}

	private void OnTestClassSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ListBox val = (ListBox)sender;
		object selectedItem = ((Selector)val).SelectedItem;
		if (selectedItem != null)
		{
			((Selector)val).SelectedItem = null;
			((FrameworkElement)SlideTestMethods).DataContext = selectedItem;
			_slides.MoveTo(SlideTestMethods);
		}
	}

	private void OnTestMethodsSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ListBox val = (ListBox)sender;
		object selectedItem = ((Selector)val).SelectedItem;
		if (selectedItem != null)
		{
			((Selector)val).SelectedItem = null;
			((FrameworkElement)SlideTestMethodDetails).DataContext = selectedItem;
			_slides.MoveTo(SlideTestMethodDetails);
		}
	}

	public bool NavigateBack()
	{
		if (_slides.Current != SlideTestAssemblies)
		{
			if (_slides.Current == SlideTestMethodDetails)
			{
				_slides.MoveTo(SlideTestMethods);
			}
			else if (_slides.Current == SlideTestMethods)
			{
				_slides.MoveTo(SlideTestClasses);
			}
			else if (_slides.Current == SlideTestClasses)
			{
				_slides.MoveTo(SlideTestAssemblies);
			}
			else
			{
				_slides.Previous();
			}
			return true;
		}
		return false;
	}

}
