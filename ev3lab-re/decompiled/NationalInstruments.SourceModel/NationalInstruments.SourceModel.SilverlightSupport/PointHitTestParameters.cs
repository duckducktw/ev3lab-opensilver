using System.Windows;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public class PointHitTestParameters : HitTestParameters
{
	private Point _point;

	public Point HitPoint
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _point;
		}
	}

	public PointHitTestParameters(Point point)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_point = point;
	}
}
