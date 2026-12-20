using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Interactivity;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Expression.Samples.Interactivity.DataHelpers;

namespace Expression.Samples.Interactivity;

public class FluidBindProperty : Behavior<FrameworkElement>
{
	public static readonly DependencyProperty BindingProperty = DependencyProperty.Register("Binding", typeof(Binding), typeof(FluidBindProperty), new PropertyMetadata((PropertyChangedCallback)HandleBindingChanged));

	public static readonly DependencyProperty DurationProperty = DependencyProperty.Register("Duration", typeof(Duration), typeof(FluidBindProperty), new PropertyMetadata((object)new Duration(TimeSpan.FromSeconds(0.25))));

	public static readonly DependencyProperty PropertyNameProperty = DependencyProperty.Register("PropertyName", typeof(string), typeof(FluidBindProperty), new PropertyMetadata((PropertyChangedCallback)null));

	private BindingListener listener;

	public static readonly DependencyProperty EaseProperty = DependencyProperty.Register("Ease", typeof(IEasingFunction), typeof(FluidBindProperty), new PropertyMetadata((PropertyChangedCallback)null));

	public Binding Binding
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Binding)((DependencyObject)this).GetValue(BindingProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BindingProperty, (object)value);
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

	public FluidBindProperty()
	{
		listener = new BindingListener(HandleBindingValueChanged);
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		listener.Element = AssociatedObject;
	}

	protected override void OnDetaching()
	{
		base.OnDetaching();
		listener.Element = null;
	}

	private void HandleBindingValueChanged(object sender, BindingChangedEventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		object value = listener.Value;
		FrameworkElement target = AssociatedObject;
		AnimateTo(target, PropertyName, value, Duration, Ease, increment: false);
	}

	internal static void AnimateTo(FrameworkElement target, string propertyName, object value, Duration duration, IEasingFunction ease, bool increment)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Expected Obj, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected Obj, but got Unknown
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected Obj, but got Unknown
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected Obj, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(propertyName) || target == null)
		{
			return;
		}
		PropertyInfo property = ((object)target).GetType().GetProperty(propertyName);
		if ((object)property == null)
		{
			throw new ArgumentException("Cannot find property " + propertyName + " on object " + ((object)target).GetType().Name);
		}
		if (!property.CanWrite)
		{
			throw new ArgumentException("Property is read-only " + propertyName + " on object " + ((object)target).GetType().Name);
		}
		object obj = value;
		TypeConverter typeConverter = ConverterHelper.GetTypeConverter(property.PropertyType);
		Exception ex = null;
		try
		{
			if (typeConverter != null && value != null && typeConverter.CanConvertFrom(value.GetType()))
			{
				obj = typeConverter.ConvertFrom(value);
			}
			object obj2 = property.GetValue(target, null);
			if (increment)
			{
				obj = Add(obj, obj2);
			}
			if (duration.HasTimeSpan)
			{
				if (typeof(FrameworkElement).IsAssignableFrom(((object)target).GetType()) && (propertyName == "Width" || propertyName == "Height") && double.IsNaN((double)obj2))
				{
					obj2 = ((!(propertyName == "Width")) ? ((object)target.ActualHeight) : ((object)target.ActualWidth));
				}
				Storyboard val = new Storyboard();
				Timeline val3;
				if (typeof(double).IsAssignableFrom(property.PropertyType))
				{
					DoubleAnimation val2 = new DoubleAnimation();
					val2.From = (double)obj2;
					val2.To = (double)obj;
					val2.EasingFunction = ease;
					val3 = (Timeline)(object)val2;
				}
				else if (typeof(Color).IsAssignableFrom(property.PropertyType))
				{
					ColorAnimation val4 = new ColorAnimation();
					val4.From = (Color)obj2;
					val4.To = (Color)obj;
					val4.EasingFunction = ease;
					val3 = (Timeline)(object)val4;
				}
				else if (typeof(Point).IsAssignableFrom(property.PropertyType))
				{
					PointAnimation val5 = new PointAnimation();
					val5.From = (Point)obj2;
					val5.To = (Point)obj;
					val5.EasingFunction = ease;
					val3 = (Timeline)(object)val5;
				}
				else
				{
					ObjectAnimationUsingKeyFrames val6 = new ObjectAnimationUsingKeyFrames();
					DiscreteObjectKeyFrame val7 = new DiscreteObjectKeyFrame();
					((ObjectKeyFrame)val7).KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0L));
					((ObjectKeyFrame)val7).Value = obj2;
					DiscreteObjectKeyFrame val8 = new DiscreteObjectKeyFrame();
					((ObjectKeyFrame)val8).KeyTime = KeyTime.FromTimeSpan(duration.TimeSpan);
					((ObjectKeyFrame)val8).Value = obj;
					((PresentationFrameworkCollection<ObjectKeyFrame>)(object)val6.KeyFrames).Add((ObjectKeyFrame)(object)val7);
					((PresentationFrameworkCollection<ObjectKeyFrame>)(object)val6.KeyFrames).Add((ObjectKeyFrame)(object)val8);
					val3 = (Timeline)(object)val6;
				}
				val3.Duration = duration;
				((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add(val3);
				Storyboard.SetTarget((Timeline)(object)val, (DependencyObject)(object)target);
				Storyboard.SetTargetProperty((Timeline)(object)val, new PropertyPath(property.Name, new object[0]));
				val.Begin();
			}
			else
			{
				property.SetValue(target, obj, new object[0]);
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

	internal static object Add(object a, object b)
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

	private static void HandleBindingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((FluidBindProperty)(object)sender).OnBindingChanged(e);
	}

	protected virtual void OnBindingChanged(DependencyPropertyChangedEventArgs e)
	{
		listener.Binding = Binding;
	}

	static FluidBindProperty()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
	}
}
