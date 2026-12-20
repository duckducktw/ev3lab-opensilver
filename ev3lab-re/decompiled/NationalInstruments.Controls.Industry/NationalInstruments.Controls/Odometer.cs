using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplateVisualState(GroupName = "TextEntryState", Name = "TextEntryStateDisabled")]
[DefaultProperty("Value")]
[TemplatePart(Name = "PART_DigitColumns", Type = typeof(Panel))]
[TemplatePart(Name = "PART_IncrementButton", Type = typeof(ButtonBase))]
[TemplateVisualState(GroupName = "ButtonsState", Name = "ButtonsStateEnabled")]
[TemplateVisualState(GroupName = "TextEntryState", Name = "TextEntryStateEnabled")]
[TemplatePart(Name = "PART_DecrementButton", Type = typeof(ButtonBase))]
[TemplateVisualState(GroupName = "ButtonsState", Name = "ButtonsStateDisabled")]
public sealed class Odometer : NumericControl<double, double>
{
	private const string EnabledState = "Enabled";

	private const string DisabledState = "Disabled";

	private const string TextEntryGroup = "TextEntryState";

	private const string ButtonsGroup = "ButtonsState";

	private const int Base10 = 10;

	public static readonly DependencyProperty IntegerDigitCountProperty;

	public static readonly DependencyProperty FractionDigitCountProperty;

	public static readonly DependencyProperty DigitTemplateProperty;

	public static readonly DependencyProperty FractionBackgroundProperty;

	public static readonly DependencyProperty FractionForegroundProperty;

	public static readonly DependencyProperty UseAnimationProperty;

	public static readonly DependencyProperty InteractionModeProperty;

	private Panel _privateBackingFieldForProperty_DigitColumns;

	private ButtonBase _privateBackingFieldForProperty_IncrementButton;

	private ButtonBase _privateBackingFieldForProperty_DecrementButton;

	private readonly Storyboard _privateBackingFieldForProperty_DigitAnimationStoryboard;

	private readonly LazyMap<DependencyProperty, Binding> _privateBackingFieldForProperty_DigitBindings;

	private bool _privateBackingFieldForProperty_IntegerDigitCount_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FractionDigitCount_RevertingDependencyPropertyChange_SL;

	private static readonly TimeSpan _animationTime;

