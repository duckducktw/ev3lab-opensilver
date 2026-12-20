using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

public class TimelineData : INotifyPropertyChanged
{
	private bool _supportsKeyFrames;

	private double _desiredHeight;

	private Collection<TimelineKeyFrameData> _keyFrames;

	private PropertyChangedEventHandler _propertyChanged;

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Need to be able to update collection for editing keyframes")]
	public Collection<TimelineKeyFrameData> KeyFrames
	{
		get
		{
			return _keyFrames;
		}
		set
		{
			_keyFrames = value;
			RaisePropertyChanged("Keyframes");
		}
	}

	public bool SupportsKeyFrames
	{
		get
		{
			return _supportsKeyFrames;
		}
		set
		{
			_supportsKeyFrames = value;
		}
	}

	public double DesiredHeight
	{
		get
		{
			return _desiredHeight;
		}
		set
		{
			_desiredHeight = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			_propertyChanged = (PropertyChangedEventHandler)Delegate.Combine(_propertyChanged, value);
		}
		remove
		{
			_propertyChanged = (PropertyChangedEventHandler)Delegate.Remove(_propertyChanged, value);
		}
	}

	public TimelineData()
	{
		_keyFrames = new Collection<TimelineKeyFrameData>(new Collection<TimelineKeyFrameData>());
	}

	private void RaisePropertyChanged(string propertyName)
	{
		_propertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected virtual void OnPropertyChanged()
	{
	}
}
