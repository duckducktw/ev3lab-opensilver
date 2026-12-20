using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class MediaElementController : INotifyPropertyChanged
{
	private IWeakEventListener<DispatcherTimer> _privateBackingFieldForProperty_DispatcherTimerTickListener;

	private readonly MediaElement _mediaElement;

	private DispatcherTimer _positionPoller;

	private MediaPresenterState _currentState;

	private IWeakEventListener<DispatcherTimer> DispatcherTimerTickListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DispatcherTimerTickListener, null))
			{
				DispatcherTimerTickListener = WeakEvent.CreateDispatcherTimerTickListener(OnPollPosition);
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

	public Duration NaturalDuration
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return GetNaturalDuration();
		}
	}

	public TimeSpan Position
	{
		get
		{
			return _mediaElement.Position;
		}
		set
		{
			if (Position != value)
			{
				SetPositionImpl(value);
				OnPropertyChanged("Position");
			}
		}
	}

	public double Volume
	{
		get
		{
			return _mediaElement.Volume;
		}
		set
		{
			if (Volume != value)
			{
				_mediaElement.Volume = value;
				OnPropertyChanged("Volume");
			}
		}
	}

	public Uri Source
	{
		get
		{
			return GetSourceImpl();
		}
		set
		{
			if (Source != value)
			{
				CurrentState = MediaPresenterState.Closed;
				SetSourceImpl(value);
				OnPropertyChanged("Source");
			}
		}
	}

	public bool IsMuted
	{
		get
		{
			return _mediaElement.IsMuted;
		}
		set
		{
			if (IsMuted != value)
			{
				_mediaElement.IsMuted = value;
				OnPropertyChanged("IsMuted");
			}
		}
	}

	public bool IsPaused => CurrentState == MediaPresenterState.Paused;

	public bool IsPlaying => CurrentState == MediaPresenterState.Playing;

	public bool CanPlay => CurrentState != MediaPresenterState.Closed;

	public bool CanPause
	{
		get
		{
			if (CurrentState != MediaPresenterState.Closed)
			{
				return false;
			}
			return false;
		}
	}

	public MediaPresenterState CurrentState
	{
		get
		{
			return _currentState;
		}
		internal set
		{
			if (CurrentState != value)
			{
				MediaPresenterState currentState = _currentState;
				_currentState = value;
				OnCurrentStateChanged(currentState, _currentState);
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public MediaElementController(MediaElement element)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		element.GuardParam<MediaElement>("element").NotNull();
		_mediaElement = element;
		_mediaElement.MediaOpened += OnMediaOpened;
		_mediaElement.MediaFailed += OnMediaFailed;
		InitializeInstance();
	}

	private void OnMediaFailed(object sender, ExceptionRoutedEventArgs e)
	{
		CurrentState = MediaPresenterState.Closed;
	}

	private void OnMediaOpened(object sender, RoutedEventArgs e)
	{
		OnPropertyChanged("CanPlay");
		OnPropertyChanged("CanPause");
		OnPropertyChanged("NaturalDuration");
	}

	private void StartPollingPosition()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (_positionPoller == null)
		{
			_positionPoller = new DispatcherTimer();
			_positionPoller.Interval = TimeSpan.FromMilliseconds(10.0);
			DispatcherTimerTickListener.Add(_positionPoller);
		}
		if (!_positionPoller.IsEnabled)
		{
			_positionPoller.Start();
		}
	}

	private void StopPollingPosition()
	{
		if (_positionPoller != null && _positionPoller.IsEnabled)
		{
			_positionPoller.Stop();
		}
	}

	private void OnPollPosition(object sender, EventArgs e)
	{
		OnPropertyChanged("Position");
	}

	public void Pause()
	{
		PauseImpl();
	}

	public void Play()
	{
		PlayImpl();
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void OnCurrentStateChanged(MediaPresenterState oldState, MediaPresenterState currentState)
	{
		if (oldState == MediaPresenterState.Closed || currentState == MediaPresenterState.Closed)
		{
			OnPropertyChanged("CanPlay");
			OnPropertyChanged("CanPause");
		}
		else
		{
			switch (oldState)
			{
			case MediaPresenterState.Paused:
				OnPropertyChanged("IsPaused");
				break;
			case MediaPresenterState.Playing:
				OnPropertyChanged("IsPlaying");
				break;
			}
		}
		switch (currentState)
		{
		case MediaPresenterState.Closed:
			OnPropertyChanged("NaturalDuration");
			StopPollingPosition();
			break;
		case MediaPresenterState.Paused:
			OnPropertyChanged("IsPaused");
			StopPollingPosition();
			break;
		case MediaPresenterState.Playing:
			OnPropertyChanged("IsPlaying");
			StartPollingPosition();
			break;
		case MediaPresenterState.Stopped:
			StopPollingPosition();
			OnPropertyChanged("Position");
			break;
		}
		OnPropertyChanged("CurrentState");
	}

	private void InitializeInstance()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		_mediaElement.MediaEnded += OnMediaEnded;
		_mediaElement.AutoPlay = false;
		_mediaElement.CurrentStateChanged += OnMediaElementStateChanged;
	}

	private void OnMediaEnded(object sender, RoutedEventArgs e)
	{
		_mediaElement.Stop();
	}

	private void OnMediaElementStateChanged(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		MediaElementState currentState = _mediaElement.CurrentState;
		switch ((int)currentState)
		{
		case 3:
			CurrentState = MediaPresenterState.Playing;
			break;
		case 5:
			CurrentState = MediaPresenterState.Stopped;
			break;
		case 4:
			CurrentState = MediaPresenterState.Paused;
			break;
		case 0:
			CurrentState = MediaPresenterState.Closed;
			break;
		case 1:
		case 2:
		case 6:
		case 7:
			break;
		}
	}

	private Duration GetNaturalDuration()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return _mediaElement.NaturalDuration;
	}

	private void PlayImpl()
	{
		_mediaElement.Play();
	}

	private void PauseImpl()
	{
		_mediaElement.Pause();
	}

	private Uri GetSourceImpl()
	{
		return _mediaElement.Source;
	}

	private void SetSourceImpl(Uri uri)
	{
		_mediaElement.Stop();
		_mediaElement.Source = uri;
		_mediaElement.Pause();
	}

	private void SetPositionImpl(TimeSpan position)
	{
		_mediaElement.Position = position;
	}
}
