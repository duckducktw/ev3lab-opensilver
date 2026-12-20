using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Primitives.Regions;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<GraphInteraction>))]
public abstract class GraphInteraction : EnumObject
{
	private sealed class NoInteraction : GraphInteraction
	{
		public static readonly NoInteraction Instance = new NoInteraction();

		public override string Name => "None";

		public override GraphInteractionTrigger Trigger => GraphInteractionTrigger.None;

		private NoInteraction()
		{
		}

		public override void Execute(Graph graph, GraphInteractionArgs args)
		{
		}

		public override bool AcceptsModifier(ModifierKeys modifiers)
		{
			return false;
		}
	}

	private sealed class ZoomInDragInteraction : GraphInteraction
	{
		public static readonly ZoomInDragInteraction Instance = new ZoomInDragInteraction();

		public override string Name => "ZoomInDrag";

		public override GraphInteractionTrigger Trigger => GraphInteractionTrigger.MouseUp | GraphInteractionTrigger.MouseMove;

		public override void Execute(Graph graph, GraphInteractionArgs args)
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			if (args.IsMouseLeftButtonDown)
			{
				Rect val = new Rect(args.DragStart, args.LastMousePosition);
				double num = val.Left + val.Width / 2.0;
				Size plotAreaSize = args.PlotAreaSize;
				double value = num / plotAreaSize.Width;
				double num2 = val.Top + val.Height / 2.0;
				Size plotAreaSize2 = args.PlotAreaSize;
				double num3 = num2 / plotAreaSize2.Height;
				args.InteractionVisual.Width = val.Width;
				args.InteractionVisual.Height = val.Height;
				RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)args.InteractionVisual, value);
				RegionPanel.SetRelativeVerticalPosition((UIElement)(object)args.InteractionVisual, 1.0 - num3);
				RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)args.InteractionVisual, RelativeAlignment.Center);
				RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)args.InteractionVisual, RelativeAlignment.Center);
				LayeredGraph.SetPosition((DependencyObject)(object)args.InteractionVisual, GraphLayerPosition.AbovePlots);
				if (!graph.Children.Contains(args.InteractionVisual))
				{
					graph.Children.Add(args.InteractionVisual);
				}
				return;
			}
			Point val2 = default;
			Point val3 = default;
			Size plotAreaSize3 = args.PlotAreaSize;
			Range<double> range = Range.Create(0.0, plotAreaSize3.Width);
			Size plotAreaSize4 = args.PlotAreaSize;
			Range<double> range2 = Range.Create(0.0, plotAreaSize4.Height);
			Point dragStart = args.DragStart;
			val2.X = range.Clip(dragStart.X);
			Point dragStart2 = args.DragStart;
			val2.Y = range2.Clip(dragStart2.Y);
			Point dragEnd = args.DragEnd;
			val3.X = range.Clip(dragEnd.X);
			Point dragEnd2 = args.DragEnd;
			val3.Y = range2.Clip(dragEnd2.Y);
			graph.Children.Remove(args.InteractionVisual);
			Rect val4 = new Rect(val2, val3);
			if (!(val4.Width <= 0.0) && !(val4.Height <= 0.0))
			{
				double left = val4.Left;
				Size plotAreaSize5 = args.PlotAreaSize;
				double relativeX = left / plotAreaSize5.Width;
				double bottom = val4.Bottom;
				Size plotAreaSize6 = args.PlotAreaSize;
				double relativeY = 1.0 - bottom / plotAreaSize6.Height;
				double width = val4.Width;
				Size plotAreaSize7 = args.PlotAreaSize;
				double relativeWidth = width / plotAreaSize7.Width;
				double height = val4.Height;
				Size plotAreaSize8 = args.PlotAreaSize;
				graph.Zoom(relativeX, relativeY, relativeWidth, height / plotAreaSize8.Height);
			}
		}

		public override bool AcceptsModifier(ModifierKeys modifiers)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			return (int)modifiers == 4;
		}
	}

	private sealed class ZoomInHorizontalDragInteraction : GraphInteraction
	{
		public static readonly ZoomInHorizontalDragInteraction Instance = new ZoomInHorizontalDragInteraction();

		public override string Name => "ZoomHorizontalDrag";

		public override GraphInteractionTrigger Trigger => GraphInteractionTrigger.MouseUp | GraphInteractionTrigger.MouseMove;

		public override void Execute(Graph graph, GraphInteractionArgs args)
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			if (args.IsMouseLeftButtonDown)
			{
				Rect val = new Rect(args.DragStart, args.LastMousePosition);
				double num = val.Left + val.Width / 2.0;
				Size plotAreaSize = args.PlotAreaSize;
				double value = num / plotAreaSize.Width;
				double num2 = val.Top + val.Height / 2.0;
				Size plotAreaSize2 = args.PlotAreaSize;
				_ = num2 / plotAreaSize2.Height;
				args.InteractionVisual.Width = val.Width;
				FrameworkElement interactionVisual = args.InteractionVisual;
				Size plotAreaSize3 = args.PlotAreaSize;
				interactionVisual.Height = plotAreaSize3.Height;
				RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)args.InteractionVisual, value);
				RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)args.InteractionVisual, RelativeAlignment.Center);
				LayeredGraph.SetPosition((DependencyObject)(object)args.InteractionVisual, GraphLayerPosition.AbovePlots);
				if (!graph.Children.Contains(args.InteractionVisual))
				{
					graph.Children.Add(args.InteractionVisual);
				}
				return;
			}
			Point val2 = default;
			Point val3 = default;
			Size plotAreaSize4 = args.PlotAreaSize;
			Range<double> range = Range.Create(0.0, plotAreaSize4.Width);
			Size plotAreaSize5 = args.PlotAreaSize;
			Range<double> range2 = Range.Create(0.0, plotAreaSize5.Height);
			Point dragStart = args.DragStart;
			val2.X = range.Clip(dragStart.X);
			val2.Y = range2.Clip(0.0);
			Point dragEnd = args.DragEnd;
			val3.X = range.Clip(dragEnd.X);
			val3.Y = range2.Clip(1.0);
			graph.Children.Remove(args.InteractionVisual);
			Rect val4 = new Rect(val2, val3);
			if (!(val4.Width <= 0.0) && !(val4.Height <= 0.0))
			{
				double left = val4.Left;
				Size plotAreaSize6 = args.PlotAreaSize;
				double relativeX = left / plotAreaSize6.Width;
				double width = val4.Width;
				Size plotAreaSize7 = args.PlotAreaSize;
				graph.Zoom(relativeX, 0.0, width / plotAreaSize7.Width, 1.0);
			}
		}

		public override bool AcceptsModifier(ModifierKeys modifiers)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			return (int)modifiers == 4;
		}
	}

	private sealed class ZoomInVerticalDragInteraction : GraphInteraction
	{
		public static readonly ZoomInVerticalDragInteraction Instance = new ZoomInVerticalDragInteraction();

		public override string Name => "ZoomVerticalDrag";

		public override GraphInteractionTrigger Trigger => GraphInteractionTrigger.MouseUp | GraphInteractionTrigger.MouseMove;

		public override void Execute(Graph graph, GraphInteractionArgs args)
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			if (args.IsMouseLeftButtonDown)
			{
				Rect val = new Rect(args.DragStart, args.LastMousePosition);
				double num = val.Left + val.Width / 2.0;
				Size plotAreaSize = args.PlotAreaSize;
				_ = num / plotAreaSize.Width;
				double num2 = val.Top + val.Height / 2.0;
				Size plotAreaSize2 = args.PlotAreaSize;
				double num3 = num2 / plotAreaSize2.Height;
				FrameworkElement interactionVisual = args.InteractionVisual;
				Size plotAreaSize3 = args.PlotAreaSize;
				interactionVisual.Width = plotAreaSize3.Width;
				args.InteractionVisual.Height = val.Height;
				RegionPanel.SetRelativeVerticalPosition((UIElement)(object)args.InteractionVisual, 1.0 - num3);
				RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)args.InteractionVisual, RelativeAlignment.Center);
				LayeredGraph.SetPosition((DependencyObject)(object)args.InteractionVisual, GraphLayerPosition.AbovePlots);
				if (!graph.Children.Contains(args.InteractionVisual))
				{
					graph.Children.Add(args.InteractionVisual);
				}
				return;
			}
			Point val2 = default;
			Point val3 = default;
			Size plotAreaSize4 = args.PlotAreaSize;
			Range<double> range = Range.Create(0.0, plotAreaSize4.Width);
			Size plotAreaSize5 = args.PlotAreaSize;
			Range<double> range2 = Range.Create(0.0, plotAreaSize5.Height);
			val2.X = range.Clip(0.0);
			Point dragStart = args.DragStart;
			val2.Y = range2.Clip(dragStart.Y);
			val3.X = range.Clip(1.0);
			Point dragEnd = args.DragEnd;
			val3.Y = range2.Clip(dragEnd.Y);
			graph.Children.Remove(args.InteractionVisual);
			Rect val4 = new Rect(val2, val3);
			if (!(val4.Width <= 0.0) && !(val4.Height <= 0.0))
			{
				double bottom = val4.Bottom;
				Size plotAreaSize6 = args.PlotAreaSize;
				double relativeY = 1.0 - bottom / plotAreaSize6.Height;
				double height = val4.Height;
				Size plotAreaSize7 = args.PlotAreaSize;
				graph.Zoom(0.0, relativeY, 1.0, height / plotAreaSize7.Height);
			}
		}

		public override bool AcceptsModifier(ModifierKeys modifiers)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			return (int)modifiers == 4;
		}
	}

	private sealed class ZoomInClickInteraction : GraphInteraction
	{
		public static readonly ZoomInClickInteraction Instance = new ZoomInClickInteraction();

		public override string Name => "ZoomInClick";

		public override GraphInteractionTrigger Trigger => GraphInteractionTrigger.MouseUp;

		private ZoomInClickInteraction()
		{
		}

		public override void Execute(Graph graph, GraphInteractionArgs args)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			if (!args.IsMouseLeftButtonDown)
			{
				graph.ZoomInOnPoint(args.LastMousePosition);
			}
		}

		public override bool AcceptsModifier(ModifierKeys modifiers)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			if (((Enum)modifiers).HasFlag((Enum)(object)(ModifierKeys)4))
			{
				return true;
			}
			return false;
		}
	}

	private sealed class ZoomOutClickInteraction : GraphInteraction
	{
		public static readonly ZoomOutClickInteraction Instance = new ZoomOutClickInteraction();

		public override string Name => "ZoomOutClick";

		public override GraphInteractionTrigger Trigger => GraphInteractionTrigger.MouseUp;

		private ZoomOutClickInteraction()
		{
		}

		public override void Execute(Graph graph, GraphInteractionArgs args)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			if (!args.IsMouseLeftButtonDown)
			{
				graph.ZoomOutOnPoint(args.LastMousePosition);
			}
		}

		public override bool AcceptsModifier(ModifierKeys modifiers)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			return (int)modifiers == 4;
		}
	}

	private sealed class PanInteraction : GraphInteraction
	{
		public static readonly PanInteraction Instance = new PanInteraction();

		public override string Name => "Pan";

		public override GraphInteractionTrigger Trigger => GraphInteractionTrigger.MouseMove;

		private PanInteraction()
		{
		}

		public override void Execute(Graph graph, GraphInteractionArgs args)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			if (args.IsMouseLeftButtonDown)
			{
				Point dragEnd = args.DragEnd;
				double x = dragEnd.X;
				Size plotAreaSize = args.PlotAreaSize;
				double num = x / plotAreaSize.Width;
				Point lastMousePosition = args.LastMousePosition;
				double x2 = lastMousePosition.X;
				Size plotAreaSize2 = args.PlotAreaSize;
				double num2 = num - x2 / plotAreaSize2.Width;
				Point dragEnd2 = args.DragEnd;
				double y = dragEnd2.Y;
				Size plotAreaSize3 = args.PlotAreaSize;
				double num3 = y / plotAreaSize3.Height;
				Point lastMousePosition2 = args.LastMousePosition;
				double y2 = lastMousePosition2.Y;
				Size plotAreaSize4 = args.PlotAreaSize;
				double yFactor = num3 - y2 / plotAreaSize4.Height;
				graph.Pan(0.0 - num2, yFactor);
			}
		}

		public override bool AcceptsModifier(ModifierKeys modifiers)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			return (int)modifiers == 2;
		}
	}

	public static GraphInteraction None => NoInteraction.Instance;

	public static GraphInteraction ZoomInDrag => ZoomInDragInteraction.Instance;

	public static GraphInteraction ZoomHorizontalDrag => ZoomInHorizontalDragInteraction.Instance;

	public static GraphInteraction ZoomVerticalDrag => ZoomInVerticalDragInteraction.Instance;

	public static GraphInteraction ZoomInClick => ZoomInClickInteraction.Instance;

	public static GraphInteraction ZoomOutClick => ZoomOutClickInteraction.Instance;

	public static GraphInteraction Pan => PanInteraction.Instance;

	public abstract GraphInteractionTrigger Trigger { get; }

	public override Type UnderlyingType => typeof(GraphInteraction);

	public abstract void Execute(Graph graph, GraphInteractionArgs args);

	public abstract bool AcceptsModifier(ModifierKeys modifiers);
}
