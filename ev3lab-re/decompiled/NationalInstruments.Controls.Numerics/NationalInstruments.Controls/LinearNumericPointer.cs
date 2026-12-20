using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_AlternateMouseAwareRegion", Type = typeof(FrameworkElement))]
public abstract class LinearNumericPointer<TValue, TOffset> : NumericPointer<TValue, TOffset>
{
	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty OrientationProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty IsInvertedProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty FillProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty ScaleLocationProperty;

	private FrameworkElement _privateBackingFieldForProperty_AlternateMouseAwareRegion;

	private bool _privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL;

	private double _dragOffset;

	[Category("Layout")]
	public Orientation Orientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(OrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OrientationProperty, (object)value);
		}
	}

	[Category("Layout")]
	public bool IsInverted
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsInvertedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsInvertedProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush Fill
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillProperty, (object)value);
		}
	}

	[Category("Layout")]
	public RelativeLocation ScaleLocation
	{
		get
		{
			return (RelativeLocation)((DependencyObject)this).GetValue(ScaleLocationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleLocationProperty, (object)value);
		}
	}

	private FrameworkElement AlternateMouseAwareRegion => _privateBackingFieldForProperty_AlternateMouseAwareRegion;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LinearNumericPointer()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(LinearNumericPointer<TValue, TOffset>), new PropertyMetadata((object)null));
		ScaleLocationProperty = DependencyProperty.Register("ScaleLocation", typeof(RelativeLocation), typeof(LinearNumericPointer<TValue, TOffset>), new PropertyMetadata((object)RelativeLocation.Near));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(LinearNumericPointer<TValue, TOffset>), new PropertyMetadata((object)(Orientation)0, (PropertyChangedCallback)OrientationChangedShim));
		IsInvertedProperty = DependencyProperty.Register("IsInverted", typeof(bool), typeof(LinearNumericPointer<TValue, TOffset>), new PropertyMetadata((object)false, (PropertyChangedCallback)IsInvertedChangedShim));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = AlternateMouseAwareRegion;
		DependencyObject templateChild = base.GetTemplateChild("PART_AlternateMouseAwareRegion");
		_privateBackingFieldForProperty_AlternateMouseAwareRegion = (FrameworkElement)(object)((templateChild is FrameworkElement) ? templateChild : null);
		InitializeTemplateParts();
	}

	private static void OrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LinearNumericPointer<TValue, TOffset> linearNumericPointer = (LinearNumericPointer<TValue, TOffset>)(object)d;
		if (!linearNumericPointer._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<Orientation>(newValue))
			{
				linearNumericPointer._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)linearNumericPointer).SetValue(OrientationProperty, e.OldValue);
				linearNumericPointer._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Orientation'.", newValue);
			}
		}
	}

	private static void IsInvertedChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LinearNumericPointer<TValue, TOffset> linearNumericPointer = (LinearNumericPointer<TValue, TOffset>)(object)d;
		linearNumericPointer.OnIsInvertedChanged();
	}

	private void InitializeTemplateParts()
	{
		AddMouseAwareRegion(AlternateMouseAwareRegion);
	}

	protected override void OnMouseLivesWhenLeftButtonDown(Point clickPoint)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (InteractionMode.HasFlag(NumericPointerInteractionModes.SnapPointer))
		{
			_dragOffset = 0.0;
			return;
		}
		Point val = Track.Geometry.RelativeToScreen(new Point(RelativeValue, 0.0));
		_dragOffset = val.X - clickPoint.X;
	}

	protected override TValue CalculatePointerValue(Point start, Point finish)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		_ = Orientation;
		finish.X += _dragOffset;
		Point val = Track.Geometry.ScreenToRelative(finish);
		IDataMapper<TValue> dataMapper = Scale.GetDataMapper(this).AssertType<IDataMapper<TValue>>(new string[0]);
		double x = val.X;
		dataMapper.TryInverseMap(x, out var value);
		return value;
	}

	private void OnIsInvertedChanged()
	{
		IsInvertedScale = IsInverted;
	}
}
