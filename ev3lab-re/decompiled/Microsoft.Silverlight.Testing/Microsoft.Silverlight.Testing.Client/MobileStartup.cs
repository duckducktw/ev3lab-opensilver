using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO.IsolatedStorage;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace Microsoft.Silverlight.Testing.Client;

public partial class MobileStartup : UserControl
{
	private const string TagHistoryKey = "TagHistory";

	private const int SecondsToWait = 5;










	private DispatcherTimer Timer { get; set; }

	private int SecondsWaited { get; set; }

	private List<string> TagHistory { get; set; }

	public event EventHandler<TagExpressionEventArgs> Complete;

	public MobileStartup(string initialTagExpression)
		: this()
	{
		if (!string.IsNullOrEmpty(initialTagExpression))
		{
			txtTag.Text = initialTagExpression;
		}
	}

	public MobileStartup()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		RoutedEventHandler val = null;
		
		InitializeComponent();
		((ButtonBase)TouchToEnterText).Click += OnTouchToEnterTextClick;
		if (val == null)
		{
			val = (object x, RoutedEventArgs xe) =>
			{
				((Control)runTestsButton).Focus();
			};
		}
		((FrameworkElement)this).Loaded += val;
		unitTestFrameworkBuild.Text = UnitTestSystem.FrameworkFileVersion;
		List<string> tagHistory = default;
		IsolatedStorageSettings.ApplicationSettings.TryGetValue<List<string>>("TagHistory", out tagHistory);
		TagHistory = tagHistory;
		if (TagHistory == null)
		{
			TagHistory = new List<string>();
		}
		txtTag.Text = ((TagHistory.Count > 0) ? TagHistory[0] : "All");
		if (TagHistory.Count <= 0)
		{
			((UIElement)pnlHistory).Visibility = (Visibility)1;
		}
		else
		{
			for (int num = 0; num < TagHistory.Count; num++)
			{
				Button val2 = new Button();
				((ContentControl)val2).Content = TagHistory[num];
				object obj = ((FrameworkElement)pnlEditor).Resources[(object)"TagButton"];
				((FrameworkElement)val2).Style = (Style)((obj is Style) ? obj : null);
				Button val3 = val2;
				((ButtonBase)val3).Click += OnTagButtonClicked;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)pnlHistory).Children).Add((UIElement)(object)val3);
			}
		}
		txtTime.Text = 5.ToString(CultureInfo.InvariantCulture);
		SecondsWaited = -1;
		Timer = new DispatcherTimer();
		Timer.Tick += OnTimerTick;
		Timer.Interval = new TimeSpan(0, 0, 1);
		Timer.Start();
	}

	protected virtual void OnComplete(TagExpressionEventArgs e)
	{
		Complete?.Invoke(this, e);
	}

	private void OnTouchToEnterTextClick(object sender, RoutedEventArgs e)
	{
		((UIElement)txtTag).Visibility = (Visibility)0;
		((UIElement)TouchToEnterText).Visibility = (Visibility)1;
	}

	private void OnTagButtonClicked(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		if (val != null)
		{
			string text = ((ContentControl)val).Content as string;
			if (!string.IsNullOrEmpty(text))
			{
				txtTag.Text = text;
				((Control)txtTag).Focus();
			}
		}
	}

	private void OnTagTouched(object sender, RoutedEventArgs e)
	{
		StopTimer();
	}

	private void OnRunClicked(object sender, RoutedEventArgs e)
	{
		StopTimer();
		RunTests();
	}

	private void OnTimerTick(object sender, EventArgs e)
	{
		SecondsWaited++;
		txtTime.Text = (5 - SecondsWaited).ToString(CultureInfo.InvariantCulture);
		if (SecondsWaited >= 5)
		{
			StopTimer();
			RunTests();
		}
	}

	public void StopTimer()
	{
		Timer.Stop();
		((UIElement)pnlAutoRun).Visibility = (Visibility)1;
	}

	private void RunTests()
	{
		string text = txtTag.Text;
		if (!string.IsNullOrEmpty(text))
		{
			TagHistory.Remove(text);
			TagHistory.Insert(0, text);
			while (TagHistory.Count > 5)
			{
				TagHistory.RemoveAt(5);
			}
			IsolatedStorageSettings.ApplicationSettings["TagHistory"] = TagHistory;
		}
		OnComplete(new TagExpressionEventArgs(text));
	}

	private void OnCancelClicked(object sender, RoutedEventArgs e)
	{
		txtTag.Text = string.Empty;
		StopTimer();
		OnComplete(new TagExpressionEventArgs(null));
	}

}
