using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class VectorRenderTarget : SingleParentRegionChild, IVectorRenderTarget, IRenderTarget, IDeferredRenderTarget
{
	[DebuggerDisplay("{_actionLists}")]
	private sealed class OrderedDrawActionList
	{
		[DebuggerDisplay("{_options}: {_actions} / {_rawElement}")]
		private sealed class ActionList
		{
			private readonly RenderTargetOptions _options;

			private readonly List<DrawAction> _actions;

			private readonly UIElement _rawElement;

			internal RenderTargetOptions Options => _options;

			internal List<DrawAction> Actions => _actions;

			internal UIElement RawElement => _rawElement;

			internal ActionList(UIElement rawElement)
			{
				_rawElement = rawElement;
			}

			internal ActionList(RenderTargetOptions options, DrawAction action)
			{
				_options = options;
				_actions = new List<DrawAction> { action };
			}
		}

		private readonly List<ActionList> _actionLists = new List<ActionList>();

		private readonly IPlot _plot;

		internal OrderedDrawActionList(IPlot plot)
		{
			_plot = plot;
		}

		internal void Add(UIElement rawElement)
		{
			_actionLists.Add(new ActionList(rawElement));
		}

		internal void Add(DrawAction action)
		{
			List<DrawAction> actionList = GetActionList(action.Options);
			if (actionList != null)
			{
				actionList.Add(action);
			}
			else
			{
				_actionLists.Add(new ActionList(action.Options, action));
			}
		}

		internal UIElement[] GetUpdatedRenderedContent(OrderedDrawActionList oldList)
		{
			List<UIElement> list = new List<UIElement>();
			List<RenderTargetOptions> list2 = new List<RenderTargetOptions>();
			foreach (ActionList actionList in _actionLists)
			{
				if (actionList.RawElement != null)
				{
					SetPlot(actionList.RawElement, _plot);
					list.Add(actionList.RawElement);
					continue;
				}
				list2.Add(actionList.Options);
				IList<DrawAction> list3 = oldList.GetActionList(actionList.Options) ?? ((IList<DrawAction>)Default<DrawAction>.EmptyArray);
				IRenderable value = (actionList.Options.GetSetting<bool>(RenderTargetOptionsSetting.EnableHitTesting) ? (actionList.Options.Owner as IRenderable) : null);
				for (int i = 0; i < actionList.Actions.Count; i++)
				{
					Type type = actionList.Actions[i].GetType();
					DrawAction previousAction = null;
					for (int j = i; j < list3.Count; j++)
					{
						if ((object)list3[j].GetType() == type)
						{
							if (i != j)
							{
								DrawAction value2 = list3[i];
								list3[i] = list3[j];
								list3[j] = value2;
							}
							previousAction = list3[i];
							break;
						}
					}
					Shape val = actionList.Actions[i].Draw(previousAction);
					SetPlot((UIElement)(object)val, _plot);
					SetRenderer((UIElement)(object)val, value);
					list.Add((UIElement)(object)val);
				}
				for (int k = actionList.Actions.Count; k < list3.Count; k++)
				{
					list3[k].RemoveBindingsAndCallbacks();
				}
			}
			foreach (ActionList actionList2 in oldList._actionLists)
			{
				if (actionList2.Options == null || list2.Contains(actionList2.Options))
				{
					continue;
				}
				foreach (DrawAction action in actionList2.Actions)
				{
					action.RemoveBindingsAndCallbacks();
				}
			}
			return list.ToArray();
		}

		private List<DrawAction> GetActionList(RenderTargetOptions options)
		{
			return (from item in _actionLists
				where object.ReferenceEquals(item.Options, options)
				select item.Actions).FirstOrDefault();
		}
	}

	internal const double InfinityReplacement = 100.0;

	internal const double PointScalingFactor = 10.0;

	private readonly NotifyingCollection<UIElement> _privateBackingFieldForProperty_RenderedContent;

	private readonly IRenderTargetOwner _privateBackingFieldForProperty_TargetOwner;

	public static readonly DependencyProperty RendererProperty;

	public static readonly DependencyProperty PlotProperty;

	private Size _size = Size.Empty;

	private OrderedDrawActionList _lastDrawList;

	private OrderedDrawActionList _toDrawList;

	private NotifyingCollection<UIElement> RenderedContent => _privateBackingFieldForProperty_RenderedContent;

	public IRenderTargetOwner TargetOwner => _privateBackingFieldForProperty_TargetOwner;

	public Control Owner => TargetOwner.Owner;

	public Size Size
	{
		get
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			if (_size.Width <= 0.0 || _size.Height <= 0.0 || double.IsInfinity(_size.Width) || double.IsInfinity(_size.Height))
			{
				_size = new Size(((FrameworkElement)Owner).ActualWidth, ((FrameworkElement)Owner).ActualHeight);
				if (_size.Width + _size.Height < 1.0 && !double.IsNaN(((FrameworkElement)Owner).Width) && !double.IsNaN(((FrameworkElement)Owner).Height))
				{
					_size = new Size(((FrameworkElement)Owner).Width, ((FrameworkElement)Owner).Height);
				}
			}
			return _size;
		}
	}

	bool IDeferredRenderTarget.CanDraw => CanDraw;

	internal IPlot CurrentPlot { get; set; }

	private bool CanDraw => _toDrawList != null;

	protected override string ParentDefinition => null;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static VectorRenderTarget()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		RendererProperty = DependencyProperty.RegisterAttached("Renderer", typeof(IRenderable), typeof(VectorRenderTarget), new PropertyMetadata((object)null));
		PlotProperty = DependencyProperty.RegisterAttached("Plot", typeof(IPlot), typeof(VectorRenderTarget), new PropertyMetadata((object)null));
	}

	internal VectorRenderTarget(NotifyingCollection<UIElement> renderedContent, IRenderTargetOwner targetOwner)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		targetOwner.GuardParam("targetOwner").NotNull();
		_privateBackingFieldForProperty_RenderedContent = renderedContent;
		_privateBackingFieldForProperty_TargetOwner = targetOwner;
		InitializeInstance();
	}

	public static IRenderable GetRenderer(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (IRenderable)((DependencyObject)element).GetValue(RendererProperty);
	}

	public static void SetRenderer(UIElement element, IRenderable value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RendererProperty, (object)value);
	}

	public static IPlot GetPlot(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (IPlot)((DependencyObject)element).GetValue(PlotProperty);
	}

	public static void SetPlot(UIElement element, IPlot value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(PlotProperty, (object)value);
	}

	public VectorRenderTarget(IRenderTargetOwner owner)
		: this(new NotifyingCollection<UIElement>(), owner)
	{
	}

	private void InitializeInstance()
	{
		RenderedContent.CollectionChanging += OnRenderedContentCollectionChanging;
	}

	public void AddUIElement(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		CanDraw.GuardValue("CanDraw").IsEqualTo(expected: true, "Cannot draw outside of a draw cycle.", new object[0]);
		_toDrawList.Add(element);
	}

	public void DrawLine(RenderTargetOptions options, Point relativeStart, Point relativeEnd)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GuardCanDrawAndOptions(options);
		_toDrawList.Add(DrawAction.CreateLine(options, relativeStart, relativeEnd));
	}

	public void DrawArea(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GuardCanDrawAndOptionsAndBuffers(options, xRelativeValues, yRelativeValues);
		if (xRelativeValues.Size > 0)
		{
			_toDrawList.Add(DrawAction.CreatePath(options, xRelativeValues, yRelativeValues, Size, isFigureFilled: true));
		}
	}

	public void DrawLines(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GuardCanDrawAndOptionsAndBuffers(options, xRelativeValues, yRelativeValues);
		if (xRelativeValues.Size > 0)
		{
			_toDrawList.Add(DrawAction.CreatePath(options, xRelativeValues, yRelativeValues, Size, isFigureFilled: false));
		}
	}

	public void DrawConstantLine(RenderTargetOptions options, Orientation orientation, double relativeValue)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		GuardCanDrawAndOptions(options);
		Tuple<Point, Point> constantPoints = RenderTargetHelper.GetConstantPoints(orientation, relativeValue);
		_toDrawList.Add(DrawAction.CreateLine(options, constantPoints.Item1, constantPoints.Item2));
	}

	public void DrawConstantLine(RenderTargetOptions options, Orientation orientation, Point relativeStart, double relativeLength, double startScreenOffset, double endScreenOffset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		GuardCanDrawAndOptions(options);
		Tuple<Point, Point> constantPoints = RenderTargetHelper.GetConstantPoints(orientation, relativeStart, relativeLength, startScreenOffset, endScreenOffset, RelativeToScreen, ScreenToRelative);
		if (constantPoints != null)
		{
			_toDrawList.Add(DrawAction.CreateLine(options, constantPoints.Item1, constantPoints.Item2));
		}
	}

	public void DrawShape(RenderTargetOptions options, Point relativePosition, PointShape shape, Size screenSize)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		GuardCanDrawAndOptions(options);
		shape.GuardParam("shape").NotNull();
		screenSize.GuardParam<Size>("screenSize").NotEmpty();
		_toDrawList.Add(DrawAction.CreateSingleShapePath(options, relativePosition, shape, screenSize));
	}

	public void DrawShapes(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues, PointShape shape, Size screenSize)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		GuardCanDrawAndOptionsAndBuffers(options, xRelativeValues, yRelativeValues);
		shape.GuardParam("shape").NotNull();
		screenSize.GuardParam<Size>("screenSize").NotEmpty();
		List<Rect> list = GenerateShapeBounds(xRelativeValues, yRelativeValues, screenSize);
		if (list != null && list.Count > 0)
		{
			_toDrawList.Add(DrawAction.CreateMultiShapePath(options, shape, list));
		}
	}

	public Point ScreenToRelative(Point screenPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Size size = Size;
		if (size.Width != 0.0)
		{
			Size size2 = Size;
			if (size2.Height != 0.0)
			{
				double x = screenPosition.X;
				Size size3 = Size;
				double num = x / size3.Width;
				double y = screenPosition.Y;
				Size size4 = Size;
				return new Point(num, 1.0 - y / size4.Height);
			}
		}
		return new Point(double.NaN, double.NaN);
	}

	public Point RelativeToScreen(Point relativePosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Size size = Size;
		if (size.Width != 0.0)
		{
			Size size2 = Size;
			if (size2.Height != 0.0)
			{
				double x = relativePosition.X;
				Size size3 = Size;
				double num = x * size3.Width;
				double num2 = 1.0 - relativePosition.Y;
				Size size4 = Size;
				return new Point(num, num2 * size4.Height);
			}
		}
		return new Point(double.NaN, double.NaN);
	}

	private void GuardCanDrawAndOptionsAndBuffers(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues)
	{
		xRelativeValues.GuardParam("xRelativeValues").NotNull();
		yRelativeValues.GuardParam("yRelativeValues").NotNull();
		xRelativeValues.Size.GuardParam("xRelativeValues").IsEqualTo(yRelativeValues.Size, "buffer sizes must be the same", new object[0]);
		GuardCanDrawAndOptions(options);
	}

	private void GuardCanDrawAndOptions(RenderTargetOptions options)
	{
		options.GuardParam("options").NotNull();
		CanDraw.GuardValue("CanDraw").IsEqualTo(expected: true, "Cannot draw outside of a draw cycle.", new object[0]);
	}

	internal List<Rect> GenerateShapeBounds(Buffer<double> xRelativeValues, Buffer<double> yRelativeValues, Size screenSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		Size size = Size;
		if (xRelativeValues.Size == 0 || size.Width <= 0.0 || size.Height <= 0.0 || double.IsNaN(size.Width) || double.IsNaN(size.Height))
		{
			return null;
		}
		double num = screenSize.Width / size.Width * 10.0;
		double num2 = screenSize.Height / size.Height * 10.0;
		double num3 = num * 0.5;
		double num4 = num2 * 0.5;
		List<Rect> list = new List<Rect>(xRelativeValues.Size);
		for (int i = 0; i < xRelativeValues.Size; i++)
		{
			double num5 = xRelativeValues[i];
			double num6 = 1.0 - yRelativeValues[i];
			if (!num5.IsSpecialValue() && !num6.IsSpecialValue())
			{
				Rect item = new Rect(num5 * 10.0 - num3, num6 * 10.0 - num4, num, num2);
				list.Add(item);
			}
		}
		return list;
	}

	void IDeferredRenderTarget.BeginDraw()
	{
		_toDrawList = new OrderedDrawActionList(CurrentPlot);
	}

	void IDeferredRenderTarget.EndDraw()
	{
		EndDrawCore();
	}

	private void EndDrawCore()
	{
		UIElement[] updatedRenderedContent = _toDrawList.GetUpdatedRenderedContent(_lastDrawList ?? new OrderedDrawActionList(null));
		if (updatedRenderedContent.Length < RenderedContent.Count)
		{
			RenderedContent.RemoveRange(updatedRenderedContent.Length, RenderedContent.Count - updatedRenderedContent.Length);
		}
		for (int i = 0; i < RenderedContent.Count; i++)
		{
			UIElement objA = RenderedContent[i];
			UIElement objB = updatedRenderedContent[i];
			if (!object.ReferenceEquals(objA, objB))
			{
				RenderedContent.RemoveRange(i, RenderedContent.Count - i);
			}
		}
		if (RenderedContent.Count < updatedRenderedContent.Length)
		{
			RenderedContent.AddRange(updatedRenderedContent.Skip(RenderedContent.Count));
		}
		_lastDrawList = _toDrawList;
		_toDrawList = null;
	}

	private void OnRenderedContentCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		ParentRegion.IfNotNull((RegionPanel p) =>
		{
			p.InvalidateRootMeasure();
		});
	}

	protected override void InitializeElements(RegionChildLayoutInfo info)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		for (RegionGeometry regionGeometry = info.ParentGeometry; regionGeometry != null; regionGeometry = regionGeometry.Parent)
		{
			_size = regionGeometry.DesiredSize;
		}
		TargetOwner.RedrawTarget(this);
		RegionElement[] array = new RegionElement[RenderedContent.Count];
		for (int i = 0; i < array.Length; i++)
		{
			UIElement element = RenderedContent[i];
			array[i] = info.GenerateElement(element);
		}
		info.Elements.Clear();
		info.Elements.AddRange(array);
	}
}
