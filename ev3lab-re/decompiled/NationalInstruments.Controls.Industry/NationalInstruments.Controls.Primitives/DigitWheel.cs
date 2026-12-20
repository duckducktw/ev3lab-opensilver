using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

[DefaultProperty("Value")]
[TemplatePart(Name = "PART_DigitPanel", Type = typeof(KeyholeSlidingPanel))]
public sealed class DigitWheel : Control
{
	private const int Base10 = 10;

	private LazyMap<DependencyProperty, Binding> _bindings;

	public static readonly DependencyProperty ValueProperty;

	public static readonly DependencyProperty DigitTemplateProperty;

	private KeyholeSlidingPanel _privateBackingFieldForProperty_DigitPanel;

	private bool _privateBackingFieldForProperty_Value_RevertingDependencyPropertyChange_SL;

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "The Value dependency property implies the existince of the value property, and this is used in other WPF objects.")]
	[Category("Data")]
	public double Value
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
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

	private KeyholeSlidingPanel DigitPanel => _privateBackingFieldForProperty_DigitPanel;

	private void InitializeInstance()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).SizeChanged += OnSizeChanged;
		_bindings = new LazyMap<DependencyProperty, Binding>((DependencyProperty dp) => this.CreateBinding(dp));
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		CalculateDigitPanelOffset();
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeDigitPanel(KeyholeSlidingPanel oldDigitPanel, KeyholeSlidingPanel newDigitPanel)
	{
		ResetDigitPanel();
	}

	private void ResetDigitPanel()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (DigitPanel != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)DigitPanel).Children).Clear();
			for (int i = 0; i < 10; i++)
			{
				ContentPresenter val = new ContentPresenter();
				val.Content = i;
				((FrameworkElement)val).SetBinding(ContentPresenter.ContentTemplateProperty, _bindings[DigitTemplateProperty]);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)DigitPanel).Children).Add((UIElement)(object)val);
			}
		}
	}

	private void OnValueChanged()
	{
		CalculateDigitPanelOffset();
	}

	private void CalculateDigitPanelOffset()
	{
		if (DigitPanel != null)
		{
			double visibleChildIndex = Value.PositiveModulus(10.0);
			DigitPanel.VisibleChildIndex = visibleChildIndex;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static DigitWheel()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		DigitTemplateProperty = DependencyProperty.Register("DigitTemplate", typeof(DataTemplate), typeof(DigitWheel), new PropertyMetadata((object)null));
		ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(DigitWheel), new PropertyMetadata((object)0.0, (PropertyChangedCallback)ValueChangedShim));
	}

	public DigitWheel()
	{
		base.DefaultStyleKey = typeof(DigitWheel);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		KeyholeSlidingPanel digitPanel = DigitPanel;
		_privateBackingFieldForProperty_DigitPanel = base.GetTemplateChild("PART_DigitPanel") as KeyholeSlidingPanel;
		InitializeDigitPanel(digitPanel, DigitPanel);
	}

	private static void ValueChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DigitWheel digitWheel = (DigitWheel)(object)d;
		if (!digitWheel._privateBackingFieldForProperty_Value_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotSpecialValue<double>(newValue))
			{
				digitWheel._privateBackingFieldForProperty_Value_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)digitWheel).SetValue(ValueProperty, e.OldValue);
				digitWheel._privateBackingFieldForProperty_Value_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Value'.", newValue);
			}
			digitWheel.OnValueChanged();
		}
	}
}
