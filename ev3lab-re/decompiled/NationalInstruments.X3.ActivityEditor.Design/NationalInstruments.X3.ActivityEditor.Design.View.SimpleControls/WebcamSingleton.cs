using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(WebcamSingleton))]
public class WebcamSingleton
{
	private CaptureSource _captureDoNotDirectlyUse;

	private List<FrameworkElement> _usingWebcam;

	private bool _videoStarted;

	[Import]
	public ICompositionHost Host { get; set; }

	private CaptureSource CaptureSource
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			if (_captureDoNotDirectlyUse == null)
			{
				_captureDoNotDirectlyUse = new CaptureSource();
			}
			return _captureDoNotDirectlyUse;
		}
	}

	public bool HasSource => _captureDoNotDirectlyUse != null;

	public VideoBrush VideoBrush { get; set; }

	public WebcamSingleton()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		_usingWebcam = new List<FrameworkElement>();
		VideoBrush = new VideoBrush();
		((TileBrush)VideoBrush).Stretch = (Stretch)2;
	}

	internal bool StartWebcam(FrameworkElement owner)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		if (!_videoStarted)
		{
			CaptureSource.VideoCaptureDevice = CaptureDeviceConfiguration.GetDefaultVideoCaptureDevice();
			if (CaptureSource.VideoCaptureDevice == null)
			{
				return false;
			}
		}
		if (CaptureDeviceConfiguration.AllowedDeviceAccess || CaptureDeviceConfiguration.RequestDeviceAccess())
		{
			if ((int)CaptureSource.State != 1)
			{
				try
				{
					CaptureSource.Start();
				}
				catch
				{
					IUserInterface exportedValue = Host.CompositionContainer.GetExportedValue<IUserInterface>();
					StudioWindow studioWindow = exportedValue.ActiveRootVisual as StudioWindow;
					studioWindow.DisplayDebugAssert(MessagesWarningsErrors.WebcamInUseError, null);
					return false;
				}
				VideoBrush.SetSource(CaptureSource);
				_videoStarted = true;
			}
			if (!_usingWebcam.Contains(owner))
			{
				_usingWebcam.Add(owner);
			}
			return true;
		}
		return false;
	}

	internal bool TakeSnapshot(EventHandler<CaptureImageCompletedEventArgs> completed, EventHandler<ExceptionRoutedEventArgs> failed)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)CaptureSource.State == 1)
		{
			CaptureSource.CaptureImageAsync();
			CaptureSource.CaptureImageCompleted += completed;
			CaptureSource.CaptureFailed += failed;
			return true;
		}
		return false;
	}

	internal void Stop(FrameworkElement owner)
	{
		if (_usingWebcam.Contains(owner))
		{
			_usingWebcam.Remove(owner);
		}
		if (_usingWebcam.Count == 0 && CaptureSource != null)
		{
			CaptureSource.Stop();
			_captureDoNotDirectlyUse = null;
			_videoStarted = false;
		}
	}

	internal void RemoveHandlers(EventHandler<CaptureImageCompletedEventArgs> completed, EventHandler<ExceptionRoutedEventArgs> failed)
	{
		CaptureSource.CaptureImageCompleted -= completed;
		CaptureSource.CaptureFailed -= failed;
	}
}
