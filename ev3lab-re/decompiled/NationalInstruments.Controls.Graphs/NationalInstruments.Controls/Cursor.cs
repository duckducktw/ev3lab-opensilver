using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class Cursor : CursorBase
{
	public static readonly DependencyProperty PlotProperty;

	public static readonly DependencyProperty IndexProperty;

	public static readonly DependencyProperty AllowablePlotsProperty;

	public static readonly DependencyProperty HorizontalCrosshairLengthProperty;

	public static readonly DependencyProperty VerticalCrosshairLengthProperty;

	public static readonly DependencyProperty LabelAlignmentProperty;

	public static readonly DependencyProperty TargetBrushProperty;

	public static readonly DependencyProperty TargetSizeProperty;

	public static readonly DependencyProperty TargetShapeProperty;

	private RenderTargetOptions _privateBackingFieldForProperty_MouseTargetOptions;

	private RenderTargetOptions _privateBackingFieldForProperty_MouseHorizontalOptions;

	private RenderTargetOptions _privateBackingFieldForProperty_MouseVerticalOptions;

	private RenderTargetOptions _privateBackingFieldForProperty_DisplayOptions;

	private static readonly DependencyProperty ActualPlotPropertyKey;

	internal static readonly DependencyProperty ActualPlotProperty;

	private static readonly DependencyProperty ValuePropertyKey;

	internal static readonly DependencyProperty ValueProperty;

	private bool _privateBackingFieldForProperty_AllowablePlots_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_HorizontalCrosshairLength_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_VerticalCrosshairLength_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_LabelAlignment_RevertingDependencyPropertyChange_SL;

	private StackPanel _valueAndLabelPanel;

	private bool _invalidPlot;

	private bool _updatingIndex;

	private Point _relativeCenter = new Point(0.5, 0.5);

	private Point _dragStartRelativeCenter;

	private CursorDataTypeHelper _verticalHelper = CursorDataTypeHelper.NullImplementation;

	private CursorDataTypeHelper _horizontalHelper = CursorDataTypeHelper.NullImplementation;

	private static readonly RenderTargetOptionsCreator _mouseOptionsCreator;

	private static readonly RenderTargetOptionsCreator _displayOptionsCreator;

	public IPlotObserver ActualPlot
	{
		get
		{
			return (IPlotObserver)((DependencyObject)this).GetValue(ActualPlotProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualPlotPropertyKey, (object)value);
		}
	}

	public IPlot Plot
	{
		get
		{
			return (IPlot)((DependencyObject)this).GetValue(PlotProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PlotProperty, (object)value);
		}
	}

	public int? Index
	{
		get
		{
			return (int?)((DependencyObject)this).GetValue(IndexProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IndexProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "By design")]
	public IList Value
	{
		get
		{
			return (IList)((DependencyObject)this).GetValue(ValueProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ValuePropertyKey, (object)value);
		}
	}

	public PlotsToSearch AllowablePlots
	{
		get
		{
			return (PlotsToSearch)((DependencyObject)this).GetValue(AllowablePlotsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AllowablePlotsProperty, (object)value);
		}
	}

	public double HorizontalCrosshairLength
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(HorizontalCrosshairLengthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HorizontalCrosshairLengthProperty, (object)value);
		}
	}

	public double VerticalCrosshairLength
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(VerticalCrosshairLengthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalCrosshairLengthProperty, (object)value);
		}
	}

	public PointAlignment LabelAlignment
	{
		get
		{
			return (PointAlignment)((DependencyObject)this).GetValue(LabelAlignmentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelAlignmentProperty, (object)value);
		}
	}

	public Brush TargetBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(TargetBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetBrushProperty, (object)value);
		}
	}

	public Size TargetSize
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(TargetSizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TargetSizeProperty, (object)value);
		}
	}

	public PointShape TargetShape
	{
		get
		{
			return (PointShape)((DependencyObject)this).GetValue(TargetShapeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetShapeProperty, (object)value);
		}
	}

	private RenderTargetOptions MouseTargetOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MouseTargetOptions, null))
			{
				MouseTargetOptions = _mouseOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(SearchDimensions.HorizontalAndVertical));
			}
			return _privateBackingFieldForProperty_MouseTargetOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_MouseTargetOptions, value))
			{
				_privateBackingFieldForProperty_MouseTargetOptions = value;
			}
		}
	}

	private RenderTargetOptions MouseHorizontalOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MouseHorizontalOptions, null))
			{
				MouseHorizontalOptions = _mouseOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(SearchDimensions.Vertical));
			}
			return _privateBackingFieldForProperty_MouseHorizontalOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_MouseHorizontalOptions, value))
			{
				_privateBackingFieldForProperty_MouseHorizontalOptions = value;
			}
		}
	}

	private RenderTargetOptions MouseVerticalOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MouseVerticalOptions, null))
			{
				MouseVerticalOptions = _mouseOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(SearchDimensions.Horizontal));
			}
			return _privateBackingFieldForProperty_MouseVerticalOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_MouseVerticalOptions, value))
			{
				_privateBackingFieldForProperty_MouseVerticalOptions = value;
			}
		}
	}

	private RenderTargetOptions DisplayOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DisplayOptions, null))
			{
				DisplayOptions = _displayOptionsCreator.CreateOptions((DependencyObject)(object)this);
			}
			return _privateBackingFieldForProperty_DisplayOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_DisplayOptions, value))
			{
				_privateBackingFieldForProperty_DisplayOptions = value;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Cursor()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected Obj, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected Obj, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected Obj, but got Unknown
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected Obj, but got Unknown
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected Obj, but got Unknown
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected Obj, but got Unknown
		_mouseOptionsCreator = new RenderTargetOptionsCreator();
		_displayOptionsCreator = new RenderTargetOptionsCreator();
		TargetBrushProperty = DependencyProperty.Register("TargetBrush", typeof(Brush), typeof(Cursor), new PropertyMetadata((object)null));
		TargetSizeProperty = DependencyProperty.Register("TargetSize", typeof(Size), typeof(Cursor), new PropertyMetadata((object)new Size(9.0, 9.0), (PropertyChangedCallback)CursorBase.OnVisualPropertyChanged));
		TargetShapeProperty = DependencyProperty.Register("TargetShape", typeof(PointShape), typeof(Cursor), new PropertyMetadata((object)PointShape.Ellipse, (PropertyChangedCallback)CursorBase.OnVisualPropertyChanged));
		ActualPlotPropertyKey = DependencyProperty.Register("ActualPlot", typeof(IPlotObserver), typeof(Cursor), new PropertyMetadata((object)null, (PropertyChangedCallback)ActualPlotChangedShim));
		ActualPlotProperty = ActualPlotPropertyKey;
		PlotProperty = DependencyProperty.Register("Plot", typeof(IPlot), typeof(Cursor), new PropertyMetadata((object)null, (PropertyChangedCallback)PlotChangedShim));
		IndexProperty = DependencyProperty.Register("Index", typeof(int?), typeof(Cursor), new PropertyMetadata((object)(int?)null, (PropertyChangedCallback)IndexChangedShim));
		ValuePropertyKey = DependencyProperty.Register("Value", typeof(IList), typeof(Cursor), new PropertyMetadata((object)null));
		ValueProperty = ValuePropertyKey;
		AllowablePlotsProperty = DependencyProperty.Register("AllowablePlots", typeof(PlotsToSearch), typeof(Cursor), new PropertyMetadata((object)PlotsToSearch.Any, (PropertyChangedCallback)AllowablePlotsChangedShim));
		HorizontalCrosshairLengthProperty = DependencyProperty.Register("HorizontalCrosshairLength", typeof(double), typeof(Cursor), new PropertyMetadata((object)double.PositiveInfinity, (PropertyChangedCallback)HorizontalCrosshairLengthChangedShim));
		VerticalCrosshairLengthProperty = DependencyProperty.Register("VerticalCrosshairLength", typeof(double), typeof(Cursor), new PropertyMetadata((object)double.PositiveInfinity, (PropertyChangedCallback)VerticalCrosshairLengthChangedShim));
		LabelAlignmentProperty = DependencyProperty.Register("LabelAlignment", typeof(PointAlignment), typeof(Cursor), new PropertyMetadata((object)PointAlignment.Auto, (PropertyChangedCallback)LabelAlignmentChangedShim));
		InitializeType();
	}

	private static void ActualPlotChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Cursor cursor = (Cursor)(object)d;
		e.OldValue.SafeSubpropertyChanged(cursor.ActualPlotSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(cursor.ActualPlotSubpropertyChanged_SL, subscribe: true);
		cursor.OnActualPlotChanged((IPlotObserver)e.OldValue, (IPlotObserver)e.NewValue);
	}

	private void ActualPlotSubpropertyChanged_SL(object sender, EventArgs e)
	{
		IPlotObserver actualPlot = ActualPlot;
		OnActualPlotChanged(actualPlot, actualPlot);
	}

	private static void PlotChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Cursor cursor = (Cursor)(object)d;
		e.OldValue.SafeSubpropertyChanged(cursor.PlotSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(cursor.PlotSubpropertyChanged_SL, subscribe: true);
		cursor.OnPlotChanged();
	}

	private void PlotSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnPlotChanged();
	}

	private static void IndexChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Cursor cursor = (Cursor)(object)d;
		cursor.OnIndexChanged((int?)e.OldValue, (int?)e.NewValue);
	}

	private static void AllowablePlotsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Cursor cursor = (Cursor)(object)d;
		if (!cursor._privateBackingFieldForProperty_AllowablePlots_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PlotsToSearch>(newValue))
			{
				cursor._privateBackingFieldForProperty_AllowablePlots_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)cursor).SetValue(AllowablePlotsProperty, e.OldValue);
				cursor._privateBackingFieldForProperty_AllowablePlots_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'AllowablePlots'.", newValue);
			}
			cursor.OnAllowablePlotsChanged();
		}
	}

	private static void HorizontalCrosshairLengthChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Cursor cursor = (Cursor)(object)d;
		if (!cursor._privateBackingFieldForProperty_HorizontalCrosshairLength_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!CrosshairLengthValidate(newValue))
			{
				cursor._privateBackingFieldForProperty_HorizontalCrosshairLength_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)cursor).SetValue(HorizontalCrosshairLengthProperty, e.OldValue);
				cursor._privateBackingFieldForProperty_HorizontalCrosshairLength_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'HorizontalCrosshairLength'.", newValue);
			}
			CursorBase.OnVisualPropertyChanged((DependencyObject)(object)cursor, e);
		}
	}

	private static void VerticalCrosshairLengthChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Cursor cursor = (Cursor)(object)d;
		if (!cursor._privateBackingFieldForProperty_VerticalCrosshairLength_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!CrosshairLengthValidate(newValue))
			{
				cursor._privateBackingFieldForProperty_VerticalCrosshairLength_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)cursor).SetValue(VerticalCrosshairLengthProperty, e.OldValue);
				cursor._privateBackingFieldForProperty_VerticalCrosshairLength_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'VerticalCrosshairLength'.", newValue);
			}
			CursorBase.OnVisualPropertyChanged((DependencyObject)(object)cursor, e);
		}
	}

	private static void LabelAlignmentChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Cursor cursor = (Cursor)(object)d;
		if (!cursor._privateBackingFieldForProperty_LabelAlignment_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<PointAlignment>(newValue))
			{
				cursor._privateBackingFieldForProperty_LabelAlignment_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)cursor).SetValue(LabelAlignmentProperty, e.OldValue);
				cursor._privateBackingFieldForProperty_LabelAlignment_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'LabelAlignment'.", newValue);
			}
			CursorBase.OnPositionalPropertyChanged((DependencyObject)(object)cursor, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design - this is used rarely and should not be exposed for bindings")]
	public Point GetRelativePosition()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GuardHasParentAndInvalidPlot();
		return _relativeCenter;
	}

	public void SetRelativePosition(Point relativePosition)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GuardHasParentAndInvalidPlot();
		relativePosition.X.GuardParam("relativePosition").NotSpecialValue();
		relativePosition.Y.GuardParam("relativePosition").NotSpecialValue();
		UpdateFromRelativePositionChange(relativePosition, SearchDimensions.HorizontalAndVertical);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design - this is used rarely and should not be exposed for bindings")]
	public Point GetScreenPosition()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		GuardHasParentAndInvalidPlot();
		return GraphParent.RelativeToScreen(_relativeCenter);
	}

	public void SetScreenPosition(Point screenPosition)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		GuardHasParentAndInvalidPlot();
		screenPosition.X.GuardParam("screenPosition").NotSpecialValue();
		screenPosition.Y.GuardParam("screenPosition").NotSpecialValue();
		Point startRelativePosition = GraphParent.ScreenToRelative(screenPosition);
		UpdateFromRelativePositionChange(startRelativePosition, SearchDimensions.HorizontalAndVertical);
	}

	public void SetDataPosition(IList dataValue)
	{
		GuardHasParentAndInvalidPlot();
		dataValue.GuardParam("dataValue").NotNull().NotEmpty();
		UpdateFromDataChange(dataValue);
	}

	protected override void RenderLegendCore(LegendRenderArgs args)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		IRenderTarget renderTarget = args.RenderTarget;
		Point relativeCenter = new Point(0.5, 0.5);
		Size legendShapeSize = CursorBase.GetLegendShapeSize(args.GlyphSize, TargetSize, 0.8);
		DrawConstantLine(renderTarget, DisplayOptions, (Orientation)1, relativeCenter, legendShapeSize);
		DrawConstantLine(renderTarget, DisplayOptions, (Orientation)0, relativeCenter, legendShapeSize);
		DrawTarget(renderTarget, DisplayOptions, relativeCenter, TargetShape, legendShapeSize);
	}

	protected override void RenderGraphCore(RenderArgs args)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (!_invalidPlot)
		{
			IRenderTarget renderTarget = args.RenderTarget;
			PointShape targetShape = TargetShape;
			Size targetSize = TargetSize;
			DrawConstantLine(renderTarget, DisplayOptions, (Orientation)1, _relativeCenter, targetSize);
			DrawConstantLine(renderTarget, DisplayOptions, (Orientation)0, _relativeCenter, targetSize);
			DrawTarget(renderTarget, DisplayOptions, _relativeCenter, targetShape, targetSize);
			PresentLabelAndValue(renderTarget as IVectorRenderTarget);
			if (IsMouseEnabled)
			{
				DrawConstantLine(renderTarget, MouseHorizontalOptions, (Orientation)1, _relativeCenter, targetSize);
				DrawConstantLine(renderTarget, MouseVerticalOptions, (Orientation)0, _relativeCenter, targetSize);
				Size hitTestSize = CursorBase.GetHitTestSize(targetSize);
				DrawTarget(renderTarget, MouseTargetOptions, _relativeCenter, targetShape ?? PointShape.Rectangle, hitTestSize);
			}
		}
	}

	protected override void OnSnapToDataChangedCore(bool oldValue, bool newValue)
	{
		UpdateFromDataChange(Value);
	}

	protected override void OnParentRegistered()
	{
		GraphParent.AllPlots.CollectionChanging += OnParentPlotsChanging;
		GraphParent.DataProcessed += OnParentDataProcessed;
		UpdateFromPlotChange();
	}

	protected override void OnParentUnregistered(IQueryableGraph oldParent)
	{
		oldParent.AllPlots.CollectionChanging -= OnParentPlotsChanging;
		oldParent.DataProcessed -= OnParentDataProcessed;
		ActualPlot = null;
		Value = null;
		SetIndexInternal(null);
		_valueAndLabelPanel = null;
	}

	protected override Point GetCursorDragStartScreenPosition(Point mouseScreenStartPosition, object context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		_dragStartRelativeCenter = _relativeCenter;
		return GraphParent.RelativeToScreen(_relativeCenter);
	}

	protected override void OnDragMoveCore(Point updatedCursorRelativePosition, object context)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SearchDimensions searchDimensions = (SearchDimensions)context;
		Point startRelativePosition = updatedCursorRelativePosition;
		switch (searchDimensions)
		{
		case SearchDimensions.Horizontal:
			startRelativePosition.Y = _dragStartRelativeCenter.Y;
			break;
		case SearchDimensions.Vertical:
			startRelativePosition.X = _dragStartRelativeCenter.X;
			break;
		}
		UpdateFromRelativePositionChange(startRelativePosition, searchDimensions);
	}

	protected override void OnDragCompleteCore()
	{
		OnDragCompleted(EventArgs.Empty);
	}

	private void GuardHasParentAndInvalidPlot()
	{
		HasParent.GuardValue("HasParent").IsEqualTo(expected: true, "Cursor must be assigned to a graph", new object[0]);
		_invalidPlot.GuardValue("_invalidPlot").IsEqualTo(expected: false, "Cursor must have a null or valid Plot", new object[0]);
	}

	private static bool CrosshairLengthValidate(object value)
	{
		double num = (double)value;
		return num >= 0.0;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void DrawTarget(IRenderTarget renderTarget, RenderTargetOptions options, Point relativeCenter, PointShape shape, Size shapeSize)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (shape != null && (shapeSize.Width > 0.0 || shapeSize.Height > 0.0))
		{
			renderTarget.DrawShape(options, relativeCenter, shape, shapeSize);
		}
	}

	private void DrawConstantLine(IRenderTarget target, RenderTargetOptions options, Orientation orientation, Point relativeCenter, Size targetSize)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		double num;
		double num2;
		if (orientation.IsHorizontal())
		{
			num = HorizontalCrosshairLength;
			num2 = targetSize.Width / 2.0;
		}
		else
		{
			num = VerticalCrosshairLength;
			num2 = targetSize.Height / 2.0;
		}
		if (num > 0.0)
		{
			target.DrawConstantLine(options, orientation, relativeCenter, num, num2, 0.0);
			target.DrawConstantLine(options, orientation, relativeCenter, 0.0 - num, 0.0 - num2, 0.0);
		}
	}

	private void PresentLabelAndValue(IVectorRenderTarget target)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		if (target != null && ((int)ValueLabelVisibility != 1 || (int)LabelVisibility != 1))
		{
			if (_valueAndLabelPanel == null)
			{
				StackPanel val = new StackPanel();
				val.Orientation = (Orientation)0;
				((UIElement)val).IsHitTestVisible = false;
				_valueAndLabelPanel = val;
				ContentPresenter labelPresenter = LabelPresenter;
				((FrameworkElement)labelPresenter).SetBinding(UIElement.VisibilityProperty, this.CreateBinding(CursorBase.LabelVisibilityProperty));
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_valueAndLabelPanel).Children).Add((UIElement)(object)labelPresenter);
				SingleValuePresenter singleValuePresenter = new SingleValuePresenter();
				((FrameworkElement)singleValuePresenter).SetBinding(SingleValuePresenter.ValueProperty, this.CreateBinding(ValueProperty));
				((FrameworkElement)singleValuePresenter).SetBinding(SingleValuePresenter.ValuePresenterProperty, this.CreateBinding(CursorBase.ValuePresenterProperty));
				((FrameworkElement)singleValuePresenter).SetBinding(UIElement.VisibilityProperty, this.CreateBinding(CursorBase.ValueLabelVisibilityProperty));
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_valueAndLabelPanel).Children).Add((UIElement)(object)singleValuePresenter);
			}
			double crosshairThickness = CrosshairThickness;
			Size targetSize = TargetSize;
			double horizontalOffset = Math.Max(crosshairThickness, targetSize.Width) / 2.0 + 2.0;
			double crosshairThickness2 = CrosshairThickness;
			Size targetSize2 = TargetSize;
			double verticalOffset = Math.Max(crosshairThickness2, targetSize2.Height) / 2.0 + 2.0;
			LabelAlignment.PositionOnRegion((FrameworkElement)(object)_valueAndLabelPanel, _relativeCenter, horizontalOffset, verticalOffset);
			target.AddUIElement((UIElement)(object)_valueAndLabelPanel);
		}
	}

	private void UpdateFromPlotChange()
	{
		IPlot plot = Plot;
		_invalidPlot = plot != null && !GraphParent.ContainsPlot(plot);
		if (_invalidPlot)
		{
			return;
		}
		if (plot != null)
		{
			ActualPlot = GraphParent.AllPlots[plot.Index];
		}
		else
		{
			ActualPlot = GraphParent.GetDefaultPlot();
			plot = ActualPlot.Value;
		}
		IScale axis = GraphParent.GetAxis(plot, (Orientation)1);
		IScale axis2 = GraphParent.GetAxis(plot, (Orientation)0);
		IList value = Value;
		if (value != null)
		{
			bool flag = CursorDataTypeHelper.TryChangeHelperAndValue(GraphParent, axis, value[0], _horizontalHelper, out var newValue, out _horizontalHelper);
			bool flag2 = CursorDataTypeHelper.TryChangeHelperAndValue(GraphParent, axis2, value[1], _verticalHelper, out var newValue2, out _verticalHelper);
			if (flag || flag2)
			{
				Value = ((newValue != null && newValue2 != null) ? new object[2] { newValue, newValue2 } : null);
			}
		}
		else
		{
			_horizontalHelper = CursorDataTypeHelper.ChangeHelper(GraphParent, axis, _horizontalHelper);
			_verticalHelper = CursorDataTypeHelper.ChangeHelper(GraphParent, axis2, _verticalHelper);
		}
		UpdateFromDataChange(Value);
	}

	private void UpdateFromDataChange(IList dataValue)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_invalidPlot)
		{
			return;
		}
		IPlotObserver actualPlot = ActualPlot;
		bool flag = false;
		if (SnapToData)
		{
			PlotValue plotValue = null;
			int? index = Index;
			if (index.HasValue)
			{
				plotValue = GraphParent.GetValue(actualPlot, index.Value);
			}
			if (plotValue == null)
			{
				GraphQueryArgs args = new GraphQueryArgs(AllowablePlots, SearchDimensions.HorizontalAndVertical, SearchDirections.ForwardAndReverse, isInclusive: true);
				Point relativePosition = ((dataValue == null) ? _relativeCenter : GraphParent.DataToRelative(actualPlot, dataValue));
				plotValue = GraphParent.FindNearestValue(actualPlot, relativePosition, args);
			}
			if (plotValue != null)
			{
				_relativeCenter = plotValue.GetRelativePosition();
				SetIndexInternal(plotValue.ValueIndex);
				Value = plotValue.Value;
				if (!object.ReferenceEquals(actualPlot, plotValue.PlotObserver))
				{
					ActualPlot = plotValue.PlotObserver;
				}
				flag = true;
			}
		}
		if (!flag)
		{
			SetIndexInternal(null);
			if (dataValue == null)
			{
				Value = GraphParent.RelativeToData(actualPlot, _relativeCenter);
			}
			else
			{
				Value = dataValue;
				_relativeCenter = GraphParent.DataToRelative(actualPlot, dataValue);
			}
		}
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
		OnPositionChanged(EventArgs.Empty);
	}

	private void SetIndexInternal(int? value)
	{
		_updatingIndex = true;
		Index = value;
		_updatingIndex = false;
	}

	private void UpdateFromRelativePositionChange(Point startRelativePosition, SearchDimensions searchDimension)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		IPlotObserver actualPlot = ActualPlot;
		bool flag = false;
		Point relativeCenter = _relativeCenter;
		if (SnapToData)
		{
			PlotsToSearch plots = (((searchDimension & SearchDimensions.HorizontalAndVertical) == 0) ? PlotsToSearch.Single : AllowablePlots);
			GraphQueryArgs args = new GraphQueryArgs(plots, searchDimension, SearchDirections.ForwardAndReverse, isInclusive: true);
			PlotValue plotValue = GraphParent.FindNearestValue(actualPlot, startRelativePosition, args);
			if (plotValue != null)
			{
				_relativeCenter = plotValue.GetRelativePosition();
				SetIndexInternal(plotValue.ValueIndex);
				Value = plotValue.Value;
				if (!object.ReferenceEquals(actualPlot, plotValue.PlotObserver))
				{
					ActualPlot = plotValue.PlotObserver;
				}
				flag = true;
			}
		}
		if (!flag)
		{
			SetIndexInternal(null);
			_relativeCenter = startRelativePosition;
			Value = GraphParent.RelativeToData(actualPlot, startRelativePosition);
		}
		if (relativeCenter != _relativeCenter)
		{
			OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
			OnPositionChanged(EventArgs.Empty);
		}
	}

	private void OnParentPlotsChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		e.AddChangeCompleteCallback(UpdateFromPlotChange);
	}

	private void OnParentDataProcessed(object sender, DataProcessedEventArgs e)
	{
		UpdateFromPlotChange();
	}

	private void OnAllowablePlotsChanged()
	{
		if (HasParent)
		{
			UpdateFromPlotChange();
		}
	}

	private void OnPlotChanged()
	{
		if (HasParent)
		{
			UpdateFromPlotChange();
		}
	}

	private void OnIndexChanged(int? oldValue, int? newValue)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_updatingIndex || _invalidPlot || !HasParent)
		{
			return;
		}
		if (newValue.HasValue)
		{
			IPlotObserver actualPlot = ActualPlot;
			PlotValue value = GraphParent.GetValue(actualPlot, Index.Value);
			if (value != null)
			{
				_relativeCenter = value.GetRelativePosition();
				Value = value.Value;
				OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
				OnPositionChanged(EventArgs.Empty);
			}
			else
			{
				SetIndexInternal(oldValue);
			}
		}
		else if (oldValue.HasValue)
		{
			SetIndexInternal(oldValue);
		}
	}

	private void OnActualPlotChanged(IPlotObserver oldObserver, IPlotObserver newObserver)
	{
		oldObserver.IfNotNull((IPlotObserver r) =>
		{
			r.Change -= OnActualPlotObserverChange;
		});
		newObserver.IfNotNull((IPlotObserver r) =>
		{
			r.Change += OnActualPlotObserverChange;
		});
	}

	private void OnActualPlotObserverChange(object sender, ObservedChangeEventArgs e)
	{
		if (e.Source == ObservedChangeSource.ObserverProperty)
		{
			UpdateFromPlotChange();
		}
	}

	private static void InitializeType()
	{
		ValueProperty.RegisterNonPublicDependencyProperty("Value", typeof(IList));
		_mouseOptionsCreator.AddSetting(RenderTargetOptionsSetting.EnableHitTesting, false).AddProperty(RenderTargetOptionsProperty.Cursor, CursorBase.CursorProperty).AddProperty(RenderTargetOptionsProperty.StrokeThickness, CursorBase.HitTestCrosshairThicknessProperty)
			.AddValue(RenderTargetOptionsProperty.Stroke, Brushes.Transparent)
			.AddValue(RenderTargetOptionsProperty.Fill, Brushes.Transparent)
			.AddValue(RenderTargetOptionsProperty.StrokeEndLineCap, (object)(PenLineCap)1)
			.AddValue(RenderTargetOptionsProperty.StrokeStartLineCap, (object)(PenLineCap)1);
		_displayOptionsCreator.AddProperty(RenderTargetOptionsProperty.Fill, TargetBrushProperty).AddProperty(RenderTargetOptionsProperty.Stroke, CursorBase.CrosshairBrushProperty).AddProperty(RenderTargetOptionsProperty.StrokeDashArray, CursorBase.CrosshairDashArrayProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeThickness, CursorBase.CrosshairThicknessProperty)
			.AddValue(RenderTargetOptionsProperty.StrokeEndLineCap, (object)(PenLineCap)1)
			.AddValue(RenderTargetOptionsProperty.StrokeStartLineCap, (object)(PenLineCap)1);
	}

	public Cursor()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
	}
}
