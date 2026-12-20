using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public static class NumericPointerScale
{
	public static readonly DependencyProperty PresenterLocationProperty;

	public static readonly DependencyProperty PrimaryLocationProperty;

	public static readonly DependencyProperty RangeProperty;

	public static readonly DependencyProperty IsRangeEditableProperty;

	public static readonly DependencyProperty IsInvertedProperty;

	public static readonly DependencyProperty StartAngleProperty;

	public static readonly DependencyProperty SweepAngleProperty;

	public static readonly DependencyProperty ParentControlProperty;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static NumericPointerScale()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected Obj, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected Obj, but got Unknown
		PresenterLocationProperty = DependencyProperty.RegisterAttached("PresenterLocation", typeof(RelativeLocation), typeof(NumericPointerScale), new PropertyMetadata((object)RelativeLocation.None));
		PrimaryLocationProperty = DependencyProperty.RegisterAttached("PrimaryLocation", typeof(RelativeLocation), typeof(NumericPointerScale), new PropertyMetadata((object)RelativeLocation.Near, (PropertyChangedCallback)OnPropertyChanged));
		RangeProperty = DependencyProperty.RegisterAttached("Range", typeof(IRange), typeof(NumericPointerScale), new PropertyMetadata((object)null, (PropertyChangedCallback)OnPropertyChanged));
		IsRangeEditableProperty = DependencyProperty.RegisterAttached("IsRangeEditable", typeof(bool), typeof(NumericPointerScale), new PropertyMetadata((object)false, (PropertyChangedCallback)OnPropertyChanged));
		IsInvertedProperty = DependencyProperty.RegisterAttached("IsInverted", typeof(bool), typeof(NumericPointerScale), new PropertyMetadata((object)false, (PropertyChangedCallback)OnPropertyChanged));
		StartAngleProperty = DependencyProperty.RegisterAttached("StartAngle", typeof(double), typeof(NumericPointerScale), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnPropertyChanged));
		SweepAngleProperty = DependencyProperty.RegisterAttached("SweepAngle", typeof(double), typeof(NumericPointerScale), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnPropertyChanged));
		ParentControlProperty = DependencyProperty.RegisterAttached("ParentControl", typeof(Control), typeof(NumericPointerScale), new PropertyMetadata((object)null));
	}

	public static RelativeLocation GetPresenterLocation(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (RelativeLocation)((DependencyObject)element).GetValue(PresenterLocationProperty);
	}

	public static void SetPresenterLocation(UIElement element, RelativeLocation value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(PresenterLocationProperty, (object)value);
	}

	public static RelativeLocation GetPrimaryLocation(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (RelativeLocation)((DependencyObject)element).GetValue(PrimaryLocationProperty);
	}

	public static void SetPrimaryLocation(ScalePresenter element, RelativeLocation value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(PrimaryLocationProperty, (object)value);
	}

	public static IRange GetRange(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (IRange)((DependencyObject)element).GetValue(RangeProperty);
	}

	public static void SetRange(ScalePresenter element, IRange value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(RangeProperty, (object)value);
	}

	public static bool GetIsRangeEditable(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (bool)((DependencyObject)element).GetValue(IsRangeEditableProperty);
	}

	public static void SetIsRangeEditable(ScalePresenter element, bool value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(IsRangeEditableProperty, (object)value);
	}

	public static bool GetIsInverted(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (bool)((DependencyObject)element).GetValue(IsInvertedProperty);
	}

	public static void SetIsInverted(ScalePresenter element, bool value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(IsInvertedProperty, (object)value);
	}

	public static double GetStartAngle(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (double)((DependencyObject)element).GetValue(StartAngleProperty);
	}

	public static void SetStartAngle(ScalePresenter element, double value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(StartAngleProperty, (object)value);
	}

	public static double GetSweepAngle(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (double)((DependencyObject)element).GetValue(SweepAngleProperty);
	}

	public static void SetSweepAngle(ScalePresenter element, double value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(SweepAngleProperty, (object)value);
	}

	public static Control GetParentControl(UIElement element)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		element.GuardParam<UIElement>("element").NotNull();
		return (Control)((DependencyObject)element).GetValue(ParentControlProperty);
	}

	public static void SetParentControl(UIElement element, Control value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(ParentControlProperty, (object)value);
	}

	private static void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((UIElement)d.AssertType<ScalePresenter>(new string[0])).InvalidateMeasure();
	}
}
