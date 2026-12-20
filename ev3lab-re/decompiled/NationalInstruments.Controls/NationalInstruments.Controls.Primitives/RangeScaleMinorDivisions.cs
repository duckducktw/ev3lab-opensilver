using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class RangeScaleMinorDivisions : RangeScaleDivisions
{
	public static readonly DependencyProperty TickCountProperty;

	public static readonly DependencyProperty TrackLineAlignmentProperty;

	public static readonly DependencyProperty RelativeTickLengthProperty;

	private bool _privateBackingFieldForProperty_TickCount_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_RelativeTickLength_RevertingDependencyPropertyChange_SL;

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

	[Category("Appearance")]
	public double RelativeTickLength
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeTickLengthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeTickLengthProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeScaleMinorDivisions()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		TickCountProperty = DependencyProperty.Register("TickCount", typeof(int), typeof(RangeScaleMinorDivisions), new PropertyMetadata((object)1, (PropertyChangedCallback)TickCountChangedShim));
		TrackLineAlignmentProperty = DependencyProperty.Register("TrackLineAlignment", typeof(RelativeAlignment), typeof(RangeScaleMinorDivisions), new PropertyMetadata((object)RelativeAlignment.Near, (PropertyChangedCallback)TrackLineAlignmentChangedShim));
		RelativeTickLengthProperty = DependencyProperty.Register("RelativeTickLength", typeof(double), typeof(RangeScaleMinorDivisions), new PropertyMetadata((object)0.5, (PropertyChangedCallback)RelativeTickLengthChangedShim));
	}

	private static void TickCountChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMinorDivisions rangeScaleMinorDivisions = (RangeScaleMinorDivisions)(object)d;
		if (!rangeScaleMinorDivisions._privateBackingFieldForProperty_TickCount_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMinorDivisions.IsFrozen)
			{
				rangeScaleMinorDivisions._privateBackingFieldForProperty_TickCount_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMinorDivisions).SetValue(TickCountProperty, e.OldValue);
				rangeScaleMinorDivisions._privateBackingFieldForProperty_TickCount_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMinorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMinorDivisions);
			}
			rangeScaleMinorDivisions.OnSubpropertyChanged();
		}
	}

	private static void TrackLineAlignmentChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMinorDivisions rangeScaleMinorDivisions = (RangeScaleMinorDivisions)(object)d;
		if (!rangeScaleMinorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMinorDivisions.IsFrozen)
			{
				rangeScaleMinorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMinorDivisions).SetValue(TrackLineAlignmentProperty, e.OldValue);
				rangeScaleMinorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMinorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMinorDivisions);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<RelativeAlignment>(newValue))
			{
				rangeScaleMinorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMinorDivisions).SetValue(TrackLineAlignmentProperty, e.OldValue);
				rangeScaleMinorDivisions._privateBackingFieldForProperty_TrackLineAlignment_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'TrackLineAlignment'.", newValue);
			}
			rangeScaleMinorDivisions.OnSubpropertyChanged();
		}
	}

	private static void RelativeTickLengthChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScaleMinorDivisions rangeScaleMinorDivisions = (RangeScaleMinorDivisions)(object)d;
		if (!rangeScaleMinorDivisions._privateBackingFieldForProperty_RelativeTickLength_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScaleMinorDivisions.IsFrozen)
			{
				rangeScaleMinorDivisions._privateBackingFieldForProperty_RelativeTickLength_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScaleMinorDivisions).SetValue(RelativeTickLengthProperty, e.OldValue);
				rangeScaleMinorDivisions._privateBackingFieldForProperty_RelativeTickLength_RevertingDependencyPropertyChange_SL = false;
				rangeScaleMinorDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScaleMinorDivisions);
			}
			rangeScaleMinorDivisions.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}
}
