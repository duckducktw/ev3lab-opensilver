using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class CursorBase : DependencyObject, IRenderable, IGraphChild
{
	private class HitTestThicknessValueConverter : IValueConverter
	{
		internal static HitTestThicknessValueConverter Instance = new HitTestThicknessValueConverter();

		private HitTestThicknessValueConverter()
		{
		}

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Math.Max((double)value, 8.0);
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw ExceptionBuilderBase.NotSupported();
		}
	}

	internal const double LabelMarginOffset = 2.0;

	private const double HitTestMinimumThickness = 8.0;

	public static readonly DependencyProperty CrosshairBrushProperty;

	public static readonly DependencyProperty CrosshairDashArrayProperty;

	public static readonly DependencyProperty CrosshairThicknessProperty;

	internal static readonly DependencyProperty HitTestCrosshairThicknessProperty;

	public static readonly DependencyProperty LabelProperty;

	public static readonly DependencyProperty LabelTemplateProperty;

	public static readonly DependencyProperty InteractionModeProperty;

	public static readonly DependencyProperty ValuePresenterProperty;

	public static readonly DependencyProperty LabelVisibilityProperty;

	public static readonly DependencyProperty ValueLabelVisibilityProperty;

	public static readonly DependencyProperty SnapToDataProperty;

	public static readonly DependencyProperty VisibilityProperty;

	private ContentPresenter _privateBackingFieldForProperty_LabelPresenter;

	private EventHandler<RenderInvalidatedEventArgs> _privateBackingFieldForEvent_Invalidated;

	private EventHandler _privateBackingFieldForEvent_PositionChanged;

	private EventHandler _privateBackingFieldForEvent_DragCompleted;

	public static readonly DependencyProperty CursorProperty;

	private static readonly object _defaultContext;

	private readonly Dictionary<object, GraphChildDragHelper> _dragHelpers = new Dictionary<object, GraphChildDragHelper>();

	private bool _invalidateOnRegister;

	private IRenderTarget _graphTarget;

	public Brush CrosshairBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(CrosshairBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CrosshairBrushProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Following conventions elsewhere in the codebase")]
	public DoubleCollection CrosshairDashArray
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DoubleCollection)((DependencyObject)this).GetValue(CrosshairDashArrayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CrosshairDashArrayProperty, (object)value);
		}
	}

	public double CrosshairThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CrosshairThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CrosshairThicknessProperty, (object)value);
		}
	}

	internal double HitTestCrosshairThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(HitTestCrosshairThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HitTestCrosshairThicknessProperty, (object)value);
		}
	}

	public object Label
	{
		get
		{
			return ((DependencyObject)this).GetValue(LabelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelProperty, value);
		}
	}

	public DataTemplate LabelTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(LabelTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelTemplateProperty, (object)value);
		}
	}

	public CursorInteractionModes InteractionMode
	{
		get
		{
			return (CursorInteractionModes)((DependencyObject)this).GetValue(InteractionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionModeProperty, (object)value);
		}
	}

	public ValuePresenter ValuePresenter
	{
		get
		{
			return (ValuePresenter)((DependencyObject)this).GetValue(ValuePresenterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValuePresenterProperty, (object)value);
		}
	}

	public Visibility LabelVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(LabelVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(LabelVisibilityProperty, (object)value);
		}
	}

	public Visibility ValueLabelVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ValueLabelVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ValueLabelVisibilityProperty, (object)value);
		}
	}

	public bool SnapToData
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(SnapToDataProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SnapToDataProperty, (object)value);
		}
	}

	public Visibility Visibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(VisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(VisibilityProperty, (object)value);
		}
	}

	internal ContentPresenter LabelPresenter
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_LabelPresenter, null))
			{
				LabelPresenter = InitializeContentPresenter();
			}
			return _privateBackingFieldForProperty_LabelPresenter;
		}
		set
		{
			if (!EqualityComparer<ContentPresenter>.Default.Equals(_privateBackingFieldForProperty_LabelPresenter, value))
			{
				_privateBackingFieldForProperty_LabelPresenter = value;
			}
		}
	}

	public Cursor Cursor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Cursor)((DependencyObject)this).GetValue(CursorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CursorProperty, (object)value);
		}
	}

	protected IQueryableGraph GraphParent { get; private set; }

	public bool HasParent => GraphParent != null;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	SupportedRenderModes IRenderable.SupportedRenderModes => SupportedRenderModes.Vector;

	internal bool IsMouseEnabled => (InteractionMode & CursorInteractionModes.Mouse) == CursorInteractionModes.Mouse;

	public event EventHandler<RenderInvalidatedEventArgs> Invalidated
	{
		add
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RenderInvalidatedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_Invalidated, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RenderInvalidatedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_Invalidated, value);
		}
	}

	public event EventHandler PositionChanged
	{
		add
		{
			_privateBackingFieldForEvent_PositionChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_PositionChanged, value);
		}
		remove
		{
			_privateBackingFieldForEvent_PositionChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_PositionChanged, value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "OK")]
	public event EventHandler DragCompletedChanged
	{
		add
		{
			_privateBackingFieldForEvent_DragCompleted = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_DragCompleted, value);
		}
		remove
		{
			_privateBackingFieldForEvent_DragCompleted = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_DragCompleted, value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static CursorBase()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected Obj, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected Obj, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected Obj, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Obj, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected Obj, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected Obj, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected Obj, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected Obj, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected Obj, but got Unknown
		_defaultContext = new object();
		CrosshairBrushProperty = DependencyProperty.Register("CrosshairBrush", typeof(Brush), typeof(CursorBase), new PropertyMetadata((object)Brushes.Black));
		CrosshairDashArrayProperty = DependencyProperty.Register("CrosshairDashArray", typeof(DoubleCollection), typeof(CursorBase), new PropertyMetadata((object)null));
		CrosshairThicknessProperty = DependencyProperty.Register("CrosshairThickness", typeof(double), typeof(CursorBase), new PropertyMetadata((object)1.0, (PropertyChangedCallback)OnVisualPropertyChanged));
		HitTestCrosshairThicknessProperty = DependencyProperty.Register("HitTestCrosshairThickness", typeof(double), typeof(CursorBase), new PropertyMetadata((object)0.0));
		LabelProperty = DependencyProperty.Register("Label", typeof(object), typeof(CursorBase), new PropertyMetadata((object)null));
		LabelTemplateProperty = DependencyProperty.Register("LabelTemplate", typeof(DataTemplate), typeof(CursorBase), new PropertyMetadata((object)null));
		LabelVisibilityProperty = DependencyProperty.Register("LabelVisibility", typeof(Visibility), typeof(CursorBase), new PropertyMetadata((object)(Visibility)1, (PropertyChangedCallback)OnPositionalPropertyChanged));
		ValueLabelVisibilityProperty = DependencyProperty.Register("ValueLabelVisibility", typeof(Visibility), typeof(CursorBase), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)OnPositionalPropertyChanged));
		VisibilityProperty = DependencyProperty.Register("Visibility", typeof(Visibility), typeof(CursorBase), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)OnPositionalPropertyChanged));
		CursorProperty = DependencyProperty.Register("Cursor", typeof(Cursor), typeof(CursorBase), new PropertyMetadata((object)Cursors.Hand));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(CursorInteractionModes), typeof(CursorBase), new PropertyMetadata((object)CursorInteractionModes.Mouse, (PropertyChangedCallback)InteractionModeChangedShim));
		ValuePresenterProperty = DependencyProperty.Register("ValuePresenter", typeof(ValuePresenter), typeof(CursorBase), new PropertyMetadata((object)new ValueFormatterGroup().SafeFreeze(), (PropertyChangedCallback)ValuePresenterChangedShim));
		SnapToDataProperty = DependencyProperty.Register("SnapToData", typeof(bool), typeof(CursorBase), new PropertyMetadata((object)true, (PropertyChangedCallback)SnapToDataChangedShim));
		InitializeType();
	}

	protected CursorBase()
	{
		LayeredGraph.SetPosition((DependencyObject)(object)this, GraphLayerPosition.AbovePlots);
		InitializeInstance();
	}

	private static void InteractionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CursorBase cursorBase = (CursorBase)(object)d;
		cursorBase.OnInteractionModeChanged((CursorInteractionModes)e.OldValue, (CursorInteractionModes)e.NewValue);
	}

	private static void ValuePresenterChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		CursorBase cursorBase = (CursorBase)(object)d;
		object objA = ((DependencyObject)cursorBase).ReadLocalValue(ValuePresenterProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		OnPositionalPropertyChanged((DependencyObject)(object)cursorBase, e);
	}

	private static void SnapToDataChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CursorBase cursorBase = (CursorBase)(object)d;
		cursorBase.OnSnapToDataChanged((bool)e.OldValue, (bool)e.NewValue);
	}

	protected virtual void OnInvalidated(RenderInvalidatedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<RenderInvalidatedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Invalidated, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	protected virtual void OnPositionChanged(EventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_PositionChanged, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	protected virtual void OnDragCompleted(EventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_DragCompleted, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	protected abstract void RenderLegendCore(LegendRenderArgs args);

	protected abstract void RenderGraphCore(RenderArgs args);

	protected abstract void OnSnapToDataChangedCore(bool oldValue, bool newValue);

	protected abstract void OnParentRegistered();

	protected abstract void OnParentUnregistered(IQueryableGraph oldParent);

	public void CancelDrag()
	{
		_dragHelpers.Values.ForEach((GraphChildDragHelper helper) =>
		{
			helper.CancelDrag();
		});
	}

	protected abstract Point GetCursorDragStartScreenPosition(Point mouseScreenStartPosition, object context);

	protected abstract void OnDragMoveCore(Point updatedCursorRelativePosition, object context);

	protected abstract void OnDragCompleteCore();

	protected RenderTargetOption[] GetRenderTargetOptionsMouseCallbacks(object context)
	{
		if (!InteractionMode.HasFlag(CursorInteractionModes.Mouse))
		{
			return null;
		}
		object obj = context ?? _defaultContext;
		if (!_dragHelpers.TryGetValue(obj, out var value))
		{
			value = new GraphChildDragHelper(GetCursorDragStartScreenPosition, OnDragMove, OnDragComplete, obj);
			value.Target = _graphTarget as IVectorRenderTarget;
			_dragHelpers.Add(obj, value);
		}
		return value.GetMouseCallbacks();
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IRenderable.Render(RenderArgs args)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		args.GuardParam("renderArgs").NotNull();
		args.RenderMode.GuardParam("renderArgs").IsEqualTo(RenderMode.Vector, "only vector rendering is supported", new object[0]);
		if (args is LegendRenderArgs args2)
		{
			RenderLegendCore(args2);
		}
		else if (HasParent)
		{
			if ((int)Visibility != 0)
			{
				_graphTarget = null;
				_dragHelpers.Values.ForEach((GraphChildDragHelper helper) =>
				{
					helper.Target = null;
				});
				return;
			}
			if (!object.ReferenceEquals(_graphTarget, args.RenderTarget))
			{
				_graphTarget = args.RenderTarget;
				_dragHelpers.Values.ForEach((GraphChildDragHelper helper) =>
				{
					helper.Target = _graphTarget as IVectorRenderTarget;
				});
			}
			RenderGraphCore(args);
		}
		else
		{
			_invalidateOnRegister = true;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.RegisterParent(IGraphBase parent)
	{
		Guard<IQueryableGraph> guard = parent.GuardParam("parent").NotNull().Is<IQueryableGraph>();
		GraphParent.GuardValue("parent").ParentNotRegistered();
		GraphParent = guard.Value;
		try
		{
			OnParentRegistered();
		}
		catch
		{
			GraphParent = null;
			throw;
		}
		if (_invalidateOnRegister)
		{
			_invalidateOnRegister = false;
			OnInvalidated(RenderInvalidatedEventArgs.VisualChange);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.Initialize()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.UnregisterParent(IGraphBase parent)
	{
		parent.GuardParam("parent").NotNull();
		GraphParent.GuardValue("parent").SameParentRegistered(parent as IQueryableGraph);
		IQueryableGraph graphParent = GraphParent;
		GraphParent = null;
		OnParentUnregistered(graphParent);
		LabelPresenter = null;
	}

	internal static void OnVisualPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		sender.AssertType<CursorBase>(new string[0]).OnInvalidated(RenderInvalidatedEventArgs.VisualChange);
	}

	internal static void OnPositionalPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		sender.AssertType<CursorBase>(new string[0]).OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	internal static Size GetLegendShapeSize(Size glyphSize, Size targetSize, double maxTargetRelativeSize)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		double width = targetSize.Width;
		double height = targetSize.Height;
		double num = 1.0;
		double num2 = glyphSize.Width * maxTargetRelativeSize;
		if (width > num2)
		{
			num = num2 / width;
		}
		double num3 = glyphSize.Height * maxTargetRelativeSize;
		if (height > num3)
		{
			num = Math.Min(num, num3 / height);
		}
		height *= num;
		width *= num;
		return new Size(width, height);
	}

	private ContentPresenter InitializeContentPresenter()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		ContentPresenter val = new ContentPresenter();
		((UIElement)val).IsHitTestVisible = false;
		ContentPresenter val2 = val;
		((FrameworkElement)val2).SetBinding(ContentPresenter.ContentProperty, this.CreateBinding(LabelProperty));
		((FrameworkElement)val2).SetBinding(ContentPresenter.ContentTemplateProperty, this.CreateBinding(LabelTemplateProperty));
		return val2;
	}

	private void OnSnapToDataChanged(bool oldValue, bool newValue)
	{
		if (HasParent)
		{
			OnSnapToDataChangedCore(oldValue, newValue);
			OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newModes", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldModes", Justification = "TODO")]
	private void OnInteractionModeChanged(CursorInteractionModes oldModes, CursorInteractionModes newModes)
	{
		if (HasParent)
		{
			UpdateHitTestCrosshairThicknessBinding();
			CancelDrag();
			OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
		}
	}

	private void OnDragMove(Point cursorScreenCurrentPosition, object context)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Point updatedCursorRelativePosition = _graphTarget.ScreenToRelative(cursorScreenCurrentPosition);
		OnDragMoveCore(updatedCursorRelativePosition, context);
	}

	private void OnDragComplete()
	{
		OnDragCompleteCore();
	}

	private static void InitializeType()
	{
		HitTestCrosshairThicknessProperty.RegisterNonPublicDependencyProperty("HitTestCrosshairThickness", typeof(double));
	}

	private void InitializeInstance()
	{
		UpdateHitTestCrosshairThicknessBinding();
	}

	private void UpdateHitTestCrosshairThicknessBinding()
	{
		BindingOperations.SetBinding((DependencyObject)(object)this, HitTestCrosshairThicknessProperty, (BindingBase)(object)this.CreateBinding("CrosshairThickness", (IValueConverter)(object)HitTestThicknessValueConverter.Instance));
	}

	internal static Size GetHitTestSize(Size startingSize)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(startingSize.Width, 8.0);
		double num2 = Math.Max(startingSize.Height, 8.0);
		return new Size(num, num2);
	}
}
