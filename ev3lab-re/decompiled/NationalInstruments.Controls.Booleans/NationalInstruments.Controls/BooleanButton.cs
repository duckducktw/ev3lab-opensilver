using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.Controls;

[TemplateVisualState(Name = "TrueState", GroupName = "BoolStates")]
[DefaultProperty("Value")]
[TemplateVisualState(Name = "FalseState", GroupName = "BoolStates")]
public abstract class BooleanButton : Button
{
	private const string BoolGroupName = "BoolStates";

	private const string TrueStateName = "TrueState";

	private const string FalseStateName = "FalseState";

	private ButtonInteractor _interactor;

	private bool _valueChanging;

	public static readonly DependencyProperty ValueProperty;

	public static readonly DependencyProperty IsMomentaryProperty;

	public static readonly DependencyProperty IsPressedProperty;

	public static readonly DependencyProperty ContentVisibilityProperty;

	public static readonly DependencyProperty IsReadOnlyProperty;

	[Category("Value")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "Remove later")]
	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "Temporary")]
	public bool Value
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public bool IsMomentary
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsMomentaryProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsMomentaryProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public bool IsPressed
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsPressedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsPressedProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Visibility ContentVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ContentVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ContentVisibilityProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public bool IsReadOnly
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsReadOnlyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsReadOnlyProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "Need for an explicit reference only")]
	static BooleanButton()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		ValueProperty = DependencyProperty.Register("Value", typeof(bool), typeof(BooleanButton), new PropertyMetadata((PropertyChangedCallback)OnValueChanged));
		IsMomentaryProperty = DependencyProperty.Register("IsMomentary", typeof(bool), typeof(BooleanButton), new PropertyMetadata((object)false));
		IsPressedProperty = DependencyProperty.Register("IsPressed", typeof(bool), typeof(BooleanButton), new PropertyMetadata((object)false));
		ContentVisibilityProperty = DependencyProperty.Register("ContentVisibility", typeof(Visibility), typeof(BooleanButton), new PropertyMetadata((object)(Visibility)0));
		IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(BooleanButton), new PropertyMetadata((object)false));
		RelativeLocation relativeLocation = RelativeLocation.Far;
		relativeLocation.ToString();
	}

	protected BooleanButton()
	{
		_interactor = new ButtonInteractor(this);
	}

	public void ToggleValue()
	{
		if (((Control)this).IsEnabled)
		{
			_valueChanging = true;
			Value = !Value;
			GotoState(useTransitions: true);
			_valueChanging = false;
		}
	}

	private void GotoState(bool useTransitions)
	{
		if (Value)
		{
			VisualStateManager.GoToState((Control)(object)this, "TrueState", useTransitions);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "FalseState", useTransitions);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		GotoState(useTransitions: false);
	}

	private static void OnValueChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		BooleanButton booleanButton = (BooleanButton)sender;
		booleanButton.OnValueChanged();
	}

	protected virtual void OnValueChanged()
	{
		if (!_valueChanging)
		{
			GotoState(useTransitions: true);
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		if (!IsReadOnly)
		{
			base.OnMouseLeftButtonDown(e);
			_interactor.HandleMouseLeftButtonDown();
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		base.OnMouseLeftButtonUp(e);
		bool ancestor = ((DependencyObject)(object)this).IsAncestorOf((DependencyObject)((RoutedEventArgs)e).OriginalSource);
		_interactor.HandleMouseLeftButtonUp(ancestor);
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		if (!IsReadOnly)
		{
			base.OnMouseEnter(e);
			_interactor.HandleMouseEnter();
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		_interactor.HandleMouseLeave();
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		base.OnKeyUp(e);
		_interactor.HandleKeyUp(e.Key);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		base.OnKeyUp(e);
		_interactor.HandleKeyDown(e.Key);
	}
}
