#define SL3_0
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[DefaultProperty("Value")]
public abstract class NumericControl<TValue, TOffset> : Control, INumericControl<TValue, TOffset>, INumericControlInteractorTarget
{
	private EventHandler<ValueChangingEventArgs<TValue>> _privateBackingFieldForEvent_ValueChanging;

	private EventHandler<ValueChangedEventArgs<TValue>> _privateBackingFieldForEvent_ValueChanged;

	private static readonly DependencyProperty CoercedValuePropertyKey;

	internal static readonly DependencyProperty CoercedValueProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty ValueProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty IntervalProperty;

	private static readonly DependencyProperty IsReadOnlyPropertyKey;

	internal static readonly DependencyProperty IsReadOnlyProperty;

	private bool _privateBackingFieldForProperty_Interval_RevertingDependencyPropertyChange_SL;

	private static readonly INumericControlOperations<TValue, TOffset> _ops;

	private readonly ScopedVariable<PropertyChangeSource> _valueChangeSource = new ScopedVariable<PropertyChangeSource>("ValueChangeSource", PropertyChangeSource.Programmatic);

	private readonly NumericControlInteractor _interactor;

	private bool _inputBindingsInitialized;

	[Category("Data")]
	public TValue CoercedValue
	{
		get
		{
			return (TValue)((DependencyObject)this).GetValue(CoercedValueProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(CoercedValuePropertyKey, (object)value);
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsReadOnlyProperty);
		}
		protected set
		{
			((DependencyObject)this).SetValue(IsReadOnlyPropertyKey, (object)value);
		}
	}

