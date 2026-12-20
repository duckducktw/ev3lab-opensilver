using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class KeyholeSlidingPanel : Panel
{
	public static readonly DependencyProperty OrientationProperty;

	private bool _privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL;

	private TranslateTransform _transform;

	private double _visibleChildIndex;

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

	public double VisibleChildIndex
	{
		get
		{
			return _visibleChildIndex;
		}
		set
		{
			value.GuardParam("value").NotSpecialValue();
			_visibleChildIndex = value;
			((UIElement)this).InvalidateArrange();
		}
	}

	private bool PutFirstChildAtEnd => _visibleChildIndex.PositiveModulus(((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count) > (double)(((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count - 1);

	private bool IsVertical
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)Orientation == 0;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static KeyholeSlidingPanel()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(KeyholeSlidingPanel), new PropertyMetadata((object)(Orientation)0, (PropertyChangedCallback)OrientationChangedShim));
	}

	private static void OrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		KeyholeSlidingPanel keyholeSlidingPanel = (KeyholeSlidingPanel)(object)d;
		if (!keyholeSlidingPanel._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<Orientation>(newValue))
			{
				keyholeSlidingPanel._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)keyholeSlidingPanel).SetValue(OrientationProperty, e.OldValue);
				keyholeSlidingPanel._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Orientation'.", newValue);
			}
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double num2 = 0.0;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item.Measure(availableSize);
			Size desiredSize = item.DesiredSize;
			num = Math.Max(num, desiredSize.Width);
			num2 = Math.Max(num2, desiredSize.Height);
		}
		return new Size(num, num2);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Rect val = new Rect(0.0, 0.0, finalSize.Width, finalSize.Height);
		if (PutFirstChildAtEnd)
		{
			val = NextSizingRectangle(val);
		}
		foreach (UIElement item in GetChildrenInDesiredOrder())
		{
			item.Arrange(val);
			if ((int)item.Visibility != 1)
			{
				val = NextSizingRectangle(val);
			}
		}
		CalculateTransformAndClip(finalSize);
		return finalSize;
	}

	private Rect NextSizingRectangle(Rect finalRect)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (IsVertical)
		{
			finalRect.Y += finalRect.Height;
		}
		else
		{
			finalRect.X += finalRect.Width;
		}
		return finalRect;
	}

	private IEnumerable<UIElement> GetChildrenInDesiredOrder()
	{
		IEnumerable<UIElement> enumerable = ((IEnumerable)((Panel)this).Children).Cast<UIElement>();
		if (PutFirstChildAtEnd)
		{
			return enumerable.Skip(1).Concat(enumerable.Take(1));
		}
		return enumerable;
	}

	private void CalculateTransformAndClip(Size childSize)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		double num = _visibleChildIndex.PositiveModulus(((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count);
		double num2 = (IsVertical ? 0.0 : (num * childSize.Width));
		double num3 = (IsVertical ? (num * childSize.Height) : 0.0);
		SetClip(new Rect(num2, num3, childSize.Width, childSize.Height));
		SetTransform(num2, num3);
	}

	private void SetClip(Rect clippingRect)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		RectangleGeometry val = ((UIElement)this).Clip.AssertTypeOrNull<RectangleGeometry>(new string[0]);
		if (val == null)
		{
			val = (RectangleGeometry)(object)(((UIElement)this).Clip = (Geometry)new RectangleGeometry());
		}
		val.Rect = clippingRect;
	}

	private void SetTransform(double x, double y)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (_transform == null)
		{
			_transform = new TranslateTransform();
			AddRenderTransform((Transform)(object)_transform);
		}
		_transform.X = -1.0 * x;
		_transform.Y = -1.0 * y;
	}

	private void AddRenderTransform(Transform transform)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		if (((UIElement)this).RenderTransform == null)
		{
			((UIElement)this).RenderTransform = transform;
			return;
		}
		if (!((UIElement)this).RenderTransform.Is<TransformGroup>())
		{
			TransformGroup val = new TransformGroup();
			((PresentationFrameworkCollection<Transform>)(object)val.Children).Add(((UIElement)this).RenderTransform);
			((UIElement)this).RenderTransform = (Transform)(object)val;
		}
		((PresentationFrameworkCollection<Transform>)(object)((UIElement)this).RenderTransform.AssertType<TransformGroup>(new string[0]).Children).Add(transform);
	}
}
