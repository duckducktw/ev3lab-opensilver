using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_BubbleCanvas", Type = typeof(Canvas))]
[DefaultProperty("BubbleCount")]
public class Bubbles : Control
{
	private const int MaxBubbles = 64;

	private const double StoppedOpacity = 0.1;

	private const double RunningOpacity = 0.6;

	private const double DefaultBubbleSize = 10.0;

	private const string DefaultName = "Bubble";

	private const int GrowTime = 500;

	private const int MaxRiseTime = 2000;

	private const int PopTime = 200;

	public static readonly DependencyProperty BubbleCountProperty;

	public static readonly DependencyProperty BubbleSizeProperty;

	public static readonly DependencyProperty BubbleGrowTimeProperty;

	public static readonly DependencyProperty BubbleRiseTimeProperty;

	public static readonly DependencyProperty DisplayBubblesProperty;

	public static readonly DependencyProperty BubbleBrushProperty;

	private IWeakEventListener<DispatcherTimer> _privateBackingFieldForProperty_DispatcherTimerTickListener;

	private Canvas _privateBackingFieldForProperty_BubbleCanvas;

	private Random _randObj = new Random(3145256);

	private int _bubbleCount;

	private Ellipse[] _bubbles;

	private Storyboard[] _storyboards;

	private static int _nextBubbleValue;

	private DispatcherTimer _oneTime;

