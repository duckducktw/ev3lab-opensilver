using System;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal static class RenderTargetHelper
{
	internal static void RenderInDrawCycle(IRenderable renderer, RenderArgs args)
	{
		if (args.RenderTarget is VectorRenderTarget vectorRenderTarget)
		{
			vectorRenderTarget.CurrentPlot = (args as PlotRenderArgs)?.Plot;
		}
		if (args.RenderTarget is IDeferredRenderTarget deferredRenderTarget)
		{
			deferredRenderTarget.BeginDraw();
			renderer.Render(args);
			deferredRenderTarget.EndDraw();
		}
		else
		{
			renderer.Render(args);
		}
	}

	internal static void ClearVisuals(RenderArgs args)
	{
		Clear(args.RenderTarget);
	}

	internal static void Clear(IRenderTarget target)
	{
		if (target is IDeferredRenderTarget deferredRenderTarget)
		{
			deferredRenderTarget.BeginDraw();
			deferredRenderTarget.EndDraw();
		}
	}

	internal static Tuple<Point, Point> GetConstantPoints(Orientation orientation, double relativeValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		orientation.GuardParam<Orientation>("orientation").EnumIsDefined<Orientation>();
		relativeValue.GuardParam("relativeValue").NotSpecialValue();
		Point item;
		Point item2;
		if ((int)orientation == 0)
		{
			item = new Point(relativeValue, 0.0);
			item2 = new Point(relativeValue, 1.0);
		}
		else
		{
			item = new Point(0.0, relativeValue);
			item2 = new Point(1.0, relativeValue);
		}
		return Tuple.Create<Point, Point>(item, item2);
	}

	internal static Tuple<Point, Point> GetConstantPoints(Orientation orientation, Point relativeStart, double relativeLength, double startScreenOffset, double endScreenOffset, Func<Point, Point> relativeToScreen, Func<Point, Point> screenToRelative)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		orientation.GuardParam<Orientation>("orientation").EnumIsDefined<Orientation>();
		relativeLength.GuardParam("relativeValue").Satisfies(!double.IsNaN(relativeLength), "cannot be NaN", new object[0]);
		startScreenOffset.GuardParam("startScreenOffset").NotSpecialValue();
		endScreenOffset.GuardParam("endScreenOffset").NotSpecialValue();
		Point arg = relativeToScreen(relativeStart);
		if (double.IsNaN(arg.X) || double.IsNaN(arg.Y))
		{
			return null;
		}
		bool flag = orientation.IsHorizontal();
		Point arg2 = relativeStart;
		if (flag)
		{
			arg2.X += relativeLength;
		}
		else
		{
			arg2.Y += relativeLength;
		}
		Point arg3 = relativeToScreen(arg2);
		if (flag)
		{
			arg.X += startScreenOffset;
			arg3.X -= endScreenOffset;
		}
		else
		{
			arg.Y -= startScreenOffset;
			arg3.Y += endScreenOffset;
		}
		Point item = ClipConstantPoint(screenToRelative(arg));
		Point item2 = ClipConstantPoint(screenToRelative(arg3));
		return Tuple.Create<Point, Point>(item, item2);
	}

	private static Point ClipConstantPoint(Point relativePoint)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		Point result = relativePoint;
		if (relativePoint.X < -1.1)
		{
			result.X = -1.1;
		}
		else if (relativePoint.X > 1.1)
		{
			result.X = 1.1;
		}
		if (relativePoint.Y < -1.1)
		{
			result.Y = -1.1;
		}
		else if (relativePoint.Y > 1.1)
		{
			result.Y = 1.1;
		}
		return result;
	}
}
