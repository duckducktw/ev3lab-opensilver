using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media.Animation;

namespace NationalInstruments.ShellControls;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Animatable", Justification = "TODO")]
public class DoubleAnimatableProperty : DependencyObject, INotifyPropertyChanged
{
	private static readonly DependencyProperty _animatedValueProperty = DependencyProperty.Register("AnimatedValue", typeof(double), typeof(DoubleAnimatableProperty), (PropertyMetadata)(object)new FrameworkPropertyMetadata(1.0, OnAnimatedValueChanged));

	private double _value;

	private bool _animate;

	private DoubleAnimation _animation;

	private Storyboard _storyboard;

	public bool Animate
	{
		get
		{
			return _animate;
		}
		set
		{
			_animate = value;
			OnPropertyChanged("Animate");
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "This is standard")]
	public double Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (_value != value)
			{
				_value = value;
				OnPropertyChanged("Value");
				UpdateAnimatedValue();
			}
		}
	}

	public double AnimatedValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(_animatedValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(_animatedValueProperty, (object)value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public DoubleAnimatableProperty()
		: this(0.0)
	{
	}

	public DoubleAnimatableProperty(double initialValue)
		: this(initialValue, animate: true)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "animate", Justification = "TODO")]
	public DoubleAnimatableProperty(double initialValue, bool animate)
	{
		_value = initialValue;
		AnimatedValue = initialValue;
		_animate = false;
	}

	private static void OnAnimatedValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DoubleAnimatableProperty doubleAnimatableProperty = (DoubleAnimatableProperty)(object)d;
		doubleAnimatableProperty.OnPropertyChanged("AnimatedValue");
	}

	protected virtual void UpdateAnimatedValue()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		if (!Animate)
		{
			AnimatedValue = Value;
			return;
		}
		double animatedValue = AnimatedValue;
		if (_storyboard != null)
		{
			_storyboard.Stop();
			AnimatedValue = animatedValue;
		}
		if (_animation == null)
		{
			_animation = new DoubleAnimation();
			_storyboard = new Storyboard();
			((Timeline)_animation).Duration = new Duration(TimeSpan.FromMilliseconds(200.0));
			((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).Add((Timeline)(object)_animation);
			Storyboard.SetTarget((Timeline)(object)_animation, (DependencyObject)(object)this);
			Storyboard.SetTargetProperty((Timeline)(object)_animation, new PropertyPath("AnimatedValue", new object[0]));
		}
		_animation.From = animatedValue;
		_animation.To = _value;
		_storyboard.Begin();
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	static DoubleAnimatableProperty()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
	}
}