	[Category("Value")]
	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "Property is distinct from DependencyObject.GetValue member.")]
	public virtual TValue Value
	{
		get
		{
			return (TValue)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public virtual TOffset Interval
	{
		get
		{
			return (TOffset)((DependencyObject)this).GetValue(IntervalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IntervalProperty, (object)value);
		}
	}

	protected virtual IEnumerable<System.Windows.Input.InputGesture> IncrementGestures
	{
		get
		{
			yield return NumericControlCommands.DefaultIncrementGesture;
		}
	}

	protected virtual IEnumerable<System.Windows.Input.InputGesture> DecrementGestures
	{
		get
		{
			yield return NumericControlCommands.DefaultDecrementGesture;
		}
	}

	protected bool IsKeyboardIncrementDecrementEnabled
	{
		get
		{
			return _interactor.EnableKeyboard;
		}
		set
		{
			_interactor.EnableKeyboard = value;
		}
	}

	protected bool IsScrollWheelIncrementDecrementEnabled
	{
		get
		{
			return _interactor.EnableScrollWheel;
		}
		set
		{
			_interactor.EnableScrollWheel = value;
		}
	}

	protected abstract Range<TValue> ActualRange { get; }

	Range<TValue> INumericControl<TValue, TOffset>.ActualRange => ActualRange;

	bool INumericControlInteractorTarget.IsReadOnly => IsReadOnly;

	NumericControlInteractor INumericControlInteractorTarget.Interactor => _interactor;

	public event EventHandler<ValueChangingEventArgs<TValue>> ValueChanging
	{
		add
		{
			_privateBackingFieldForEvent_ValueChanging = (EventHandler<ValueChangingEventArgs<TValue>>)Delegate.Combine(_privateBackingFieldForEvent_ValueChanging, value);
		}
		remove
		{
			_privateBackingFieldForEvent_ValueChanging = (EventHandler<ValueChangingEventArgs<TValue>>)Delegate.Remove(_privateBackingFieldForEvent_ValueChanging, value);
		}
	}

	public event EventHandler<ValueChangedEventArgs<TValue>> ValueChanged
	{
		add
		{
			_privateBackingFieldForEvent_ValueChanged = (EventHandler<ValueChangedEventArgs<TValue>>)Delegate.Combine(_privateBackingFieldForEvent_ValueChanged, value);
		}
		remove
		{
			_privateBackingFieldForEvent_ValueChanged = (EventHandler<ValueChangedEventArgs<TValue>>)Delegate.Remove(_privateBackingFieldForEvent_ValueChanged, value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static NumericControl()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		_ops = GetNumericControlOperations();
		CoercedValuePropertyKey = DependencyProperty.Register("CoercedValue", typeof(TValue), typeof(NumericControl<TValue, TOffset>), new PropertyMetadata((object)default(TValue), (PropertyChangedCallback)CoercedValueChangedShim));
		CoercedValueProperty = CoercedValuePropertyKey;
		ValueProperty = DependencyProperty.Register("Value", typeof(TValue), typeof(NumericControl<TValue, TOffset>), new PropertyMetadata((object)_ops.DefaultValue, (PropertyChangedCallback)ValueChangedShim));
		IntervalProperty = DependencyProperty.Register("Interval", typeof(TOffset), typeof(NumericControl<TValue, TOffset>), new PropertyMetadata((object)_ops.DefaultInterval, (PropertyChangedCallback)IntervalChangedShim));
		IsReadOnlyPropertyKey = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(NumericControl<TValue, TOffset>), new PropertyMetadata((object)false, (PropertyChangedCallback)IsReadOnlyChangedShim));
		IsReadOnlyProperty = IsReadOnlyPropertyKey;
		InitializeType();
	}

	private static void CoercedValueChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericControl<TValue, TOffset> numericControl = (NumericControl<TValue, TOffset>)(object)d;
		numericControl.OnCoercedValueChanged((TValue)e.OldValue, (TValue)e.NewValue);
	}

	protected virtual void OnCoercedValueChanged(TValue oldValue, TValue newValue)
	{
	}

	private static void IsReadOnlyChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericControl<TValue, TOffset> numericControl = (NumericControl<TValue, TOffset>)(object)d;
		numericControl.OnIsReadOnlyChanged((bool)e.OldValue, (bool)e.NewValue);
	}

	protected virtual void OnIsReadOnlyChanged(bool oldValue, bool newValue)
	{
	}

	protected virtual void OnValueChanging(ValueChangingEventArgs<TValue> e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<ValueChangingEventArgs<TValue>> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_ValueChanging, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	protected virtual void OnValueChanged(ValueChangedEventArgs<TValue> e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<ValueChangedEventArgs<TValue>> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_ValueChanged, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	private static void ValueChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericControl<TValue, TOffset> numericControl = (NumericControl<TValue, TOffset>)(object)d;
		numericControl.OnValueChanged((TValue)e.OldValue, (TValue)e.NewValue);
	}

	protected virtual void OnValueChanged(TValue oldValue, TValue newValue)
	{
		OnValueChanged();
	}

	protected virtual void OnIntervalChanged(TOffset oldValue, TOffset newValue)
	{
	}

	private static void IntervalChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericControl<TValue, TOffset> numericControl = (NumericControl<TValue, TOffset>)(object)d;
		if (!numericControl._privateBackingFieldForProperty_Interval_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsGreaterThanZeroAndNotSpecialValue<TOffset>(newValue))
			{
				numericControl._privateBackingFieldForProperty_Interval_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)numericControl).SetValue(IntervalProperty, e.OldValue);
				numericControl._privateBackingFieldForProperty_Interval_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Interval'.", newValue);
			}
			numericControl.OnIntervalChanged((TOffset)e.OldValue, (TOffset)e.NewValue);
		}
	}

	protected NumericControl()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		((Control)(object)this).EnableSilverlightClassCommandBindings();
		_interactor = new NumericControlInteractor(this);
		((UIElement)this).MouseWheel += _interactor.ExecuteScrollWheelInteraction;
	}

	public void MoveNext()
	{
		IncrementByMultiple(1, PropertyChangeSource.Programmatic);
	}

	public void MovePrevious()
	{
		IncrementByMultiple(-1, PropertyChangeSource.Programmatic);
	}

	protected void IncrementByMultiple(int multiple, PropertyChangeSource changeSource)
	{
		CommitValueChange();
		TValue multipleIncrementValue = GetMultipleIncrementValue(CoercedValue, multiple);
		ChangeValue(multipleIncrementValue, changeSource);
	}

	protected virtual TValue GetMultipleIncrementValue(TValue value, int multiple)
	{
		return _ops.MultipleIncrement(value, Interval, multiple);
	}

	protected void ChangeValue(TValue newValue, PropertyChangeSource changeSource)
	{
		using (_valueChangeSource.SetValue(changeSource))
		{
			TValue newValue2 = CoerceValue(newValue);
			ValueChangingEventArgs<TValue> e = new ValueChangingEventArgs<TValue>(Value, newValue2);
			OnValueChanging(e);
			if (!e.Cancel)
			{
				Value = e.NewValue;
			}
		}
	}

	protected TValue CoerceValue(TValue value)
	{
		TValue coercedValue = CoerceValueCore(value);
		return ClipCoercedValue(coercedValue);
	}

	protected virtual TValue ClipCoercedValue(TValue coercedValue)
	{
		return ActualRange.Clip(coercedValue);
	}

	protected virtual TValue CoerceValueCore(TValue value)
	{
		return value;
	}

	protected void InvalidateCoercedValue()
	{
		TValue coercedValue = CoerceValue(Value);
		CoercedValue = coercedValue;
	}

	protected virtual void CommitValueChange()
	{
	}

	protected virtual void CancelValueChange()
	{
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		InitializeInputBindings();
	}

	private static void InitializeType()
	{
		CommandBinding[] commandBindings = NumericControlCommands.AllNumericControlCommands.Select((RoutedCommand command) => new CommandBinding(command, NumericControlInteractor.ExecuteCommand, NumericControlInteractor.CanExecuteCommand)).ToArray();
		typeof(NumericControl<TValue, TOffset>).RegisterClassCommandBindings(commandBindings);
	}

	private static INumericControlOperations<TValue, TOffset> GetNumericControlOperations()
	{
		IGenericMaker<Func<INumericControlOperations<TValue, TOffset>>> genericMaker = GenericMemberUtility.CreateTypeMaker<INumericControlOperations<TValue, TOffset>>(new Type[1] { typeof(NumericControlOperations<, , >) });
		Func<INumericControlOperations<TValue, TOffset>> func = genericMaker.Make(typeof(TValue), typeof(TOffset));
		func.GuardValue("TValue").Satisfies(func != null, "Data type {0} does not support required numeric operations for {1}.", typeof(TValue), typeof(NumericControl<TValue, TOffset>).Name);
		return func();
	}

	private static System.Windows.Input.InputBinding CreateInputBinding(RoutedCommand command, System.Windows.Input.InputGesture gesture, object parameter)
	{
		InputBinding inputBinding = new InputBinding(command, gesture);
		inputBinding.CommandParameter = parameter;
		return inputBinding;
	}

	private static IEnumerable<System.Windows.Input.InputBinding> CreateInputBindings(RoutedCommand command, IEnumerable<System.Windows.Input.InputGesture> gestures)
	{
		return gestures.Select((InputGesture gesture) => CreateInputBinding(command, gesture, "Keyboard"));
	}

	internal void InitializeInputBindings()
	{
		if (_inputBindingsInitialized)
		{
			return;
		}
		_inputBindingsInitialized = true;
		InputBinding inputBinding = CreateInputBinding(NumericControlCommands.CommitValueCommand, NumericControlCommands.DefaultCommitValueGesture, null);
		InputBinding inputBinding2 = CreateInputBinding(NumericControlCommands.CancelValueCommand, NumericControlCommands.DefaultCancelValueGesture, null);
		IEnumerable<InputBinding> second = CreateInputBindings(NumericControlCommands.IncrementCommand, IncrementGestures);
		IEnumerable<InputBinding> second2 = CreateInputBindings(NumericControlCommands.DecrementCommand, DecrementGestures);
		IEnumerable<InputBinding> enumerable = new InputBinding[2] { inputBinding, inputBinding2 }.Concat(second).Concat(second2);
		InputBindingCollection inputBindings = ((UIElement)(object)this).GetInputBindings();
		foreach (InputBinding item in enumerable)
		{
			inputBindings.Add(item);
		}
	}

	private void OnValueChanged()
	{
		InvalidateCoercedValue();
		PropertyChangeSource value = _valueChangeSource.Value;
		ValueChangedEventArgs<TValue> e = new ValueChangedEventArgs<TValue>(Value, value);
		OnValueChanged(e);
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (!e.Handled && IsKeyboardIncrementDecrementEnabled)
		{
			e.Handled = ((Control)this).Focus();
		}
	}

	void INumericControlInteractorTarget.CommitValueChange()
	{
		CommitValueChange();
	}

	void INumericControlInteractorTarget.CancelValueChange()
	{
		CancelValueChange();
	}

	void INumericControlInteractorTarget.DoMultipleIncrement(int multiple)
	{
		IncrementByMultiple(multiple, PropertyChangeSource.Interactive);
	}
}
