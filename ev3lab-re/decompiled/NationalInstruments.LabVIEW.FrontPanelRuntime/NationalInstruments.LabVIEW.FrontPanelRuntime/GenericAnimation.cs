using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Xml;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class GenericAnimation : INotifyPropertyChanged
{
	public static readonly DependencyProperty IsLVAnimationTransformProperty = DependencyProperty.RegisterAttached("IsLVAnimationTransform", typeof(bool), typeof(GenericAnimation), (PropertyMetadata)null);

	private Storyboard _storyboard;

	private string _name;

	private EventInfoEventType _trigger;

	private string _propertyTrigger;

	private Canvas _topLevelCanvas;

	private string _modelElementName;

	private bool _isexpanded;

	public Storyboard Storyboard
	{
		get
		{
			return _storyboard;
		}
		set
		{
			if (_storyboard != value)
			{
				_storyboard = value;
				NotifyPropertyChanged("Storyboard");
			}
		}
	}

	public EventInfoEventType Trigger
	{
		get
		{
			return _trigger;
		}
		set
		{
			_trigger = value;
			NotifyPropertyChanged("Trigger");
		}
	}

	public string PropertyTrigger
	{
		get
		{
			return _propertyTrigger;
		}
		set
		{
			_propertyTrigger = value;
			NotifyPropertyChanged("PropertyTrigger");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			NotifyPropertyChanged("Name");
		}
	}

	public RepeatBehavior RepeatBehavior
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((Timeline)_storyboard).RepeatBehavior;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((Timeline)_storyboard).RepeatBehavior = value;
			NotifyPropertyChanged("RepeatBehavior");
		}
	}

	public bool AutoReverse
	{
		get
		{
			return ((Timeline)_storyboard).AutoReverse;
		}
		set
		{
			((Timeline)_storyboard).AutoReverse = value;
			NotifyPropertyChanged("AutoReverse");
		}
	}

	public string ModelElementName
	{
		get
		{
			return _modelElementName;
		}
		set
		{
			_modelElementName = value;
		}
	}

	public Canvas TopLevelCanvas
	{
		get
		{
			return _topLevelCanvas;
		}
		set
		{
			_topLevelCanvas = value;
		}
	}

	public bool IsExpanded
	{
		get
		{
			return _isexpanded;
		}
		set
		{
			_isexpanded = value;
			NotifyPropertyChanged("IsExpanded");
		}
	}

	public FrameworkElement SelectedElement { get; set; }

	public double ScrollOffset { get; set; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public GenericAnimation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		_storyboard = new Storyboard();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "orig", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public GenericAnimation(GenericAnimation orig)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected Obj, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected Obj, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		Storyboard = new Storyboard();
		((Timeline)Storyboard).AutoReverse = ((Timeline)orig.Storyboard).AutoReverse;
		((Timeline)Storyboard).RepeatBehavior = ((Timeline)orig.Storyboard).RepeatBehavior;
		foreach (Timeline item in (PresentationFrameworkCollection<Timeline>)(object)orig.Storyboard.Children)
		{
			Timeline val = null;
			if (item is DoubleAnimation)
			{
				DoubleAnimation val2 = new DoubleAnimation();
				((Timeline)val2).BeginTime = ((item is DoubleAnimation) ? item : null).BeginTime;
				((Timeline)val2).Duration = ((item is DoubleAnimation) ? item : null).Duration;
				val2.From = ((DoubleAnimation)((item is DoubleAnimation) ? item : null)).From;
				val2.To = ((DoubleAnimation)((item is DoubleAnimation) ? item : null)).To;
				val = (Timeline)(object)val2;
			}
			else if (item is ColorAnimation)
			{
				ColorAnimation val3 = new ColorAnimation();
				((Timeline)val3).BeginTime = ((item is ColorAnimation) ? item : null).BeginTime;
				((Timeline)val3).Duration = ((item is ColorAnimation) ? item : null).Duration;
				val3.From = ((ColorAnimation)((item is ColorAnimation) ? item : null)).From;
				val3.To = ((ColorAnimation)((item is ColorAnimation) ? item : null)).To;
				val = (Timeline)(object)val3;
			}
			else if (item is DoubleAnimationUsingKeyFrames)
			{
				DoubleAnimationUsingKeyFrames val4 = new DoubleAnimationUsingKeyFrames();
				((Timeline)val4).BeginTime = ((item is DoubleAnimationUsingKeyFrames) ? item : null).BeginTime;
				((Timeline)val4).Duration = ((item is DoubleAnimationUsingKeyFrames) ? item : null).Duration;
				foreach (DoubleKeyFrame item2 in (PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)((item is DoubleAnimationUsingKeyFrames) ? item : null)).KeyFrames)
				{
					LinearDoubleKeyFrame val5 = new LinearDoubleKeyFrame();
					((DoubleKeyFrame)val5).KeyTime = item2.KeyTime;
					((DoubleKeyFrame)val5).Value = item2.Value;
					((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val4.KeyFrames).Add((DoubleKeyFrame)(object)val5);
				}
				val = (Timeline)(object)val4;
			}
			else if (item is ColorAnimationUsingKeyFrames)
			{
				ColorAnimationUsingKeyFrames val6 = new ColorAnimationUsingKeyFrames();
				((Timeline)val6).BeginTime = ((item is ColorAnimationUsingKeyFrames) ? item : null).BeginTime;
				((Timeline)val6).Duration = ((item is ColorAnimationUsingKeyFrames) ? item : null).Duration;
				foreach (ColorKeyFrame item3 in (PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)((item is ColorAnimationUsingKeyFrames) ? item : null)).KeyFrames)
				{
					LinearColorKeyFrame val7 = new LinearColorKeyFrame();
					((ColorKeyFrame)val7).KeyTime = item3.KeyTime;
					((ColorKeyFrame)val7).Value = item3.Value;
					((PresentationFrameworkCollection<ColorKeyFrame>)(object)val6.KeyFrames).Add((ColorKeyFrame)(object)val7);
				}
				val = (Timeline)(object)val6;
			}
			Storyboard.SetTargetName(val, Storyboard.GetTargetName(item));
			Storyboard.SetTargetProperty(val, Storyboard.GetTargetProperty(item));
			((PresentationFrameworkCollection<Timeline>)(object)Storyboard.Children).Add(val);
		}
		Trigger = orig.Trigger;
		PropertyTrigger = orig.PropertyTrigger;
		IsExpanded = orig.IsExpanded;
		ScrollOffset = orig.ScrollOffset;
		ModelElementName = orig.ModelElementName;
		TopLevelCanvas = orig.TopLevelCanvas;
		Name = orig.Name;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "f", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "f", Justification = "TODO")]
	public GenericAnimation(FrameworkElement f)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		_storyboard = new Storyboard();
	}

	public static int FindTransform(Type transformType, TransformGroup tg, bool first, Transform newTransform)
	{
		bool flag = true;
		int num = 0;
		foreach (Transform item in (PresentationFrameworkCollection<Transform>)(object)tg.Children)
		{
			if ((object)((object)item).GetType() == transformType)
			{
				object value = ((DependencyObject)item).GetValue(IsLVAnimationTransformProperty);
				if (value != null && (bool)value)
				{
					if (first && flag)
					{
						return num;
					}
					if (!first && !flag)
					{
						return num;
					}
					flag = false;
				}
			}
			num++;
		}
		((DependencyObject)newTransform).SetValue(IsLVAnimationTransformProperty, (object)true);
		((PresentationFrameworkCollection<Transform>)(object)tg.Children).Add(newTransform);
		return num;
	}

	private void NotifyPropertyChanged(string propname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propname));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "transformCount", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "writer", Justification = "TODO")]
	public void WriteAnimation(XmlWriter writer, ref int transformCount)
	{
	}
}
