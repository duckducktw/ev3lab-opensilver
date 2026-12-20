using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class RangeScaleMajorDivisions : RangeScaleDivisions
{
	public static readonly DependencyProperty TickCountProperty;

	public static readonly DependencyProperty TickLabelBrushProperty;

	public static readonly DependencyProperty TickLabelFormatProperty;

	public static readonly DependencyProperty TickLabelOrientationProperty;

	public static readonly DependencyProperty TickLabelVisibilityProperty;

	public static readonly DependencyProperty TrackLineAlignmentProperty;

	public static readonly DependencyProperty TickLengthProperty;

	private bool _privateBackingFieldForProperty_TickCount_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickLabelBrush_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickLabelFormat_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickLabelOrientation_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickLabelVisibility_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TickLength_RevertingDependencyPropertyChange_SL;

	[Category("Appearance")]
	public int TickCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(TickCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickCountProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush TickLabelBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(TickLabelBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickLabelBrushProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public ValueFormatter TickLabelFormat
	{
		get
		{
			return (ValueFormatter)((DependencyObject)this).GetValue(TickLabelFormatProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickLabelFormatProperty, (object)value);
		}
	}

	[Category("Layout")]
	public RelativeOrientation TickLabelOrientation
	{
		get
		{
			return (RelativeOrientation)((DependencyObject)this).GetValue(TickLabelOrientationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickLabelOrientationProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Visibility TickLabelVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(TickLabelVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TickLabelVisibilityProperty, (object)value);
		}
	}

	[Category("Layout")]
	public RelativeAlignment TrackLineAlignment
	{
		get
		{
			return (RelativeAlignment)((DependencyObject)this).GetValue(TrackLineAlignmentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TrackLineAlignmentProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double TickLength
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(TickLengthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickLengthProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeScaleMajorDivisions()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_006e: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		TickCountProperty = DependencyProperty.Register("TickCount", typeof(int), typeof(RangeScaleMajorDivisions), new PropertyMetadata((object)(-1), (PropertyChangedCallback)TickCountChangedShim));
		TickLabelBrushProperty = DependencyProperty.Register("TickLabelBrush", typeof(Brush), typeof(RangeScaleMajorDivisions), new PropertyMetadata((object)new SolidColorBrush(Colors.Black), (PropertyChangedCallback)TickLabelBrushChangedShim));
		TickLabelFormatProperty = DependencyProperty.Register("TickLabelFormat", typeof(ValueFormatter), typeof(RangeScaleMajorDivisions), new PropertyMetadata((object)null, (PropertyChangedCallback)TickLabelFormatChangedShim));
		TickLabelOrientationProperty = DependencyProperty.Register("TickLabelOrientation", typeof(RelativeOrientation), typeof(RangeScaleMajorDivisions), new PropertyMetadata((object)RelativeOrientation.None, (PropertyChangedCallback)TickLabelOrientationChangedShim));
		TickLabelVisibilityProperty = DependencyProperty.Register("TickLabelVisibility", typeof(Visibility), typeof(RangeScaleMajorDivisions), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)TickLabelVisibilityChangedShim));
		TrackLineAlignmentProperty = DependencyProperty.Register("TrackLineAlignment", typeof(RelativeAlignment), typeof(RangeScaleMajorDivisions), new PropertyMetadata((object)RelativeAlignment.Near, (PropertyChangedCallback)TrackLineAlignmentChangedShim));
		TickLengthProperty = DependencyProperty.Register("TickLength", typeof(double), typeof(RangeScaleMajorDivisions), new PropertyMetadata((object)5.0, (PropertyChangedCallback)TickLengthChangedShim));
	}

	private static void TickCountChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMajorDivisions rangeScaleMajorDivisions = (RangeScaleMajorDivisions)(object)d;
		if (!rangeScaleMajorDivisions._privateBackingFieldForProperty_TickCount_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMajorDivisions.IsFrozen)
			{
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickCount_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TickCountProperty, e.OldValue);
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickCount_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMajorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMajorDivisions);
			}
			rangeScaleMajorDivisions.OnSubpropertyChanged();
		}
	}

	private static void TickLabelBrushChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMajorDivisions rangeScaleMajorDivisions = (RangeScaleMajorDivisions)(object)d;
		if (!rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelBrush_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMajorDivisions.IsFrozen)
			{
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelBrush_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TickLabelBrushProperty, e.OldValue);
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelBrush_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMajorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMajorDivisions);
			}
			e.OldValue.SafeSubpropertyChanged(rangeScaleMajorDivisions.TickLabelBrushSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(rangeScaleMajorDivisions.TickLabelBrushSubpropertyChanged_SL, subscribe: true);
			rangeScaleMajorDivisions.OnSubpropertyChanged();
		}
	}

	private void TickLabelBrushSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void TickLabelFormatChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMajorDivisions rangeScaleMajorDivisions = (RangeScaleMajorDivisions)(object)d;
		if (!rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelFormat_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMajorDivisions.IsFrozen)
			{
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelFormat_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TickLabelFormatProperty, e.OldValue);
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelFormat_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMajorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMajorDivisions);
			}
			e.OldValue.SafeSubpropertyChanged(rangeScaleMajorDivisions.TickLabelFormatSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(rangeScaleMajorDivisions.TickLabelFormatSubpropertyChanged_SL, subscribe: true);
			rangeScaleMajorDivisions.OnSubpropertyChanged();
		}
	}

	private void TickLabelFormatSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void TickLabelOrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMajorDivisions rangeScaleMajorDivisions = (RangeScaleMajorDivisions)(object)d;
		if (!rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelOrientation_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMajorDivisions.IsFrozen)
			{
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelOrientation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TickLabelOrientationProperty, e.OldValue);
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelOrientation_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMajorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMajorDivisions);
			}
			object newValue = e.NewValue;
			object obj = TickLabelOrientationCoerce(d, newValue);
			if (!object.Equals(obj, newValue))
			{
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TickLabelOrientationProperty, obj);
			}
			else
			{
				rangeScaleMajorDivisions.OnSubpropertyChanged();
			}
		}
	}

	private static void TickLabelVisibilityChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMajorDivisions rangeScaleMajorDivisions = (RangeScaleMajorDivisions)(object)d;
		if (!rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelVisibility_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMajorDivisions.IsFrozen)
			{
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelVisibility_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TickLabelVisibilityProperty, e.OldValue);
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelVisibility_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMajorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMajorDivisions);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<Visibility>(newValue))
			{
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelVisibility_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TickLabelVisibilityProperty, e.OldValue);
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLabelVisibility_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'TickLabelVisibility'.", newValue);
			}
			rangeScaleMajorDivisions.OnSubpropertyChanged();
		}
	}

	private static void TrackLineAlignmentChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMajorDivisions rangeScaleMajorDivisions = (RangeScaleMajorDivisions)(object)d;
		if (!rangeScaleMajorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMajorDivisions.IsFrozen)
			{
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TrackLineAlignmentProperty, e.OldValue);
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMajorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMajorDivisions);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<RelativeAlignment>(newValue))
			{
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TrackLineAlignmentProperty, e.OldValue);
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'TrackLineAlignment'.", newValue);
			}
			rangeScaleMajorDivisions.OnSubpropertyChanged();
		}
	}

	private static void TickLengthChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMajorDivisions rangeScaleMajorDivisions = (RangeScaleMajorDivisions)(object)d;
		if (!rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLength_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMajorDivisions.IsFrozen)
			{
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLength_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TickLengthProperty, e.OldValue);
				rangeScaleMajorDivisions._privateBackingFieldForProperty_TickLength_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMajorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMajorDivisions);
			}
			object newValue = e.NewValue;
			object obj = DependencyPropertyCallbacks.CoerceNonNegative<double>(d, newValue);
			if (!object.Equals(obj, newValue))
			{
				((DependencyObject)rangeScaleMajorDivisions).SetValue(TickLengthProperty, obj);
			}
			else
			{
				rangeScaleMajorDivisions.OnSubpropertyChanged();
			}
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		TickLabelBrush.SafeFreeze<Brush>();
		TickLabelFormat.SafeFreeze();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sender", Justification = "Must match Boilen template.")]
	private static object TickLabelOrientationCoerce(DependencyObject sender, object value)
	{
		if (value == null)
		{
			return RelativeOrientation.None;
		}
		return value;
	}
}
