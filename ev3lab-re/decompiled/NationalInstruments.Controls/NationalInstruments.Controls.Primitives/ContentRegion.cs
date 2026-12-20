using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class ContentRegion : HostedRegion
{
	public static readonly DependencyProperty RelativeWidthProperty;

	public static readonly DependencyProperty RelativeHeightProperty;

	public static readonly DependencyProperty RelativeTopPositionProperty;

	public static readonly DependencyProperty RelativeLeftPositionProperty;

	public static readonly DependencyProperty RelativeRightPositionProperty;

	public static readonly DependencyProperty RelativeBottomPositionProperty;

	public static readonly DependencyProperty RelativeWidthCenterProperty;

	public static readonly DependencyProperty RelativeHeightCenterProperty;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ContentRegion()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		RelativeWidthProperty = DependencyProperty.RegisterAttached("RelativeWidth", typeof(object), typeof(ContentRegion), new PropertyMetadata((object)null));
		RelativeHeightProperty = DependencyProperty.RegisterAttached("RelativeHeight", typeof(object), typeof(ContentRegion), new PropertyMetadata((object)null));
		RelativeTopPositionProperty = DependencyProperty.RegisterAttached("RelativeTopPosition", typeof(object), typeof(ContentRegion), new PropertyMetadata((object)null));
		RelativeLeftPositionProperty = DependencyProperty.RegisterAttached("RelativeLeftPosition", typeof(object), typeof(ContentRegion), new PropertyMetadata((object)null));
		RelativeRightPositionProperty = DependencyProperty.RegisterAttached("RelativeRightPosition", typeof(object), typeof(ContentRegion), new PropertyMetadata((object)null));
		RelativeBottomPositionProperty = DependencyProperty.RegisterAttached("RelativeBottomPosition", typeof(object), typeof(ContentRegion), new PropertyMetadata((object)null));
		RelativeWidthCenterProperty = DependencyProperty.RegisterAttached("RelativeWidthCenter", typeof(object), typeof(ContentRegion), new PropertyMetadata((object)null));
		RelativeHeightCenterProperty = DependencyProperty.RegisterAttached("RelativeHeightCenter", typeof(object), typeof(ContentRegion), new PropertyMetadata((object)null));
	}

	public static object GetRelativeWidth(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeWidthProperty);
	}

	public static void SetRelativeWidth(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeWidthProperty, value);
	}

	public static object GetRelativeHeight(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeHeightProperty);
	}

	public static void SetRelativeHeight(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeHeightProperty, value);
	}

	public static object GetRelativeTopPosition(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeTopPositionProperty);
	}

	public static void SetRelativeTopPosition(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeTopPositionProperty, value);
	}

	public static object GetRelativeLeftPosition(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeLeftPositionProperty);
	}

	public static void SetRelativeLeftPosition(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeLeftPositionProperty, value);
	}

	public static object GetRelativeRightPosition(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeRightPositionProperty);
	}

	public static void SetRelativeRightPosition(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeRightPositionProperty, value);
	}

	public static object GetRelativeBottomPosition(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeBottomPositionProperty);
	}

	public static void SetRelativeBottomPosition(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeBottomPositionProperty, value);
	}

	public static object GetRelativeWidthCenter(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeWidthCenterProperty);
	}

	public static void SetRelativeWidthCenter(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeWidthCenterProperty, value);
	}

	public static object GetRelativeHeightCenter(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeHeightCenterProperty);
	}

	public static void SetRelativeHeightCenter(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeHeightCenterProperty, value);
	}
}
