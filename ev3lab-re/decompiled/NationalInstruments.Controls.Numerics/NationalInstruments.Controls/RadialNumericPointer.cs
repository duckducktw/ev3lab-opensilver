using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public abstract class RadialNumericPointer<TValue, TOffset> : NumericPointer<TValue, TOffset>
{
	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty ScaleArcProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty AllowsValueWraparoundProperty;

	private double _screenAngleDragOffset;

	[Category("Appearance")]
	public ArcSweep ScaleArc
	{
		get
		{
			return (ArcSweep)((DependencyObject)this).GetValue(ScaleArcProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleArcProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public bool AllowsValueWraparound
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AllowsValueWraparoundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AllowsValueWraparoundProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RadialNumericPointer()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		AllowsValueWraparoundProperty = DependencyProperty.Register("AllowsValueWraparound", typeof(bool), typeof(RadialNumericPointer<TValue, TOffset>), new PropertyMetadata((object)false));
		ScaleArcProperty = DependencyProperty.Register("ScaleArc", typeof(ArcSweep), typeof(RadialNumericPointer<TValue, TOffset>), new PropertyMetadata((object)new ArcSweep().SafeFreeze(), (PropertyChangedCallback)ScaleArcChangedShim));
	}

	private static void ScaleArcChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RadialNumericPointer<TValue, TOffset> radialNumericPointer = (RadialNumericPointer<TValue, TOffset>)(object)d;
		object objA = ((DependencyObject)radialNumericPointer).ReadLocalValue(ScaleArcProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(radialNumericPointer.ScaleArcSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(radialNumericPointer.ScaleArcSubpropertyChanged_SL, subscribe: true);
		radialNumericPointer.OnScaleArcChanged();
	}

	private void ScaleArcSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnScaleArcChanged();
	}

	protected override void OnMouseLivesWhenLeftButtonDown(Point clickPoint)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (InteractionMode.HasFlag(NumericPointerInteractionModes.SnapPointer))
		{
			_screenAngleDragOffset = 0.0;
			return;
		}
		Point actualMouseAwareCenterPoint = GetActualMouseAwareCenterPoint();
		double num = AngleModifiedForSweepDirection(clickPoint, actualMouseAwareCenterPoint);
		double num2 = AngleUtility.PercentToAngleInRange(RelativeValue, ScaleArc.StartAngle, ScaleArc.SweepAngle);
		_screenAngleDragOffset = num2 - num;
	}

	protected override TValue CalculatePointerValue(Point start, Point finish)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IDataMapper<TValue> dataMapper = Scale.GetDataMapper(this).AssertType<IDataMapper<TValue>>(new string[0]);
		Point actualMouseAwareCenterPoint = GetActualMouseAwareCenterPoint();
		double num = AngleModifiedForSweepDirection(finish, actualMouseAwareCenterPoint);
		if (0.0 != _screenAngleDragOffset)
		{
			num += _screenAngleDragOffset;
			num = AngleUtility.ModAngleToBetweenNegAndPos360(num, inclusive: false);
		}
		double relativeValue;
		if (AllowsValueWraparound)
		{
			relativeValue = AngleUtility.PinAnglePercent(ScaleArc.StartAngle, ScaleArc.SweepAngle, num);
		}
		else
		{
			double num2 = dataMapper.Map(CoercedValue);
			if (ScaleArc.SweepAngle < 0.0)
			{
				num2 = 1.0 - num2;
			}
			relativeValue = AngleUtility.PinAnglePercentWithoutWraparound(ScaleArc.StartAngle, ScaleArc.SweepAngle, num2, num);
		}
		dataMapper.TryInverseMap(relativeValue, out var value);
		return value;
	}

	private void OnScaleArcChanged()
	{
		IsInvertedScale = ScaleArc.GetValueOrDefault((ArcSweep arc) => arc.SweepAngle < 0.0);
	}

	private Point GetActualMouseAwareCenterPoint()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return Track.Geometry.RelativeToScreen(new Point(0.0, 0.0));
	}

	private double AngleModifiedForSweepDirection(Point target, Point center)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		double absoluteAngle = AngleUtility.GetAbsoluteAngle(target, center);
		if (!(ScaleArc.SweepAngle < 0.0))
		{
			return 360.0 - absoluteAngle;
		}
		return 180.0 + absoluteAngle;
	}
}
