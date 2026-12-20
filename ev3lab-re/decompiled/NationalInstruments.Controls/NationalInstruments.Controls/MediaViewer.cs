using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_MediaHost", Type = typeof(ContentControl))]
public class MediaViewer : Control
{
	private MediaElement _privateBackingFieldForProperty_MediaElement;

	private MediaElementController _privateBackingFieldForProperty_Controller;

	public static readonly DependencyProperty SourceProperty;

	public static readonly DependencyProperty VolumeProperty;

	public static readonly DependencyProperty IsMutedProperty;

	public static readonly DependencyProperty PositionProperty;

	private ContentControl _privateBackingFieldForProperty_MediaHost;

	private static readonly DependencyProperty IsPausedPropertyKey;

	internal static readonly DependencyProperty IsPausedProperty;

	private static readonly DependencyProperty CanPlayPropertyKey;

	internal static readonly DependencyProperty CanPlayProperty;

	private static readonly DependencyProperty CanPausePropertyKey;

	internal static readonly DependencyProperty CanPauseProperty;

	private static readonly DependencyProperty IsPlayingPropertyKey;

	internal static readonly DependencyProperty IsPlayingProperty;

	private static readonly DependencyProperty DurationPropertyKey;

	internal static readonly DependencyProperty DurationProperty;

	private static readonly DependencyProperty CurrentStatePropertyKey;

	internal static readonly DependencyProperty CurrentStateProperty;

	private static readonly Duration _emptyDuration;

	private TimeSpan _lastReceivedPosition;

	private RoutedEventHandler _currentStateInvalidated;

