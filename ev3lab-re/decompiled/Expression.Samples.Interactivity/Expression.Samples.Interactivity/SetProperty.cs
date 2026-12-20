using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Interactivity;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Expression.Samples.Interactivity.DataHelpers;

namespace Expression.Samples.Interactivity;

public class SetProperty : TargetedTriggerAction<DependencyObject>
{
	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(SetProperty), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PropertyNameProperty = DependencyProperty.Register("PropertyName", typeof(string), typeof(SetProperty), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty EaseProperty = DependencyProperty.Register("Ease", typeof(IEasingFunction), typeof(SetProperty), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty DurationProperty = DependencyProperty.Register("Duration", typeof(Duration), typeof(SetProperty), new PropertyMetadata((object)new Duration(TimeSpan.FromSeconds(0.25))));

	public static readonly DependencyProperty IncrementProperty = DependencyProperty.Register("Increment", typeof(bool), typeof(SetProperty), new PropertyMetadata((PropertyChangedCallback)null));

	public object Value
	{
		get
		{
			return ((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, value);
		}
	}

	public string PropertyName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(PropertyNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PropertyNameProperty, (object)value);
		}
	}

	public IEasingFunction Ease
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (IEasingFunction)((DependencyObject)this).GetValue(EaseProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EaseProperty, (object)value);
		}
	}

	public Duration Duration
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Duration)((DependencyObject)this).GetValue(DurationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(DurationProperty, (object)value);
		}
	}

	public bool Increment
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IncrementProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IncrementProperty, (object)value);
		}
	}

	protected override void Invoke(object parameter)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected Obj, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected Obj, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected Obj, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected Obj, but got Unknown
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected Obj, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected Obj, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(PropertyName) || Target == null)
		{
			return;
		}
		Type type = ((object)Target).GetType();
		PropertyInfo property = type.GetProperty(PropertyName);
		if ((object)property == null)
		{
			throw new ArgumentException("Cannot find property " + PropertyName + " on object " + ((object)Target).GetType().Name);
		}
		if (!property.CanWrite)
		{
			throw new ArgumentException("Property is read-only " + PropertyName + " on object " + ((object)Target).GetType().Name);
		}
		object obj = Value;
		TypeConverter typeConverter = ConverterHelper.GetTypeConverter(property.PropertyType);
		Exception ex = null;
		try
		{
			if (typeConverter != null && Value != null && typeConverter.CanConvertFrom(Value.GetType()))
			{
				obj = typeConverter.ConvertFrom(Value);
			}
			object obj2 = property.GetValue(Target, null);
			if (Increment)
			{
				obj = Add(obj, obj2);
			}
			Duration duration = Duration;
			if (duration.HasTimeSpan)
			{
				if (typeof(FrameworkElement).IsAssignableFrom(type) && (PropertyName == "Width" || PropertyName == "Height") && double.IsNaN((double)obj2))
				{
					FrameworkElement val = (FrameworkElement)Target;
					obj2 = ((!(PropertyName == "Width")) ? ((object)val.ActualHeight) : ((object)val.ActualWidth));
				}
				Storyboard val2 = new Storyboard();
				Timeline val4;
				if (typeof(double).IsAssignableFrom(property.PropertyType))
				{
					DoubleAnimation val3 = new DoubleAnimation();
					val3.From = (double)obj2;
					val3.To = (double)obj;
					val3.EasingFunction = Ease;
					val4 = (Timeline)(object)val3;
				}
				else if (typeof(Color).IsAssignableFrom(property.PropertyType))
				{
					ColorAnimation val5 = new ColorAnimation();
					val5.From = (Color)obj2;
					val5.To = (Color)obj;
					val5.EasingFunction = Ease;
					val4 = (Timeline)(object)val5;
				}
				else if (typeof(Point).IsAssignableFrom(property.PropertyType))
				{
					PointAnimation val6 = new PointAnimation();
					val6.From = (Point)obj2;
					val6.To = (Point)obj;
					val6.EasingFunction = Ease;
					val4 = (Timeline)(object)val6;
				}
				else
				{
					ObjectAnimationUsingKeyFrames val7 = new ObjectAnimationUsingKeyFrames();
					DiscreteObjectKeyFrame val8 = new DiscreteObjectKeyFrame();
					((ObjectKeyFrame)val8).KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0L));
					((ObjectKeyFrame)val8).Value = obj2;
					DiscreteObjectKeyFrame val9 = new DiscreteObjectKeyFrame();
					Duration duration2 = Duration;
					((ObjectKeyFrame)val9).KeyTime = KeyTime.FromTimeSpan(duration2.TimeSpan);
					((ObjectKeyFrame)val9).Value = obj;
					((PresentationFrameworkCollection<ObjectKeyFrame>)(object)val7.KeyFrames).Add((ObjectKeyFrame)(object)val8);
					((PresentationFrameworkCollection<ObjectKeyFrame>)(object)val7.KeyFrames).Add((ObjectKeyFrame)(object)val9);
					val4 = (Timeline)(object)val7;
				}
				val4.Duration = Duration;
				((PresentationFrameworkCollection<Timeline>)(object)val2.Children).Add(val4);
				Storyboard.SetTarget((Timeline)(object)val2, Target);
				Storyboard.SetTargetProperty((Timeline)(object)val2, new PropertyPath(property.Name, new object[0]));
				val2.Begin();
			}
			else
			{
				property.SetValue(Target, obj, new object[0]);
			}
		}
		catch (FormatException ex2)
		{
			ex = ex2;
		}
		catch (ArgumentException ex3)
		{
			ex = ex3;
		}
		catch (MethodAccessException ex4)
		{
			ex = ex4;
		}
		if (ex != null)
		{
			throw new ArgumentException(ex.Message);
		}
	}

	private static object Add(object a, object b)
	{
		if ((object)a.GetType() != b.GetType())
		{
			throw new Exception("Types must match");
		}
		Type type = a.GetType();
		if ((object)type == typeof(double))
		{
			return (double)a + (double)b;
		}
		if ((object)type == typeof(int))
		{
			return (int)a + (int)b;
		}
		if ((object)type == typeof(string))
		{
			return (string)a + (string)b;
		}
		if ((object)type == typeof(float))
		{
			return (float)a + (float)b;
		}
		MethodInfo method = type.GetMethod("op_Addition");
		if ((object)method != null)
		{
			return method.Invoke(null, new object[2] { a, b });
		}
		throw new Exception("Unable to add type " + type);
	}

	static SetProperty()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
	}
}
