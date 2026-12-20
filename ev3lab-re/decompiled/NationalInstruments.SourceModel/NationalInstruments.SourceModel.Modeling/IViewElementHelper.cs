using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Modeling;

public static class IViewElementHelper
{
	public static Matrix GetMatrix(this IViewElement viewElement)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		double num = viewElement.Angle * Math.PI / 180.0;
		return new Matrix(Math.Cos(num) * viewElement.Scale, 0.0 - Math.Sin(num), Math.Sin(num), Math.Cos(num) * viewElement.Scale, 0.0, 0.0);
	}

	public static Point TransformPoint(this IViewElement thisViewModel, Point point, IViewElement toViewModel)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (thisViewModel == toViewModel)
		{
			return point;
		}
		if (toViewModel == null)
		{
			Matrix transformToOrigin = thisViewModel.GetTransformToOrigin();
			return transformToOrigin.Transform(point);
		}
		IViewElement commonAncestor = thisViewModel.GetCommonAncestor(toViewModel);
		if (commonAncestor != null)
		{
			Matrix transformToAncestor = thisViewModel.GetTransformToAncestor(commonAncestor);
			Matrix transformToAncestor2 = toViewModel.GetTransformToAncestor(commonAncestor);
			Matrix val = MatrixHelpers.Invert(transformToAncestor2);
			return val.Transform(transformToAncestor.Transform(point));
		}
		return point;
	}

	public static Point TransformPointToOrigin(this IViewElement thisViewModel, Point point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Matrix transformToOrigin = thisViewModel.GetTransformToOrigin();
		return transformToOrigin.Transform(point);
	}

	public static Rect TransformRect(this IViewElement thisViewModel, Rect rect, IViewElement toViewModel)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		IViewElement commonAncestor = thisViewModel.GetCommonAncestor(toViewModel);
		if (commonAncestor != null)
		{
			Matrix transformToAncestor = thisViewModel.GetTransformToAncestor(commonAncestor);
			Matrix transformToAncestor2 = toViewModel.GetTransformToAncestor(commonAncestor);
			Point val = new Point(rect.Left, rect.Top);
			Point val2 = new Point(rect.Right, rect.Bottom);
			Matrix val3 = MatrixHelpers.Invert(transformToAncestor2);
			val = val3.Transform(transformToAncestor.Transform(val));
			Matrix val4 = MatrixHelpers.Invert(transformToAncestor2);
			val2 = val4.Transform(transformToAncestor.Transform(val2));
			return new Rect(val, val2);
		}
		return rect;
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Windows.Point", Justification = "TODO")]
	private static Matrix GetTransformToAncestor(this IViewElement thisViewModel, IViewElement ancestorViewModel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Matrix val = Matrix.Identity;
		new Point(0.0, 0.0);
		IViewElement viewElement = thisViewModel;
		while (viewElement != null && viewElement != ancestorViewModel)
		{
			if (viewElement.GetParent() != null)
			{
				val = MatrixHelpers.Multiply(viewElement.GetMatrix(), val);
				val = MatrixHelpers.Multiply(new Matrix(1.0, 0.0, 0.0, 1.0, viewElement.Left, viewElement.Top), val);
				viewElement = viewElement.GetParent();
			}
			else
			{
				viewElement = null;
			}
		}
		return val;
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Windows.Point", Justification = "TODO")]
	private static Matrix GetTransformToOrigin(this IViewElement thisViewModel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Matrix val = Matrix.Identity;
		new Point(0.0, 0.0);
		for (IViewElement viewElement = thisViewModel; viewElement != null; viewElement = viewElement.GetParent())
		{
			val = MatrixHelpers.Multiply(viewElement.GetMatrix(), val);
			val = MatrixHelpers.Multiply(new Matrix(1.0, 0.0, 0.0, 1.0, viewElement.Left, viewElement.Top), val);
		}
		return val;
	}

	private static IViewElement GetParent(this IViewElement thisViewModel)
	{
		if (thisViewModel is Element { Parent: not null } element)
		{
			return element.Parent as IViewElement;
		}
		return null;
	}

	private static IViewElement GetCommonAncestor(this IViewElement thisViewModel, IViewElement otherViewModel)
	{
		Element element = thisViewModel as Element;
		Element element2 = otherViewModel as Element;
		if (element != null && element2 != null)
		{
			Element commonAncestor = element.GetCommonAncestor(element2);
			if (commonAncestor != null)
			{
				return commonAncestor as IViewElement;
			}
		}
		return null;
	}
}
