using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class SoundEditorViewModel : ViewModelBase, ISoundEditor
{
	private const double MAX_LOADED = 8.0;

	private const double MIN_SELECTION = 0.005;

	private const double MAX_SAVE = 10.1;

	public static string Resource = "SoundEditor";

	private bool isTracking;

	private bool startMoving;

	private bool endMoving;

	private double trackingLocation;

	private double _waveformWidth;

	private RangeFinder _ranger;

	private bool isDirty;

	private SoundEditorState _stateVal;

	public static string readyText => PluginHost.Environment.GetLocalizedString("SoundEditor", "StatusReady");

	public static string loadingText => PluginHost.Environment.GetLocalizedString("MessagesWarningsErrors", "ProjectLoading");

	public bool CanClose
	{
		get
		{
			return Get((object x) => CanClose);
		}
		set
		{
			Set((object x) => CanClose, value, PropertySetOptions.UpdatesCanExecute);
		}
	}

	public override Type ViewType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public double MaxLoaded => 8.0;

	public MicrophoneManager Mic { get; private set; }

	public AudioBuffer Buffer { get; private set; }

	public ZoomRange Zoom { get; set; }

	public Stack<ZoomRange> ZoomStack { get; private set; }

	public Dispatcher Dispatcher { get; private set; }

	public SoundEditorState State
	{
		get
		{
			return _stateVal;
		}
		set
		{
			_stateVal = value;
			_stateVal.InitializeState();
		}
	}

	public WriteableBitmap WaveformBitmap
	{
		get
		{
			return Get((object x) => WaveformBitmap);
		}
		set
		{
			Set((object x) => WaveformBitmap, value);
		}
	}

	public string StatusText
	{
		get
		{
			return Get((object x) => StatusText);
		}
		set
		{
			Set((object x) => StatusText, value);
		}
	}

	public bool PlayOrStop
	{
		get
		{
			return Get((object x) => PlayOrStop);
		}
		set
		{
			Set((object x) => PlayOrStop, value);
			OnPropertyChanged((object x) => PlayEnabled);
		}
	}

	public bool RecordOrStop
	{
		get
		{
			return Get((object x) => RecordOrStop);
		}
		set
		{
			Set((object x) => RecordOrStop, value);
			OnPropertyChanged((object x) => RecordEnabled);
		}
	}

	public Uri VolumeImage
	{
		get
		{
			return Get((object x) => VolumeImage);
		}
		set
		{
			Set((object x) => VolumeImage, value);
		}
	}

	public double StartBarLocation
	{
		get
		{
			return Get((object x) => StartBarLocation);
		}
		set
		{
			isDirty = true;
			Set((object x) => StartBarLocation, value);
			OnPropertyChanged((object x) => ZoomInEnabled);
			OnPropertyChanged((object x) => SaveEnabled);
			OnPropertyChanged((object x) => SelectionWidth);
			OnPropertyChanged((object x) => SpanSelected);
		}
	}

	public double SelectionWidth => Math.Abs(EndBarLocation - StartBarLocation);

	public double StartBarFraction => StartBarLocation / _waveformWidth;

	public double EndBarLocation
	{
		get
		{
			return Get((object x) => EndBarLocation);
		}
		set
		{
			isDirty = true;
			Set((object x) => EndBarLocation, value);
			OnPropertyChanged((object x) => ZoomInEnabled);
			OnPropertyChanged((object x) => SaveEnabled);
			OnPropertyChanged((object x) => SelectionWidth);
			OnPropertyChanged((object x) => SpanSelected);
		}
	}

	public double EndBarFraction => EndBarLocation / _waveformWidth;

	public double TimeSelected => (EndBarFraction - StartBarFraction) * (Zoom.end - Zoom.start) * Buffer.TotalTimeSeconds;

	public string SpanSelected
	{
		get
		{
			if (double.IsNaN(TimeSelected) || double.IsInfinity(TimeSelected) || TimeSelected == 0.0)
			{
				return "- - : - - : - -";
			}
			return TimeSpan.FromSeconds(TimeSelected).ToString("hh\\:mm\\:ss\\.ff");
		}
	}

	public bool SelectionMinimumMet => TimeSelected > 0.005;

	public bool SelectionMaximumMet => TimeSelected < 10.1;

	public bool IsBusy
	{
		get
		{
			return Get((object x) => IsBusy);
		}
		set
		{
			Set((object x) => IsBusy, value);
			OnPropertyChanged((object x) => ZoomInEnabled);
			OnPropertyChanged((object x) => ZoomOutEnabled);
			OnPropertyChanged((object x) => SaveEnabled);
			OnPropertyChanged((object x) => LoadEnabled);
			OnPropertyChanged((object x) => RecordEnabled);
			OnPropertyChanged((object x) => PlayEnabled);
		}
	}

	public bool ZoomInEnabled => !IsBusy & SelectionMinimumMet;

	public bool ZoomOutEnabled => !IsBusy & Buffer.HasData;

	public bool SaveEnabled => !IsBusy & SelectionMinimumMet & SelectionMaximumMet;

	public bool LoadEnabled => !IsBusy;

	public bool PlayEnabled
	{
		get
		{
			if (!IsBusy || !PlayOrStop)
			{
				return Get((object x) => PlayEnabled);
			}
			return false;
		}
		set
		{
			Set((object x) => PlayEnabled, value);
		}
	}

	public bool RecordEnabled
	{
		get
		{
			if (!IsBusy || !RecordOrStop)
			{
				return Get((object x) => RecordEnabled);
			}
			return false;
		}
		set
		{
			Set((object x) => RecordEnabled, value);
		}
	}

	public double PlayBarLocation
	{
		get
		{
			return Get((object x) => PlayBarLocation);
		}
		set
		{
			Set((object x) => PlayBarLocation, value);
		}
	}

	public Visibility PlayBarVisible
	{
		get
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			return Get((object x) => PlayBarVisible);
		}
		set
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			Set((object x) => PlayBarVisible, value);
		}
	}

	public SoundEditorViewModel(Dispatcher d)
	{
		Dispatcher = d;
		Mic = new MicrophoneManager();
		ZoomStack = new Stack<ZoomRange>();
		Buffer = new AudioBuffer();
		AudioBuffer buffer = Buffer;
		OnSampleArrive value = (int size) =>
		{
			State.SampleArrive();
		};
		buffer.ArriveEvent += value;
		Buffer.ClearEvent += () =>
		{
			_ranger = new RangeFinder(Buffer.Stream);
		};
		_ranger = new RangeFinder(Buffer.Stream);
		StatusText = readyText;
	}

	public void InitAfterLoad(int w, int h)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		_waveformWidth = w;
		WaveformBitmap = new WriteableBitmap(w, h);
		ResetSelection();
		WaveformBitmap.ClearWaveform();
		State = new InitialState(this);
	}

	public void waveformCanvas_MouseLeftButtonDown(double x)
	{
		if (!IsBusy && Buffer.HasData)
		{
			trackingLocation = x;
			isTracking = true;
			if (withinTolerance(x, StartBarLocation) && withinTolerance(x, EndBarLocation))
			{
				startMoving = true;
				endMoving = true;
			}
			else if (withinTolerance(x, StartBarLocation))
			{
				startMoving = true;
			}
			else if (withinTolerance(x, EndBarLocation))
			{
				endMoving = true;
			}
			else
			{
				double startBarLocation = (EndBarLocation = (trackingLocation = x));
				StartBarLocation = startBarLocation;
				isTracking = true;
			}
		}
	}

	private bool withinTolerance(double x, double barLocation)
	{
		if (x >= barLocation - 10.0)
		{
			return x <= barLocation + 10.0;
		}
		return false;
	}

	public void waveformCanvas_MouseMove(double x)
	{
		if (startMoving && endMoving)
		{
			dragEnd(x);
		}
		else if (startMoving)
		{
			dragStart(x);
		}
		else if (endMoving)
		{
			dragEnd(x);
		}
		else
		{
			dragToSpot(x);
		}
	}

	public void waveformCanvas_MouseLeftButtonUp(double x)
	{
		isTracking = false;
		startMoving = false;
		endMoving = false;
	}

	public void waveformCanvas_MouseLeave()
	{
		isTracking = false;
		startMoving = false;
		endMoving = false;
	}

	private void dragStart(double x)
	{
		if (x > EndBarLocation)
		{
			StartBarLocation = EndBarLocation;
			endMoving = true;
			startMoving = false;
		}
		else
		{
			StartBarLocation = x;
		}
	}

	private void dragEnd(double x)
	{
		if (x < StartBarLocation)
		{
			EndBarLocation = StartBarLocation;
			startMoving = true;
			endMoving = false;
		}
		else
		{
			EndBarLocation = x;
		}
	}

	private void dragToSpot(double x)
	{
		if (!isTracking || IsBusy)
		{
			return;
		}
		if (x > trackingLocation)
		{
			EndBarLocation = x;
			if (StartBarLocation != trackingLocation)
			{
				StartBarLocation = trackingLocation;
			}
		}
		else
		{
			StartBarLocation = x;
			if (EndBarLocation != trackingLocation)
			{
				EndBarLocation = trackingLocation;
			}
		}
	}

	public void RecordButtonPressed()
	{
		State.ClickRecord();
	}

	public void PlayButtonPressed(MediaElement mediaPlayer)
	{
		State.ClickPlay(mediaPlayer);
	}

	public void MediaEnded()
	{
		State.MediaEnd();
	}

	public void ClickZoomOut()
	{
		State.ClickZoomOut();
	}

	public void ClickZoomIn()
	{
		State.ClickZoomIn();
	}

	public void saveButton_Click()
	{
		State.ClickSave((bool saved) =>
		{
			if (saved)
			{
				isDirty = false;
			}
		});
	}

	public void loadButton_Click()
	{
		try
		{
			State.ClickLoad();
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
	}

	public void ResetSelection()
	{
		ZoomStack.Clear();
		Zoom = new ZoomRange
		{
			start = 0.0,
			end = 1.0
		};
		StartBarLocation = 0.0;
		EndBarLocation = ((BitmapSource)WaveformBitmap).PixelWidth;
	}

	public void ClearAudio()
	{
		Buffer.ClearMemoryStream();
	}

	public void OnClosing(Action<bool> onComplete)
	{
		if (!isDirty || !(State is LoadedState))
		{
			onComplete(obj: true);
			return;
		}
		if (isDirty && !Buffer.HasData)
		{
			onComplete(obj: true);
			return;
		}
		string localizedString = PluginHost.Environment.GetLocalizedString("SoundEditor", "SaveWarn");
		string localizedString2 = PluginHost.Environment.GetLocalizedString("SoundEditor", "ButtonSaveWarnSave");
		string localizedString3 = PluginHost.Environment.GetLocalizedString("SoundEditor", "ButtonSaveWarnDontSave");
		string localizedString4 = PluginHost.Environment.GetLocalizedString("SoundEditor", "ButtonSaveWarnCancel");
		PluginHost.Environment.ShowMessageDialog(localizedString, localizedString2, localizedString3, localizedString4, (Action<IX3EditorDialogResponse>)((IX3EditorDialogResponse response) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			if ((int)response == 1)
			{
				State.ClickSave(onComplete);
			}
			else
			{
				bool obj = true;
				if ((int)response == 3 || (int)response == 0)
				{
					obj = false;
				}
				onComplete(obj);
			}
		}));
	}

	public void UpdateWaveform()
	{
		if (Buffer.HasData)
		{
			WaveformBitmap.DrawWaveform(_ranger, (int)((double)Buffer.Stream.Length * Zoom.start), (int)((double)Buffer.Stream.Length * Zoom.end), StartBarFraction, EndBarFraction);
		}
		else
		{
			WaveformBitmap.ClearWaveform();
		}
		((DependencyObject)WaveformBitmap).Dispatcher.BeginInvoke((Action)(() =>
		{
			WaveformBitmap.Invalidate();
		}));
		((DependencyObject)WaveformBitmap).Dispatcher.BeginInvoke((Action)(() =>
		{
			OnPropertyChanged((object x) => SpanSelected);
		}));
	}
}
