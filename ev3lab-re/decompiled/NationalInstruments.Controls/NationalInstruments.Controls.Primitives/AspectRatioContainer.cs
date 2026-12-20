using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class AspectRatioContainer : Panel
{
	public static readonly DependencyProperty AspectRatioProperty;

	public static readonly DependencyProperty RelativeContainerHeightProperty;

	public static readonly DependencyProperty RelativeContainerWidthProperty;

	public static readonly DependencyProperty PaddingProperty;

	public static readonly DependencyProperty ClipToPaddedBoundsProperty;

	private bool _privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_RelativeContainerHeight_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_RelativeContainerWidth_RevertingDependencyPropertyChange_SL;

	[Category("Layout")]
	public double AspectRatio
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(AspectRatioProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AspectRatioProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double RelativeContainerHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeContainerHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeContainerHeightProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double RelativeContainerWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeContainerWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeContainerWidthProperty, (object)value);
		}
	}

	[Category("Layout")]
	public Thickness Padding
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Thickness)((DependencyObject)this).GetValue(PaddingProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(PaddingProperty, (object)value);
		}
	}

	[Category("Layout")]
	public bool ClipToPaddedBounds
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ClipToPaddedBoundsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ClipToPaddedBoundsProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static AspectRatioContainer()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		AspectRatioProperty = DependencyProperty.Register("AspectRatio", typeof(double), typeof(AspectRatioContainer), new PropertyMetadata((object)1.0, (PropertyChangedCallback)AspectRatioChangedShim));
		RelativeContainerHeightProperty = DependencyProperty.Register("RelativeContainerHeight", typeof(double), typeof(AspectRatioContainer), new PropertyMetadata((object)1.0, (PropertyChangedCallback)RelativeContainerHeightChangedShim));
		RelativeContainerWidthProperty = DependencyProperty.Register("RelativeContainerWidth", typeof(double), typeof(AspectRatioContainer), new PropertyMetadata((object)1.0, (PropertyChangedCallback)RelativeContainerWidthChangedShim));
		PaddingProperty = DependencyProperty.Register("Padding", typeof(Thickness), typeof(AspectRatioContainer), new PropertyMetadata((object)default(Thickness), (PropertyChangedCallback)PaddingChangedShim));
		ClipToPaddedBoundsProperty = DependencyProperty.Register("ClipToPaddedBounds", typeof(bool), typeof(AspectRatioContainer), new PropertyMetadata((object)false, (PropertyChangedCallback)ClipToPaddedBoundsChangedShim));
	}

	private static void AspectRatioChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AspectRatioContainer aspectRatioContainer = (AspectRatioContainer)(object)d;
		if (!aspectRatioContainer._privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!AspectRatioValidate(newValue))
			{
				aspectRatioContainer._privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)aspectRatioContainer).SetValue(AspectRatioProperty, e.OldValue);
				aspectRatioContainer._privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'AspectRatio'.", newValue);
			}
			((UIElement)aspectRatioContainer).InvalidateMeasure();
		}
	}

	private static void RelativeContainerHeightChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AspectRatioContainer aspectRatioContainer = (AspectRatioContainer)(object)d;
		if (!aspectRatioContainer._privateBackingFieldForProperty_RelativeContainerHeight_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!RelativeContainerHeightValidate(newValue))
			{
				aspectRatioContainer._privateBackingFieldForProperty_RelativeContainerHeight_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)aspectRatioContainer).SetValue(RelativeContainerHeightProperty, e.OldValue);
				aspectRatioContainer._privateBackingFieldForProperty_RelativeContainerHeight_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'RelativeContainerHeight'.", newValue);
			}
			((UIElement)aspectRatioContainer).InvalidateMeasure();
		}
	}

	private static void RelativeContainerWidthChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AspectRatioContainer aspectRatioContainer = (AspectRatioContainer)(object)d;
		if (!aspectRatioContainer._privateBackingFieldForProperty_RelativeContainerWidth_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!RelativeContainerWidthValidate(newValue))
			{
				aspectRatioContainer._privateBackingFieldForProperty_RelativeContainerWidth_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)aspectRatioContainer).SetValue(RelativeContainerWidthProperty, e.OldValue);
				aspectRatioContainer._privateBackingFieldForProperty_RelativeContainerWidth_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'RelativeContainerWidth'.", newValue);
			}
			((UIElement)aspectRatioContainer).InvalidateMeasure();
		}
	}

	private static void PaddingChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AspectRatioContainer aspectRatioContainer = (AspectRatioContainer)(object)d;
		((UIElement)aspectRatioContainer).InvalidateMeasure();
	}

	private static void ClipToPaddedBoundsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AspectRatioContainer aspectRatioContainer = (AspectRatioContainer)(object)d;
		aspectRatioContainer.OnClipToPaddedBoundsChanged((bool)e.OldValue, (bool)e.NewValue);
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		double aspectRatio = AspectRatio;
		Size size = ContentSize(constraint);
		Size downAdjustedSize = GetDownAdjustedSize(size, aspectRatio);
		double num = 0.0;
		double num2 = 0.0;
		IEnumerable<UIElement> enumerable = ((IEnumerable)((Panel)this).Children).Cast<UIElement>().WhereNotNull();
		foreach (UIElement item in enumerable)
		{
			item.Measure(downAdjustedSize);
			double val = num;
			Size desiredSize = item.DesiredSize;
			num = Math.Max(val, desiredSize.Height);
			double val2 = num2;
			Size desiredSize2 = item.DesiredSize;
			num2 = Math.Max(val2, desiredSize2.Width);
		}
		if ((int)((FrameworkElement)this).HorizontalAlignment == 3 && !double.IsInfinity(downAdjustedSize.Width))
		{
			num2 = downAdjustedSize.Width;
		}
		if ((int)((FrameworkElement)this).VerticalAlignment == 3 && !double.IsInfinity(downAdjustedSize.Height))
		{
			num = downAdjustedSize.Height;
		}
		Size size2 = new Size(num2, num);
		Size upAdjustedSize = GetUpAdjustedSize(size2, aspectRatio);
		return ContainerSize(upAdjustedSize);
	}

	protected override Size ArrangeOverride(Size arrangeSize)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		double aspectRatio = AspectRatio;
		Size downAdjustedSize = GetDownAdjustedSize(ContentSize(arrangeSize), aspectRatio);
		Size val = GetUpAdjustedSize(downAdjustedSize, aspectRatio);
		val = ContainerSize(val);
		double width = val.Width;
		Thickness padding = Padding;
		double num = width - padding.Right - downAdjustedSize.Width;
		Thickness padding2 = Padding;
		Rect val2 = new Rect(num, padding2.Top, downAdjustedSize.Width, downAdjustedSize.Height);
		IEnumerable<UIElement> enumerable = ((IEnumerable)((Panel)this).Children).Cast<UIElement>().WhereNotNull();
		foreach (UIElement item in enumerable)
		{
			item.Arrange(val2);
		}
		return val;
	}

	private static Size GetDownAdjustedSize(Size size, double ratio)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		double num = size.Height * ratio;
		if (num < size.Width)
		{
			return new Size(num, size.Height);
		}
		double num2 = size.Width / ratio;
		return new Size(size.Width, num2);
	}

	private static Size GetUpAdjustedSize(Size size, double ratio)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		double num = size.Height * ratio;
		if (num > size.Width)
		{
			return new Size(num, size.Height);
		}
		double num2 = size.Width / ratio;
		return new Size(size.Width, num2);
	}

	private Size ContainerSize(Size contentSize)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		double num = contentSize.Width;
		if (!double.IsInfinity(contentSize.Width))
		{
			num = contentSize.Width * RelativeContainerWidth;
			double num2 = num;
			Thickness padding = Padding;
			double left = padding.Left;
			Thickness padding2 = Padding;
			num = num2 + (left + padding2.Right);
		}
		double num3 = contentSize.Height;
		if (!double.IsInfinity(contentSize.Height))
		{
			num3 = contentSize.Height * RelativeContainerHeight;
			double num4 = num3;
			Thickness padding3 = Padding;
			double top = padding3.Top;
			Thickness padding4 = Padding;
			num3 = num4 + (top + padding4.Bottom);
		}
		return new Size(num, num3);
	}

	private Size ContentSize(Size containerSize)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		double num = containerSize.Width;
		if (!double.IsInfinity(containerSize.Width))
		{
			double num2 = num;
			Thickness padding = Padding;
			double left = padding.Left;
			Thickness padding2 = Padding;
			num = Math.Max(0.0, num2 - (left + padding2.Right));
			num /= RelativeContainerWidth;
		}
		double num3 = containerSize.Height;
		if (!double.IsInfinity(containerSize.Height))
		{
			double num4 = num3;
			Thickness padding3 = Padding;
			double top = padding3.Top;
			Thickness padding4 = Padding;
			num3 = Math.Max(0.0, num4 - (top + padding4.Bottom));
			num3 /= RelativeContainerHeight;
		}
		return new Size(num, num3);
	}

	private static bool AspectRatioValidate(object value)
	{
		double num = value.AssertType<double>(new string[0]);
		return num > 0.0;
	}

	private static bool RelativeContainerHeightValidate(object value)
	{
		double num = value.AssertType<double>(new string[0]);
		return num > 0.0;
	}

	private static bool RelativeContainerWidthValidate(object value)
	{
		double num = value.AssertType<double>(new string[0]);
		return num > 0.0;
	}

	public AspectRatioContainer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (ClipToPaddedBounds)
		{
			((FrameworkElement)this).Loaded += OnLoaded;
			((FrameworkElement)this).SizeChanged += OnSizeChanged;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (ClipToPaddedBounds)
		{
			ChangeClipping();
		}
	}

	private void OnClipToPaddedBoundsChanged(bool oldValue, bool newValue)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= OnLoaded;
		((FrameworkElement)this).SizeChanged -= OnSizeChanged;
		if (oldValue)
		{
			((UIElement)this).Clip = null;
		}
		if (newValue)
		{
			((FrameworkElement)this).Loaded += OnLoaded;
			((FrameworkElement)this).SizeChanged += OnSizeChanged;
			ChangeClipping();
		}
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		ChangeClipping();
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		ChangeClipping();
	}

	private void ChangeClipping()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		Thickness padding = Padding;
		double num = Math.Max(0.0, ((FrameworkElement)this).ActualWidth - padding.Left - padding.Right);
		double num2 = Math.Max(0.0, ((FrameworkElement)this).ActualHeight - padding.Top - padding.Bottom);
		Rect rect = new Rect(padding.Left, padding.Top, num, num2);
		Geometry clip = ((UIElement)this).Clip;
		RectangleGeometry val = (RectangleGeometry)(object)((clip is RectangleGeometry) ? clip : null);
		if (val == null)
		{
			val = (RectangleGeometry)(object)(((UIElement)this).Clip = (Geometry)new RectangleGeometry());
		}
		val.Rect = rect;
	}
}
