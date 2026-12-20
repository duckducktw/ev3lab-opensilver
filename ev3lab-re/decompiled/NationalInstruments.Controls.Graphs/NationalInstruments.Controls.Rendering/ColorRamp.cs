using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public abstract class ColorRamp : DependencyObject, IFreezable
{
	public static readonly DependencyProperty DurationProperty;

	public static readonly DependencyProperty DurationKindProperty;

	private bool _privateBackingFieldForProperty_Duration_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_DurationKind_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	public int Duration
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(DurationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DurationProperty, (object)value);
		}
	}

	public DurationKind DurationKind
	{
		get
		{
			return (DurationKind)((DependencyObject)this).GetValue(DurationKindProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DurationKindProperty, (object)value);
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

	public abstract void GetColorData(int[] colorData);

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ColorRamp()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		DurationProperty = DependencyProperty.Register("Duration", typeof(int), typeof(ColorRamp), new PropertyMetadata((object)10, (PropertyChangedCallback)DurationChangedShim));
		DurationKindProperty = DependencyProperty.Register("DurationKind", typeof(DurationKind), typeof(ColorRamp), new PropertyMetadata((object)DurationKind.Frames, (PropertyChangedCallback)DurationKindChangedShim));
	}

	private static void DurationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ColorRamp colorRamp = (ColorRamp)(object)d;
		if (!colorRamp._privateBackingFieldForProperty_Duration_RevertingDependencyPropertyChange_SL)
		{
			if (colorRamp.IsFrozen)
			{
				colorRamp._privateBackingFieldForProperty_Duration_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)colorRamp).SetValue(DurationProperty, e.OldValue);
				colorRamp._privateBackingFieldForProperty_Duration_RevertingDependencyPropertyChange_SL = false;
				colorRamp.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", colorRamp);
			}
			colorRamp.OnSubpropertyChanged();
		}
	}

	private static void DurationKindChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ColorRamp colorRamp = (ColorRamp)(object)d;
		if (!colorRamp._privateBackingFieldForProperty_DurationKind_RevertingDependencyPropertyChange_SL)
		{
			if (colorRamp.IsFrozen)
			{
				colorRamp._privateBackingFieldForProperty_DurationKind_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)colorRamp).SetValue(DurationKindProperty, e.OldValue);
				colorRamp._privateBackingFieldForProperty_DurationKind_RevertingDependencyPropertyChange_SL = false;
				colorRamp.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", colorRamp);
			}
			colorRamp.OnSubpropertyChanged();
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

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Implemented as part of SL Freezable pattern.")]
	protected virtual void FreezeProperties()
	{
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
