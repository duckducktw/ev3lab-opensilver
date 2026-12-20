using System;
using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Silverlight.Testing.Client;

[TemplatePart(Name = "FixedHeader", Type = typeof(object))]
[TemplateVisualState(Name = "PositionLeft", GroupName = "SlidePosition")]
[TemplateVisualState(Name = "PositionRight", GroupName = "SlidePosition")]
[TemplateVisualState(Name = "PositionNormal", GroupName = "SlidePosition")]
[TemplatePart(Name = "Header", Type = typeof(object))]
[TemplatePart(Name = "Content", Type = typeof(object))]
public class Slide : ContentControl
{
	private const string GroupPosition = "SlidePosition";

	private const string StatePositionLeft = "PositionLeft";

	private const string StatePositionRight = "PositionRight";

	private const string StatePositionNormal = "PositionNormal";

	private const string PartContent = "Content";

	private const string PartHeader = "Header";

	private const string PartFixedHeader = "FixedHeader";

	private SlideManager _parent;

	public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register("Header", typeof(object), typeof(Slide), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty FixedHeaderProperty = DependencyProperty.Register("FixedHeader", typeof(object), typeof(Slide), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PositionProperty = DependencyProperty.Register("Position", typeof(SlidePosition), typeof(Slide), new PropertyMetadata((object)SlidePosition.Normal, (PropertyChangedCallback)OnPositionPropertyChanged));

	public object Header
	{
		get
		{
			return ((DependencyObject)this).GetValue(HeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderProperty, value);
		}
	}

	public object FixedHeader
	{
		get
		{
			return ((DependencyObject)this).GetValue(FixedHeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FixedHeaderProperty, value);
		}
	}

	public SlidePosition Position
	{
		get
		{
			return (SlidePosition)((DependencyObject)this).GetValue(PositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PositionProperty, (object)value);
		}
	}

	public SlideManager SlideManager
	{
		get
		{
			return _parent;
		}
		set
		{
			_parent = value;
		}
	}

	public event EventHandler SlideChanged;

	private static void OnPositionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Slide slide = d as Slide;
		SlidePosition slidePosition = (SlidePosition)e.NewValue;
		if (slidePosition != SlidePosition.Left && slidePosition != SlidePosition.Normal && slidePosition != SlidePosition.Right)
		{
			d.SetValue(e.Property, e.OldValue);
		}
		else
		{
			slide.UpdateVisualState(useTransitions: true, slidePosition);
		}
	}

	public Slide()
	{
		base.DefaultStyleKey = typeof(Slide);
	}

	public void RemoveFromManager()
	{
		if (_parent != null)
		{
			_parent.Remove(this);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		VisualStateGroup val = VisualStates.TryGetVisualStateGroup((DependencyObject)(object)this, "SlidePosition");
		if (val != null)
		{
			val.CurrentStateChanged += OnCurrentStateChanged;
		}
		UpdateVisualState(useTransitions: false, Position);
	}

	protected void OnSlideChanged()
	{
		SlideChanged?.Invoke(this, EventArgs.Empty);
	}

	private void OnCurrentStateChanged(object sender, VisualStateChangedEventArgs e)
	{
		if (e.NewState.Name != "PositionNormal")
		{
			((UIElement)this).Visibility = (Visibility)1;
			OnSlideChanged();
		}
	}

	public override string ToString()
	{
		string name = ((FrameworkElement)this).Name;
		if (!string.IsNullOrEmpty(name))
		{
			return name + " : " + ((object)this).ToString();
		}
		return ((object)this).ToString();
	}

	private void UpdateVisualState(bool useTransitions, SlidePosition sp)
	{
		string text = Position switch
		{
			SlidePosition.Left => "PositionLeft", 
			SlidePosition.Right => "PositionRight", 
			_ => "PositionNormal", 
		};
		((UIElement)this).Visibility = (Visibility)0;
		VisualStateManager.GoToState((Control)(object)this, text, false);
	}

	static Slide()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
	}
}