	private MediaElement MediaElement
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MediaElement, null))
			{
				MediaElement = new MediaElement();
			}
			return _privateBackingFieldForProperty_MediaElement;
		}
		set
		{
			if (!EqualityComparer<MediaElement>.Default.Equals(_privateBackingFieldForProperty_MediaElement, value))
			{
				_privateBackingFieldForProperty_MediaElement = value;
			}
		}
	}

	private MediaElementController Controller
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_Controller, null))
			{
				Controller = new MediaElementController(MediaElement);
			}
			return _privateBackingFieldForProperty_Controller;
		}
		set
		{
			if (!EqualityComparer<MediaElementController>.Default.Equals(_privateBackingFieldForProperty_Controller, value))
			{
				_privateBackingFieldForProperty_Controller = value;
			}
		}
	}

	[Category("Value")]
	public Uri Source
	{
		get
		{
			return (Uri)((DependencyObject)this).GetValue(SourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceProperty, (object)value);
		}
	}

	public bool IsPaused
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsPausedProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsPausedPropertyKey, (object)value);
		}
	}

	public bool CanPlay
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(CanPlayProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(CanPlayPropertyKey, (object)value);
		}
	}

	public bool CanPause
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(CanPauseProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(CanPausePropertyKey, (object)value);
		}
	}

	public bool IsPlaying
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsPlayingProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsPlayingPropertyKey, (object)value);
		}
	}

	[Category("Behavior")]
	public double Volume
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(VolumeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VolumeProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public bool IsMuted
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsMutedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsMutedProperty, (object)value);
		}
	}

	public Duration Duration
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Duration)((DependencyObject)this).GetValue(DurationProperty);
		}
		private set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(DurationPropertyKey, (object)value);
		}
	}

	[Category("Behavior")]
	public TimeSpan Position
	{
		get
		{
			return (TimeSpan)((DependencyObject)this).GetValue(PositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PositionProperty, (object)value);
		}
	}

	public MediaPresenterState CurrentState
	{
		get
		{
			return (MediaPresenterState)((DependencyObject)this).GetValue(CurrentStateProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(CurrentStatePropertyKey, (object)value);
		}
	}

	private ContentControl MediaHost => _privateBackingFieldForProperty_MediaHost;

	public event RoutedEventHandler CurrentStateInvalidated
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_currentStateInvalidated = (RoutedEventHandler)Delegate.Combine((Delegate?)(object)_currentStateInvalidated, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_currentStateInvalidated = (RoutedEventHandler)Delegate.Remove((Delegate?)(object)_currentStateInvalidated, (Delegate?)(object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static MediaViewer()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected Obj, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected Obj, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected Obj, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected Obj, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Expected Obj, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected Obj, but got Unknown
		_emptyDuration = new Duration(TimeSpan.Zero);
		SourceProperty = DependencyProperty.Register("Source", typeof(Uri), typeof(MediaViewer), new PropertyMetadata((object)null, (PropertyChangedCallback)SourceChangedShim));
		IsPausedPropertyKey = DependencyProperty.Register("IsPaused", typeof(bool), typeof(MediaViewer), new PropertyMetadata((object)false));
		IsPausedProperty = IsPausedPropertyKey;
		CanPlayPropertyKey = DependencyProperty.Register("CanPlay", typeof(bool), typeof(MediaViewer), new PropertyMetadata((object)false, (PropertyChangedCallback)CanPlayChanged));
		CanPlayProperty = CanPlayPropertyKey;
		CanPausePropertyKey = DependencyProperty.Register("CanPause", typeof(bool), typeof(MediaViewer), new PropertyMetadata((object)false, (PropertyChangedCallback)CanPauseChanged));
		CanPauseProperty = CanPausePropertyKey;
		IsPlayingPropertyKey = DependencyProperty.Register("IsPlaying", typeof(bool), typeof(MediaViewer), new PropertyMetadata((object)false));
		IsPlayingProperty = IsPlayingPropertyKey;
		VolumeProperty = DependencyProperty.Register("Volume", typeof(double), typeof(MediaViewer), new PropertyMetadata((object)0.5, (PropertyChangedCallback)VolumeChangedShim));
		IsMutedProperty = DependencyProperty.Register("IsMuted", typeof(bool), typeof(MediaViewer), new PropertyMetadata((object)false, (PropertyChangedCallback)IsMutedChangedShim));
		DurationPropertyKey = DependencyProperty.Register("Duration", typeof(Duration), typeof(MediaViewer), new PropertyMetadata((object)_emptyDuration));
		DurationProperty = DurationPropertyKey;
		PositionProperty = DependencyProperty.Register("Position", typeof(TimeSpan), typeof(MediaViewer), new PropertyMetadata((object)default(TimeSpan), (PropertyChangedCallback)PositionChangedShim));
		CurrentStatePropertyKey = DependencyProperty.Register("CurrentState", typeof(MediaPresenterState), typeof(MediaViewer), new PropertyMetadata((object)MediaPresenterState.Closed, (PropertyChangedCallback)CurrentStateChangedShim));
		CurrentStateProperty = CurrentStatePropertyKey;
	}

	public MediaViewer()
	{
		base.DefaultStyleKey = typeof(MediaViewer);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ContentControl mediaHost = MediaHost;
		DependencyObject templateChild = base.GetTemplateChild("PART_MediaHost");
		_privateBackingFieldForProperty_MediaHost = (ContentControl)(object)((templateChild is ContentControl) ? templateChild : null);
		InitializeMediaHost(mediaHost, MediaHost);
	}

	private static void SourceChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MediaViewer mediaViewer = (MediaViewer)(object)d;
		mediaViewer.OnSourceChanged();
	}

	private static void VolumeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MediaViewer mediaViewer = (MediaViewer)(object)d;
		mediaViewer.OnVolumeChanged();
	}

	private static void IsMutedChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MediaViewer mediaViewer = (MediaViewer)(object)d;
		mediaViewer.OnIsMutedChanged();
	}

	private static void PositionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MediaViewer mediaViewer = (MediaViewer)(object)d;
		mediaViewer.OnPositionChanged();
	}

	private static void CurrentStateChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MediaViewer mediaViewer = (MediaViewer)(object)d;
		mediaViewer.OnCurrentStateChanged((MediaPresenterState)e.OldValue, (MediaPresenterState)e.NewValue);
	}

	private void InitializeInstance()
	{
		Controller.PropertyChanged += OnControllerPropertyChanged;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeMediaHost(ContentControl oldMediaHost, ContentControl newMediaHost)
	{
		if (oldMediaHost != null)
		{
			oldMediaHost.Content = null;
		}
		if (newMediaHost != null)
		{
			newMediaHost.Content = MediaElement;
		}
	}

	private void OnControllerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		switch (e.PropertyName)
		{
		case "Position":
			_lastReceivedPosition = Controller.Position;
			Position = _lastReceivedPosition;
			break;
		case "CanPlay":
			CanPlay = Controller.CanPlay;
			break;
		case "CanPause":
			CanPause = Controller.CanPause;
			break;
		case "CurrentState":
			CurrentState = Controller.CurrentState;
			break;
		case "NaturalDuration":
			Duration = Controller.NaturalDuration;
			break;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldState", Justification = "Boilen generated")]
	private void OnCurrentStateChanged(MediaPresenterState oldState, MediaPresenterState newState)
	{
		IsPlaying = newState == MediaPresenterState.Playing;
		IsPaused = newState == MediaPresenterState.Paused;
		OnCurrentStateInvalidated();
	}

	private static void CanPlayChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
	}

	private static void CanPauseChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
	}

	private void OnSourceChanged()
	{
		Controller.Source = Source;
	}

	private void OnVolumeChanged()
	{
		Controller.Volume = Volume;
	}

	private void OnIsMutedChanged()
	{
		Controller.IsMuted = IsMuted;
	}

	private void OnPositionChanged()
	{
		if (Position != _lastReceivedPosition)
		{
			Controller.Position = Position;
		}
	}

	public void Play()
	{
		if (CanPlay)
		{
			Controller.Play();
		}
	}

	public void Pause()
	{
		if (CanPause)
		{
			Controller.Pause();
		}
	}

	protected virtual void OnCurrentStateInvalidated()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		RoutedEventHandler currentStateInvalidated = _currentStateInvalidated;
		if (currentStateInvalidated != null)
		{
			currentStateInvalidated.Invoke((object)this, new RoutedEventArgs());
		}
	}
}
