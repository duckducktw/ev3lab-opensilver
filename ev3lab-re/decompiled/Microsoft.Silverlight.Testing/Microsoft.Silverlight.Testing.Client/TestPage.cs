using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Silverlight.Testing.Controls;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Client;

public partial class TestPage : UserControl, ITestPage
{
	public Microsoft.Silverlight.Testing.Controls.TreeView TreeView => resultsTreeView;

	public Panel TestPanel => (Panel)(object)TestStage;

	private UnitTestHarness _harness;

	private DataManager _model;

	private DispatcherTimer _startupTimer;

	private bool? _clipboardFeatureSupported = null;

















	public UnitTestHarness UnitTestHarness => _harness;


	public TestPage()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		InitializeComponent();
		unitTestFrameworkBuild.Text = UnitTestSystem.FrameworkFileVersion;
		DispatcherTimer val = new DispatcherTimer();
		val.Interval = TimeSpan.FromMilliseconds(10.0);
		_startupTimer = val;
		_startupTimer.Tick += StartupMonitor;
		_startupTimer.Start();
	}

	public TestPage(UnitTestHarness harness)
		: this()
	{
		harness.TestPage = this;
		_harness = harness;
	}

	private void StartupMonitor(object sender, EventArgs e)
	{
		if (_harness == null || _harness.Settings == null)
		{
			return;
		}
		_startupTimer.Stop();
		_startupTimer.Tick -= StartupMonitor;
		_startupTimer = null;
		if (Application.Current.IfApplicationHostSource() && Application.Current.Host.Source.Query != null && Application.Current.Host.Source.Query.Contains("test_run"))
		{
			StartTestRun();
			return;
		}
		TagEditor tagEditor;
		if (_harness.Settings == null)
		{
			tagEditor = new TagEditor();
		}
		else if (_harness.Settings.StartRunImmediately)
		{
			tagEditor = null;
		}
		else
		{
			tagEditor = ((_harness.Settings.SampleTags != null) ? new TagEditor(_harness.Settings.TagExpression, _harness.Settings.SampleTags) : new TagEditor(_harness.Settings.TagExpression));
		}
		if (tagEditor == null)
		{
			StartTestRun();
			return;
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)overlayGrid).Children).Add((UIElement)(object)tagEditor);
		((UIElement)overlayGrid).Visibility = (Visibility)0;
		tagEditor.Complete += OnTagExpressionSelected;
	}

	private void StartTestRun()
	{
		_model = DataManager.Create(_harness);
		_model.Hook();
		((FrameworkElement)this).DataContext = _model.Data;
		ScrollViewer sv = Microsoft.Silverlight.Testing.Controls.ItemsControlExtensions.GetScrollHost((ItemsControl)(object)resultsTreeView);
		_harness.TestClassStarting += (object x, TestClassStartingEventArgs xe) =>
		{
			if (resultsTreeView != null)
			{
				resultsTreeView.SelectItem(_model.GetClassModel(xe.TestClass));
			}
		};
		_harness.TestMethodStarting += (object x, TestMethodStartingEventArgs xe) =>
		{
			if (sv != null)
			{
				sv.ScrollToBottom();
			}
		};
		_harness.TestMethodCompleted += OnTestMethodCompleted;
		_harness.TestHarnessCompleted += OnTestHarnessCompleted;
		_harness.TestAssemblyStarting += OnTestAssemblyStarting;
		_harness.Run();
	}

	private void OnTestAssemblyStarting(object sender, TestAssemblyStartingEventArgs e)
	{
		ExpandCollapseTestStage(expand: true);
	}

	private void OnTestHarnessCompleted(object sender, TestHarnessCompletedEventArgs e)
	{
		ExpandCollapseTestStage(expand: false);
	}

	private void OnTestStageExpanderClick(object sender, EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		ExpandCollapseTestStage((int)((UIElement)TestStageBorder).Visibility == 1);
	}

	private void ExpandCollapseTestStage(bool expand)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		TestStageRowDefinition.Height = (GridLength)(expand ? new GridLength(3.0, (GridUnitType)2) : GridLength.Auto);
		((UIElement)TestStageBorder).Visibility = (!expand ? Visibility.Collapsed : Visibility.Visible);
		TestStageExpander.Angle = ((!expand) ? 180 : 0);
	}

	private void OnTestMethodCompleted(object sender, TestMethodCompletedEventArgs e)
	{
		ScenarioResult result = e.Result;
		if (result.Result != TestOutcome.Passed)
		{
			_model.GetMethodModel(e.Result.TestMethod, _model.GetClassModel(e.Result.TestClass));
		}
	}

	protected virtual void OnTagExpressionSelected(object sender, TagExpressionEventArgs e)
	{
		if (sender is TagEditor tagEditor)
		{
			tagEditor.Complete -= OnTagExpressionSelected;
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)overlayGrid).Children).Clear();
		((UIElement)overlayGrid).Visibility = (Visibility)1;
		if (_harness == null)
		{
			return;
		}
		if (e != null && _harness.Settings != null)
		{
			_harness.Settings.TagExpression = e.TagExpression;
			if (!string.IsNullOrEmpty(e.TagExpression))
			{
				Notifications notifications = Notifications;
				Notification notification = new Notification
				{
					Title = "Tag Expression in Use"
				};
				((ContentControl)notification).Content = e.TagExpression;
				notifications.AddNotification(notification);
			}
		}
		StartTestRun();
	}

	private void OnResultNavigationClick(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Button val = (Button)sender;
		string text = (string)((FrameworkElement)val).Tag;
		TestMethodData testMethodData = (TestMethodData)((FrameworkElement)val).DataContext;
		TestMethodData testMethodData2 = null;
		testMethodData2 = text switch
		{
			"Previous" => testMethodData.PreviousResult, 
			"PreviousFailure" => testMethodData.PreviousFailingResult, 
			"NextFailure" => testMethodData.NextFailingResult, 
			"Next" => testMethodData.NextResult, 
			_ => throw new InvalidOperationException(), 
		};
		if (testMethodData2 != null)
		{
			resultsTreeView.SelectItem(testMethodData2);
		}
	}

	protected virtual void OnInstallClick(object sender, EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Application.Current.InstallState != 2)
		{
			Application.Current.Install();
		}
	}

	protected virtual void OnClipboardButtonClick(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Button val = (Button)sender;
		string text = (string)((FrameworkElement)val).Tag;
		string clipboardText = string.Empty;
		switch (text)
		{
		case "CopyAllChecked":
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (KeyValuePair<object, Microsoft.Silverlight.Testing.Controls.TreeViewItem> checkedItemsAndContainer in resultsTreeView.GetCheckedItemsAndContainers())
			{
				if (checkedItemsAndContainer.Key is TestMethodData testMethodData)
				{
					stringBuilder.AppendLine(testMethodData.GetResultReport());
					num++;
				}
			}
			if (num == 0)
			{
				stringBuilder.AppendLine("There were no checked results.");
				clipboardText = stringBuilder.ToString();
				break;
			}
			clipboardText = "There were " + num + " results checked." + Environment.NewLine + Environment.NewLine + stringBuilder.ToString();
			break;
		}
		case "CopyResults":
			if (resultsTreeView.SelectedItem is IProvideResultReports provideResultReports)
			{
				clipboardText = provideResultReports.GetResultReport();
			}
			break;
		default:
			ClipboardContents.Text = string.Empty;
			((UIElement)ClipboardHelperGrid).Visibility = (Visibility)1;
			return;
		}
		SetClipboardText(clipboardText);
	}

	private void OnPlayPauseClick(object sender, RoutedEventArgs e)
	{
		_harness.IsDispatcherRunning = !_harness.IsDispatcherRunning;
	}

	private void SetClipboardText(string text)
	{
		if (!_clipboardFeatureSupported.HasValue)
		{
			_clipboardFeatureSupported = ClipboardHelper.IsClipboardFeatureSupported;
		}
		bool flag = true;
		if (_clipboardFeatureSupported == true)
		{
			try
			{
				ClipboardHelper.SetText(text);
				flag = false;
			}
			catch (SecurityException)
			{
				flag = true;
			}
		}
		if (flag)
		{
			ClipboardContents.Text = text;
			((UIElement)ClipboardHelperGrid).Visibility = (Visibility)0;
			ClipboardContents.SelectAll();
			((Control)ClipboardContents).Focus();
		}
	}

}
