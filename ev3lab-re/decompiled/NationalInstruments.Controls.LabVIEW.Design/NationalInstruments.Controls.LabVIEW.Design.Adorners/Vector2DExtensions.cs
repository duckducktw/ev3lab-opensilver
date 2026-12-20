using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public static class Vector2DExtensions
{
	public static Vector2D TransformVector(this GeneralTransform transform, Vector2D v)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Point b = transform.Transform(default(Point));
		Point a = transform.Transform(new Point(v.X, v.Y));
		return Vector2D.CreateFromPoints(a, b);
	}
}
