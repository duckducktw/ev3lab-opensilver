using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.X3.PluginInterfaces.View;

public partial class VideoControl : UserControl
{
	private VideoControlInternal _videoControlInternal;

	public static readonly DependencyProperty DisplayDebuggingInfoProperty = DependencyProperty.Register("DisplayDebuggingInfo", typeof(bool), typeof(VideoControl), new PropertyMetadata((object)false, (PropertyChangedCallback)DisplayDebuggingInfoChanged));

	public static readonly DependencyProperty HideVideoElementProperty = DependencyProperty.Register("HideVideoElement", typeof(bool), typeof(VideoControl), new PropertyMetadata((object)false, (PropertyChangedCallback)HideVideoElementChanged));

	public static readonly DependencyProperty HideFullScreenButtonProperty = DependencyProperty.Register("HideFullScreenButton", typeof(bool), typeof(VideoControl), new PropertyMetadata((object)false, (PropertyChangedCallback)HideFullScreenButtonChanged));

	public static readonly DependencyProperty ResetVideoAtEndProperty = DependencyProperty.Register("ResetVideoAtEnd", typeof(bool), typeof(VideoControl), new PropertyMetadata((object)false, (PropertyChangedCallback)ResetVideoAtEndChanged));




	public VideoControlInternal Internal => _videoControlInternal;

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

	public bool HideVideoElement
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(HideVideoElementProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HideVideoElementProperty, (object)value);
		}
	}

	public TimeSpan Position
	{
		get
		{
			return MediaElement.Position;
		}
		set
		{
			MediaElement.Position = value;
		}
	}

	public bool HideFullScreenButton
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(HideFullScreenButtonProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HideFullScreenButtonProperty, (object)value);
		}
	}

	public bool ResetVideoAtEnd
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ResetVideoAtEndProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ResetVideoAtEndProperty, (object)value);
		}
	}

	public event EventHandler<MediaElementStateEventArgs> PlayerStateChanged;

	public static void DisplayDebuggingInfoChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is VideoControl videoControl)
		{
			videoControl._videoControlInternal.DisplayDebuggingInfo = videoControl.DisplayDebuggingInfo;
		}
	}

	public static void HideVideoElementChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is VideoControl { MediaElement: var mediaElement })
		{
			((UIElement)mediaElement).Visibility = (Visibility)(((bool)e.NewValue) ? 1 : 0);
		}
	}

	public VideoControl()
	{
		InitializeComponent();
		_videoControlInternal = new VideoControlInternal(this);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Add((UIElement)(object)_videoControlInternal);
		Internal.PlayerStateChanged += Internal_PlayerStateChanged;
	}

	public void ClearOverlayImageAndVideoSource()
	{
		_videoControlInternal.ResetVideoSource(null, null);
	}

	public void SetVideoSource(Stream videoStream)
	{
		_videoControlInternal.ResetVideoSource(videoStream, null);
	}

	public void SetImageOverlay(byte[] overlayImageData)
	{
		_videoControlInternal.ResetVideoSource(null, overlayImageData);
	}

	public void SetVideoSourceImageAndOverlay(Stream videoStream, byte[] overlayImageData)
	{
		_videoControlInternal.ResetVideoSource(videoStream, overlayImageData);
	}

	private void Internal_PlayerStateChanged(object sender, MediaElementStateEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		OnPlayerStateChanged(e.MediaElementState);
	}

	protected virtual void OnPlayerStateChanged(MediaElementState mediaElementState)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerStateChanged != null)
		{
			PlayerStateChanged(this, new MediaElementStateEventArgs(mediaElementState));
		}
	}

	public void Play()
	{
		MediaElement.Play();
	}

	public void Pause()
	{
		MediaElement.Pause();
	}

	public void Stop()
	{
		MediaElement.Stop();
	}

	protected static void HideFullScreenButtonChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		VideoControl videoControl = sender as VideoControl;
		bool? flag = args.NewValue as bool?;
		if (videoControl != null && flag.HasValue)
		{
			videoControl._videoControlInternal.HideFullScreenButton(flag.Value);
		}
	}

	protected static void ResetVideoAtEndChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		VideoControl videoControl = sender as VideoControl;
		bool? flag = args.NewValue as bool?;
		if (videoControl != null && flag.HasValue)
		{
			videoControl._videoControlInternal.ResetAtEndOfVideo(flag.Value);
		}
	}

	[DebuggerNonUserCode]
	static VideoControl()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
	}
}
