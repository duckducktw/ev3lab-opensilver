using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ThumbSelectedInfo : INotifyPropertyChanged
{
	private object _value;

	private PropertyChangedEventHandler _propertyChanged;

	public int KeyframeIndex { get; set; }

	public Timeline Animation { get; set; }

	public object Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
			RaisePropertyChanged("Value");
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

	public void UpdateValue()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		if (Animation is DoubleAnimation)
		{
			if (KeyframeIndex == 0)
			{
				Value = ((DoubleAnimation)Animation).From.Value.ToString("G5", CultureInfo.CurrentCulture);
			}
			else
			{
				Value = ((DoubleAnimation)Animation).To.Value.ToString("G5", CultureInfo.CurrentCulture);
			}
		}
		else if (Animation is DoubleAnimationUsingKeyFrames)
		{
			Value = ((PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)Animation).KeyFrames)[KeyframeIndex].Value.ToString("G5", CultureInfo.CurrentCulture);
		}
		else if (Animation is ColorAnimation)
		{
			if (KeyframeIndex == 0)
			{
				Color value = ((ColorAnimation)Animation).From.Value;
				Value = (object)new SolidColorBrush(value);
			}
			else
			{
				Color value2 = ((ColorAnimation)Animation).To.Value;
				Value = value2;
			}
		}
		else if (Animation is ColorAnimationUsingKeyFrames)
		{
			Color value3 = ((PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)Animation).KeyFrames)[KeyframeIndex].Value;
			Value = value3;
		}
	}

	private void RaisePropertyChanged(string propertyName)
	{
		_propertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected virtual void OnPropertyChanged()
	{
	}
}
