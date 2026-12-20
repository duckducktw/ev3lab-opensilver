using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO.IsolatedStorage;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;

namespace Microsoft.Silverlight.Testing.Client;

public partial class TagEditor : UserControl
{
	private const string TagHistoryKey = "TagHistory";

	private const string TagLastRunHistoryKey = "TagUsedLastRun";

	private const int SecondsToWait = 5;

	private bool _lastRunUsedExpressions;










	private DispatcherTimer Timer { get; set; }

	private int SecondsWaited { get; set; }

	private List<string> TagHistory { get; set; }

	public event EventHandler<TagExpressionEventArgs> Complete;

	public TagEditor(string initialTagExpression, IList<string> sampleTags)
		: this(initialTagExpression)
	{
		if (sampleTags == null || sampleTags.Count <= 0)
		{
			return;
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)SampleTags).Children).Clear();
		foreach (string sampleTag in sampleTags)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)SampleTags).Children).Add((UIElement)(object)CreateTagButton(sampleTag));
		}
	}

	public TagEditor(string initialTagExpression)
		: this()
	{
		if (!string.IsNullOrEmpty(initialTagExpression))
		{
			txtTag.Text = initialTagExpression;
		}
	}

	public TagEditor()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		RoutedEventHandler val = null;
		
		InitializeComponent();
		if (!IsolatedStorageSettings.ApplicationSettings.TryGetValue<bool>("TagUsedLastRun", out _lastRunUsedExpressions))
		{
			_lastRunUsedExpressions = false;
		}
		if (val == null)
		{
			val = (object x, RoutedEventArgs xe) =>
			{
				Button val2 = (_lastRunUsedExpressions ? runTestsButton : CancelButton);
				((Control)val2).Focus();
			};
		}
		((FrameworkElement)this).Loaded += val;
		((Control)CancelButton).FontWeight = (_lastRunUsedExpressions ? FontWeights.Normal : FontWeights.Bold);
		((Control)runTestsButton).FontWeight = (_lastRunUsedExpressions ? FontWeights.Bold : FontWeights.Normal);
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
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)pnlHistory).Children).Add((UIElement)(object)CreateTagButton(TagHistory[num]));
			}
		}
		txtTime.Text = 5.ToString(CultureInfo.InvariantCulture);
		SecondsWaited = 0;
		Timer = new DispatcherTimer();
		Timer.Tick += OnTimerTick;
		Timer.Interval = new TimeSpan(0, 0, 1);
		Timer.Start();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if ((int)e.Key == 8)
		{
			OnCancelClicked(this, new RoutedEventArgs());
		}
		if ((int)e.Key == 3)
		{
			if (_lastRunUsedExpressions)
			{
				OnRunClicked(this, new RoutedEventArgs());
			}
			else
			{
				OnCancelClicked(this, new RoutedEventArgs());
			}
		}
		base.OnKeyDown(e);
	}

	protected virtual void OnComplete(TagExpressionEventArgs e)
	{
		IsolatedStorageSettings.ApplicationSettings["TagUsedLastRun"] = _lastRunUsedExpressions;
		Complete?.Invoke(this, e);
	}

	private Button CreateTagButton(string content)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		Button val = new Button();
		((ContentControl)val).Content = content;
		object obj = ((FrameworkElement)pnlEditor).Resources[(object)"TagButton"];
		((FrameworkElement)val).Style = (Style)((obj is Style) ? obj : null);
		Button val2 = val;
		((ButtonBase)val2).Click += OnTagButtonClicked;
		return val2;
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
			if (!_lastRunUsedExpressions)
			{
				txtTag.Text = string.Empty;
			}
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
			_lastRunUsedExpressions = true;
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
		_lastRunUsedExpressions = false;
		StopTimer();
		OnComplete(new TagExpressionEventArgs(null));
	}

}
