using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.PluginInterfaces.View;

public partial class VideoControlInternal : UserControl
{
	private VideoControl _videoControlParent;

	private bool _hasOverlayImage;

	private bool _hasVideo;

	private ImageBrush _imageBrush;

	private VideoBrush _videoBrush;

	private Stream _videoStream;

	private bool _resetAtEnd;

	private DispatcherTimer _videoSliderUpdateTimer;

	private DispatcherTimer _dispatcherTimerForDebugging;

	private DispatcherTimer _hideVideoControlsTimer;

	private TimeSpan _mouseOverTimeSpan = new TimeSpan(0, 0, 0, 2, 500);

	private TimeSpan _mouseLeaveTimeSpan = new TimeSpan(0, 0, 0, 1, 0);

	private bool _ignoreLoaded;

	private bool _ignoreUnloaded;

	public static readonly DependencyProperty DisplayDebuggingInfoProperty = DependencyProperty.Register("DisplayDebuggingInfo", typeof(bool), typeof(VideoControlInternal), new PropertyMetadata((object)false, (PropertyChangedCallback)DisplayDebuggingInfoChanged));

	private bool _clicking;

	private bool _settingVideoSource;

	private object _queueingVideoLock = new object();

	private bool _queuedSet;

	private Stream _queuedVideoStream;

	private byte[] _queuedOverlayImage;

	private bool _startPlayingOnOpened;

	private bool _inFullScreen;

	private MouseEventArgs _lastControlsEventArgs;














	private Grid VideoControlLayoutRoot => _videoControlParent.LayoutRoot;

	private MediaElement MediaElement => _videoControlParent.MediaElement;

