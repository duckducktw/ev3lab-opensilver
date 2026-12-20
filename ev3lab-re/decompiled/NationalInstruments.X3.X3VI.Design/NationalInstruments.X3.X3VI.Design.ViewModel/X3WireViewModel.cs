using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class X3WireViewModel : WireViewModel
{
	public const string IsHiddenPropertyName = "IsHidden";

	private PathGeometry _darkerPathData;

	private ObservableCollection<X3PlugViewModel> _wireEndJointsViewModel = new ObservableCollection<X3PlugViewModel>();

	private bool _isHidden;

	public PathGeometry DarkerPathData
	{
		get
		{
			if (_darkerPathData == null)
			{
				_darkerPathData = CreatePathData();
			}
			return _darkerPathData;
		}
	}

	public ObservableCollection<X3PlugViewModel> WireEndJointsViewModel => _wireEndJointsViewModel;

	public bool IsHidden
	{
		get
		{
			return _isHidden;
		}
		set
		{
			if (_isHidden != value)
			{
				_isHidden = value;
				NotifyPropertyChanged("IsHidden");
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public X3WireViewModel(Element element)
		: base(element)
	{
		RefreshWireJointViewModels();
	}

	protected override Tuple<double, double> GetJointCurveSize(Vector lastWireDelta, Vector currentWireDelta)
	{
		double val = lastWireDelta.Length / 2.0;
		double val2 = currentWireDelta.Length / 2.0;
		double num = Math.Min(val, val2);
		if (num > 5.0)
		{
			num = 5.0;
		}
		return new Tuple<double, double>(num, num);
	}

	protected override bool GetUseJointCurves()
	{
		return true;
	}

	public void UpdateIsHidden()
	{
		IsHidden = Wire.DataType == X3SequenceWireDataType.DataType && Joints.Count == 2 && WireJoint.JointEqual(Joints[0].Y, Joints[1].Y) && WireJoint.JointEqual(Joints[0].X, Joints[1].X);
	}

	protected override void NotifyPropertyChanged(string name)
	{
		base.NotifyPropertyChanged(name);
		if (name == "Joints")
		{
			RefreshWireJointViewModels();
		}
	}

	private void RefreshWireJointViewModels()
	{
		UpdateIsHidden();
		List<WireJoint> list = new List<WireJoint>();
		foreach (WireJoint joint in Joints)
		{
			if (joint.Purpose == WireJointPurpose.End || joint.Purpose == WireJointPurpose.TerminalEnd || joint.Purpose == WireJointPurpose.TerminalBranch)
			{
				list.Add(joint);
			}
		}
		while (list.Count != WireEndJointsViewModel.Count)
		{
			if (WireEndJointsViewModel.Count < list.Count)
			{
				WireEndJointsViewModel.Add(new X3PlugViewModel());
			}
			else
			{
				WireEndJointsViewModel.RemoveAt(WireEndJointsViewModel.Count - 1);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			WireJoint wireJoint = list[i];
			WireEndJointsViewModel[i].WireJoint = wireJoint;
			wireJoint.OnPropertyChanged("X");
			wireJoint.OnPropertyChanged("Y");
		}
	}

	public void DoubleClickOnSegment(WireSegment segment)
	{
		using IActiveTransaction activeTransaction = EditControl.SourceFile.TransactionManager.BeginTransaction("Cleanup Branch", TransactionPurpose.User);
		if (Wire != null && Wire.Joints.Count > 0)
		{
			Wire.GetWiringBehavior().CleanUpBranch(segment, Wire);
			ClearSelection();
		}
		activeTransaction.Commit();
	}

	protected override void UpdatePathData(bool finalizing)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		Point offset = Offset;
		bool flag = base.AnimatePropertyChanges && !finalizing;
		PathFigureCollection figures = InnerPathData.Figures;
		QuadraticBezierSegment segment = null;
		QuadraticBezierSegment segment2 = null;
		PathFigure figure = null;
		int nextFigure = 0;
		int nextSegment = 0;
		PathFigureCollection figures2 = DarkerPathData.Figures;
		QuadraticBezierSegment segment3 = null;
		QuadraticBezierSegment segment4 = null;
		PathFigure figure2 = null;
		int nextFigure2 = 0;
		int nextSegment2 = 0;
		WireRouteDirections wireRouteDirections = WireRouteDirections.None;
		WireRouteDirections previousDirection = WireRouteDirections.None;
		WireRouteDirections wireRouteDirections2 = WireRouteDirections.None;
		Point offset2 = default;
		double num = 2.0;
		if (Wire.DataType != null && Wire.DataType.IsArray)
		{
			num = 4.0;
		}
		if (flag)
		{
			PrepareForAnimation();
		}
		Point animatedEnd = default;
		Vector vector = default;
		List<AdjacentOrderedPair<WireJoint>> list = new List<AdjacentOrderedPair<WireJoint>>(Wire.WalkJoints());
		bool flag2 = true;
		for (int i = 0; i < list.Count; i++)
		{
			AdjacentOrderedPair<WireJoint> adjacentOrderedPair = list[i];
			if (adjacentOrderedPair.IsStart)
			{
				continue;
			}
			Vector vector2 = new Vector(adjacentOrderedPair.Current.X - adjacentOrderedPair.Previous.X, adjacentOrderedPair.Current.Y - adjacentOrderedPair.Previous.Y);
			if (flag2 || adjacentOrderedPair.IsBranch)
			{
				flag2 = false;
				previousDirection = WireRouteDirections.None;
				wireRouteDirections = GetDirection(adjacentOrderedPair.IsBranch, adjacentOrderedPair, previousDirection);
				offset2 = GetOffset(offset2, wireRouteDirections, previousDirection, num / 2.0);
				Point value = new Point(adjacentOrderedPair.Previous.X - offset.X, adjacentOrderedPair.Previous.Y - offset.Y);
				GetNextFigure(figures, ref figure, ref nextFigure, ref nextSegment, clearExtraSegments: true, flag, animatedEnd);
				SetStartPoint(flag, figure, value);
				Point value2 = new Point(value.X - offset2.X, value.Y - offset2.Y);
				GetNextFigure(figures2, ref figure2, ref nextFigure2, ref nextSegment2, clearExtraSegments: true, flag, animatedEnd);
				SetStartPoint(flag, figure2, value2);
			}
			if (GetUseJointCurves() && segment2 != null && !adjacentOrderedPair.IsBranch)
			{
				Tuple<double, double> jointCurveSize = GetJointCurveSize(vector, vector2);
				double length = vector.Length;
				double length2 = vector2.Length;
				Vector vector3 = vector * (0.0 - jointCurveSize.Item1 / length);
				Point val = new Point(adjacentOrderedPair.Previous.X - offset.X, adjacentOrderedPair.Previous.Y - offset.Y);
				Point val2 = new Point(val.X - offset2.X, val.Y - offset2.Y);
				SetSegmentData(flag, segment, val + vector3);
				SetSegmentData(flag, segment3, val2 + vector3);
				SetSegmentControlPoint(flag, segment, val + vector3);
				SetSegmentControlPoint(flag, segment3, val2 + vector3);
				Vector vector4 = vector2 * (jointCurveSize.Item2 / length2);
				Point value3 = val + vector4;
				Point value4 = val2 + vector4;
				SetSegmentData(flag, segment2, value3);
				SetSegmentData(flag, segment4, value4);
				SetSegmentControlPoint(flag, segment2, val);
				SetSegmentControlPoint(flag, segment4, val2);
			}
			wireRouteDirections = GetDirection(adjacentOrderedPair.IsBranch, adjacentOrderedPair, previousDirection);
			offset2 = GetOffset(offset2, wireRouteDirections, previousDirection, num / 2.0);
			previousDirection = wireRouteDirections;
			wireRouteDirections2 = ((i + 1 != list.Count && !list[i + 1].IsBranch) ? GetDirection(initialDirection: false, list[i + 1], wireRouteDirections) : WireRouteDirections.None);
			offset2 = GetOffset(offset2, wireRouteDirections2, wireRouteDirections, num / 2.0);
			Point val3 = new Point(adjacentOrderedPair.Current.X - offset.X, adjacentOrderedPair.Current.Y - offset.Y);
			Point value5 = new Point(val3.X - offset2.X, val3.Y - offset2.Y);
			GetNextSegment(figure, ref segment2, ref nextSegment);
			GetNextSegment(figure2, ref segment4, ref nextSegment2);
			if (!GetUseJointCurves() || adjacentOrderedPair.IsEnd)
			{
				SetSegmentData(flag, segment2, val3);
				SetSegmentData(flag, segment4, value5);
				SetSegmentControlPoint(flag, segment2, val3);
				SetSegmentControlPoint(flag, segment4, value5);
			}
			animatedEnd = val3;
			if (GetUseJointCurves())
			{
				segment = segment2;
				segment3 = segment4;
				GetNextSegment(figure, ref segment2, ref nextSegment);
				GetNextSegment(figure2, ref segment4, ref nextSegment2);
				if (adjacentOrderedPair.IsEnd)
				{
					SetSegmentData(flag, segment2, val3);
					SetSegmentData(flag, segment4, value5);
					SetSegmentControlPoint(flag, segment2, val3);
					SetSegmentControlPoint(flag, segment4, value5);
				}
			}
			vector = vector2;
		}
		ClearExtraSegments(figure, ref nextSegment, flag, animatedEnd);
		ClearExtraFigures(figures, ref nextFigure, flag);
		ClearExtraSegments(figure2, ref nextSegment2, flag, animatedEnd);
		ClearExtraFigures(figures2, ref nextFigure2, flag);
	}

	private Point GetOffset(Point offset, WireRouteDirections currentDirection, WireRouteDirections previousDirection, double distance)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		if (currentDirection == WireRouteDirections.None)
		{
			switch (previousDirection)
			{
			case WireRouteDirections.North:
			case WireRouteDirections.South:
				offset.Y = 0.0;
				break;
			case WireRouteDirections.East:
			case WireRouteDirections.West:
				offset.X = 0.0;
				break;
			}
			return offset;
		}
		switch (previousDirection)
		{
		case WireRouteDirections.None:
			switch (currentDirection)
			{
			case WireRouteDirections.South:
				offset.X = distance;
				break;
			case WireRouteDirections.East:
				offset.Y = 0.0 - distance;
				break;
			case WireRouteDirections.North:
				offset.X = 0.0 - distance;
				break;
			case WireRouteDirections.West:
				offset.Y = 0.0 - distance;
				break;
			}
			break;
		case WireRouteDirections.East:
			if (currentDirection == WireRouteDirections.South)
			{
				offset.X = distance;
			}
			else
			{
				offset.X = 0.0 - distance;
			}
			break;
		case WireRouteDirections.West:
			if (currentDirection == WireRouteDirections.South)
			{
				offset.X = distance;
			}
			else
			{
				offset.X = 0.0 - distance;
			}
			break;
		case WireRouteDirections.North:
			if (currentDirection == WireRouteDirections.West)
			{
				offset.Y = distance;
			}
			else
			{
				offset.Y = 0.0 - distance;
			}
			break;
		case WireRouteDirections.South:
			if (currentDirection == WireRouteDirections.West)
			{
				offset.Y = distance;
			}
			else
			{
				offset.Y = 0.0 - distance;
			}
			break;
		}
		return offset;
	}

	private WireRouteDirections GetDirection(bool initialDirection, AdjacentOrderedPair<WireJoint> pair, WireRouteDirections previousDirection)
	{
		int num = WireJoint.CompareJointsByX(pair.Previous, pair.Current);
		int num2 = WireJoint.CompareJointsByY(pair.Previous, pair.Current);
		WireRouteDirections wireRouteDirections = WireRouteDirections.None;
		if (num != 0)
		{
			if (num < 0)
			{
				return WireRouteDirections.East;
			}
			return WireRouteDirections.West;
		}
		if (num2 < 0)
		{
			return WireRouteDirections.South;
		}
		return WireRouteDirections.North;
	}
}
