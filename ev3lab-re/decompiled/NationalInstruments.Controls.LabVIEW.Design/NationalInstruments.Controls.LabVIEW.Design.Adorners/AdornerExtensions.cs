using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public static class AdornerExtensions
{
	public static double GetXScale(this Adorner adorner, UIElement relative)
	{
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform(adorner, relative);
		return adornerTransform.TransformVector(Vector2D.XAxis).Length;
	}

	public static double GetYScale(this Adorner adorner, UIElement relative)
	{
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform(adorner, relative);
		return adornerTransform.TransformVector(Vector2D.YXais).Length;
	}

	public static Matrix GetOrientation(this Adorner adorner, UIElement relative)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform(adorner, relative);
		Vector2D vector2D = adornerTransform.TransformVector(Vector2D.XAxis).Normalize();
		Vector2D vector2D2 = adornerTransform.TransformVector(Vector2D.YXais).Normalize();
		return new Matrix(vector2D.X, 0.0 - vector2D2.X, 0.0 - vector2D.Y, vector2D2.Y, 0.0, 0.0);
	}
}
