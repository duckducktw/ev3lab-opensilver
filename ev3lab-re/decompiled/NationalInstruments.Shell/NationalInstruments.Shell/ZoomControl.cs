using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.Shell;

public partial class ZoomControl : UserControl, INotifyPropertyChanged
{
	private const int ZoomDelayMilliseconds = 150;

	public static readonly DependencyProperty ZoomValueProperty = DependencyProperty.Register("ZoomValue", typeof(double), typeof(ZoomControl), new PropertyMetadata((PropertyChangedCallback)OnZoomChanged));

	private DispatcherTimer _zoomOutTimer;

	private DispatcherTimer _zoomInTimer;

	public static readonly DependencyProperty ZoomEnabledProperty = DependencyProperty.Register("ZoomEnabled", typeof(bool), typeof(ZoomControl), new PropertyMetadata((object)true, (PropertyChangedCallback)ZoomEnabledChanged));


	public double ZoomValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ZoomValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ZoomValueProperty, (object)value);
			Notify("ZoomValue");
		}
	}

	public bool ZoomEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ZoomEnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ZoomEnabledProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void InitializeZoomTimers()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		_zoomOutTimer = new DispatcherTimer();
		_zoomOutTimer.Interval = new TimeSpan(0, 0, 0, 0, 150);
		_zoomOutTimer.Tick += HandleZoomOut;
		_zoomInTimer = new DispatcherTimer();
		_zoomInTimer.Interval = new TimeSpan(0, 0, 0, 0, 150);
		_zoomInTimer.Tick += HandleZoomIn;
	}

	private static void OnZoomChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ZoomControl zoomControl = (ZoomControl)(object)d;
		zoomControl.Notify("ZoomValue");
	}

	private void On100Percent(object sender, RoutedEventArgs e)
	{
		ZoomValue = 1.0;
	}

	private void HandleZoomInMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		HandleZoomIn(null, null);
		_zoomInTimer.Start();
	}

	private void HandleZoomInMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		_zoomInTimer.Stop();
	}

	private void HandleZoomOutMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		HandleZoomOut(null, null);
		_zoomOutTimer.Start();
	}

	private void HandleZoomOutMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		_zoomOutTimer.Stop();
	}

	private void HandleZoomIn(object sender, EventArgs e)
	{
		double zoomValue = ZoomValue;
		zoomValue *= ((sender == null) ? 1.1 : 1.08);
		if (zoomValue > 10.0)
		{
			zoomValue = 10.0;
		}
		ZoomValue = zoomValue;
	}

	private void HandleZoomOut(object sender, EventArgs e)
	{
		double zoomValue = ZoomValue;
		zoomValue *= ((sender == null) ? 0.9 : 0.93);
		if (zoomValue < 0.1)
		{
			zoomValue = 0.1;
		}
		ZoomValue = zoomValue;
	}

	private void Notify(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChangedEventArgs e = new PropertyChangedEventArgs(name);
			PropertyChanged(this, e);
		}
	}

	public ZoomControl()
	{
		InitializeZoomTimers();
		InitializeComponent();
		((BindingHelper)((FrameworkElement)(object)this).FindResource("ZoomBinding")).Value = this;
	}

	private static void ZoomEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((ZoomControl)(object)d).UpdateIsEnabled((bool)e.NewValue);
	}

	private void UpdateIsEnabled(bool isEnabled)
	{
		((Control)this).IsEnabled = isEnabled;
	}

	private void HandleZoomOutMouseLeave(object sender, MouseEventArgs e)
	{
		_zoomOutTimer.Stop();
	}

	private void HandleZoomInMouseLeave(object sender, MouseEventArgs e)
	{
		_zoomInTimer.Stop();
	}

	[DebuggerNonUserCode]
	static ZoomControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
	}
}
