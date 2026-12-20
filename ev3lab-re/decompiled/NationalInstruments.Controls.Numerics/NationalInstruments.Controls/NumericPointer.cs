using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_RootPanel", Type = typeof(RegionPanel))]
[TemplatePart(Name = "PART_PointerContainer", Type = typeof(RegionPanel))]
[TemplatePart(Name = "PART_Track", Type = typeof(ContentDefinition))]
public abstract class NumericPointer<TValue, TOffset> : FiniteNumericControl<TValue, TOffset>, INumericPointerControl<TValue, TOffset>, INumericControl<TValue, TOffset>
{
	private IWeakEventListener<IDataMapper> _privateBackingFieldForProperty_ScaleDataMapperListener;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty PointerTemplateProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty MechanicalActionProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty CoercionModeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty PointerBrushProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty InteractionModeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty ScaleProperty;

	private bool _privateBackingFieldForProperty_IsInvertedScale;

	private RegionPanel _privateBackingFieldForProperty_RootPanel;

	private ContentDefinition _privateBackingFieldForProperty_Track;

	private RegionPanel _privateBackingFieldForProperty_PointerContainer;

	private static readonly DependencyProperty PointerValuePropertyKey;

	internal static readonly DependencyProperty PointerValueProperty;

	private static readonly DependencyProperty RelativeValuePropertyKey;

	internal static readonly DependencyProperty RelativeValueProperty;

	private bool _privateBackingFieldForProperty_MechanicalAction_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Scale_RevertingDependencyPropertyChange_SL;

	private List<PointerViewModel> _pointerInfoList = new List<PointerViewModel>();

	private List<UIElement> _pointers = new List<UIElement>();

	private readonly DependencyProperty[] _pointerDependencyProperties = new DependencyProperty[6]
	{
		PointerViewModel.BackgroundProperty,
		PointerViewModel.BorderBrushProperty,
		PointerViewModel.ForegroundProperty,
		PointerViewModel.BorderThicknessProperty,
		PointerViewModel.RelativeValueProperty,
		PointerViewModel.PointerBrushProperty
	};

	private TValue _coercedValueOnMouseDown;

	private Point _lastMousePoint;

	private bool _isInMouseDrag;

	private List<FrameworkElement> _mouseAwareRegions;

	private FrameworkElement _currentMouseAwareRegion;

