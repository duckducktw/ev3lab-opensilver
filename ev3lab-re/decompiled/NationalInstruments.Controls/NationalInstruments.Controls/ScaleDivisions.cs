using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class ScaleDivisions : DependencyObject, IFreezable
{
	private const string TickWidthPath = "TickSize.Width";

	private const string TickHeightPath = "TickSize.Height";

	private readonly LazyMap<string, Binding> _bindings;

	public static readonly DependencyProperty CountProperty;

	public static readonly DependencyProperty TickVisibilityProperty;

	public static readonly DependencyProperty TickMarkProperty;

	public static readonly DependencyProperty TickSizeProperty;

	public static readonly DependencyProperty BaselineAlignmentProperty;

	public static readonly DependencyProperty TickBrushProperty;

	private bool _privateBackingFieldForProperty_Count_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickMark_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickSize_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_BaselineAlignment_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickBrush_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	public int Count
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(CountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CountProperty, (object)value);
		}
	}

	public Visibility TickVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(TickVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TickVisibilityProperty, (object)value);
		}
	}

	public TickShape TickMark
	{
		get
		{
			return (TickShape)((DependencyObject)this).GetValue(TickMarkProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickMarkProperty, (object)value);
		}
	}

	public Size TickSize
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(TickSizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TickSizeProperty, (object)value);
		}
	}

	public RelativeAlignment BaselineAlignment
	{
		get
		{
			return (RelativeAlignment)((DependencyObject)this).GetValue(BaselineAlignmentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BaselineAlignmentProperty, (object)value);
		}
	}

	public Brush TickBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(TickBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickBrushProperty, (object)value);
		}
	}

	public bool IsFrozen => _privateBackingFieldForProperty_IsFrozen;

	event EventHandler IFreezable.SubpropertyChanged
	{
		add
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
		remove
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
	}

	public ScaleDivisions()
	{
		_bindings = new LazyMap<string, Binding>(this.CreateBinding);
	}

	public virtual void SetTickBindings(UIElement tick, ScalePresenter presenter)
	{
		tick.GuardParam<UIElement>("tick").NotNull();
		BindingOperations.SetBinding((DependencyObject)(object)tick, UIElement.VisibilityProperty, (BindingBase)(object)GetBinding(TickVisibilityProperty.GetName(typeof(ScaleDivisions))));
		FrameworkElement val = (FrameworkElement)(object)((tick is FrameworkElement) ? tick : null);
		if (val == null)
		{
			return;
		}
		if (val is Shape)
		{
			Binding val2 = ((presenter != null && presenter.Owner != null && TickBrush == null) ? presenter.Owner.CreateBinding(Control.ForegroundProperty.GetName(typeof(Control))) : GetBinding(TickBrushProperty.GetName(typeof(ScaleDivisions))));
			val.SetBinding(Shape.FillProperty, val2);
			if (val is Line)
			{
				val.SetBinding(Line.Y2Property, GetBinding("TickSize.Height"));
			}
		}
		val.SetBinding(FrameworkElement.WidthProperty, GetBinding("TickSize.Width"));
		val.SetBinding(FrameworkElement.HeightProperty, GetBinding("TickSize.Height"));
	}

	protected Binding GetBinding(string propertyPath)
	{
		return _bindings[propertyPath];
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ScaleDivisions()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected Obj, but got Unknown
		CountProperty = DependencyProperty.Register("Count", typeof(int), typeof(ScaleDivisions), new PropertyMetadata((object)10, (PropertyChangedCallback)CountChangedShim));
		TickVisibilityProperty = DependencyProperty.Register("TickVisibility", typeof(Visibility), typeof(ScaleDivisions), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)TickVisibilityChangedShim));
		TickMarkProperty = DependencyProperty.Register("TickMark", typeof(TickShape), typeof(ScaleDivisions), new PropertyMetadata((object)TickShape.Rectangle, (PropertyChangedCallback)TickMarkChangedShim));
		TickSizeProperty = DependencyProperty.Register("TickSize", typeof(Size), typeof(ScaleDivisions), new PropertyMetadata((object)new Size(1.0, 5.0), (PropertyChangedCallback)TickSizeChangedShim));
		BaselineAlignmentProperty = DependencyProperty.Register("BaselineAlignment", typeof(RelativeAlignment), typeof(ScaleDivisions), new PropertyMetadata((object)RelativeAlignment.Near, (PropertyChangedCallback)BaselineAlignmentChangedShim));
		TickBrushProperty = DependencyProperty.Register("TickBrush", typeof(Brush), typeof(ScaleDivisions), new PropertyMetadata((object)null, (PropertyChangedCallback)TickBrushChangedShim));
	}

	private static void CountChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisions scaleDivisions = (ScaleDivisions)(object)d;
		if (!scaleDivisions._privateBackingFieldForProperty_Count_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisions.IsFrozen)
			{
				scaleDivisions._privateBackingFieldForProperty_Count_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisions).SetValue(CountProperty, e.OldValue);
				scaleDivisions._privateBackingFieldForProperty_Count_RevertingDependencyPropertyChange_SL = false;
				scaleDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisions);
			}
			object newValue = e.NewValue;
			object obj = DependencyPropertyCallbacks.CoerceNonNegative<int>(d, newValue);
			if (!object.Equals(obj, newValue))
			{
				((DependencyObject)scaleDivisions).SetValue(CountProperty, obj);
			}
			else
			{
				scaleDivisions.OnSubpropertyChanged();
			}
		}
	}

	private static void TickVisibilityChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisions scaleDivisions = (ScaleDivisions)(object)d;
		if (!scaleDivisions._privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisions.IsFrozen)
			{
				scaleDivisions._privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisions).SetValue(TickVisibilityProperty, e.OldValue);
				scaleDivisions._privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL = false;
				scaleDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisions);
			}
			scaleDivisions.OnSubpropertyChanged();
		}
	}

	private static void TickMarkChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisions scaleDivisions = (ScaleDivisions)(object)d;
		if (!scaleDivisions._privateBackingFieldForProperty_TickMark_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisions.IsFrozen)
			{
				scaleDivisions._privateBackingFieldForProperty_TickMark_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisions).SetValue(TickMarkProperty, e.OldValue);
				scaleDivisions._privateBackingFieldForProperty_TickMark_RevertingDependencyPropertyChange_SL = false;
				scaleDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisions);
			}
			scaleDivisions.OnSubpropertyChanged();
		}
	}

	private static void TickSizeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisions scaleDivisions = (ScaleDivisions)(object)d;
		if (!scaleDivisions._privateBackingFieldForProperty_TickSize_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisions.IsFrozen)
			{
				scaleDivisions._privateBackingFieldForProperty_TickSize_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisions).SetValue(TickSizeProperty, e.OldValue);
				scaleDivisions._privateBackingFieldForProperty_TickSize_RevertingDependencyPropertyChange_SL = false;
				scaleDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisions);
			}
			scaleDivisions.OnSubpropertyChanged();
		}
	}

	private static void BaselineAlignmentChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisions scaleDivisions = (ScaleDivisions)(object)d;
		if (!scaleDivisions._privateBackingFieldForProperty_BaselineAlignment_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisions.IsFrozen)
			{
				scaleDivisions._privateBackingFieldForProperty_BaselineAlignment_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisions).SetValue(BaselineAlignmentProperty, e.OldValue);
				scaleDivisions._privateBackingFieldForProperty_BaselineAlignment_RevertingDependencyPropertyChange_SL = false;
				scaleDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisions);
			}
			scaleDivisions.OnSubpropertyChanged();
		}
	}

	private static void TickBrushChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisions scaleDivisions = (ScaleDivisions)(object)d;
		if (!scaleDivisions._privateBackingFieldForProperty_TickBrush_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisions.IsFrozen)
			{
				scaleDivisions._privateBackingFieldForProperty_TickBrush_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisions).SetValue(TickBrushProperty, e.OldValue);
				scaleDivisions._privateBackingFieldForProperty_TickBrush_RevertingDependencyPropertyChange_SL = false;
				scaleDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisions);
			}
			e.OldValue.SafeSubpropertyChanged(scaleDivisions.TickBrushSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(scaleDivisions.TickBrushSubpropertyChanged_SL, subscribe: true);
			scaleDivisions.OnSubpropertyChanged();
		}
	}

	private void TickBrushSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	public void Freeze()
	{
		if (!IsFrozen)
		{
			FreezeProperties();
			_privateBackingFieldForEvent_SubpropertyChanged = null;
			_privateBackingFieldForProperty_IsFrozen = true;
		}
	}

	protected virtual void FreezeProperties()
	{
		TickBrush.SafeFreeze<Brush>();
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	protected void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}
}