	[Category("Value")]
	public int BubbleCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleCountProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public double BubbleSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BubbleSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleSizeProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public int BubbleGrowTime
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleGrowTimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleGrowTimeProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public int BubbleRiseTime
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleRiseTimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleRiseTimeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public bool DisplayBubbles
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(DisplayBubblesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DisplayBubblesProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush BubbleBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BubbleBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleBrushProperty, (object)value);
		}
	}

	private IWeakEventListener<DispatcherTimer> DispatcherTimerTickListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DispatcherTimerTickListener, null))
			{
				DispatcherTimerTickListener = WeakEvent.CreateDispatcherTimerTickListener(BubbleStart);
			}
			return _privateBackingFieldForProperty_DispatcherTimerTickListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<DispatcherTimer>>.Default.Equals(_privateBackingFieldForProperty_DispatcherTimerTickListener, value))
			{
				_privateBackingFieldForProperty_DispatcherTimerTickListener = value;
			}
		}
	}

	private Canvas BubbleCanvas => _privateBackingFieldForProperty_BubbleCanvas;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Bubbles()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		BubbleCountProperty = DependencyProperty.Register("BubbleCount", typeof(int), typeof(Bubbles), new PropertyMetadata((object)10, (PropertyChangedCallback)BubbleCountChangedShim));
		BubbleSizeProperty = DependencyProperty.Register("BubbleSize", typeof(double), typeof(Bubbles), new PropertyMetadata((object)10.0, (PropertyChangedCallback)BubbleSizeChangedShim));
		BubbleGrowTimeProperty = DependencyProperty.Register("BubbleGrowTime", typeof(int), typeof(Bubbles), new PropertyMetadata((object)500, (PropertyChangedCallback)BubbleGrowTimeChangedShim));
		BubbleRiseTimeProperty = DependencyProperty.Register("BubbleRiseTime", typeof(int), typeof(Bubbles), new PropertyMetadata((object)2000, (PropertyChangedCallback)BubbleRiseTimeChangedShim));
		DisplayBubblesProperty = DependencyProperty.Register("DisplayBubbles", typeof(bool), typeof(Bubbles), new PropertyMetadata((object)true, (PropertyChangedCallback)DisplayBubblesChangedShim));
		BubbleBrushProperty = DependencyProperty.Register("BubbleBrush", typeof(Brush), typeof(Bubbles), new PropertyMetadata((object)null, (PropertyChangedCallback)BubbleBrushChangedShim));
	}

	public Bubbles()
	{
		base.DefaultStyleKey = typeof(Bubbles);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Canvas bubbleCanvas = BubbleCanvas;
		DependencyObject templateChild = base.GetTemplateChild("PART_BubbleCanvas");
		_privateBackingFieldForProperty_BubbleCanvas = (Canvas)(object)((templateChild is Canvas) ? templateChild : null);
		InitializeBubbleCanvas(bubbleCanvas, BubbleCanvas);
		InitializeTemplateParts();
	}

	private static void BubbleCountChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Bubbles bubbles = (Bubbles)(object)d;
		object newValue = e.NewValue;
		object obj = BubbleCountCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)bubbles).SetValue(BubbleCountProperty, obj);
		}
		else
		{
			bubbles.OnBubbleCountChanged((int)e.OldValue, (int)e.NewValue);
		}
	}

	private static void BubbleSizeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Bubbles bubbles = (Bubbles)(object)d;
		object newValue = e.NewValue;
		object obj = BubbleSizeCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)bubbles).SetValue(BubbleSizeProperty, obj);
		}
		else
		{
			bubbles.OnBubbleSizeChanged();
		}
	}

	private static void BubbleGrowTimeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Bubbles bubbles = (Bubbles)(object)d;
		object newValue = e.NewValue;
		object obj = BubbleGrowTimeCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)bubbles).SetValue(BubbleGrowTimeProperty, obj);
		}
		else
		{
			bubbles.OnBubbleGrowTimeChanged();
		}
	}

	private static void BubbleRiseTimeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Bubbles bubbles = (Bubbles)(object)d;
		object newValue = e.NewValue;
		object obj = BubbleRiseTimeCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)bubbles).SetValue(BubbleRiseTimeProperty, obj);
		}
		else
		{
			bubbles.OnBubbleRiseTimeChanged();
		}
	}

	private static void DisplayBubblesChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Bubbles bubbles = (Bubbles)(object)d;
		bubbles.OnDisplayBubblesChanged();
	}

	private static void BubbleBrushChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Bubbles bubbles = (Bubbles)(object)d;
		e.OldValue.SafeSubpropertyChanged(bubbles.BubbleBrushSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(bubbles.BubbleBrushSubpropertyChanged_SL, subscribe: true);
		bubbles.OnBubbleBrushChanged();
	}

	private void BubbleBrushSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnBubbleBrushChanged();
	}

	private void InitializeInstance()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += Bubbles_Loaded;
		((FrameworkElement)this).Unloaded += Bubbles_Unloaded;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeBubbleCanvas(Canvas oldBubbleCanvas, Canvas newBubbleCanvas)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		if (oldBubbleCanvas != null)
		{
			((FrameworkElement)oldBubbleCanvas).SizeChanged -= Bubbles_SizeChanged;
		}
		if (newBubbleCanvas != null)
		{
			((FrameworkElement)newBubbleCanvas).SizeChanged += Bubbles_SizeChanged;
		}
	}

	private void InitializeTemplateParts()
	{
		OnDisplayBubblesChanged();
		OnBubbleCountChanged(0, BubbleCount);
	}

	public void OnDisplayBubblesChanged()
	{
		if (DisplayBubbles)
		{
			StartBubbles();
		}
		else if (_storyboards != null && _storyboards.Length > 0)
		{
			StopBubbles();
		}
		if (BubbleCanvas != null)
		{
			if (!DisplayBubbles)
			{
				((UIElement)BubbleCanvas).Opacity = 0.1;
			}
			else
			{
				((UIElement)BubbleCanvas).Opacity = 0.6;
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldValue", Justification = "Called from generated code")]
	public void OnBubbleCountChanged(int oldValue, int newValue)
	{
		_bubbleCount = newValue;
		if (_bubbleCount > 64)
		{
			_bubbleCount = 64;
		}
		if (_bubbleCount < 0)
		{
			_bubbleCount = 0;
		}
		if (BubbleCanvas != null && DisplayBubbles)
		{
			if (_bubbleCount == 0)
			{
				((UIElement)BubbleCanvas).Opacity = 0.1;
			}
			else
			{
				((UIElement)BubbleCanvas).Opacity = 0.6;
			}
			RestartBubbles();
		}
	}

	public void OnBubbleSizeChanged()
	{
		if (DisplayBubbles)
		{
			RestartBubbles();
		}
	}

	public void OnBubbleBrushChanged()
	{
		if (DisplayBubbles)
		{
			RestartBubbles();
		}
	}

	public void OnBubbleGrowTimeChanged()
	{
		if (DisplayBubbles)
		{
			RestartBubbles();
		}
	}

	public void OnBubbleRiseTimeChanged()
	{
		if (DisplayBubbles)
		{
			RestartBubbles();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "WPF Only")]
	public void OnBubblePopTimeChanged()
	{
	}

	private void Bubbles_Loaded(object sender, RoutedEventArgs e)
	{
		RestartBubbles();
	}

	private void Bubbles_Unloaded(object sender, RoutedEventArgs e)
	{
		StopBubblesTimer();
		StopBubbles();
	}

	private void BubbleStart(object sender, EventArgs e)
	{
		if (StopBubblesTimer())
		{
			if (_storyboards != null && _storyboards.Length > 0)
			{
				StopBubbles();
			}
			StartBubbles();
		}
	}

	private void Bubbles_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		RestartBubbles();
		if (BubbleCanvas != null)
		{
			RectangleGeometry val = new RectangleGeometry();
			Size newSize = e.NewSize;
			double width = newSize.Width;
			Size newSize2 = e.NewSize;
			val.Rect = new Rect(0.0, 0.0, width, newSize2.Height);
			((UIElement)BubbleCanvas).Clip = (Geometry)(object)val;
		}
	}

	private Ellipse CreateBubble(double x)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Ellipse val = new Ellipse();
		((FrameworkElement)val).Name = "Bubble" + _nextBubbleValue++;
		((UIElement)val).Visibility = (Visibility)1;
		double width = (((FrameworkElement)val).Height = BubbleSize);
		((FrameworkElement)val).Width = width;
		((Shape)val).Fill = BubbleBrush;
		if (BubbleCanvas != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)BubbleCanvas).Children).Add((UIElement)(object)val);
			if (x < ((FrameworkElement)val).Width / 2.0)
			{
				x = ((FrameworkElement)val).Width / 2.0;
			}
			if (x > ((FrameworkElement)BubbleCanvas).ActualWidth - ((FrameworkElement)val).Width)
			{
				x = ((FrameworkElement)BubbleCanvas).ActualWidth - ((FrameworkElement)val).Width;
			}
		}
		Canvas.SetLeft((UIElement)(object)val, x);
		Canvas.SetTop((UIElement)(object)val, 0.0);
		return val;
	}

	private Storyboard AnimateBubble(Ellipse bubble, double y)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected Obj, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected Obj, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		if (BubbleCanvas == null || ((FrameworkElement)BubbleCanvas).ActualHeight == 0.0)
		{
			return null;
		}
		if (y > ((FrameworkElement)BubbleCanvas).ActualHeight - ((FrameworkElement)bubble).Width)
		{
			y -= ((FrameworkElement)bubble).Width;
		}
		if (y < 0.0)
		{
			y = 0.0;
		}
		TransformGroup val = null;
		Storyboard val2 = new Storyboard();
		val = (TransformGroup)(object)(((UIElement)bubble).RenderTransform = (Transform)new TransformGroup());
		ScaleTransform val4 = new ScaleTransform();
		val4.CenterX = ((FrameworkElement)bubble).Width / 2.0;
		val4.CenterY = ((FrameworkElement)bubble).Height / 2.0;
		val4.ScaleX = 1.0;
		val4.ScaleY = 1.0;
		((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val4);
		DoubleAnimation val5 = new DoubleAnimation();
		val5.From = 0.0;
		val5.To = 1.0;
		((Timeline)val5).Duration = new TimeSpan(0, 0, 0, 0, BubbleGrowTime);
		((PresentationFrameworkCollection<Timeline>)(object)val2.Children).Add((Timeline)(object)val5);
		Storyboard.SetTarget((Timeline)(object)val5, (DependencyObject)(object)bubble);
		Storyboard.SetTargetProperty((Timeline)(object)val5, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleX)", new object[0]));
		DoubleAnimation val6 = new DoubleAnimation();
		val6.From = 0.0;
		val6.To = 1.0;
		((Timeline)val6).Duration = new TimeSpan(0, 0, 0, 0, BubbleGrowTime);
		((PresentationFrameworkCollection<Timeline>)(object)val2.Children).Add((Timeline)(object)val6);
		Storyboard.SetTarget((Timeline)(object)val6, (DependencyObject)(object)bubble);
		Storyboard.SetTargetProperty((Timeline)(object)val6, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleY)", new object[0]));
		TranslateTransform val7 = new TranslateTransform();
		((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val7);
		int milliseconds = (int)((double)BubbleRiseTime * y / ((FrameworkElement)BubbleCanvas).ActualHeight);
		DoubleAnimation val8 = new DoubleAnimation();
		val8.From = y;
		val8.To = 0.0;
		((Timeline)val8).Duration = new TimeSpan(0, 0, 0, 0, milliseconds);
		((PresentationFrameworkCollection<Timeline>)(object)val2.Children).Add((Timeline)(object)val8);
		Storyboard.SetTarget((Timeline)(object)val8, (DependencyObject)(object)bubble);
		Storyboard.SetTargetProperty((Timeline)(object)val8, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform.Y)", new object[0]));
		((Timeline)val2).RepeatBehavior = RepeatBehavior.Forever;
		((Timeline)val2).AutoReverse = false;
		((UIElement)bubble).Visibility = (Visibility)0;
		val2.Begin();
		return val2;
	}

	private void StartBubbles()
	{
		if (_bubbleCount != 0 && BubbleCanvas != null && DisplayBubbles)
		{
			_randObj = new Random(Environment.TickCount);
			_bubbles = new Ellipse[_bubbleCount];
			for (int i = 0; i < _bubbleCount; i++)
			{
				_bubbles[i] = CreateBubble(((FrameworkElement)BubbleCanvas).ActualWidth * _randObj.NextDouble());
			}
			_storyboards = new Storyboard[_bubbleCount];
			for (int j = 0; j < _bubbleCount; j++)
			{
				_storyboards[j] = AnimateBubble(_bubbles[j], ((FrameworkElement)BubbleCanvas).ActualHeight * _randObj.NextDouble());
			}
		}
	}

	private void StopBubbles()
	{
		if (_storyboards == null || BubbleCanvas == null)
		{
			return;
		}
		int num = _storyboards.Length;
		for (int i = 0; i < num; i++)
		{
			if (_storyboards[i] != null)
			{
				_storyboards[i].Stop();
			}
			((UIElement)_bubbles[i]).Visibility = (Visibility)1;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)BubbleCanvas).Children).Remove((UIElement)(object)_bubbles[i]);
		}
		_storyboards = null;
	}

	private void RestartBubbles()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		if (_bubbleCount != 0 && _oneTime == null)
		{
			_oneTime = new DispatcherTimer();
			_oneTime.Interval = TimeSpan.FromSeconds(1.0);
			DispatcherTimerTickListener.Add(_oneTime);
			_oneTime.Start();
		}
	}

	private bool StopBubblesTimer()
	{
		if (_oneTime != null)
		{
			_oneTime.Stop();
			DispatcherTimerTickListener.Remove(_oneTime);
			_oneTime = null;
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sender", Justification = "Required parameters for callback")]
	private static object BubbleCountCoerce(DependencyObject sender, object value)
	{
		int num = (int)value;
		if (num < 0)
		{
			num = 0;
		}
		else if (num > 64)
		{
			num = 64;
		}
		return num;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sender", Justification = "Required parameters for callback")]
	private static object BubbleSizeCoerce(DependencyObject sender, object value)
	{
		double num = (double)value;
		if (num < 0.0)
		{
			num = 0.0;
		}
		return num;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sender", Justification = "Required parameters for callback")]
	private static object BubbleRiseTimeCoerce(DependencyObject sender, object value)
	{
		int num = (int)value;
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sender", Justification = "Required parameters for callback")]
	private static object BubbleGrowTimeCoerce(DependencyObject sender, object value)
	{
		int num = (int)value;
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sender", Justification = "Required parameters for callback")]
	private static object BubblePopTimeCoerce(DependencyObject sender, object value)
	{
		int num = (int)value;
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}
}