	private IWeakEventListener<IDataMapper> ScaleDataMapperListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_ScaleDataMapperListener, null))
			{
				ScaleDataMapperListener = WeakEvent.CreateDataMapperChangedListener(OnScaleDataMapperChanged);
			}
			return _privateBackingFieldForProperty_ScaleDataMapperListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<IDataMapper>>.Default.Equals(_privateBackingFieldForProperty_ScaleDataMapperListener, value))
			{
				_privateBackingFieldForProperty_ScaleDataMapperListener = value;
			}
		}
	}

	[Category("Data")]
	public TValue PointerValue
	{
		get
		{
			return (TValue)((DependencyObject)this).GetValue(PointerValueProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(PointerValuePropertyKey, (object)value);
		}
	}

	[Category("Data")]
	internal double RelativeValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeValueProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(RelativeValuePropertyKey, (object)value);
		}
	}

	public DataTemplate PointerTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(PointerTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointerTemplateProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public MechanicalAction MechanicalAction
	{
		get
		{
			return (MechanicalAction)((DependencyObject)this).GetValue(MechanicalActionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MechanicalActionProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public NumericPointerCoercionMode CoercionMode
	{
		get
		{
			return (NumericPointerCoercionMode)((DependencyObject)this).GetValue(CoercionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CoercionModeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush PointerBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(PointerBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointerBrushProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public NumericPointerInteractionModes InteractionMode
	{
		get
		{
			return (NumericPointerInteractionModes)((DependencyObject)this).GetValue(InteractionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionModeProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public INumericScale Scale
	{
		get
		{
			return (INumericScale)((DependencyObject)this).GetValue(ScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleProperty, (object)value);
		}
	}

	protected bool IsInvertedScale
	{
		get
		{
			return _privateBackingFieldForProperty_IsInvertedScale;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_privateBackingFieldForProperty_IsInvertedScale, value))
			{
				bool privateBackingFieldForProperty_IsInvertedScale = _privateBackingFieldForProperty_IsInvertedScale;
				_privateBackingFieldForProperty_IsInvertedScale = value;
				IsInvertedScaleChanged(privateBackingFieldForProperty_IsInvertedScale);
			}
		}
	}

	private RegionPanel RootPanel => _privateBackingFieldForProperty_RootPanel;

	protected ContentDefinition Track => _privateBackingFieldForProperty_Track;

	private RegionPanel PointerContainer => _privateBackingFieldForProperty_PointerContainer;

	protected override IEnumerable<System.Windows.Input.InputGesture> IncrementGestures
	{
		get
		{
			IEnumerable<InputGesture> incrementGestures = base.IncrementGestures;
			InputGesture item = new KeyGesture(Key.Right);
			return incrementGestures.Concat(item.MakeEnumerable());
		}
	}

	protected override IEnumerable<System.Windows.Input.InputGesture> DecrementGestures
	{
		get
		{
			IEnumerable<InputGesture> decrementGestures = base.DecrementGestures;
			InputGesture item = new KeyGesture(Key.Left);
			return decrementGestures.Concat(item.MakeEnumerable());
		}
	}

	private IRangeDataMapper<TValue> ScaleDataMapper
	{
		get
		{
			IDataMapper dataMapper = Scale.GetDataMapper(this);
			return Proxy.UnwrapTo<IRangeDataMapper<TValue>>(dataMapper);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static NumericPointer()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected Obj, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected Obj, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected Obj, but got Unknown
		PointerTemplateProperty = DependencyProperty.Register("PointerTemplate", typeof(DataTemplate), typeof(NumericPointer<TValue, TOffset>), new PropertyMetadata((object)null));
		PointerBrushProperty = DependencyProperty.Register("PointerBrush", typeof(Brush), typeof(NumericPointer<TValue, TOffset>), new PropertyMetadata((object)null));
		PointerValuePropertyKey = DependencyProperty.Register("PointerValue", typeof(TValue), typeof(NumericPointer<TValue, TOffset>), new PropertyMetadata((object)default(TValue)));
		PointerValueProperty = PointerValuePropertyKey;
		RelativeValuePropertyKey = DependencyProperty.Register("RelativeValue", typeof(double), typeof(NumericPointer<TValue, TOffset>), new PropertyMetadata((object)0.0));
		RelativeValueProperty = RelativeValuePropertyKey;
		MechanicalActionProperty = DependencyProperty.Register("MechanicalAction", typeof(MechanicalAction), typeof(NumericPointer<TValue, TOffset>), new PropertyMetadata((object)MechanicalAction.SwitchWhileDragging, (PropertyChangedCallback)MechanicalActionChangedShim));
		CoercionModeProperty = DependencyProperty.Register("CoercionMode", typeof(NumericPointerCoercionMode), typeof(NumericPointer<TValue, TOffset>), new PropertyMetadata((object)NumericPointerCoercionMode.None, (PropertyChangedCallback)CoercionModeChangedShim));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(NumericPointerInteractionModes), typeof(NumericPointer<TValue, TOffset>), new PropertyMetadata((object)(NumericPointerInteractionModes.ArrowKeys | NumericPointerInteractionModes.ScrollWheel | NumericPointerInteractionModes.SnapPointer | NumericPointerInteractionModes.DragPointer), (PropertyChangedCallback)InteractionModeChangedShim));
		ScaleProperty = DependencyProperty.Register("Scale", typeof(INumericScale), typeof(NumericPointer<TValue, TOffset>), new PropertyMetadata((object)new NumericScale().SafeFreeze(), (PropertyChangedCallback)ScaleChangedShim));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = RootPanel;
		_privateBackingFieldForProperty_RootPanel = base.GetTemplateChild("PART_RootPanel") as RegionPanel;
		_ = Track;
		_privateBackingFieldForProperty_Track = base.GetTemplateChild("PART_Track") as ContentDefinition;
		_ = PointerContainer;
		_privateBackingFieldForProperty_PointerContainer = base.GetTemplateChild("PART_PointerContainer") as RegionPanel;
		InitializeTemplateParts();
	}

	private static void MechanicalActionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericPointer<TValue, TOffset> numericPointer = (NumericPointer<TValue, TOffset>)(object)d;
		if (!numericPointer._privateBackingFieldForProperty_MechanicalAction_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<MechanicalAction>(newValue))
			{
				numericPointer._privateBackingFieldForProperty_MechanicalAction_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)numericPointer).SetValue(MechanicalActionProperty, e.OldValue);
				numericPointer._privateBackingFieldForProperty_MechanicalAction_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'MechanicalAction'.", newValue);
			}
		}
	}

	private static void CoercionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericPointer<TValue, TOffset> numericPointer = (NumericPointer<TValue, TOffset>)(object)d;
		numericPointer.OnCoercionModeChanged();
	}

	private static void InteractionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericPointer<TValue, TOffset> numericPointer = (NumericPointer<TValue, TOffset>)(object)d;
		numericPointer.OnInteractionModeChanged();
	}

	private static void ScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericPointer<TValue, TOffset> numericPointer = (NumericPointer<TValue, TOffset>)(object)d;
		if (!numericPointer._privateBackingFieldForProperty_Scale_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<INumericScale>(newValue))
			{
				numericPointer._privateBackingFieldForProperty_Scale_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)numericPointer).SetValue(ScaleProperty, e.OldValue);
				numericPointer._privateBackingFieldForProperty_Scale_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Scale'.", newValue);
			}
			object objA = ((DependencyObject)numericPointer).ReadLocalValue(ScaleProperty);
			if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
			{
				e.NewValue.SafeFreeze();
			}
			e.OldValue.SafeSubpropertyChanged(numericPointer.ScaleSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(numericPointer.ScaleSubpropertyChanged_SL, subscribe: true);
			numericPointer.OnScaleChanged((INumericScale)e.OldValue, (INumericScale)e.NewValue);
		}
	}

	private void ScaleSubpropertyChanged_SL(object sender, EventArgs e)
	{
		INumericScale scale = Scale;
		OnScaleChanged(scale, scale);
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO (acederq): Caused by temporary change to make TData properties virtual.")]
	protected NumericPointer()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		_mouseAwareRegions = new List<FrameworkElement> { (FrameworkElement)(object)this };
		_currentMouseAwareRegion = (FrameworkElement)(object)this;
		((UIElement)this).MouseMove += Throttle.MouseEvent(HandleMouseMove);
		((UIElement)this).MouseLeftButtonUp += HandleMouseLeftButtonUp;
		((UIElement)this).LostMouseCapture += HandleLostMouseCapture;
		Range<TValue> range = Default<TValue>.Range;
		Minimum = range.Minimum;
		Maximum = range.Maximum;
		InvalidateCoercedValue();
		UpdateRelativeValue();
	}

	private void AddPointer()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		UpdateRelativeValue();
		if (PointerContainer != null && PointerTemplate != null)
		{
			FrameworkElement val = (FrameworkElement)PointerTemplate.LoadContent();
			if (val != null)
			{
				PointerViewModel pointerViewModel = (PointerViewModel)(val.DataContext = new PointerViewModel());
				BuildPointerInfoBindings(pointerViewModel);
				PointerContainer.RegionChildren.AddElement((UIElement)(object)val);
				_pointers.Add((UIElement)(object)val);
				_pointerInfoList.Add(pointerViewModel);
			}
		}
	}

	private void BuildPointerInfoBindings(PointerViewModel info)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		DependencyProperty[] pointerDependencyProperties = _pointerDependencyProperties;
		foreach (DependencyProperty val in pointerDependencyProperties)
		{
			string name = val.GetName(typeof(PointerViewModel));
			Binding val2 = this.CreateBinding(name);
			val2.Path = new PropertyPath(name, new object[0]);
			BindingOperations.SetBinding((DependencyObject)(object)info, val, (BindingBase)(object)val2);
		}
	}

	protected void AddMouseAwareRegion(FrameworkElement region)
	{
		if (region != null)
		{
			_mouseAwareRegions.Add(region);
		}
	}

	private void OnScaleChanged(INumericScale oldNumericScale, INumericScale newNumericScale)
	{
		IDataMapper oldSource;
		if (oldNumericScale != null)
		{
			oldSource = oldNumericScale.GetDataMapper(this);
			oldNumericScale.CleanScale(this);
		}
		else
		{
			oldSource = null;
		}
		IDataMapper dataMapper = newNumericScale.GetDataMapper(this);
		ScaleDataMapperListener.Replace(oldSource, dataMapper);
	}

	private void OnScaleDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		Range = ScaleDataMapper.Range;
	}

	protected override TValue GetMultipleIncrementValue(TValue value, int multiple)
	{
		return CoercionMode.GetMultipleIncrementValue(this, value, multiple);
	}

	protected override TValue CoerceValueCore(TValue value)
	{
		return CoercionMode.CoerceValue(this, value);
	}

	protected override void CommitValueChange()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		base.CommitValueChange();
		HandleCommitDragValueEvent(_lastMousePoint);
	}

	protected override void CancelValueChange()
	{
		base.CancelValueChange();
		HandleCancelDragValueEvent();
	}

	protected override void OnIntervalChanged(TOffset oldValue, TOffset newValue)
	{
		base.OnIntervalChanged(oldValue, newValue);
		InvalidateCoercedValue();
	}

	protected override void OnCoercedValueChanged(TValue oldValue, TValue newValue)
	{
		base.OnCoercedValueChanged(oldValue, newValue);
		PointerValue = CoercedValue;
		UpdateRelativeValue();
	}

	protected override void OnRangeChanged(Range<TValue> oldValue, Range<TValue> newValue)
	{
		base.OnRangeChanged(oldValue, newValue);
		if (Scale != null)
		{
			ScaleDataMapper.Range = Range;
		}
		UpdateRelativeValue();
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		OnMouseLeftButtonDownInternal(MousePositionGetter((MouseEventArgs)(object)e), (Func<bool>)((UIElement)this).CaptureMouse, e.Handled);
		base.OnMouseLeftButtonDown(e);
	}

	internal void OnMouseLeftButtonDownInternal(Func<Point> getMousePosition, Func<bool> captureMouse, bool handled)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (!handled && (InteractionMode.HasFlag(NumericPointerInteractionModes.SnapPointer) || InteractionMode.HasFlag(NumericPointerInteractionModes.DragPointer)))
		{
			CalculateCurrentMouseAwareRegion();
			if (captureMouse())
			{
				_coercedValueOnMouseDown = CoercedValue;
				_lastMousePoint = getMousePosition();
				_isInMouseDrag = true;
				OnMouseLivesWhenLeftButtonDown(_lastMousePoint);
				HandleMouseMoveInternal(getMousePosition);
			}
		}
	}

	protected abstract void OnMouseLivesWhenLeftButtonDown(Point clickPoint);

	protected abstract TValue CalculatePointerValue(Point start, Point finish);

	private void InitializeTemplateParts()
	{
		_mouseAwareRegions.Clear();
		AddMouseAwareRegion((FrameworkElement)(object)RootPanel);
		UpdateRelativeValue();
		AddPointer();
	}

	private void CalculateCurrentMouseAwareRegion()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		_currentMouseAwareRegion = (FrameworkElement)(object)this;
		foreach (FrameworkElement mouseAwareRegion in _mouseAwareRegions)
		{
			if ((int)((UIElement)mouseAwareRegion).Visibility != 1 && mouseAwareRegion.ActualHeight != 0.0 && mouseAwareRegion.ActualWidth != 0.0)
			{
				_currentMouseAwareRegion = mouseAwareRegion;
				break;
			}
		}
	}

	private void ChangePointerValue(Point start, Point finish, bool shouldDoInteractiveChangeValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		TValue value = CalculatePointerValue(start, finish);
		PointerValue = CoerceValue(value);
		UpdateRelativeValue();
		if (shouldDoInteractiveChangeValue)
		{
			ChangeValue(PointerValue, PropertyChangeSource.Interactive);
		}
	}

	private void ChangeValueAndPointerValue(TValue newValue)
	{
		ChangeValue(newValue, PropertyChangeSource.Interactive);
		PointerValue = CoercedValue;
		UpdateRelativeValue();
	}

	private void UpdateRelativeValue()
	{
		IDataMapper<TValue> dataMapper = (IDataMapper<TValue>)Scale.GetDataMapper(this);
		double relativeValue = dataMapper.Map(PointerValue);
		RelativeValue = relativeValue;
	}

	private void OnCoercionModeChanged()
	{
		InvalidateCoercedValue();
	}

	private void OnInteractionModeChanged()
	{
		NumericPointerInteractionModes interactionMode = InteractionMode;
		IsKeyboardIncrementDecrementEnabled = interactionMode.HasFlag(NumericPointerInteractionModes.ArrowKeys);
		IsScrollWheelIncrementDecrementEnabled = interactionMode.HasFlag(NumericPointerInteractionModes.ScrollWheel);
		IsReadOnly = interactionMode == NumericPointerInteractionModes.ReadOnly;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void IsInvertedScaleChanged(bool oldValue)
	{
		IRangeDataMapper<TValue> scaleDataMapper = ScaleDataMapper;
		scaleDataMapper.IsInverted = IsInvertedScale;
		UpdateRelativeValue();
	}

	private Func<Point> MousePositionGetter(MouseEventArgs e)
	{
		return () =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return e.GetPosition((UIElement)(object)_currentMouseAwareRegion);
		};
	}

	private void HandleMouseMove(object sender, MouseEventArgs e)
	{
		HandleMouseMoveInternal(MousePositionGetter(e));
	}

	internal void HandleMouseMoveInternal(Func<Point> getMousePosition)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (InteractionMode.HasFlag(NumericPointerInteractionModes.DragPointer) && _isInMouseDrag)
		{
			bool shouldDoInteractiveChangeValue = false;
			switch (MechanicalAction)
			{
			case MechanicalAction.SwitchWhileDragging:
			case MechanicalAction.SwitchUntilReleased:
				shouldDoInteractiveChangeValue = true;
				break;
			}
			Point val = getMousePosition();
			ChangePointerValue(_lastMousePoint, val, shouldDoInteractiveChangeValue);
			_lastMousePoint = val;
		}
	}

	private void HandleLostMouseCapture(object sender, MouseEventArgs e)
	{
		HandleLostMouseCaptureInternal(MousePositionGetter(e));
	}

	internal void HandleLostMouseCaptureInternal(Func<Point> getMousePosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		HandleCommitDragValueEvent(getMousePosition());
	}

	private void HandleMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		HandleMouseLeftButtonUpInternal(sender, MousePositionGetter((MouseEventArgs)(object)e));
	}

	internal void HandleMouseLeftButtonUpInternal(object sender, Func<Point> getMousePosition)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (_isInMouseDrag)
		{
			UIElement val = (UIElement)((sender is UIElement) ? sender : null);
			if (val != null)
			{
				val.ReleaseMouseCapture();
			}
			HandleCommitDragValueEvent(getMousePosition());
		}
	}

	private void HandleCommitDragValueEvent(Point mousePosition)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (_isInMouseDrag)
		{
			_isInMouseDrag = false;
			if (!InteractionMode.HasFlag(NumericPointerInteractionModes.DragPointer))
			{
				_lastMousePoint = mousePosition;
			}
			switch (MechanicalAction)
			{
			case MechanicalAction.SwitchUntilReleased:
				ChangeValueAndPointerValue(_coercedValueOnMouseDown);
				break;
			case MechanicalAction.SwitchWhileDragging:
			case MechanicalAction.SwitchWhenReleased:
				ChangePointerValue(_lastMousePoint, mousePosition, shouldDoInteractiveChangeValue: true);
				break;
			}
		}
	}

	private void HandleCancelDragValueEvent()
	{
		if (_isInMouseDrag)
		{
			_isInMouseDrag = false;
			ChangeValueAndPointerValue(_coercedValueOnMouseDown);
		}
	}
}
