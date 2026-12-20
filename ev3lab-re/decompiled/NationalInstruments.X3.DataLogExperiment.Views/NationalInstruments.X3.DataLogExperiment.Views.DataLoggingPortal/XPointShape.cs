using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class XPointShape : PointShape
{
	public override string Name => "XPointShape";

	public override PathFigure CreateFigure(Rect boundingBox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = new PathFigure();
		double num = boundingBox.X + 0.5 * boundingBox.Width;
		double num2 = boundingBox.Y + 0.5 * boundingBox.Height;
		val.StartPoint = new Point(boundingBox.Left, boundingBox.Top);
		PathSegmentCollection segments = val.Segments;
		LineSegment val2 = new LineSegment();
		val2.Point = new Point(boundingBox.Right, boundingBox.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments).Add((PathSegment)(object)val2);
		PathSegmentCollection segments2 = val.Segments;
		LineSegment val3 = new LineSegment();
		val3.Point = new Point(num, num2);
		((PresentationFrameworkCollection<PathSegment>)(object)segments2).Add((PathSegment)(object)val3);
		PathSegmentCollection segments3 = val.Segments;
		LineSegment val4 = new LineSegment();
		val4.Point = new Point(boundingBox.Left, boundingBox.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments3).Add((PathSegment)(object)val4);
		PathSegmentCollection segments4 = val.Segments;
		LineSegment val5 = new LineSegment();
		val5.Point = new Point(boundingBox.Right, boundingBox.Top);
		((PresentationFrameworkCollection<PathSegment>)(object)segments4).Add((PathSegment)(object)val5);
		PathSegmentCollection segments5 = val.Segments;
		LineSegment val6 = new LineSegment();
		val6.Point = new Point(num, num2);
		((PresentationFrameworkCollection<PathSegment>)(object)segments5).Add((PathSegment)(object)val6);
		val.IsClosed = true;
		return val;
	}
}
