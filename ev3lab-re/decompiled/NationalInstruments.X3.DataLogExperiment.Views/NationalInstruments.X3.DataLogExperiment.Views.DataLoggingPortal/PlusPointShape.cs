using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class PlusPointShape : PointShape
{
	public override string Name => "PlusPointShape";

	public override PathFigure CreateFigure(Rect boundingBox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		PathFigure val = new PathFigure();
		double num = boundingBox.X + 0.5 * boundingBox.Width;
		double num2 = boundingBox.Y + 0.5 * boundingBox.Height;
		val.StartPoint = new Point(num, boundingBox.Top);
		PathSegmentCollection segments = val.Segments;
		LineSegment val2 = new LineSegment();
		val2.Point = new Point(num, boundingBox.Bottom);
		((PresentationFrameworkCollection<PathSegment>)(object)segments).Add((PathSegment)(object)val2);
		PathSegmentCollection segments2 = val.Segments;
		LineSegment val3 = new LineSegment();
		val3.Point = new Point(num, num2);
		((PresentationFrameworkCollection<PathSegment>)(object)segments2).Add((PathSegment)(object)val3);
		PathSegmentCollection segments3 = val.Segments;
		LineSegment val4 = new LineSegment();
		val4.Point = new Point(boundingBox.Left, num2);
		((PresentationFrameworkCollection<PathSegment>)(object)segments3).Add((PathSegment)(object)val4);
		PathSegmentCollection segments4 = val.Segments;
		LineSegment val5 = new LineSegment();
		val5.Point = new Point(boundingBox.Right, num2);
		((PresentationFrameworkCollection<PathSegment>)(object)segments4).Add((PathSegment)(object)val5);
		PathSegmentCollection segments5 = val.Segments;
		LineSegment val6 = new LineSegment();
		val6.Point = new Point(num, num2);
		((PresentationFrameworkCollection<PathSegment>)(object)segments5).Add((PathSegment)(object)val6);
		val.IsClosed = true;
		return val;
	}
}
