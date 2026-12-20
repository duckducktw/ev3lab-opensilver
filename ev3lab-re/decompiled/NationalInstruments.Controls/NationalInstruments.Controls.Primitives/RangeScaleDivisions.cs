using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class RangeScaleDivisions : DependencyObject, IFreezable
{
	public static readonly DependencyProperty TickBrushProperty;

	public static readonly DependencyProperty TickThicknessProperty;

	public static readonly DependencyProperty TickVisibilityProperty;

	private bool _privateBackingFieldForProperty_TickBrush_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickThickness_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	[Category("Appearance")]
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

	[Category("Appearance")]
	public double TickThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(TickThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickThicknessProperty, (object)value);
		}
	}

	[Category("Appearance")]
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

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeScaleDivisions()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		TickBrushProperty = DependencyProperty.Register("TickBrush", typeof(Brush), typeof(RangeScaleDivisions), new PropertyMetadata((object)new SolidColorBrush(Colors.Black), (PropertyChangedCallback)TickBrushChangedShim));
		TickThicknessProperty = DependencyProperty.Register("TickThickness", typeof(double), typeof(RangeScaleDivisions), new PropertyMetadata((object)1.0, (PropertyChangedCallback)TickThicknessChangedShim));
		TickVisibilityProperty = DependencyProperty.Register("TickVisibility", typeof(Visibility), typeof(RangeScaleDivisions), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)TickVisibilityChangedShim));
	}

	private static void TickBrushChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleDivisions rangeScaleDivisions = (RangeScaleDivisions)(object)d;
		if (!rangeScaleDivisions._privateBackingFieldForProperty_TickBrush_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleDivisions.IsFrozen)
			{
				rangeScaleDivisions._privateBackingFieldForProperty_TickBrush_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleDivisions).SetValue(TickBrushProperty, e.OldValue);
				rangeScaleDivisions._privateBackingFieldForProperty_TickBrush_RevertingDependencyPropertyChange_SL = false;
				rangeScaleDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleDivisions);
			}
			e.OldValue.SafeSubpropertyChanged(rangeScaleDivisions.TickBrushSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(rangeScaleDivisions.TickBrushSubpropertyChanged_SL, subscribe: true);
			rangeScaleDivisions.OnSubpropertyChanged();
		}
	}

	private void TickBrushSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void TickThicknessChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleDivisions rangeScaleDivisions = (RangeScaleDivisions)(object)d;
		if (!rangeScaleDivisions._privateBackingFieldForProperty_TickThickness_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleDivisions.IsFrozen)
			{
				rangeScaleDivisions._privateBackingFieldForProperty_TickThickness_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleDivisions).SetValue(TickThicknessProperty, e.OldValue);
				rangeScaleDivisions._privateBackingFieldForProperty_TickThickness_RevertingDependencyPropertyChange_SL = false;
				rangeScaleDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleDivisions);
			}
			object newValue = e.NewValue;
			object obj = DependencyPropertyCallbacks.CoerceNonNegative<double>(d, newValue);
			if (!object.Equals(obj, newValue))
			{
				((DependencyObject)rangeScaleDivisions).SetValue(TickThicknessProperty, obj);
			}
			else
			{
				rangeScaleDivisions.OnSubpropertyChanged();
			}
		}
	}

	private static void TickVisibilityChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleDivisions rangeScaleDivisions = (RangeScaleDivisions)(object)d;
		if (!rangeScaleDivisions._privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleDivisions.IsFrozen)
			{
				rangeScaleDivisions._privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleDivisions).SetValue(TickVisibilityProperty, e.OldValue);
				rangeScaleDivisions._privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL = false;
				rangeScaleDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleDivisions);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<Visibility>(newValue))
			{
				rangeScaleDivisions._privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleDivisions).SetValue(TickVisibilityProperty, e.OldValue);
				rangeScaleDivisions._privateBackingFieldForProperty_TickVisibility_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'TickVisibility'.", newValue);
			}
			rangeScaleDivisions.OnSubpropertyChanged();
		}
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
