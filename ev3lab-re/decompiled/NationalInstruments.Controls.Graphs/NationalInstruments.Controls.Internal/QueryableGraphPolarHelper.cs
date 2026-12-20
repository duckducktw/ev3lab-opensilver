using System;
using System.Windows;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal sealed class QueryableGraphPolarHelper : QueryableGraphHelper
{
	private Point? _cartesianStart = null;

	internal QueryableGraphPolarHelper(LayeredGraph graph, DefaultPipelineDataProcessor dataProcessor)
		: base(graph, dataProcessor)
	{
	}

	protected override bool IsValidAndCloser(Point relativeStart, Point relativeCurrent, GraphQueryArgs args, ref double minXorCombinedDistance, ref double minYDistance, out bool searchFinished)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		double xDistance = relativeCurrent.X - relativeStart.X;
		double yDistance = relativeCurrent.Y - relativeStart.Y;
		searchFinished = false;
		if (QueryableGraphHelper.IsValidPosition(xDistance, yDistance, args))
		{
			if (!_cartesianStart.HasValue)
			{
				_cartesianStart = GetCartesianPoint(relativeStart.X, relativeStart.Y);
			}
			Point cartesianPoint = GetCartesianPoint(relativeCurrent.X, relativeCurrent.Y);
			double x = cartesianPoint.X;
			Point value = _cartesianStart.Value;
			double xDistance2 = x - value.X;
			double y = cartesianPoint.Y;
			Point value2 = _cartesianStart.Value;
			double yDistance2 = y - value2.Y;
			return QueryableGraphHelper.IsCloser(args.Dimension, xDistance2, yDistance2, ref minXorCombinedDistance, ref minYDistance, out searchFinished);
		}
		return false;
	}

	protected override void ClearCachedValues()
	{
		_cartesianStart = null;
	}

	private static Point GetCartesianPoint(double xRelative, double yRelative)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		double num = xRelative * (Math.PI * 2.0);
		double num2 = Math.Cos(num) * yRelative;
		double num3 = Math.Sin(num) * yRelative;
		return new Point(num2, num3);
	}
}
