using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class PointAnnotation : Annotation
{
	private Point _relativeTargetCenter = new Point(0.5, 0.5);

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Point _relativeCaptionCenter = new Point(0.5, 0.5);

	private VectorRenderTarget _renderTarget;

	private bool _delayInvalidate;

	private static readonly RenderTargetOptionsCreator _targetOptionsCreator;

	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty TargetShapeProperty;

	public static readonly DependencyProperty TargetSizeProperty;

	public static readonly DependencyProperty HorizontalPositionProperty;

	public static readonly DependencyProperty VerticalPositionProperty;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public static readonly DependencyProperty ArrowHeadPositionProperty;

	private IScale _privateBackingFieldForProperty_ActualHorizontalAxis;

	private IScale _privateBackingFieldForProperty_ActualVerticalAxis;

	private RenderTargetOptions _privateBackingFieldForProperty_TargetOptions;

	public Brush Fill
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillProperty, (object)value);
		}
	}

	public Brush Stroke
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(StrokeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeProperty, (object)value);
		}
	}

	public double StrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeThicknessProperty, (object)value);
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

	public object HorizontalPosition
	{
		get
		{
			return ((DependencyObject)this).GetValue(HorizontalPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HorizontalPositionProperty, value);
		}
	}

	public object VerticalPosition
	{
		get
		{
			return ((DependencyObject)this).GetValue(VerticalPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalPositionProperty, value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public ArrowHeadPosition ArrowHeadPosition
	{
		get
		{
			return (ArrowHeadPosition)((DependencyObject)this).GetValue(ArrowHeadPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArrowHeadPositionProperty, (object)value);
		}
	}

	private IScale ActualHorizontalAxis
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_ActualHorizontalAxis, null))
			{
				ActualHorizontalAxis = HorizontalAxis ?? GraphParent.GetValueOrDefault((IQueryableGraph p) => p.GetDefaultAxis((Orientation)1));
			}
			return _privateBackingFieldForProperty_ActualHorizontalAxis;
		}
		set
		{
			if (!EqualityComparer<IScale>.Default.Equals(_privateBackingFieldForProperty_ActualHorizontalAxis, value))
			{
				IScale privateBackingFieldForProperty_ActualHorizontalAxis = _privateBackingFieldForProperty_ActualHorizontalAxis;
				_privateBackingFieldForProperty_ActualHorizontalAxis = value;
				ActualHorizontalAxisChanged(privateBackingFieldForProperty_ActualHorizontalAxis);
			}
		}
	}

	private IScale ActualVerticalAxis
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_ActualVerticalAxis, null))
			{
				ActualVerticalAxis = VerticalAxis ?? GraphParent.GetValueOrDefault((IQueryableGraph p) => p.GetDefaultAxis((Orientation)0));
			}
			return _privateBackingFieldForProperty_ActualVerticalAxis;
		}
		set
		{
			if (!EqualityComparer<IScale>.Default.Equals(_privateBackingFieldForProperty_ActualVerticalAxis, value))
			{
				IScale privateBackingFieldForProperty_ActualVerticalAxis = _privateBackingFieldForProperty_ActualVerticalAxis;
				_privateBackingFieldForProperty_ActualVerticalAxis = value;
				ActualVerticalAxisChanged(privateBackingFieldForProperty_ActualVerticalAxis);
			}
		}
	}

	private RenderTargetOptions TargetOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_TargetOptions, null))
			{
				TargetOptions = _targetOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(AnnotationDraggable.Target));
			}
			return _privateBackingFieldForProperty_TargetOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_TargetOptions, value))
			{
				_privateBackingFieldForProperty_TargetOptions = value;
			}
		}
	}

	protected override Point GetTargetRelativePosition()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return _relativeTargetCenter;
	}

	protected override Point GetArrowHeadRelativePosition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		Point result = default;
		double arrowRotationAngle = GetArrowRotationAngle();
		Point val = default;
		Size plotAreaSize = GraphParent.GetPlotAreaSize();
		Point val2 = new Point(_relativeTargetCenter.X * plotAreaSize.Width, _relativeTargetCenter.Y * plotAreaSize.Height);
		Point targetIntercept = Annotation.GetTargetIntercept(arrowRotationAngle, TargetSize);
		val.X = val2.X + targetIntercept.X;
		val.Y = val2.Y - targetIntercept.Y;
		double num = (val.Y - val2.Y) / (val.X - val2.X);
		double y = targetIntercept.Y;
		Size targetSize = TargetSize;
		if (MathUtility.AreClose(y, 0.0 - targetSize.Height / 2.0))
		{
			double y2 = val2.Y;
			Size arrowHeadSize = ArrowHeadSize;
			result.Y = y2 + arrowHeadSize.Height / 2.0;
			Size arrowHeadSize2 = ArrowHeadSize;
			double num2 = arrowHeadSize2.Height / 2.0 / num;
			if (ArrowHeadPosition == ArrowHeadPosition.ShapeBounds)
			{
				double y3 = result.Y;
				Size targetSize2 = TargetSize;
				result.Y = y3 + targetSize2.Height / 2.0;
				double num3 = num2;
				Size targetSize3 = TargetSize;
				num2 = num3 + targetSize3.Height / 2.0 / num;
			}
			num2 += val2.X;
			result.Y /= plotAreaSize.Height;
			result.X = num2 / plotAreaSize.Width;
		}
		else
		{
			double x = targetIntercept.X;
			Size targetSize4 = TargetSize;
			if (x == targetSize4.Width / 2.0)
			{
				double x2 = val2.X;
				Size arrowHeadSize3 = ArrowHeadSize;
				result.X = x2 + arrowHeadSize3.Width / 2.0;
				Size arrowHeadSize4 = ArrowHeadSize;
				double num4 = arrowHeadSize4.Width / 2.0 * num;
				if (ArrowHeadPosition == ArrowHeadPosition.ShapeBounds)
				{
					double num5 = num4;
					Size targetSize5 = TargetSize;
					num4 = num5 + targetSize5.Width / 2.0 * num;
					double x3 = result.X;
					Size targetSize6 = TargetSize;
					result.X = x3 + targetSize6.Width / 2.0;
				}
				num4 += val2.Y;
				result.X /= plotAreaSize.Width;
				result.Y = num4 / plotAreaSize.Height;
			}
			else
			{
				double y4 = targetIntercept.Y;
				Size targetSize7 = TargetSize;
				if (y4 == targetSize7.Height / 2.0)
				{
					double y5 = val2.Y;
					Size arrowHeadSize5 = ArrowHeadSize;
					result.Y = y5 - arrowHeadSize5.Height / 2.0;
					Size arrowHeadSize6 = ArrowHeadSize;
					double num6 = (0.0 - arrowHeadSize6.Height / 2.0) / num;
					if (ArrowHeadPosition == ArrowHeadPosition.ShapeBounds)
					{
						double y6 = result.Y;
						Size targetSize8 = TargetSize;
						result.Y = y6 - targetSize8.Height / 2.0;
						double num7 = num6;
						Size targetSize9 = TargetSize;
						num6 = num7 - targetSize9.Height / 2.0 / num;
					}
					num6 += val2.X;
					result.Y /= plotAreaSize.Height;
					result.X = num6 / plotAreaSize.Width;
				}
				else
				{
					double x4 = val2.X;
					Size arrowHeadSize7 = ArrowHeadSize;
					result.X = x4 - arrowHeadSize7.Width / 2.0;
					Size arrowHeadSize8 = ArrowHeadSize;
					double num8 = (0.0 - arrowHeadSize8.Width / 2.0) * num;
					if (ArrowHeadPosition == ArrowHeadPosition.ShapeBounds)
					{
						double x5 = result.X;
						Size targetSize10 = TargetSize;
						result.X = x5 - targetSize10.Width / 2.0;
						double num9 = num8;
						Size targetSize11 = TargetSize;
						num8 = num9 - targetSize11.Width / 2.0 * num;
					}
					num8 += val2.Y;
					result.X /= plotAreaSize.Width;
					result.Y = num8 / plotAreaSize.Height;
				}
			}
		}
		return result;
	}

	protected override void RenderLegendCore(RenderArgs args)
	{
	}

	protected override void RenderGraphCore(RenderArgs args)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		_renderTarget = (VectorRenderTarget)args.RenderTarget;
		_renderTarget.DrawShape(TargetOptions, _relativeTargetCenter, TargetShape, TargetSize);
	}

	protected override void OnDragMoveCore(Point updatedAnnotationRelativePosition, object context)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		AnnotationDraggable annotationDraggable = (AnnotationDraggable)context;
		Point relativeTargetCenter = updatedAnnotationRelativePosition;
		_delayInvalidate = true;
		if (annotationDraggable == AnnotationDraggable.Target)
		{
			_ = relativeTargetCenter.X;
			_ = _relativeTargetCenter.X;
			_ = relativeTargetCenter.Y;
			_ = _relativeTargetCenter.Y;
			_relativeTargetCenter = relativeTargetCenter;
			UpdateCaptionReferencePoint(GraphParent.RelativeToScreen(_relativeTargetCenter));
			ActualHorizontalAxis.GetDataMapper(GraphParent).UnsafeTryInverseMap(_relativeTargetCenter.X, out var value);
			ActualVerticalAxis.GetDataMapper(GraphParent).UnsafeTryInverseMap(_relativeTargetCenter.Y, out var value2);
			HorizontalPosition = value;
			VerticalPosition = value2;
		}
		else
		{
			Point captionScreenCenter = GetCaptionScreenCenter();
			double x = updatedAnnotationRelativePosition.X;
			Size size = _renderTarget.Size;
			double num = x * size.Width;
			Size size2 = _renderTarget.Size;
			double height = size2.Height;
			double y = updatedAnnotationRelativePosition.Y;
			Size size3 = _renderTarget.Size;
			double num2 = height - y * size3.Height;
			double screenXDelta = num - captionScreenCenter.X;
			double screenYDelta = num2 - captionScreenCenter.Y;
			UpdateCaptionOffset(screenXDelta, screenYDelta);
		}
		_delayInvalidate = false;
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	protected override void OnDragCompleteCore()
	{
	}

	protected override void OnParentRegistered()
	{
		ActualHorizontalAxis = null;
		ActualVerticalAxis = null;
		HorizontalPosition = HorizontalPosition ?? GraphParent.RelativeToData(ActualHorizontalAxis, 0.5);
		VerticalPosition = VerticalPosition ?? GraphParent.RelativeToData(ActualVerticalAxis, 0.5);
		Graph item = GraphParent as Graph;
		item.IfNotNull((Graph n) =>
		{
			n.Axes.CollectionChanging += OnAxesCollectionChanging;
		});
		UpdateRelativeTargetCenter();
	}

	protected override void OnParentUnregistered(IQueryableGraph oldParent)
	{
		Graph item = oldParent as Graph;
		item.IfNotNull((Graph n) =>
		{
			n.Axes.CollectionChanging -= OnAxesCollectionChanging;
		});
		ActualHorizontalAxis = null;
		ActualVerticalAxis = null;
		TargetOptions = null;
	}

	protected override void OnHorizontalAxisChanged(IScale oldValue, IScale newValue)
	{
		base.OnHorizontalAxisChanged(oldValue, newValue);
		ActualHorizontalAxis = newValue;
	}

	protected override void OnVerticalAxisChanged(IScale oldValue, IScale newValue)
	{
		base.OnVerticalAxisChanged(oldValue, newValue);
		ActualVerticalAxis = newValue;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void ActualHorizontalAxisChanged(IScale oldValue)
	{
		if (HasParent)
		{
			IScale actualHorizontalAxis = ActualHorizontalAxis;
			oldValue.IfNotNull((IScale o) =>
			{
				o.GetDataMapper(GraphParent).DataMapperChanged -= HorizontalAxisDataMapperChanged;
			});
			actualHorizontalAxis.IfNotNull((IScale o) =>
			{
				o.GetDataMapper(GraphParent).DataMapperChanged += HorizontalAxisDataMapperChanged;
			});
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void ActualVerticalAxisChanged(IScale oldValue)
	{
		if (HasParent)
		{
			IScale actualVerticalAxis = ActualVerticalAxis;
			oldValue.IfNotNull((IScale o) =>
			{
				o.GetDataMapper(GraphParent).DataMapperChanged -= VerticalAxisDataMapperChanged;
			});
			actualVerticalAxis.IfNotNull((IScale o) =>
			{
				o.GetDataMapper(GraphParent).DataMapperChanged += VerticalAxisDataMapperChanged;
			});
		}
	}

	private void OnAxesCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		ActualHorizontalAxis = null;
		ActualVerticalAxis = null;
		e.AddChangeCompleteCallback(UpdateRelativeTargetCenter);
	}

	private void UpdateRelativeTargetCenter()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (HorizontalPosition != null && VerticalPosition != null && GraphParent != null)
		{
			IDataMapper dataMapper = ActualHorizontalAxis.GetDataMapper(GraphParent);
			object value = ConversionUtility.ConvertToType(HorizontalPosition, dataMapper.DataType);
			_relativeTargetCenter.X = dataMapper.UnsafeMap(value);
			IDataMapper dataMapper2 = ActualVerticalAxis.GetDataMapper(GraphParent);
			object value2 = ConversionUtility.ConvertToType(VerticalPosition, dataMapper2.DataType);
			_relativeTargetCenter.Y = dataMapper2.UnsafeMap(value2);
			UpdateCaptionReferencePoint(GraphParent.RelativeToScreen(_relativeTargetCenter));
			if (!_delayInvalidate)
			{
				OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
			}
		}
	}

	private void OnHorizontalPositionChanged()
	{
		UpdateRelativeTargetCenter();
	}

	private void OnVerticalPositionChanged()
	{
		UpdateRelativeTargetCenter();
	}

	private void HorizontalAxisDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		UpdateRelativeTargetCenter();
	}

	private void VerticalAxisDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		UpdateRelativeTargetCenter();
	}

	private static void InitializeType()
	{
		_targetOptionsCreator.AddProperty(RenderTargetOptionsProperty.Fill, FillProperty).AddProperty(RenderTargetOptionsProperty.Stroke, StrokeProperty).AddProperty(RenderTargetOptionsProperty.StrokeThickness, StrokeThicknessProperty);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PointAnnotation()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected Obj, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected Obj, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected Obj, but got Unknown
		_targetOptionsCreator = new RenderTargetOptionsCreator();
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(PointAnnotation), new PropertyMetadata((object)Brushes.RoyalBlue));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(PointAnnotation), new PropertyMetadata((object)Brushes.LightBlue));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(PointAnnotation), new PropertyMetadata((object)1.0, (PropertyChangedCallback)Annotation.OnVisualPropertyChanged));
		TargetShapeProperty = DependencyProperty.Register("TargetShape", typeof(PointShape), typeof(PointAnnotation), new PropertyMetadata((object)PointShape.Rectangle, (PropertyChangedCallback)Annotation.OnVisualPropertyChanged));
		TargetSizeProperty = DependencyProperty.Register("TargetSize", typeof(Size), typeof(PointAnnotation), new PropertyMetadata((object)new Size(25.0, 25.0), (PropertyChangedCallback)Annotation.OnVisualPropertyChanged));
		ArrowHeadPositionProperty = DependencyProperty.Register("ArrowHeadPosition", typeof(ArrowHeadPosition), typeof(PointAnnotation), new PropertyMetadata((object)ArrowHeadPosition.Position, (PropertyChangedCallback)Annotation.OnVisualPropertyChanged));
		HorizontalPositionProperty = DependencyProperty.Register("HorizontalPosition", typeof(object), typeof(PointAnnotation), new PropertyMetadata((object)null, (PropertyChangedCallback)HorizontalPositionChangedShim));
		VerticalPositionProperty = DependencyProperty.Register("VerticalPosition", typeof(object), typeof(PointAnnotation), new PropertyMetadata((object)null, (PropertyChangedCallback)VerticalPositionChangedShim));
		InitializeType();
	}

	private static void HorizontalPositionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointAnnotation pointAnnotation = (PointAnnotation)(object)d;
		pointAnnotation.OnHorizontalPositionChanged();
	}

	private static void VerticalPositionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PointAnnotation pointAnnotation = (PointAnnotation)(object)d;
		pointAnnotation.OnVerticalPositionChanged();
	}

	public PointAnnotation()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
	}
}
