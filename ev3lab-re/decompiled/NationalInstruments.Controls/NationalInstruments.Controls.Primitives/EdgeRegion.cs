using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class EdgeRegion : HostedRegion
{
	public static readonly DependencyProperty GroupProperty;

	public static readonly DependencyProperty RelativeOrientationProperty;

	public static readonly DependencyProperty RelativePositionProperty;

	public static readonly DependencyProperty RelativeStartPositionProperty;

	public static readonly DependencyProperty RelativeEndPositionProperty;

	public object EdgePath { get; set; }

	public object EdgeGeometry { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static EdgeRegion()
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
		GroupProperty = DependencyProperty.RegisterAttached("Group", typeof(object), typeof(EdgeRegion), new PropertyMetadata((object)null));
		RelativeOrientationProperty = DependencyProperty.RegisterAttached("RelativeOrientation", typeof(object), typeof(EdgeRegion), new PropertyMetadata((object)null));
		RelativePositionProperty = DependencyProperty.RegisterAttached("RelativePosition", typeof(object), typeof(EdgeRegion), new PropertyMetadata((object)null));
		RelativeStartPositionProperty = DependencyProperty.RegisterAttached("RelativeStartPosition", typeof(object), typeof(EdgeRegion), new PropertyMetadata((object)null));
		RelativeEndPositionProperty = DependencyProperty.RegisterAttached("RelativeEndPosition", typeof(object), typeof(EdgeRegion), new PropertyMetadata((object)null));
	}

	public static object GetGroup(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(GroupProperty);
	}

	public static void SetGroup(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(GroupProperty, value);
	}

	public static object GetRelativeOrientation(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeOrientationProperty);
	}

	public static void SetRelativeOrientation(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeOrientationProperty, value);
	}

	public static object GetRelativePosition(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativePositionProperty);
	}

	public static void SetRelativePosition(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativePositionProperty, value);
	}

	public static object GetRelativeStartPosition(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeStartPositionProperty);
	}

	public static void SetRelativeStartPosition(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeStartPositionProperty, value);
	}

	public static object GetRelativeEndPosition(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return ((DependencyObject)element).GetValue(RelativeEndPositionProperty);
	}

	public static void SetRelativeEndPosition(UIElement element, object value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeEndPositionProperty, value);
	}
}
