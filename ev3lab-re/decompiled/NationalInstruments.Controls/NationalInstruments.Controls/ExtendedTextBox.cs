using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplateVisualState(Name = "Watermarked")]
[TemplateVisualState(Name = "Unwatermarked")]
public class ExtendedTextBox : TextBox
{
	private const string WatermarkedStateName = "Watermarked";

	private const string UnwatermarkedStateName = "Unwatermarked";

	private bool _hasFocus;

	public static readonly DependencyProperty WatermarkBrushProperty;

	public static readonly DependencyProperty WatermarkTextProperty;

	public static readonly DependencyProperty FocusSelectionModeProperty;

	private bool _privateBackingFieldForProperty_FocusSelectionMode_RevertingDependencyPropertyChange_SL;

	protected virtual bool WatermarkVisible
	{
		get
		{
			if (string.IsNullOrEmpty(((TextBox)this).Text))
			{
				return !_hasFocus;
			}
			return false;
		}
	}

	public Brush WatermarkBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(WatermarkBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WatermarkBrushProperty, (object)value);
		}
	}

	public string WatermarkText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(WatermarkTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WatermarkTextProperty, (object)value);
		}
	}

	public FocusSelectionMode FocusSelectionMode
	{
		get
		{
			return (FocusSelectionMode)((DependencyObject)this).GetValue(FocusSelectionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FocusSelectionModeProperty, (object)value);
		}
	}

	private void InitializeInstance()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(ExtendedTextBox);
		((TextBox)this).TextChanged += OnTextChanged;
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		_hasFocus = false;
		ChangeVisualState(useTransitions: true);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
		_hasFocus = true;
		ChangeVisualState(useTransitions: true);
		if (FocusSelectionMode != FocusSelectionMode.Caret)
		{
			((TextBox)this).SelectAll();
			((UIElement)this).ReleaseMouseCapture();
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ChangeVisualState(useTransitions: false);
	}

	protected void ChangeVisualState(bool useTransitions)
	{
		string text = (WatermarkVisible ? "Watermarked" : "Unwatermarked");
		VisualStateManager.GoToState((Control)(object)this, text, useTransitions);
	}

	private void OnTextChanged(object sender, TextChangedEventArgs e)
	{
		ChangeVisualState(useTransitions: true);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ExtendedTextBox()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		WatermarkBrushProperty = DependencyProperty.Register("WatermarkBrush", typeof(Brush), typeof(ExtendedTextBox), new PropertyMetadata((object)null));
		WatermarkTextProperty = DependencyProperty.Register("WatermarkText", typeof(string), typeof(ExtendedTextBox), new PropertyMetadata((object)null));
		FocusSelectionModeProperty = DependencyProperty.Register("FocusSelectionMode", typeof(FocusSelectionMode), typeof(ExtendedTextBox), new PropertyMetadata((object)FocusSelectionMode.Caret, (PropertyChangedCallback)FocusSelectionModeChangedShim));
	}

	public ExtendedTextBox()
	{
		base.DefaultStyleKey = typeof(ExtendedTextBox);
		InitializeInstance();
	}

	private static void FocusSelectionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ExtendedTextBox extendedTextBox = (ExtendedTextBox)(object)d;
		if (!extendedTextBox._privateBackingFieldForProperty_FocusSelectionMode_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<FocusSelectionMode>(newValue))
			{
				extendedTextBox._privateBackingFieldForProperty_FocusSelectionMode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)extendedTextBox).SetValue(FocusSelectionModeProperty, e.OldValue);
				extendedTextBox._privateBackingFieldForProperty_FocusSelectionMode_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'FocusSelectionMode'.", newValue);
			}
		}
	}
}
