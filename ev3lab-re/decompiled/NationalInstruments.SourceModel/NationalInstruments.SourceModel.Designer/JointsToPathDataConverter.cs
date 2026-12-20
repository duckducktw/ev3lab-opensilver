using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class JointsToPathDataConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		switch (parameter as string)
		{
		case "True":
		case "true":
			flag = true;
			break;
		}
		Point val = new Point(0.0, 0.0);
		IList<WireJoint> list = value as IList<WireJoint>;
		if (flag)
		{
			double num = double.PositiveInfinity;
			double num2 = double.PositiveInfinity;
			foreach (WireJoint item in list)
			{
				double val2 = num;
				Point point = item.Point;
				num = Math.Min(val2, point.X);
				double val3 = num2;
				Point point2 = item.Point;
				num2 = Math.Min(val3, point2.Y);
			}
			if (num != double.PositiveInfinity)
			{
				val.X = num;
			}
			if (num2 != double.PositiveInfinity)
			{
				val.Y = num2;
			}
		}
		if (value == null)
		{
			return DependencyProperty.UnsetValue;
		}
		PathFigureCollection val4 = new PathFigureCollection();
		IEnumerable<AdjacentOrderedPair<WireJoint>> enumerable = Wire.WalkJoints(list);
		PathFigure val5 = null;
		foreach (AdjacentOrderedPair<WireJoint> item2 in enumerable)
		{
			if (item2.IsStart)
			{
				val5 = new PathFigure();
				val5.StartPoint = new Point(item2.Current.X - val.X, item2.Current.Y - val.Y);
				((PresentationFrameworkCollection<PathFigure>)(object)val4).Add(val5);
				continue;
			}
			if (item2.IsBranch)
			{
				val5 = new PathFigure();
				((PresentationFrameworkCollection<PathFigure>)(object)val4).Add(val5);
				val5.StartPoint = new Point(item2.Previous.X - val.X, item2.Previous.Y - val.Y);
			}
			if (item2.Previous != null)
			{
				LineSegment val6 = new LineSegment();
				val6.Point = new Point(item2.Current.X - val.X, item2.Current.Y - val.Y);
				((PresentationFrameworkCollection<PathSegment>)(object)val5.Segments).Add((PathSegment)(object)val6);
			}
		}
		PathGeometry val7 = new PathGeometry();
		val7.Figures = val4;
		return val7;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