	private Range<double> _actualRange = default;

	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", Justification = "Integer describes the mathematical type, not the C# type.")]
	[Category("Behavior")]
	public int IntegerDigitCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(IntegerDigitCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IntegerDigitCountProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public int FractionDigitCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(FractionDigitCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FractionDigitCountProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public DataTemplate DigitTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(DigitTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DigitTemplateProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush FractionBackground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FractionBackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FractionBackgroundProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush FractionForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FractionForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FractionForegroundProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public bool UseAnimation
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(UseAnimationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UseAnimationProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public OdometerInteractionModes InteractionMode
	{
		get
		{
			return (OdometerInteractionModes)((DependencyObject)this).GetValue(InteractionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionModeProperty, (object)value);
		}
	}

	private Panel DigitColumns => _privateBackingFieldForProperty_DigitColumns;

	private ButtonBase IncrementButton => _privateBackingFieldForProperty_IncrementButton;

	private ButtonBase DecrementButton => _privateBackingFieldForProperty_DecrementButton;

	private Storyboard DigitAnimationStoryboard => _privateBackingFieldForProperty_DigitAnimationStoryboard;

	private LazyMap<DependencyProperty, Binding> DigitBindings => _privateBackingFieldForProperty_DigitBindings;

	protected override Range<double> ActualRange => _actualRange;

	internal int ActualIntegerDigitCount { get; private set; }

	internal int ActualFractionDigitCount { get; private set; }

	private int FirstDigitExponent => ActualIntegerDigitCount - 1;

	private int LastDigitExponent => -ActualFractionDigitCount;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Odometer()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		_animationTime = TimeSpan.FromSeconds(0.3);
		DigitTemplateProperty = DependencyProperty.Register("DigitTemplate", typeof(DataTemplate), typeof(Odometer), new PropertyMetadata((object)null));
		FractionBackgroundProperty = DependencyProperty.Register("FractionBackground", typeof(Brush), typeof(Odometer), new PropertyMetadata((object)null));
		FractionForegroundProperty = DependencyProperty.Register("FractionForeground", typeof(Brush), typeof(Odometer), new PropertyMetadata((object)null));
		UseAnimationProperty = DependencyProperty.Register("UseAnimation", typeof(bool), typeof(Odometer), new PropertyMetadata((object)true));
		IntegerDigitCountProperty = DependencyProperty.Register("IntegerDigitCount", typeof(int), typeof(Odometer), new PropertyMetadata((object)6, (PropertyChangedCallback)IntegerDigitCountChangedShim));
		FractionDigitCountProperty = DependencyProperty.Register("FractionDigitCount", typeof(int), typeof(Odometer), new PropertyMetadata((object)1, (PropertyChangedCallback)FractionDigitCountChangedShim));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(OdometerInteractionModes), typeof(Odometer), new PropertyMetadata((object)OdometerInteractionModes.ReadOnly, (PropertyChangedCallback)InteractionModeChangedShim));
	}

	public Odometer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		_privateBackingFieldForProperty_DigitAnimationStoryboard = new Storyboard();
		_privateBackingFieldForProperty_DigitBindings = new LazyMap<DependencyProperty, Binding>(GetOdometerBinding);
		base.DefaultStyleKey = typeof(Odometer);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = DigitColumns;
		DependencyObject templateChild = base.GetTemplateChild("PART_DigitColumns");
		_privateBackingFieldForProperty_DigitColumns = (Panel)(object)((templateChild is Panel) ? templateChild : null);
		ButtonBase incrementButton = IncrementButton;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_IncrementButton");
		_privateBackingFieldForProperty_IncrementButton = (ButtonBase)(object)((templateChild2 is ButtonBase) ? templateChild2 : null);
		InitializeIncrementButton(incrementButton, IncrementButton);
		ButtonBase decrementButton = DecrementButton;
		DependencyObject templateChild3 = base.GetTemplateChild("PART_DecrementButton");
		_privateBackingFieldForProperty_DecrementButton = (ButtonBase)(object)((templateChild3 is ButtonBase) ? templateChild3 : null);
		InitializeDecrementButton(decrementButton, DecrementButton);
		InitializeTemplateParts();
	}

	private static void IntegerDigitCountChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Odometer odometer = (Odometer)(object)d;
		if (!odometer._privateBackingFieldForProperty_IntegerDigitCount_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!IntegerDigitCountValidate(newValue))
			{
				odometer._privateBackingFieldForProperty_IntegerDigitCount_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)odometer).SetValue(IntegerDigitCountProperty, e.OldValue);
				odometer._privateBackingFieldForProperty_IntegerDigitCount_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'IntegerDigitCount'.", newValue);
			}
			odometer.OnIntegerDigitCountChanged();
		}
	}

	private static void FractionDigitCountChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Odometer odometer = (Odometer)(object)d;
		if (!odometer._privateBackingFieldForProperty_FractionDigitCount_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!FractionDigitCountValidate(newValue))
			{
				odometer._privateBackingFieldForProperty_FractionDigitCount_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)odometer).SetValue(FractionDigitCountProperty, e.OldValue);
				odometer._privateBackingFieldForProperty_FractionDigitCount_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'FractionDigitCount'.", newValue);
			}
			odometer.OnFractionDigitCountChanged();
		}
	}

	private static void InteractionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Odometer odometer = (Odometer)(object)d;
		odometer.OnInteractionModeChanged();
	}

	private void InitializeInstance()
	{
		OnInteractionModeChanged();
		CalculateDigitCountsAndRange();
	}

	private Binding GetOdometerBinding(DependencyProperty odometerSourceProperty)
	{
		return this.CreateBinding(odometerSourceProperty);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeIncrementButton(ButtonBase oldIncrementButton, ButtonBase newIncrementButton)
	{
		oldIncrementButton.IfNotNull((ButtonBase b) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			b.Click -= IncrementOnClick;
		});
		newIncrementButton.IfNotNull((ButtonBase b) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			b.Click += IncrementOnClick;
		});
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeDecrementButton(ButtonBase oldDecrementButton, ButtonBase newDecrementButton)
	{
		oldDecrementButton.IfNotNull((ButtonBase b) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			b.Click -= DecrementOnClick;
		});
		newDecrementButton.IfNotNull((ButtonBase b) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			b.Click += DecrementOnClick;
		});
	}

	private void IncrementOnClick(object sender, RoutedEventArgs e)
	{
		IncrementByMultiple(1, PropertyChangeSource.Interactive);
	}

	private void DecrementOnClick(object sender, RoutedEventArgs e)
	{
		IncrementByMultiple(-1, PropertyChangeSource.Interactive);
	}

	private void InitializeTemplateParts()
	{
		UpdateDigits();
		GoToState(useTransitions: false);
	}

	private void GoToState(bool useTransitions)
	{
		if (InteractionMode.HasFlag(OdometerInteractionModes.MouseClicks))
		{
			VisualStateManager.GoToState((Control)(object)this, "ButtonsStateEnabled", useTransitions);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "ButtonsStateDisabled", useTransitions);
		}
	}

	private void OnInteractionModeChanged()
	{
		OdometerInteractionModes interactionMode = InteractionMode;
		IsKeyboardIncrementDecrementEnabled = interactionMode.HasFlag(OdometerInteractionModes.ArrowKeys);
		IsScrollWheelIncrementDecrementEnabled = interactionMode.HasFlag(OdometerInteractionModes.ScrollWheel);
		IsReadOnly = interactionMode == OdometerInteractionModes.ReadOnly;
		GoToState(useTransitions: true);
	}

	private static bool IntegerDigitCountValidate(object value)
	{
		return value.AssertType<int>(new string[0]) >= 1;
	}

	private static bool FractionDigitCountValidate(object value)
	{
		return value.AssertType<int>(new string[0]) >= 0;
	}

	private void OnValueTextBoxKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		Key key = e.Key;
		if ((int)key == 3)
		{
			((Control)this).Focus();
		}
	}

	protected override double CoerceValueCore(double value)
	{
		if (value.IsSpecialValue())
		{
			return 0.0;
		}
		if (_actualRange.IsEmpty)
		{
			CalculateDigitCountsAndRange();
		}
		double value2 = Math.Round(value, ActualFractionDigitCount);
		return value2.PositiveModulus(ActualRange.Maximum);
	}

	protected override void OnCoercedValueChanged(double oldValue, double newValue)
	{
		base.OnCoercedValueChanged(oldValue, newValue);
		SetDigitWheelValues();
	}

	private void SetDigitWheelValues()
	{
		if (DigitColumns == null)
		{
			return;
		}
		if (DigitAnimationStoryboard == null)
		{
			DisplayDigitColumnValues(useAnimation: false);
			return;
		}
		DigitAnimationStoryboard.Pause();
		DisplayDigitColumnValues(UseAnimation);
		if (UseAnimation)
		{
			DigitAnimationStoryboard.Begin();
		}
	}

	private void DisplayDigitColumnValues(bool useAnimation)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		double coercedValue = CoercedValue;
		for (int num = FirstDigitExponent; num >= LastDigitExponent; num--)
		{
			double d = coercedValue * Math.Pow(10.0, -num);
			double value = Math.Floor(d);
			int num2 = FirstDigitExponent - num;
			if (useAnimation)
			{
				DoubleAnimation val = (DoubleAnimation)((PresentationFrameworkCollection<Timeline>)(object)DigitAnimationStoryboard.Children)[num2];
				((Timeline)val).Duration = (_animationTime);
				val.To = value;
			}
			else
			{
				((DigitWheel)(object)((PresentationFrameworkCollection<UIElement>)(object)DigitColumns.Children)[num2]).Value = value;
			}
		}
	}

	private void OnIntegerDigitCountChanged()
	{
		UpdateDigits();
	}

	private void OnFractionDigitCountChanged()
	{
		UpdateDigits();
	}

	private void UpdateDigits()
	{
		CalculateDigitCountsAndRange();
		InvalidateCoercedValue();
		if (DigitColumns != null)
		{
			UIElement[] items = (from UIElement child in (IEnumerable)DigitColumns.Children
				where !(child is DigitWheel)
				select child).ToArray();
			ClearDigitColumnContainers();
			for (int num = FirstDigitExponent; num >= LastDigitExponent; num--)
			{
				DigitWheel digitWheel = ((num >= 0) ? CreateDigitWheel(Control.ForegroundProperty, Control.BackgroundProperty) : CreateDigitWheel(FractionForegroundProperty, FractionBackgroundProperty));
				((PresentationFrameworkCollection<UIElement>)(object)DigitColumns.Children).Add((UIElement)(object)digitWheel);
				AddWheelAnimation(digitWheel);
			}
			items.ForEach((UIElement c) =>
			{
				((PresentationFrameworkCollection<UIElement>)(object)DigitColumns.Children).Add(c);
			});
			DisplayDigitColumnValues(useAnimation: false);
		}
	}

	private void CalculateDigitCountsAndRange()
	{
		ActualIntegerDigitCount = ((IntegerDigitCount > 15) ? 15 : IntegerDigitCount);
		int num = 15 - ActualIntegerDigitCount;
		ActualFractionDigitCount = ((FractionDigitCount > num) ? num : FractionDigitCount);
		_actualRange = new Range<double>(0.0, Math.Pow(10.0, ActualIntegerDigitCount));
	}

	private void AddWheelAnimation(DigitWheel wheel)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		if (DigitAnimationStoryboard != null)
		{
			DoubleAnimation val = new DoubleAnimation();
			Storyboard.SetTargetProperty((Timeline)(object)val, new PropertyPath(DigitWheel.ValueProperty));
			Storyboard.SetTarget((Timeline)(object)val, (DependencyObject)(object)wheel);
			((PresentationFrameworkCollection<Timeline>)(object)DigitAnimationStoryboard.Children).Add((Timeline)(object)val);
		}
	}

	private void ClearDigitColumnContainers()
	{
		if (DigitAnimationStoryboard != null)
		{
			DigitAnimationStoryboard.Stop();
			((PresentationFrameworkCollection<Timeline>)(object)DigitAnimationStoryboard.Children).Clear();
		}
		((PresentationFrameworkCollection<UIElement>)(object)DigitColumns.Children).Clear();
	}

	private DigitWheel CreateDigitWheel(DependencyProperty columnForegroundProperty, DependencyProperty columnBackgroundProperty)
	{
		DigitWheel digitWheel = new DigitWheel();
		((FrameworkElement)digitWheel).SetBinding(DigitWheel.DigitTemplateProperty, DigitBindings[DigitTemplateProperty]);
		((FrameworkElement)digitWheel).SetBinding(Control.BackgroundProperty, DigitBindings[columnBackgroundProperty]);
		((FrameworkElement)digitWheel).SetBinding(Control.ForegroundProperty, DigitBindings[columnForegroundProperty]);
		return digitWheel;
	}
}