	public bool DisplayDebuggingInfo
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(DisplayDebuggingInfoProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DisplayDebuggingInfoProperty, (object)value);
		}
	}

	public event EventHandler<MediaElementStateEventArgs> PlayerStateChanged;

	public event EventHandler<EventArgs> VideoOpenedOrFailed;

	public VideoControlInternal(VideoControl videoControl)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected Obj, but got Unknown
		_videoControlParent = videoControl;
		_videoSliderUpdateTimer = new DispatcherTimer();
		_videoSliderUpdateTimer.Interval = new TimeSpan(0, 0, 0, 0, 35);
		_videoSliderUpdateTimer.Tick += _videoSliderUpdateTimer_Tick;
		_dispatcherTimerForDebugging = new DispatcherTimer();
		_dispatcherTimerForDebugging.Interval = new TimeSpan(0, 0, 0, 0, 100);
		_dispatcherTimerForDebugging.Tick += _dispatcherTimerForDebugging_Tick;
		_hideVideoControlsTimer = new DispatcherTimer();
		_hideVideoControlsTimer.Interval = _mouseLeaveTimeSpan;
		_hideVideoControlsTimer.Tick += _hideVideoControlsTimer_Tick;
		InitializeComponent();
		_totalTimeTextBlock.Text = "0:00";
		((UIElement)_totalTimeTextBlock).Opacity = 0.0;
		_videoBrush = new VideoBrush();
		((TileBrush)_videoBrush).Stretch = (Stretch)2;
		_videoBrush.SetSource(MediaElement);
		_hasVideo = false;
		_imageBrush = null;
		_hasOverlayImage = false;
		MediaElement.AutoPlay = false;
		MediaElement.CurrentStateChanged += _videoPlayer_CurrentStateChanged;
		_volumeSlider.ClickMoved += _volumeSlider_ClickMoved;
		_volumeSlider.ThumbDragCompleted += _volumeSlider_ThumbDragCompleted;
		((RangeBase)_volumeSlider).Minimum = 0.0;
		((RangeBase)_volumeSlider).Maximum = 1.0;
		((RangeBase)_volumeSlider).SmallChange = 0.1;
		((RangeBase)_volumeSlider).LargeChange = 0.1;
		((RangeBase)_volumeSlider).Value = MediaElement.Volume;
		_videoSlider.ThumbDragCompleted += _videoSlider_ThumbDragCompleted;
		_videoSlider.ClickMoved += _videoSlider_ClickMoved;
		((FrameworkElement)this).Loaded += VideoControlInternal_Loaded;
		((FrameworkElement)this).Unloaded += VideoControlInternal_Unloaded;
	}

	private void VideoControlInternal_Loaded(object sender, RoutedEventArgs e)
	{
		if (_ignoreLoaded)
		{
			_ignoreLoaded = false;
		}
		else if (_hasOverlayImage)
		{
			((Panel)_videoGrid).Background = (Brush)(object)_imageBrush;
		}
		else if (_hasVideo && _videoStream != null)
		{
			SetVideoSource(_videoStream);
			((Panel)_videoGrid).Background = (Brush)(object)_videoBrush;
		}
	}

	private void VideoControlInternal_Unloaded(object sender, RoutedEventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		if (_settingVideoSource)
		{
			_settingVideoSource = false;
			MediaElement.MediaOpened -= _videoPlayer_MediaOpened;
			MediaElement.MediaFailed -= _videoPlayer_MediaFailed;
		}
		if (_ignoreUnloaded)
		{
			_ignoreUnloaded = false;
			return;
		}
		MediaElement.Stop();
		OnPauseOrStop();
		ResetVideoToBeginning();
	}

	public static void DisplayDebuggingInfoChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is VideoControlInternal videoControlInternal)
		{
			if (videoControlInternal.DisplayDebuggingInfo)
			{
				((UIElement)videoControlInternal.FPSDebuggingInfo).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)videoControlInternal.FPSDebuggingInfo).Visibility = (Visibility)1;
			}
		}
	}

	private void _dispatcherTimerForDebugging_Tick(object sender, EventArgs e)
	{
		FPSDebuggingInfo.Text = "Rendered/dropped fps: " + string.Format(CultureInfo.InvariantCulture, "{0:00}", new object[1] { 0 }) + "/" + string.Format(CultureInfo.InvariantCulture, "{0:00}", new object[1] { 0 });
	}

	protected virtual void OnPlayerStateChanged(MediaElementState mediaElementState)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerStateChanged != null)
		{
			PlayerStateChanged(this, new MediaElementStateEventArgs(mediaElementState));
		}
	}

	private void _videoPlayer_CurrentStateChanged(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		MediaElementState currentState = MediaElement.CurrentState;
		switch ((int)currentState)
		{
		case 3:
			MediaPlayed();
			break;
		case 4:
			MediaPaused();
			break;
		case 5:
			MediaStopped();
			break;
		}
		OnPlayerStateChanged(MediaElement.CurrentState);
	}

	private void MediaPlayed()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (_hasOverlayImage && _imageBrush != null && (object)((Panel)_videoGrid).Background == _imageBrush)
		{
			if (_hasVideo)
			{
				SetVideoSource(_videoStream);
				((Panel)_videoGrid).Background = (Brush)(object)_videoBrush;
			}
			else if (Application.Current.RootVisual is IShowX3Dialog)
			{
				IShowX3Dialog showX3Dialog = (IShowX3Dialog)Application.Current.RootVisual;
				showX3Dialog.ShowErrorDialog(_videoControlParent.HideVideoElement ? ErrorType.NoSoundError : ErrorType.NoVideoError);
			}
		}
		if ((MediaElement.Position) == MediaElement.NaturalDuration && MediaElement.NaturalDuration != (TimeSpan.Zero))
		{
			ResetVideoToBeginning();
		}
		_videoSliderUpdateTimer.Start();
		if (DisplayDebuggingInfo)
		{
			_dispatcherTimerForDebugging.Start();
		}
		((UIElement)_playButtonBig).Visibility = (Visibility)1;
		((UIElement)_playButton).Visibility = (Visibility)1;
		((UIElement)_pauseButton).Visibility = (Visibility)0;
		ResetHideVideoControlsTimer(_mouseLeaveTimeSpan);
	}

	private void MediaPaused()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		OnPauseOrStop();
		if ((MediaElement.Position) == MediaElement.NaturalDuration && MediaElement.NaturalDuration != (TimeSpan.Zero))
		{
			if (_resetAtEnd)
			{
				ResetVideoToBeginning();
			}
			if (_inFullScreen)
			{
				HideFullScreen();
			}
		}
	}

	private void MediaStopped()
	{
		OnPauseOrStop();
		ResetVideoToBeginning();
		if (_inFullScreen)
		{
			HideFullScreen();
		}
	}

	private void OnPauseOrStop()
	{
		_videoSliderUpdateTimer.Stop();
		if (DisplayDebuggingInfo)
		{
			_dispatcherTimerForDebugging.Stop();
		}
		((UIElement)_playButtonBig).Visibility = (Visibility)(_videoControlParent.HideVideoElement ? 1 : 0);
		((UIElement)_playButton).Visibility = (Visibility)0;
		((UIElement)_pauseButton).Visibility = (Visibility)1;
		HideControlsGridAnimation.Stop();
		((UIElement)ControlsGrid).Opacity = 1.0;
		_hideVideoControlsTimer.Stop();
	}

	private void ResetVideoToBeginning()
	{
		ResetVideoToBeginning(followedByMediaPlayed: false);
	}

	private void ResetVideoToBeginning(bool followedByMediaPlayed)
	{
		MediaElement.Position = TimeSpan.Zero;
		((RangeBase)_videoSlider).Value = 0.0;
		if (!followedByMediaPlayed && _hasOverlayImage)
		{
			((Panel)_videoGrid).Background = (Brush)(object)_imageBrush;
		}
	}

	private void _videoSliderUpdateTimer_Tick(object sender, EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (MediaElement.NaturalDuration == (TimeSpan.Zero))
		{
			((DispatcherTimer)sender).Stop();
		}
		if (!_videoSlider.IsDragging && !_clicking)
		{
			((RangeBase)_videoSlider).Value = MediaElement.Position.TotalMilliseconds;
		}
	}

	private void _videoSlider_ThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		if (_hasOverlayImage && _hasVideo && _imageBrush != null && (object)((Panel)_videoGrid).Background == _imageBrush)
		{
			((RangeBase)_videoSlider).Value = 0.0;
		}
		else if (false)
		{
			MediaElement.Position = new TimeSpan(0, 0, 0, 0, (int)((RangeBase)_videoSlider).Value);
		}
	}

	private void _videoSlider_ClickMoved(object sender, SliderClickMovedEventArgs e)
	{
		if (_hasOverlayImage && _hasVideo && _imageBrush != null && (object)((Panel)_videoGrid).Background == _imageBrush)
		{
			((RangeBase)_videoSlider).Value = 0.0;
		}
		else if (false)
		{
			_clicking = true;
			((RangeBase)_videoSlider).Value = e.Value;
			MediaElement.Position = new TimeSpan(0, 0, 0, 0, (int)((RangeBase)_videoSlider).Value);
			_clicking = false;
		}
	}

	private void _volumeSlider_ThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		MediaElement.Volume = ((RangeBase)_volumeSlider).Value;
	}

	private void _volumeSlider_ClickMoved(object sender, SliderClickMovedEventArgs e)
	{
		((RangeBase)_volumeSlider).Value = e.Value;
		MediaElement.Volume = ((RangeBase)_volumeSlider).Value;
	}

	private void _volumeButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		((UIElement)_volumeSliderGrid).Visibility = (((int)((UIElement)_volumeSliderGrid).Visibility != 1) ? Visibility.Collapsed : Visibility.Visible);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "It's fine.")]
	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "It's fine.")]
	internal void ResetVideoSource(Stream videoStream, byte[] overlayImageData)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		_totalTimeTextBlock.Text = "0:00";
		((UIElement)_totalTimeTextBlock).Opacity = 0.0;
		bool flag = overlayImageData != null;
		bool flag2 = videoStream != null;
		lock (_queueingVideoLock)
		{
			if (_settingVideoSource)
			{
				_queuedSet = true;
				if (!flag && !flag2)
				{
					_queuedOverlayImage = null;
					_queuedVideoStream = null;
				}
				else if (flag && flag2)
				{
					_queuedOverlayImage = overlayImageData;
					_queuedVideoStream = videoStream;
				}
				else if (flag)
				{
					_queuedOverlayImage = overlayImageData;
				}
				else
				{
					_queuedVideoStream = videoStream;
				}
				return;
			}
		}
		MediaElement.Stop();
		OnPauseOrStop();
		ResetVideoToBeginning();
		((UIElement)_volumeSliderGrid).Visibility = (Visibility)1;
		if (videoStream == null && overlayImageData == null)
		{
			_hasOverlayImage = false;
			_imageBrush = null;
			_hasVideo = false;
			_videoStream = null;
			((Control)_videoSlider).IsEnabled = false;
			((UIElement)_playButtonBig).Visibility = (Visibility)1;
			((Panel)_videoGrid).Background = null;
			((DependencyObject)MediaElement).ClearValue(MediaElement.SourceProperty);
		}
		else if (overlayImageData != null)
		{
			_hasOverlayImage = true;
			((Control)_videoSlider).IsEnabled = false;
			_imageBrush = new ImageBrush();
			((TileBrush)_imageBrush).Stretch = (Stretch)2;
			using (MemoryStream stream = new MemoryStream(overlayImageData))
			{
				BitmapImage imageSource = VerifyFileHelper.CreateBitmap(stream, () =>
				{
					SetVideoSource(videoStream);
					((Panel)_videoGrid).Background = (Brush)(object)_videoBrush;
					if (Application.Current.RootVisual is IShowX3Dialog)
					{
						IShowX3Dialog showX3Dialog = (IShowX3Dialog)Application.Current.RootVisual;
						showX3Dialog.ShowErrorDialog(ErrorType.BadImageError);
					}
				});
				_imageBrush.ImageSource = (ImageSource)(object)imageSource;
				((Panel)_videoGrid).Background = (Brush)(object)_imageBrush;
			}
			if (videoStream != null)
			{
				_hasVideo = true;
				((UIElement)_playButtonBig).Visibility = (Visibility)(_videoControlParent.HideVideoElement ? 1 : 0);
				((DependencyObject)MediaElement).ClearValue(MediaElement.SourceProperty);
				_videoStream = videoStream;
			}
		}
		else if (videoStream != null)
		{
			_hasVideo = true;
			((UIElement)_playButtonBig).Visibility = (Visibility)(_videoControlParent.HideVideoElement ? 1 : 0);
			_videoStream = videoStream;
			if (!_hasOverlayImage)
			{
				SetVideoSource(_videoStream);
				((Panel)_videoGrid).Background = (Brush)(object)_videoBrush;
			}
		}
	}

	private void SetVideoSource(Stream videoStream)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		if (videoStream == null)
		{
			X3Log.DebugLog.WriteLine("Attempting to SetVideoSource with a null stream.");
			return;
		}
		lock (_queueingVideoLock)
		{
			if (!_settingVideoSource)
			{
				_settingVideoSource = true;
				MediaElement.SetSource(videoStream);
				MediaElement.MediaOpened += _videoPlayer_MediaOpened;
				MediaElement.MediaFailed += _videoPlayer_MediaFailed;
			}
		}
	}

	private void _videoPlayer_MediaFailed(object sender, ExceptionRoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		MediaElement.MediaOpened -= _videoPlayer_MediaOpened;
		MediaElement.MediaFailed -= _videoPlayer_MediaFailed;
		if (_hasOverlayImage)
		{
			((Panel)_videoGrid).Background = (Brush)(object)_imageBrush;
		}
		((UIElement)_playButtonBig).Visibility = (Visibility)1;
		((Control)_videoSlider).IsEnabled = false;
		if (Application.Current.RootVisual is IShowX3Dialog)
		{
			IShowX3Dialog showX3Dialog = (IShowX3Dialog)Application.Current.RootVisual;
			showX3Dialog.ShowErrorDialog(_videoControlParent.HideVideoElement ? ErrorType.BadSoundError : ErrorType.BadVideoError);
		}
		OnVideoOpenedOrFailed();
		SetVideoIfQueued();
	}

	private void _videoPlayer_MediaOpened(object sender, RoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		MediaElement.MediaOpened -= _videoPlayer_MediaOpened;
		MediaElement.MediaFailed -= _videoPlayer_MediaFailed;
		Duration naturalDuration = MediaElement.NaturalDuration;
		TimeSpan timeSpan = naturalDuration.TimeSpan;
		((Control)_videoSlider).IsEnabled = true;
		((RangeBase)_videoSlider).Minimum = 0.0;
		((RangeBase)_videoSlider).Maximum = timeSpan.TotalMilliseconds;
		((RangeBase)_videoSlider).Value = 0.0;
		TimeSpan timeSpan2 = new TimeSpan(0, 0, 0, 0, (int)(timeSpan.TotalMilliseconds - (double)timeSpan.Milliseconds + (double)((timeSpan.Milliseconds != 0) ? 1000 : 0)));
		_totalTimeTextBlock.Text = timeSpan2.ToString(HoursOptionalTimeFormat(timeSpan), CultureInfo.InvariantCulture);
		((UIElement)_totalTimeTextBlock).Opacity = 1.0;
		if (_startPlayingOnOpened)
		{
			MediaElement.Play();
		}
		_startPlayingOnOpened = false;
		OnVideoOpenedOrFailed();
		SetVideoIfQueued();
	}

	private void SetVideoIfQueued()
	{
		bool flag = false;
		byte[] overlayImageData = null;
		Stream videoStream = null;
		lock (_queueingVideoLock)
		{
			_settingVideoSource = false;
			if (_queuedSet)
			{
				_queuedSet = false;
				overlayImageData = _queuedOverlayImage;
				videoStream = _queuedVideoStream;
				_queuedOverlayImage = null;
				_queuedVideoStream = null;
				flag = true;
			}
		}
		if (flag)
		{
			ResetVideoSource(videoStream, overlayImageData);
		}
	}

	protected virtual void OnVideoOpenedOrFailed()
	{
		if (VideoOpenedOrFailed != null)
		{
			VideoOpenedOrFailed(this, new EventArgs());
		}
	}

	private static string HoursOptionalTimeFormat(TimeSpan ts)
	{
		if ((int)ts.TotalHours > 0)
		{
			return "h\\:mm\\:ss";
		}
		return "m\\:ss";
	}

	private void PlayPause_Click(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		if ((int)MediaElement.CurrentState == 3)
		{
			Pause_Click(sender, e);
		}
		else if ((int)MediaElement.CurrentState == 4 || (int)MediaElement.CurrentState == 5)
		{
			Play_Click(sender, e);
		}
	}

	private void Pause_Click(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		if (((int)MediaElement.CurrentState == 4 || (int)MediaElement.CurrentState == 5) && Application.Current.RootVisual is IDebugAssertLog)
		{
			((IDebugAssertLog)Application.Current.RootVisual).DebugLogAssert(assertion: false, "Warning: We're showing the pause button even though we're stopped or paused... bad.");
		}
		if ((int)MediaElement.CurrentState == 3)
		{
			MediaElement.Pause();
		}
	}

	private void Play_Click(object sender, RoutedEventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I4
		if (_hasOverlayImage && _hasVideo && _imageBrush != null && (object)((Panel)_videoGrid).Background == _imageBrush)
		{
			_startPlayingOnOpened = true;
			SetVideoSource(_videoStream);
			((Panel)_videoGrid).Background = (Brush)(object)_videoBrush;
		}
		if ((int)MediaElement.CurrentState == 3 && Application.Current.RootVisual is IDebugAssertLog)
		{
			((IDebugAssertLog)Application.Current.RootVisual).DebugLogAssert(assertion: false, "Warning: We're showing the play button even though we're stopped or playing... bad.");
		}
		if ((int)MediaElement.CurrentState == 4 || (int)MediaElement.CurrentState == 5)
		{
			TimeSpan position = MediaElement.Position;
			Duration naturalDuration = MediaElement.NaturalDuration;
			if (position == naturalDuration.TimeSpan)
			{
				ResetVideoToBeginning(followedByMediaPlayed: true);
			}
			MediaElement.Play();
		}
	}

	private void _fullScreenButton_Click(object sender, RoutedEventArgs e)
	{
		if (!(Application.Current.RootVisual is IFullScreenVideo))
		{
			return;
		}
		if (!_inFullScreen)
		{
			Grid fullScreenVideoGrid = ((IFullScreenVideo)Application.Current.RootVisual).FullScreenVideoGrid;
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)fullScreenVideoGrid).Children).Count != 0)
			{
				if (Application.Current.RootVisual is IDebugAssertLog)
				{
					((IDebugAssertLog)Application.Current.RootVisual).DebugLogAssert(assertion: false, "Warning: Something is in our video grid that shouldn't be and we're trying to full screen into it...");
				}
			}
			else
			{
				ShowFullScreen();
			}
		}
		else
		{
			HideFullScreen();
		}
	}

	private void ShowFullScreen()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		Grid fullScreenVideoGrid = ((IFullScreenVideo)Application.Current.RootVisual).FullScreenVideoGrid;
		_inFullScreen = true;
		_ignoreUnloaded = true;
		_ignoreLoaded = true;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)VideoControlLayoutRoot).Children).Remove((UIElement)(object)this);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)fullScreenVideoGrid).Children).Add((UIElement)(object)this);
		Application.Current.Host.Content.IsFullScreen = true;
		((UIElement)fullScreenVideoGrid).Visibility = (Visibility)0;
		Application.Current.RootVisual.KeyDown += FullScreenRootVisual_KeyDown;
		_fullScreenButton.ImageSource = (ImageSource)new BitmapImage(new Uri("Resources/restore-full-screen-button.png", UriKind.Relative));
		_fullScreenButton.ImageSourceMouseOver = (ImageSource)new BitmapImage(new Uri("Resources/restore-full-screen-button-mouseover.png", UriKind.Relative));
		_fullScreenButton.ImageSourcePressed = (ImageSource)new BitmapImage(new Uri("Resources/restore-full-screen-button-pressed.png", UriKind.Relative));
		_fullScreenButton.ImageSourceDisabled = (ImageSource)new BitmapImage(new Uri("Resources/restore-full-screen-button.png", UriKind.Relative));
	}

	private void HideFullScreen()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		Grid fullScreenVideoGrid = ((IFullScreenVideo)Application.Current.RootVisual).FullScreenVideoGrid;
		_inFullScreen = false;
		_ignoreUnloaded = true;
		_ignoreLoaded = true;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)fullScreenVideoGrid).Children).Remove((UIElement)(object)this);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)VideoControlLayoutRoot).Children).Add((UIElement)(object)this);
		Application.Current.Host.Content.IsFullScreen = false;
		((UIElement)fullScreenVideoGrid).Visibility = (Visibility)1;
		Application.Current.RootVisual.KeyDown -= FullScreenRootVisual_KeyDown;
		_fullScreenButton.ImageSource = (ImageSource)new BitmapImage(new Uri("Resources/full-screen-button.png", UriKind.Relative));
		_fullScreenButton.ImageSourceMouseOver = (ImageSource)new BitmapImage(new Uri("Resources/full-screen-button-mouseover.png", UriKind.Relative));
		_fullScreenButton.ImageSourcePressed = (ImageSource)new BitmapImage(new Uri("Resources/full-screen-button-pressed.png", UriKind.Relative));
		_fullScreenButton.ImageSourceDisabled = (ImageSource)new BitmapImage(new Uri("Resources/full-screen-button.png", UriKind.Relative));
	}

	private void FullScreenRootVisual_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (_inFullScreen && e.Key == System.Windows.Input.Key.Escape)
		{
			HideFullScreen();
			e.Handled = true;
		}
	}

	private void RootVideoGrid_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (_lastControlsEventArgs == e)
		{
			_lastControlsEventArgs = null;
			return;
		}
		_lastControlsEventArgs = null;
		if ((int)MediaElement.CurrentState == 3)
		{
			ResetHideVideoControlsTimer(_mouseOverTimeSpan);
		}
	}

	private void RootVideoGrid_MouseLeave(object sender, MouseEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)MediaElement.CurrentState == 3)
		{
			ResetHideVideoControlsTimer(_mouseLeaveTimeSpan);
		}
	}

	private void ResetHideVideoControlsTimer(TimeSpan timespan)
	{
		HideControlsGridAnimation.Stop();
		((UIElement)ControlsGrid).Opacity = 1.0;
		_hideVideoControlsTimer.Stop();
		_hideVideoControlsTimer.Interval = timespan;
		_hideVideoControlsTimer.Start();
	}

	private void _hideVideoControlsTimer_Tick(object sender, EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)MediaElement.CurrentState == 3 && !_videoControlParent.HideVideoElement)
		{
			HideControlsGridAnimation.Begin();
		}
		_hideVideoControlsTimer.Stop();
	}

	private void ControlsGrid_MouseMove(object sender, MouseEventArgs e)
	{
		_lastControlsEventArgs = e;
		_hideVideoControlsTimer.Stop();
	}

	public void HideFullScreenButton(bool hide)
	{
		((UIElement)_fullScreenButton).Visibility = (Visibility)(hide ? 1 : 0);
	}

	public void ResetAtEndOfVideo(bool resetAtEnd)
	{
		_resetAtEnd = resetAtEnd;
	}

	[DebuggerNonUserCode]
	static VideoControlInternal()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
