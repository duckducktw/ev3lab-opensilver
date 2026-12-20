using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class RasterRenderTarget : SingleParentRegionChild, IRasterRenderTarget, IRenderTarget, IDeferredRenderTarget, IShiftableRenderTarget
{
	internal struct Point2D(double x, double y)
	{
		public double X = x;

		public double Y = y;

		public static implicit operator Point2D(Point point)
		{
			return new Point2D(point.X, point.Y);
		}
	}

	internal struct Int32Rect
	{
		private int _x;

		private int _y;

		private int _width;

		private int _height;

		internal int X
		{
			get
			{
				return _x;
			}
			set
			{
				_x = value;
			}
		}

		internal int Y
		{
			get
			{
				return _y;
			}
			set
			{
				_y = value;
			}
		}

		internal int Width
		{
			get
			{
				return _width;
			}
			set
			{
				_width = value;
			}
		}

		internal int Height
		{
			get
			{
				return _height;
			}
			set
			{
				_height = value;
			}
		}

		internal Int32Rect(int x, int y, int width, int height)
		{
			_x = x;
			_y = y;
			_width = width;
			_height = height;
		}
	}

	private const int MinTimeBetweenPhosphorUpdates = 25;

	private readonly IRenderTargetOwner _privateBackingFieldForProperty_TargetOwner;

	public static readonly DependencyProperty PhosphorColorRampProperty;

	private Image _renderImage;

	private WriteableBitmap _bitmap;

	private PhosphorEffect _phosphorEffect;

	private int _bitmapWidth;

	private int _bitmapHeight;

	private int _bufferLength;

	private double _totalDiff;

	private int[] _pixelBuffer;

	private int[] _phosphorPixelBuffer;

	private DateTime _mostRecentFlushTime;

	private IDisposable _renderingWeakEventListener;

	private WriteableBitmap _polyLineBitmap;

	private Polyline _polyLine = new Polyline();

	private WriteableBitmap _texture;

	private bool _canDraw;

	private bool _drawingStarted;

	private IList<IPlot> _plots;

	private int _currentPlotIndex = -1;

	private BitArray[] _pixelPlotBuffer;

	public IRenderTargetOwner TargetOwner => _privateBackingFieldForProperty_TargetOwner;

	[Category("Graph")]
	public ColorRamp PhosphorColorRamp
	{
		get
		{
			return (ColorRamp)((DependencyObject)this).GetValue(PhosphorColorRampProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PhosphorColorRampProperty, (object)value);
		}
	}

	public Control Owner => TargetOwner.Owner;

	public Visibility ImageVisibility
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((UIElement)_renderImage).Visibility;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((UIElement)_renderImage).Visibility = value;
		}
	}

	public int PixelWidth => _bitmapWidth;

	public int PixelHeight => _bitmapHeight;

	public bool HasCleared { get; private set; }

	internal bool HasShifted { get; private set; }

	bool IShiftableRenderTarget.HasShifted => HasShifted;

	bool IDeferredRenderTarget.CanDraw => _canDraw;

	protected override string ParentDefinition => null;

	private Array PixelBuffer => (Array)(((object)_pixelPlotBuffer) ?? ((object)_pixelBuffer));

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RasterRenderTarget()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		PhosphorColorRampProperty = DependencyProperty.Register("PhosphorColorRamp", typeof(ColorRamp), typeof(RasterRenderTarget), new PropertyMetadata((object)null, (PropertyChangedCallback)PhosphorColorRampChangedShim));
	}

	public RasterRenderTarget(IRenderTargetOwner targetOwner)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		targetOwner.GuardParam("targetOwner").NotNull();
		_privateBackingFieldForProperty_TargetOwner = targetOwner;
		InitializeInstance();
	}

	private static void PhosphorColorRampChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RasterRenderTarget rasterRenderTarget = (RasterRenderTarget)(object)d;
		e.OldValue.SafeSubpropertyChanged(rasterRenderTarget.PhosphorColorRampSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(rasterRenderTarget.PhosphorColorRampSubpropertyChanged_SL, subscribe: true);
		rasterRenderTarget.OnPhosphorColorRampChanged();
	}

	private void PhosphorColorRampSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnPhosphorColorRampChanged();
	}

	private void InitializeInstance()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		_renderImage = new Image();
		RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)_renderImage, RelativeAlignment.Far);
		RegionPanel.SetRelativeVerticalPosition((UIElement)(object)_renderImage, 1.0);
		((UIElement)_renderImage).UseLayoutRounding = true;
		_renderImage.Stretch = (Stretch)0;
		((UIElement)_renderImage).IsHitTestVisible = false;
		InitBitmapFields(default);
		((FrameworkElement)Owner).SizeChanged += OnOwnerSizeChanged;
		((FrameworkElement)this).Unloaded += RasterRenderTarget_Unloaded;
	}

	private void RasterRenderTarget_Unloaded(object sender, RoutedEventArgs e)
	{
		StopTimeBasedPhosphor();
	}

	private void OnCompositionTargetRendering(object sender, EventArgs e)
	{
		UpdateTimeBasedPhosphor();
	}

	private void UpdateTimeBasedPhosphor()
	{
		if (!((DateTime.Now - _mostRecentFlushTime).TotalMilliseconds < 25.0) && !_drawingStarted && _canDraw && TargetOwner != null)
		{
			TargetOwner.RedrawTarget(this);
		}
	}

	private void OnPhosphorColorRampChanged()
	{
		StopTimeBasedPhosphor();
		if (PhosphorColorRamp == null)
		{
			_phosphorEffect = null;
			return;
		}
		_phosphorEffect = new PhosphorEffect(PhosphorColorRamp);
		if (PhosphorColorRamp.DurationKind == DurationKind.Time)
		{
			StartTimeBasedPhosphor();
		}
	}

	private void StartTimeBasedPhosphor()
	{
		if (_renderingWeakEventListener == null)
		{
			_renderingWeakEventListener = WeakEvent.CreateCompositionTargetRenderingListener(OnCompositionTargetRendering);
		}
	}

	private void StopTimeBasedPhosphor()
	{
		if (_renderingWeakEventListener != null)
		{
			_renderingWeakEventListener.Dispose();
			_renderingWeakEventListener = null;
		}
	}

	public void DrawRectangle(Color color, int left, int top, int width, int height)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GuardAndInitializeDraw();
		DrawRectangleCore(color, left, top, width, height);
	}

	private void DrawRectangleCore(Color color, int left, int top, int width, int height)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (left < 0)
		{
			width += left;
			left = 0;
		}
		if (top < 0)
		{
			height += top;
			top = 0;
		}
		int num = left + width - _bitmapWidth;
		if (num > 0)
		{
			width -= num;
		}
		int num2 = top + height - _bitmapHeight;
		if (num2 > 0)
		{
			height -= num2;
		}
		if (_bitmapWidth <= 1 || _bitmapHeight <= 1 || width <= 0 || height <= 0)
		{
			return;
		}
		if (_pixelPlotBuffer != null)
		{
			for (int i = top; i < height + top; i++)
			{
				int num3 = i * _bitmapWidth;
				for (int j = left; j < width + left; j++)
				{
					int plotAtPixel = num3 + j;
					SetPlotAtPixel(plotAtPixel);
				}
			}
			return;
		}
		RenderTargetOptions.PreMultiply(ref color);
		int colorValue = GetColorValue(color);
		for (int k = top; k < height + top; k++)
		{
			int num4 = k * _bitmapWidth;
			for (int l = left; l < width + left; l++)
			{
				int num5 = num4 + l;
				_pixelBuffer[num5] = colorValue;
			}
		}
	}

	public void DrawRectangle(RenderTargetOptions options, int left, int top, int width, int height)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GuardAndInitializeDraw(options);
		Color fillColor = options.FillColor;
		DrawRectangleCore(fillColor, left, top, width, height);
	}

	public void DrawLine(RenderTargetOptions options, Point relativeStart, Point relativeEnd)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		GuardAndInitializeDraw(options);
		DrawLineCore(options, relativeStart, relativeEnd);
	}

	private void DrawLineCore(RenderTargetOptions options, Point relativeStart, Point relativeEnd)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Color fillColor = options.FillColor;
		if (fillColor.A == 0 || relativeStart.Equals(relativeEnd))
		{
			return;
		}
		double[] samples = new double[2] { relativeStart.X, relativeEnd.X };
		double[] samples2 = new double[2] { relativeStart.Y, relativeEnd.Y };
		using Buffer<double> xRelativeValues = BufferPool.Default.GetBuffer(samples, Unit.None);
		using Buffer<double> yRelativeValues = BufferPool.Default.GetBuffer(samples2, Unit.None);
		DrawLines(options, xRelativeValues, yRelativeValues);
	}

	public void DrawArea(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GuardAndInitializeDraw(options);
		Color strokeColor = options.StrokeColor;
		DrawLinesCore(strokeColor, xRelativeValues, yRelativeValues);
	}

	public void DrawLines(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		GuardAndInitializeDraw(options);
		Color strokeColor = options.StrokeColor;
		double strokeThickness = ((LinePlotRenderer)(object)options.Owner).StrokeThickness;
		if (strokeThickness <= 1.0)
		{
			DrawLinesCore(strokeColor, xRelativeValues, yRelativeValues);
			return;
		}
		Array.Copy(_pixelBuffer, _polyLineBitmap.Pixels, _pixelBuffer.Length);
		options.SetPropertiesAndCallbacks((Shape)(object)_polyLine);
		((Shape)_polyLine).StrokeLineJoin = (PenLineJoin)2;
		((PresentationFrameworkCollection<Point>)(object)_polyLine.Points).Clear();
		int size = xRelativeValues.Size;
		for (int i = 0; i < size; i++)
		{
			if (!double.IsNaN(yRelativeValues[i]))
			{
				Point2D point = GetPoint(xRelativeValues[i], yRelativeValues[i]);
				((PresentationFrameworkCollection<Point>)(object)_polyLine.Points).Add(new Point(point.X, point.Y));
			}
		}
		_polyLineBitmap.Invalidate();
		_polyLineBitmap.Render((UIElement)(object)_polyLine, (Transform)null);
		_polyLineBitmap.Invalidate();
		Array.Copy(_polyLineBitmap.Pixels, _pixelBuffer, _pixelBuffer.Length);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO: -jmeyer")]
	private void DrawLinesCore(Color color, Buffer<double> xValues, Buffer<double> yValues)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		int size = xValues.Size;
		if (!IsDrawPossible(color) || size <= 1)
		{
			return;
		}
		int index = -1;
		IList<int> cullLocations = BufferExtensions.GetCullLocations(xValues, yValues);
		int nextIndexValue = cullLocations.GetNextIndexValue(ref index, 1);
		int colorValue = GetColorValue(color);
		Point2D point = GetPoint(xValues[0], yValues[0]);
		Rect region = new Rect(0.0, 0.0, (double)_bitmapWidth, (double)_bitmapHeight);
		for (int i = 1; i < size; i++)
		{
			Point2D begin = point;
			Point2D end = (point = GetPoint(xValues[i], yValues[i]));
			if (i == nextIndexValue)
			{
				nextIndexValue = cullLocations.GetNextIndexValue(ref index);
			}
			else
			{
				if (!NormalizePoints(ref begin, ref end) || (begin.X < 0.0 && end.X < 0.0) || (begin.Y < 0.0 && end.Y < 0.0) || (begin.X >= (double)_bitmapWidth && end.X >= (double)_bitmapWidth) || (begin.Y >= (double)_bitmapHeight && end.Y >= (double)_bitmapHeight) || !GetRegionClippedPoints(region, ref begin, ref end) || (begin.X.IsSpecialValue() && end.X.IsSpecialValue()) || (begin.Y.IsSpecialValue() && end.Y.IsSpecialValue()))
				{
					continue;
				}
				GetLineDeltaAndStep(begin.X, end.X, 1, out var delta, out var step);
				GetLineDeltaAndStep(begin.Y, end.Y, _bitmapWidth, out var delta2, out var step2);
				int num = (int)begin.X;
				int num2 = (int)Math.Round(begin.Y) * _bitmapWidth;
				int xFix = Math.Min(num, _bitmapWidth - 1);
				SetPixel(num, num2, xFix, colorValue);
				if (delta > delta2)
				{
					int num3 = delta2 - (delta >> 1);
					int num4 = (int)end.X;
					while (num != num4)
					{
						if (num3 >= 0)
						{
							num2 += step2;
							num3 -= delta;
						}
						num += step;
						num3 += delta2;
						xFix = Math.Min(num, _bitmapWidth - 1);
						SetPixel(num, num2, xFix, colorValue);
					}
				}
				else
				{
					if (delta + delta2 == 0)
					{
						continue;
					}
					int num5 = delta - (delta2 >> 1);
					int num6 = (int)Math.Round(end.Y) * _bitmapWidth;
					while (num2 != num6)
					{
						if (num5 >= 0)
						{
							num += step;
							num5 -= delta2;
							xFix = Math.Min(num, _bitmapWidth - 1);
						}
						num2 += step2;
						num5 += delta;
						SetPixel(num, num2, xFix, colorValue);
					}
				}
			}
		}
	}

	public void DrawConstantLine(RenderTargetOptions options, Orientation orientation, double relativeValue)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		GuardAndInitializeDraw(options);
		Tuple<Point, Point> constantPoints = RenderTargetHelper.GetConstantPoints(orientation, relativeValue);
		DrawLineCore(options, constantPoints.Item1, constantPoints.Item2);
	}

	public void DrawConstantLine(RenderTargetOptions options, Orientation orientation, Point relativeStart, double relativeLength, double startScreenOffset, double endScreenOffset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		GuardAndInitializeDraw(options);
		Tuple<Point, Point> constantPoints = RenderTargetHelper.GetConstantPoints(orientation, relativeStart, relativeLength, startScreenOffset, endScreenOffset, RelativeToScreen, ScreenToRelative);
		if (constantPoints != null)
		{
			DrawLineCore(options, constantPoints.Item1, constantPoints.Item2);
		}
	}

	public void DrawShape(RenderTargetOptions options, Point relativePosition, PointShape shape, Size screenSize)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		screenSize.GuardParam<Size>("size").NotEmpty();
		options.GuardParam("options").NotNull();
		GuardAndInitializeDraw(options);
		Color fillColor = options.FillColor;
		if (IsDrawPossible(fillColor) && TryRelativeToScreenRect(relativePosition.X, relativePosition.Y, screenSize, _bitmapWidth, _bitmapHeight, out var screenRect))
		{
			DrawRectangleCore(fillColor, screenRect.X, screenRect.Y, screenRect.Width, screenRect.Height);
		}
	}

	public void DrawShapes(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues, PointShape shape, Size screenSize)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		GuardAndInitializeDraw(options);
		Color strokeColor = options.StrokeColor;
		if (!IsDrawPossible(strokeColor))
		{
			return;
		}
		double num = 3.0;
		screenSize.Width += num;
		screenSize.Height += num;
		int num2 = (int)screenSize.Width;
		int num3 = (int)screenSize.Height;
		_texture = new WriteableBitmap(num2, num3);
		Path val = new Path();
		((FrameworkElement)val).Width = num2;
		((FrameworkElement)val).Height = num3;
		PathFigure val2 = shape.CreateFigure(new Rect(0.0, 0.0, (double)num2, (double)num3));
		PathGeometry val3 = new PathGeometry();
		((PresentationFrameworkCollection<PathFigure>)(object)val3.Figures).Add(val2);
		val.Data = (Geometry)(object)val3;
		options.SetPropertiesAndCallbacks((Shape)(object)val);
		_texture.Invalidate();
		_texture.Render((UIElement)(object)val, (Transform)null);
		_texture.Invalidate();
		for (int i = 0; i < xRelativeValues.Size; i++)
		{
			if (TryRelativeToScreenRect(xRelativeValues[i], yRelativeValues[i], screenSize, _bitmapWidth, _bitmapHeight, out var screenRect))
			{
				DrawTexturedRectangleCore(screenRect.X, screenRect.Y, num2, num3);
			}
		}
	}

	private void DrawTexturedRectangleCore(int left, int top, int width, int height)
	{
		int num = width;
		int num2 = 0;
		if (left < 0)
		{
			num2 -= left;
			width += left;
			left = 0;
		}
		else if (left == 0)
		{
			width /= 2;
			num2 += width;
		}
		int num3 = 0;
		if (top < 0)
		{
			num3 -= top;
			height += top;
			top = 0;
		}
		int num4 = left + width - _bitmapWidth;
		if (num4 > 0)
		{
			width -= num4;
		}
		int num5 = top + height - _bitmapHeight;
		if (num5 > 0)
		{
			height -= num5;
		}
		if (_bitmapWidth <= 1 || _bitmapHeight <= 1 || width <= 0 || height <= 0)
		{
			return;
		}
		int num6 = top;
		int num7 = num3;
		while (num6 < height + top)
		{
			int num8 = num6 * _bitmapWidth;
			int num9 = num7 * num;
			int num10 = left;
			int num11 = num2;
			while (num10 < width + left)
			{
				int num12 = num9 + num11;
				int num13 = num8 + num10;
				uint num14 = (uint)_texture.Pixels[num12];
				uint color = (uint)_pixelBuffer[num13];
				uint num15 = A(num14);
				if (IsOpaque(num15))
				{
					_pixelBuffer[num13] = (int)num14;
				}
				else if (num15 != 0)
				{
					uint num16 = 255 - num15;
					_pixelBuffer[num13] = (int)(((num16 * A(color) >> 8) + num15 << 24) + R(num16 * R(color) >> 8) + R(num14) + G(num16 * G(color) >> 8) + G(num14) + B(num16 * B(color) >> 8) + B(num14));
				}
				num10++;
				num11++;
			}
			num6++;
			num7++;
		}
	}

	private static bool IsOpaque(uint alpha)
	{
		return alpha == 255;
	}

	private static uint A(uint color)
	{
		return color >> 24;
	}

	private static uint R(uint color)
	{
		return color & 0xFF0000;
	}

	private static uint G(uint color)
	{
		return color & 0xFF00;
	}

	private static uint B(uint color)
	{
		return color & 0xFF;
	}

	public Point ScreenToRelative(Point screenPosition)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return new Point(screenPosition.X / (double)_bitmapWidth, 1.0 - screenPosition.Y / (double)_bitmapHeight);
	}

	public Point RelativeToScreen(Point relativePosition)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return new Point(relativePosition.X * (double)_bitmapWidth, (1.0 - relativePosition.Y) * (double)_bitmapHeight);
	}

	public void Clear()
	{
		_drawingStarted.GuardValue("_drawingStarted").IsEqualTo(expected: false, "Cannot clear after starting to draw", new object[0]);
		if (!HasCleared && (_bitmap != null || _pixelPlotBuffer != null))
		{
			if (_pixelPlotBuffer != null)
			{
				Array.Clear(_pixelPlotBuffer, 0, _bufferLength);
			}
			else if (_phosphorEffect == null)
			{
				Array.Clear(_pixelBuffer, 0, _bufferLength);
			}
			HasCleared = true;
		}
	}

	private void FlushRenderBuffer()
	{
		if (_bitmap == null)
		{
			return;
		}
		_mostRecentFlushTime = DateTime.Now;
		int[] array;
		if (_phosphorEffect == null)
		{
			array = _pixelBuffer;
		}
		else
		{
			bool flag = _phosphorEffect.ApplyPhosphorToPixels(_pixelBuffer, _phosphorPixelBuffer);
			array = _phosphorPixelBuffer;
			if (PhosphorColorRamp.DurationKind == DurationKind.Time)
			{
				if (!flag)
				{
					StopTimeBasedPhosphor();
				}
				else
				{
					StartTimeBasedPhosphor();
				}
			}
		}
		Array.Copy(array, _bitmap.Pixels, array.Length);
		_bitmap.Invalidate();
	}

	private void OnOwnerSizeChanged(object sender, SizeChangedEventArgs e)
	{
		ParentRegion.IfNotNull((RegionPanel pr) =>
		{
			pr.InvalidateRootMeasure();
		});
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", Justification = "Considered and rejected")]
	internal static bool GetRegionClippedPoints(Rect region, ref Point2D firstPoint, ref Point2D secondPoint)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (region.Contains(firstPoint.X, firstPoint.Y) && region.Contains(secondPoint.X, secondPoint.Y))
		{
			return true;
		}
		double num = 0.0;
		double num2 = 1.0;
		double num3 = secondPoint.X - firstPoint.X;
		double num4 = secondPoint.Y - firstPoint.Y;
		for (int i = 0; i < 4; i++)
		{
			double num5;
			double num6;
			switch (i)
			{
			case 0:
				num5 = 0.0 - num3;
				num6 = 0.0 - (region.Left - firstPoint.X);
				break;
			case 1:
				num5 = num3;
				num6 = region.Right - firstPoint.X;
				break;
			case 2:
				num5 = 0.0 - num4;
				num6 = 0.0 - (region.Top - firstPoint.Y);
				break;
			default:
				num5 = num4;
				num6 = region.Bottom - firstPoint.Y;
				break;
			}
			double num7 = num6 / num5;
			if (num5 == 0.0 && num6 < 0.0)
			{
				return false;
			}
			if (num5 < 0.0)
			{
				if (num7 > num2)
				{
					return false;
				}
				if (num7 > num)
				{
					num = num7;
				}
			}
			else if (num5 > 0.0)
			{
				if (num7 < num)
				{
					return false;
				}
				if (num7 < num2)
				{
					num2 = num7;
				}
			}
		}
		secondPoint.X = firstPoint.X + num2 * num3;
		secondPoint.Y = firstPoint.Y + num2 * num4;
		firstPoint.X += num * num3;
		firstPoint.Y += num * num4;
		return true;
	}

	internal bool InitBitmapFields(Size bitmapSize)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		int num = (int)Math.Max(1.0, Math.Round(bitmapSize.Width));
		int num2 = (int)Math.Max(1.0, Math.Round(bitmapSize.Height));
		if (_bitmap != null && _bitmapWidth == num && _bitmapHeight == num2)
		{
			return false;
		}
		_bitmap = new WriteableBitmap(num, num2);
		_polyLineBitmap = new WriteableBitmap(num, num2);
		_bufferLength = num * num2;
		_pixelBuffer = new int[_bufferLength];
		_phosphorPixelBuffer = new int[_bufferLength];
		_bitmapWidth = ((BitmapSource)_bitmap).PixelWidth;
		_bitmapHeight = ((BitmapSource)_bitmap).PixelHeight;
		_renderImage.Source = (ImageSource)(object)_bitmap;
		((FrameworkElement)_renderImage).Width = _bitmapWidth;
		return true;
	}

	private bool IsDrawPossible(Color fillColor)
	{
		if (_bitmapWidth == 0 || _bitmapHeight == 0 || fillColor.A == 0)
		{
			return false;
		}
		if (_pixelPlotBuffer != null)
		{
			return true;
		}
		if (Owner != null && ((FrameworkElement)Owner).ActualHeight > 0.0 && ((FrameworkElement)Owner).ActualWidth > 0.0)
		{
			return _pixelBuffer != null;
		}
		return false;
	}

	internal static bool TryRelativeToScreenRect(double xCenter, double yCenter, Size screenSize, int bitmapWidth, int bitmapHeight, out Int32Rect screenRect)
	{
		if (xCenter.IsSpecialValue() || yCenter.IsSpecialValue())
		{
			screenRect = default;
			return false;
		}
		double num = xCenter * (double)bitmapWidth;
		double num2 = (1.0 - yCenter) * (double)bitmapHeight;
		int num3 = (int)Math.Round(num - screenSize.Width / 2.0);
		int num4 = (int)Math.Round(num2 - screenSize.Height / 2.0);
		int num5 = (int)screenSize.Width;
		int num6 = (int)screenSize.Height;
		if (num3 < 0)
		{
			if (num3 + num5 > 0)
			{
				num5 = num3 + num5;
				num3 = 0;
			}
			else
			{
				num5 = 0;
			}
		}
		if (num4 < 0 && num4 + num6 > 0)
		{
			num6 = num4 + num6;
		}
		int num7 = ((num3 + num5 >= bitmapWidth) ? (bitmapWidth - num3) : num5);
		int num8 = ((num4 + num6 >= bitmapHeight) ? (bitmapHeight - num4) : num6);
		if (num8 == 0 || num7 == 0 || num3 - num5 > bitmapWidth || num4 - num6 > bitmapHeight || num3 + num5 <= 0 || num4 + num6 <= 0)
		{
			screenRect = default;
			return false;
		}
		screenRect = new Int32Rect(num3, num4, num7, num8);
		return true;
	}

	private static int GetColorValue(Color color)
	{
		return (color.A << 24) | (color.R << 16) | (color.G << 8) | color.B;
	}

	private Point2D GetPoint(double x, double y)
	{
		return new Point2D(x * (double)(_bitmapWidth - 1), (1.0 - y) * (double)(_bitmapHeight - 1));
	}

	private bool NormalizePoints(ref Point2D begin, ref Point2D end)
	{
		if (Normalize(ref begin.X, ref begin.Y, end.Y, _bitmapWidth) && Normalize(ref begin.Y, ref begin.X, end.X, _bitmapHeight) && Normalize(ref end.X, ref end.Y, begin.Y, _bitmapWidth))
		{
			return Normalize(ref end.Y, ref end.X, begin.X, _bitmapHeight);
		}
		return false;
	}

	private static bool Normalize(ref double valueA, ref double valueB, double alternateB, double maximumA)
	{
		bool result;
		if (double.IsPositiveInfinity(valueA))
		{
			result = true;
			valueB = alternateB;
			valueA = 1.0 + maximumA;
		}
		else if (double.IsNegativeInfinity(valueA))
		{
			result = true;
			valueB = alternateB;
			valueA = -1.0;
		}
		else
		{
			result = !double.IsNaN(valueA);
		}
		return result;
	}

	private static void GetLineDeltaAndStep(double begin, double end, int stepAbsolute, out int delta, out int step)
	{
		delta = 2 * (int)(end - begin);
		if (delta < 0)
		{
			delta = -delta;
			step = -stepAbsolute;
		}
		else
		{
			step = stepAbsolute;
		}
	}

	private void SetPixel(int x, int y, int xFix, int pixelColor)
	{
		int num = y + xFix;
		if (num >= 0 && num < _bufferLength && xFix >= 0 && x < _bitmapWidth)
		{
			if (_pixelPlotBuffer != null)
			{
				SetPlotAtPixel(num);
			}
			else
			{
				_pixelBuffer[num] = pixelColor;
			}
		}
	}

	public void Shift(double horizontalRelativeDelta, double verticalRelativeDelta)
	{
		HasCleared.GuardValue("HasCleared").IsEqualTo(expected: false, "Cannot shift after being cleared", new object[0]);
		HasShifted.GuardValue("HasShifted").IsEqualTo(expected: false, "Cannot shift more than once", new object[0]);
		_drawingStarted.GuardValue("_drawingStarted").IsEqualTo(expected: false, "Cannot shift after starting to draw", new object[0]);
		if (horizontalRelativeDelta > 0.0)
		{
			ShiftRight(horizontalRelativeDelta);
		}
		else if (horizontalRelativeDelta < 0.0)
		{
			ShiftLeft(0.0 - horizontalRelativeDelta);
		}
		if (verticalRelativeDelta > 0.0)
		{
			ShiftDown(verticalRelativeDelta);
		}
		else if (verticalRelativeDelta < 0.0)
		{
			ShiftUp(0.0 - verticalRelativeDelta);
		}
		HasShifted = true;
	}

	private void ShiftLeft(double delta)
	{
		delta = Math.Min(delta, 1.0);
		double num = delta * (double)_bitmapWidth;
		int num2 = (int)(delta * (double)_bitmapWidth);
		_totalDiff += num - (double)num2;
		num2 += (int)_totalDiff;
		if (_totalDiff >= 1.0)
		{
			_totalDiff -= (int)_totalDiff;
		}
		Array pixelBuffer = PixelBuffer;
		int num3 = num2;
		int num4 = 0;
		for (int i = 0; i < _bitmapHeight; i++)
		{
			Array.Copy(pixelBuffer, num3, pixelBuffer, num4, _bitmapWidth - num2);
			Array.Clear(pixelBuffer, _bitmapWidth * (i + 1) - num2, num2);
			num3 += _bitmapWidth;
			num4 += _bitmapWidth;
		}
		FlushRenderBuffer();
	}

	private void ShiftRight(double delta)
	{
		delta = Math.Min(delta, 1.0);
		double num = delta * (double)_bitmapWidth;
		int num2 = (int)(delta * (double)_bitmapWidth);
		_totalDiff += num - (double)num2;
		num2 += (int)_totalDiff;
		if (_totalDiff >= 1.0)
		{
			_totalDiff -= (int)_totalDiff;
		}
		Array pixelBuffer = PixelBuffer;
		int num3 = _bitmapHeight * _bitmapWidth - _bitmapWidth;
		int num4 = _bitmapHeight * _bitmapWidth - _bitmapWidth + num2;
		for (int num5 = _bitmapHeight - 1; num5 >= 0; num5--)
		{
			Array.Copy(pixelBuffer, num3, pixelBuffer, num4, _bitmapWidth - num2);
			Array.Clear(pixelBuffer, num3, num2);
			num3 -= _bitmapWidth;
			num4 -= _bitmapWidth;
		}
		FlushRenderBuffer();
	}

	private void ShiftUp(double delta)
	{
		int num = (int)(delta * (double)_bitmapHeight);
		int sourceIndex = _bitmapWidth * num;
		int destinationIndex = 0;
		Array.Copy(PixelBuffer, sourceIndex, PixelBuffer, destinationIndex, _bitmapHeight * _bitmapWidth - _bitmapWidth * num);
		Array.Clear(PixelBuffer, _bitmapHeight * _bitmapWidth - _bitmapWidth * num, _bitmapWidth * num);
		FlushRenderBuffer();
	}

	private void ShiftDown(double delta)
	{
		int num = (int)(delta * (double)_bitmapHeight);
		int sourceIndex = 0;
		int destinationIndex = _bitmapWidth * num;
		Array.Clear(PixelBuffer, 0, _bitmapWidth * num);
		Array.Copy(PixelBuffer, sourceIndex, PixelBuffer, destinationIndex, _bitmapHeight * _bitmapWidth - _bitmapWidth * num);
		FlushRenderBuffer();
	}

	void IDeferredRenderTarget.BeginDraw()
	{
		_canDraw = true;
		_currentPlotIndex = -1;
	}

	void IDeferredRenderTarget.EndDraw()
	{
		_canDraw = false;
		_drawingStarted = false;
		HasShifted = false;
		HasCleared = false;
		FlushRenderBuffer();
	}

	private void GuardAndInitializeDraw(RenderTargetOptions options)
	{
		options.GuardParam("options").NotNull();
		GuardAndInitializeDraw();
	}

	private void GuardAndInitializeDraw()
	{
		_canDraw.GuardValue("CanDraw").IsEqualTo(expected: true, "Cannot draw outside of a draw cycle.", new object[0]);
		if (!HasShifted && !HasCleared)
		{
			Clear();
		}
		_drawingStarted = true;
	}

	protected override void InitializeElements(RegionChildLayoutInfo info)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		IList<RegionElement> elements = info.Elements;
		if (InitBitmapFields(((UIElement)Owner).RenderSize))
		{
			TargetOwner.RedrawTarget(this);
		}
		elements.UpdateItem(0, info.GenerateElement((UIElement)(object)_renderImage));
	}

	internal RasterRenderTarget(Size plotAreaSize, IList<IPlot> plots)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		plotAreaSize.GuardParam<Size>("plotAreaSize").Satisfies(plotAreaSize.Width > 0.0 && plotAreaSize.Height > 0.0, "Width and height must be greater than zero", new object[0]);
		_bitmapWidth = (int)plotAreaSize.Width;
		_bitmapHeight = (int)plotAreaSize.Height;
		_bufferLength = _bitmapWidth * _bitmapHeight;
		_pixelPlotBuffer = new BitArray[_bufferLength];
		_plots = plots.ToArray();
		_pixelBuffer = new int[_bufferLength];
		_polyLineBitmap = new WriteableBitmap(_bitmapWidth, _bitmapHeight);
	}

	internal void SetCurrentPlot(IPlot plot)
	{
		_currentPlotIndex = plot.Index;
	}

	private void SetPlotAtPixel(int pixelIndex)
	{
		if (object.ReferenceEquals(_pixelPlotBuffer[pixelIndex], null))
		{
			_pixelPlotBuffer[pixelIndex] = new BitArray(_plots.Count);
		}
		_pixelPlotBuffer[pixelIndex][_currentPlotIndex] = true;
	}

	internal IEnumerable<IPlot> HitTestPlots(Point point)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		int pixelIndex = _bitmapWidth * (int)point.Y + (int)point.X;
		BitArray plotIndices = _pixelPlotBuffer[pixelIndex];
		if (plotIndices == null)
		{
			yield break;
		}
		for (int plotIndex = _plots.Count - 1; plotIndex >= 0; plotIndex--)
		{
			if (plotIndices[plotIndex])
			{
				yield return _plots[plotIndex];
			}
		}
	}
}
