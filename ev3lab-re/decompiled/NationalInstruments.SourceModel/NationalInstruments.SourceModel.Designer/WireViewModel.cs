using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class WireViewModel : ElementPositionViewModel
{
	private bool _jointsMayHaveChanged;

	private bool _boundsMayHaveChanged;

	private Point _lastOffset;

	private Rect _bounds;

	private IDataType _lastDataType;

	private WireSegment _mouseOverSegment;

	private WireSegment _selectedSegment;

	private ObservableCollection<WireSegment> _selectedSegments = new ObservableCollection<WireSegment>();

	private WireSelectionMode _selectionMode;

	private bool _delayUpdateSelection;

	private PathGeometry _outerPathData;

	private PathGeometry _innerPathData;

	private double _silverlightHackNudgeAmount = 0.0001;

	public override double Left => _lastOffset.X;

	public override double Top => _lastOffset.Y;

	public Wire Wire => (Wire)Element;

	public IDataType DataType => Wire.DataType;

	public IList<WireJoint> Joints => Wire.Joints;

	public PathGeometry OuterPathData => _outerPathData;

	public PathGeometry InnerPathData => _innerPathData;

	public Point Offset
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _lastOffset;
		}
	}

	public Rect Bounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _bounds;
		}
	}

	public WireSegment SelectedSegment
	{
		get
		{
			return _selectedSegment;
		}
		set
		{
			if (_selectedSegment != value)
			{
				bool flag = _selectedSegment == null || value == null;
				_selectedSegment = value;
				AddToSelection(value);
				NotifyPropertyChanged("SelectedSegment");
				if (flag)
				{
					NotifyPropertyChanged("HardSelected");
				}
			}
		}
	}

	public WireSegment MouseOverSegment
	{
		get
		{
			return _mouseOverSegment;
		}
		set
		{
			if (_mouseOverSegment != value)
			{
				_mouseOverSegment = value;
				NotifyPropertyChanged("MouseOverSegment");
			}
		}
	}

	public WireSelectionMode SelectionMode
	{
		get
		{
			return _selectionMode;
		}
		private set
		{
			if (_selectionMode != value)
			{
				_selectionMode = value;
				NotifyPropertyChanged("SelectionMode");
			}
		}
	}

	public bool HardSelected => SelectedSegment != null;

	public IEnumerable<WireSegment> SelectedSegments => _selectedSegments;

	public IEnumerable<WireSegment> ValidSelectedSegments => _selectedSegments.Where((WireSegment segment) => segment.Wire == Wire);

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public WireViewModel(Element element)
		: base(element)
	{
		_outerPathData = CreatePathData();
		_innerPathData = CreatePathData();
		_jointsMayHaveChanged = false;
		_boundsMayHaveChanged = true;
		RecomputeBounds();
		UpdatePathData(finalizing: true);
		_lastDataType = Wire.DataType;
		_selectedSegments.CollectionChanged += HandleSelectedSegmentsChanged;
	}

	public void DeselectSegment(WireSegment segment)
	{
		_selectedSegments.Remove(segment);
		if (SelectedSegment == segment)
		{
			SelectedSegment = _selectedSegments.FirstOrDefault();
		}
	}

	public void ClickOnSegment(WireSegment segment)
	{
		if (KeyboardHelpers.IsJustExtendKeyDown() || KeyboardHelpers.IsJustShiftKeyDown())
		{
			SelectedSegment = segment;
		}
		else if (IsSelected(segment))
		{
			SelectedSegment = segment;
			RotateSelectionMode();
		}
		else
		{
			ClearSelection();
			SelectedSegment = segment;
			SelectionMode = WireSelectionMode.SelectSegment;
		}
	}

	public void ClearSelection()
	{
		SelectedSegment = null;
		_selectedSegments.Clear();
		SelectionMode = WireSelectionMode.SelectSegment;
	}

	public void AddToSelection(WireSegment segment)
	{
		if (segment != null && !SelectedSegments.Contains(segment))
		{
			_selectedSegments.Add(segment);
		}
	}

	public void AddToSelection(IEnumerable<WireSegment> segments)
	{
		if (segments == null)
		{
			return;
		}
		foreach (WireSegment segment in segments)
		{
			AddToSelection(segment);
		}
	}

	public void SelectSegment()
	{
		if (SelectedSegmentIsValid())
		{
			_selectedSegments.Clear();
			_selectedSegments.Add(_selectedSegment);
			SelectionMode = WireSelectionMode.SelectSegment;
		}
	}

	public void SelectBranch()
	{
		if (SelectedSegmentIsValid())
		{
			_selectedSegments.Clear();
			_selectedSegments.AddRange(Wire.GetBranchWithSegment(_selectedSegment));
			SelectionMode = WireSelectionMode.SelectBranch;
		}
	}

	public void SelectWire()
	{
		_selectedSegments.Clear();
		_selectedSegments.AddRange(Wire.Segments);
		SelectionMode = WireSelectionMode.SelectWire;
	}

	public void RotateSelectionMode()
	{
		if (SelectionMode == WireSelectionMode.SelectSegment)
		{
			SelectBranch();
		}
		else if (SelectionMode == WireSelectionMode.SelectBranch)
		{
			SelectWire();
		}
		else
		{
			SelectSegment();
		}
	}

	public bool IsSelected(WireSegment segment)
	{
		if (segment != null)
		{
			return SelectedSegments.Contains(segment);
		}
		return false;
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		base.Rebind(oldElement, newElement);
		NotifyJointsChanged(finalizing: true);
		NotifyTypeChanged();
	}

	protected override void AtomicAnimationComplete(object sender, EventArgs e)
	{
		RecomputeBounds();
		NotifyJointsChanged(finalizing: true);
		base.AtomicAnimationComplete(sender, e);
	}

	protected override void OutermostTransactionComplete()
	{
		if (!IsAnimatingPropertyChanges)
		{
			RecomputeBounds();
			if (_jointsMayHaveChanged)
			{
				NotifyJointsChanged(finalizing: true);
			}
			if (_delayUpdateSelection)
			{
				UpdateSelectionFromWire();
			}
		}
		base.OutermostTransactionComplete();
	}

	protected override void UserModificationComplete()
	{
		base.UserModificationComplete();
		if (_jointsMayHaveChanged)
		{
			NotifyJointsChanged(finalizing: false);
		}
		NotifyTypeChanged();
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "Joints")
		{
			_boundsMayHaveChanged = true;
			_jointsMayHaveChanged = true;
			if (InUserModification)
			{
				NeedUserModificationComplete();
				return;
			}
			RecomputeBounds();
			NotifyJointsChanged(finalizing: false);
		}
		else if (propertyName == "DataType")
		{
			if (InUserModification)
			{
				NeedUserModificationComplete();
			}
			else
			{
				NotifyTypeChanged();
			}
		}
	}

	protected override void ViewElementCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if ((e.NewItems != null && e.NewItems.OfType<WireJoint>().Any()) || (e.OldItems != null && e.OldItems.OfType<WireJoint>().Any()))
		{
			_jointsMayHaveChanged = true;
			_boundsMayHaveChanged = true;
			if (InUserModification)
			{
				NeedUserModificationComplete();
			}
			else
			{
				RecomputeBounds();
				NotifyJointsChanged(finalizing: false);
			}
		}
		if ((e.NewItems != null && e.NewItems.OfType<WireSegment>().Any()) || (e.OldItems != null && e.OldItems.OfType<WireSegment>().Any()))
		{
			if (InUserModification)
			{
				_delayUpdateSelection = true;
			}
			else
			{
				UpdateSelectionFromWire();
			}
		}
		base.ViewElementCollectionChanged(sender, e);
	}

	private void HandleSelectedSegmentsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add && SelectedSegment == null)
		{
			SelectedSegment = SelectedSegments.FirstOrDefault();
		}
		else if (e.Action == NotifyCollectionChangedAction.Remove && SelectedSegment != null && e.OldItems.Contains(SelectedSegment))
		{
			SelectedSegment = null;
		}
	}

	private void UpdateSelectionFromWire()
	{
		_delayUpdateSelection = false;
		IEnumerable<WireSegment> enumerable = null;
		if (SelectionMode == WireSelectionMode.SelectWire)
		{
			enumerable = Wire.Segments;
		}
		else if (SelectionMode == WireSelectionMode.SelectBranch)
		{
			WireSegment wireSegment = ValidSelectedSegments.FirstOrDefault();
			if (wireSegment != null)
			{
				enumerable = Wire.GetBranchWithSegment(wireSegment);
			}
		}
		if (enumerable != null)
		{
			IEnumerable<WireSegment> bothElemsOnly = SelectedSegments.Intersect(enumerable);
			IEnumerable<WireSegment> enumeration = enumerable.Where((WireSegment s) => !bothElemsOnly.Contains(s));
			List<WireSegment> list = SelectedSegments.Where((WireSegment s) => !bothElemsOnly.Contains(s)).ToList();
			list.Remove(SelectedSegment);
			list.ForEach((WireSegment old) =>
			{
				_selectedSegments.Remove(old);
			});
			_selectedSegments.AddRange(enumeration);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected PathGeometry CreatePathData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		PathGeometry val = new PathGeometry();
		PathFigureCollection figures = new PathFigureCollection();
		val.Figures = figures;
		return val;
	}

	private bool RecomputeBounds()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (!_boundsMayHaveChanged)
		{
			return false;
		}
		_boundsMayHaveChanged = false;
		if (Wire.Joints.Any())
		{
			Rect bounds = Wire.Bounds;
			if (_bounds != bounds)
			{
				_jointsMayHaveChanged = true;
				_bounds = bounds;
				Point val = Bounds.TopLeft();
				if (val != Offset)
				{
					_lastOffset = val;
					NotifyPropertyChanged("Offset");
					NotifyLeftChanged(finalizingPosition: true);
					NotifyTopChanged(finalizingPosition: true);
				}
				NotifyPropertyChanged("Bounds");
				return true;
			}
		}
		return false;
	}

	protected void AnimateDeleteWithCollapse()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		PathFigureCollection figures = _innerPathData.Figures;
		PathFigure figure = null;
		int nextFigure = 0;
		int nextSegment = 0;
		PathFigureCollection figures2 = _outerPathData.Figures;
		PathFigure figure2 = null;
		int nextFigure2 = 0;
		int nextSegment2 = 0;
		PrepareForAnimation();
		Point val = default;
		val = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0].StartPoint;
		ClearExtraSegments(figure, ref nextSegment, animating: true, val);
		ClearExtraFigures(figures, ref nextFigure, animating: true);
		ClearExtraSegments(figure2, ref nextSegment2, animating: true, val);
		ClearExtraFigures(figures2, ref nextFigure2, animating: true);
	}

	public override bool AnimateDelete(bool multiDelete)
	{
		if (multiDelete)
		{
			return base.AnimateDelete(multiDelete);
		}
		AnimateDeleteWithCollapse();
		return true;
	}

	protected void PrepareForAnimation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		Point lastOffset = _lastOffset;
		PathFigureCollection figures = _innerPathData.Figures;
		QuadraticBezierSegment segment = null;
		PathFigure figure = null;
		int nextFigure = 0;
		int nextSegment = 0;
		PathFigureCollection figures2 = _outerPathData.Figures;
		QuadraticBezierSegment segment2 = null;
		PathFigure figure2 = null;
		int nextFigure2 = 0;
		int nextSegment2 = 0;
		Point val = new Point(0.0, 0.0);
		Point val2 = new Point(0.0, 0.0);
		IEnumerable<AdjacentOrderedPair<WireJoint>> enumerable = Wire.WalkJoints();
		bool flag = true;
		foreach (AdjacentOrderedPair<WireJoint> item in enumerable)
		{
			if (item.IsStart)
			{
				continue;
			}
			if (flag || item.IsBranch)
			{
				flag = false;
				Point animatedEnd = new Point(item.Previous.X - lastOffset.X, item.Previous.Y - lastOffset.Y);
				GetNextFigure(figures, ref figure, ref nextFigure, ref nextSegment, clearExtraSegments: false, animating: true, animatedEnd);
				if (GetNextFigure(figures2, ref figure2, ref nextFigure2, ref nextSegment2, clearExtraSegments: false, animating: true, animatedEnd))
				{
					figure.StartPoint = val;
					figure2.StartPoint = val;
				}
				else
				{
					val = figure.StartPoint;
					val2 = val;
				}
			}
			if (item.Previous != null)
			{
				Point val3 = new Point(item.Current.X - lastOffset.X, item.Current.Y - lastOffset.Y);
				GetNextSegment(figure, ref segment, ref nextSegment);
				if (GetNextSegment(figure2, ref segment2, ref nextSegment2))
				{
					segment.Point1 = val2;
					segment2.Point1 = val2;
					segment.Point2 = val2;
					segment2.Point2 = val2;
				}
				else
				{
					val2 = segment.Point2;
				}
			}
			if (GetUseJointCurves())
			{
				GetNextSegment(figure, ref segment, ref nextSegment);
				if (GetNextSegment(figure2, ref segment2, ref nextSegment2))
				{
					segment.Point1 = val2;
					segment2.Point1 = val2;
					segment.Point2 = val2;
					segment2.Point2 = val2;
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected virtual bool GetUseJointCurves()
	{
		return false;
	}

	protected virtual Tuple<double, double> GetJointCurveSize(Vector lastWireDelta, Vector currentWireDelta)
	{
		return null;
	}

	protected virtual void UpdatePathData(bool finalizing)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		Point lastOffset = _lastOffset;
		bool flag = base.AnimatePropertyChanges && !finalizing;
		PathFigureCollection figures = _innerPathData.Figures;
		QuadraticBezierSegment segment = null;
		QuadraticBezierSegment segment2 = null;
		PathFigure figure = null;
		int nextFigure = 0;
		int nextSegment = 0;
		PathFigureCollection figures2 = _outerPathData.Figures;
		QuadraticBezierSegment segment3 = null;
		QuadraticBezierSegment segment4 = null;
		PathFigure figure2 = null;
		int nextFigure2 = 0;
		int nextSegment2 = 0;
		if (flag)
		{
			PrepareForAnimation();
		}
		Point animatedEnd = default;
		Vector vector = default;
		IEnumerable<AdjacentOrderedPair<WireJoint>> enumerable = Wire.WalkJoints();
		bool flag2 = true;
		foreach (AdjacentOrderedPair<WireJoint> item in enumerable)
		{
			if (item.IsStart)
			{
				continue;
			}
			Vector vector2 = new Vector(item.Current.X - item.Previous.X, item.Current.Y - item.Previous.Y);
			if (flag2 || item.IsBranch)
			{
				flag2 = false;
				Point val = new Point(item.Previous.X - lastOffset.X, item.Previous.Y - lastOffset.Y);
				GetNextFigure(figures, ref figure, ref nextFigure, ref nextSegment, clearExtraSegments: true, flag, animatedEnd);
				SetStartPoint(flag, figure, val);
				GetNextFigure(figures2, ref figure2, ref nextFigure2, ref nextSegment2, clearExtraSegments: true, flag, animatedEnd);
				SetStartPoint(flag, figure2, val);
				animatedEnd = val;
			}
			if (GetUseJointCurves() && segment2 != null && !item.IsBranch)
			{
				Tuple<double, double> jointCurveSize = GetJointCurveSize(vector, vector2);
				double length = vector.Length;
				double length2 = vector2.Length;
				Vector vector3 = vector * (0.0 - jointCurveSize.Item1 / length);
				Point val2 = new Point(item.Previous.X - lastOffset.X, item.Previous.Y - lastOffset.Y);
				SetSegmentData(flag, segment, val2 + vector3);
				SetSegmentData(flag, segment3, val2 + vector3);
				SetSegmentControlPoint(flag, segment, val2 + vector3);
				SetSegmentControlPoint(flag, segment3, val2 + vector3);
				Vector vector4 = vector2 * (jointCurveSize.Item2 / length2);
				Point value = val2 + vector4;
				SetSegmentData(flag, segment2, value);
				SetSegmentData(flag, segment4, value);
				SetSegmentControlPoint(flag, segment2, val2);
				SetSegmentControlPoint(flag, segment4, val2);
			}
			Point val3 = new Point(item.Current.X - lastOffset.X, item.Current.Y - lastOffset.Y);
			GetNextSegment(figure, ref segment2, ref nextSegment);
			GetNextSegment(figure2, ref segment4, ref nextSegment2);
			if (!GetUseJointCurves() || item.IsEnd)
			{
				SetSegmentData(flag, segment2, val3);
				SetSegmentData(flag, segment4, val3);
				SetSegmentControlPoint(flag, segment2, val3);
				SetSegmentControlPoint(flag, segment4, val3);
			}
			animatedEnd = val3;
			if (GetUseJointCurves())
			{
				segment = segment2;
				segment3 = segment4;
				GetNextSegment(figure, ref segment2, ref nextSegment);
				GetNextSegment(figure2, ref segment4, ref nextSegment2);
				if (item.IsEnd)
				{
					SetSegmentData(flag, segment2, val3);
					SetSegmentData(flag, segment4, val3);
					SetSegmentControlPoint(flag, segment2, val3);
					SetSegmentControlPoint(flag, segment4, val3);
				}
			}
			vector = vector2;
		}
		ClearExtraSegments(figure, ref nextSegment, flag, animatedEnd);
		ClearExtraFigures(figures, ref nextFigure, flag);
		ClearExtraSegments(figure2, ref nextSegment2, flag, animatedEnd);
		ClearExtraFigures(figures2, ref nextFigure2, flag);
	}

	protected void SetStartPoint(bool animate, PathFigure figure, Point value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		if (animate)
		{
			Timeline animation = DocumentEditor.CreatePointAnimation(this, (DependencyObject)(object)figure, new PropertyPath(PathFigure.StartPointProperty), figure.StartPoint, value);
			AddToAtomicAnimation(animation);
		}
		else
		{
			figure.StartPoint = value;
		}
	}

	protected void SetSegmentControlPoint(bool animate, QuadraticBezierSegment segment, Point value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		if (animate)
		{
			Timeline animation = DocumentEditor.CreatePointAnimation(this, (DependencyObject)(object)segment, new PropertyPath(QuadraticBezierSegment.Point1Property), segment.Point1, value);
			AddToAtomicAnimation(animation);
		}
		else
		{
			segment.Point1 = value;
		}
	}

	protected void SetSegmentData(bool animate, QuadraticBezierSegment segment, Point value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		if (animate)
		{
			Timeline animation = DocumentEditor.CreatePointAnimation(this, (DependencyObject)(object)segment, new PropertyPath(QuadraticBezierSegment.Point2Property), segment.Point2, value);
			AddToAtomicAnimation(animation);
		}
		else
		{
			segment.Point2 = value;
		}
	}

	protected bool GetNextFigure(PathFigureCollection figures, ref PathFigure figure, ref int nextFigure, ref int nextSegment, bool clearExtraSegments, bool animating, Point animatedEnd)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		bool result = false;
		if (clearExtraSegments)
		{
			ClearExtraSegments(figure, ref nextSegment, animating, animatedEnd);
		}
		if (nextFigure < ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count)
		{
			figure = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[nextFigure++];
		}
		else
		{
			result = true;
			figure = new PathFigure();
			((PresentationFrameworkCollection<PathFigure>)(object)figures).Add(figure);
			nextFigure++;
		}
		nextSegment = 0;
		return result;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected bool GetNextSegment(PathFigure figure, ref QuadraticBezierSegment segment, ref int nextSegment)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		bool result = false;
		if (nextSegment < ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Count)
		{
			segment = (QuadraticBezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[nextSegment++];
		}
		else
		{
			result = true;
			segment = new QuadraticBezierSegment();
			((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Add((PathSegment)(object)segment);
			nextSegment++;
		}
		return result;
	}

	protected void ClearExtraSegments(PathFigure figure, ref int nextSegment, bool animating, Point animatedEnd)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		if (figure != null)
		{
			if (animating)
			{
				for (int i = nextSegment; i < ((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Count; i++)
				{
					QuadraticBezierSegment val = (QuadraticBezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments)[i];
					Timeline animation = DocumentEditor.CreatePointAnimation(this, (DependencyObject)(object)val, new PropertyPath(QuadraticBezierSegment.Point2Property), val.Point2, animatedEnd);
					AddToAtomicAnimation(animation);
					Timeline animation2 = DocumentEditor.CreatePointAnimation(this, (DependencyObject)(object)val, new PropertyPath(QuadraticBezierSegment.Point1Property), val.Point1, animatedEnd);
					AddToAtomicAnimation(animation2);
				}
			}
			else
			{
				while (((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Count > nextSegment)
				{
					((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).RemoveAt(((PresentationFrameworkCollection<PathSegment>)(object)figure.Segments).Count - 1);
				}
			}
		}
		nextSegment = 0;
	}

	protected void ClearExtraFigures(PathFigureCollection figures, ref int nextFigure, bool animating)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (figures != null)
		{
			if (animating)
			{
				for (int i = nextFigure; i < ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count; i++)
				{
					int nextSegment = 0;
					ClearExtraSegments(((PresentationFrameworkCollection<PathFigure>)(object)figures)[i], ref nextSegment, animating: true, ((PresentationFrameworkCollection<PathFigure>)(object)figures)[i].StartPoint);
				}
			}
			else
			{
				while (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count > nextFigure)
				{
					((PresentationFrameworkCollection<PathFigure>)(object)figures).RemoveAt(((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1);
				}
			}
		}
		nextFigure = 0;
	}

	protected virtual void NotifyJointsChanged(bool finalizing)
	{
		_jointsMayHaveChanged = false;
		UpdatePathData(finalizing);
		NotifyPropertyChanged("Joints");
	}

	private void NotifyTypeChanged()
	{
		if (_lastDataType != DataType)
		{
			_lastDataType = DataType;
			NotifyPropertyChanged("DataType");
		}
	}

	protected override double SilverlightHackNudge()
	{
		_silverlightHackNudgeAmount *= -1.0;
		return _silverlightHackNudgeAmount;
	}

	private bool SelectedSegmentIsValid()
	{
		if (SelectedSegment != null)
		{
			return SelectedSegment.Parent is Wire;
		}
		return false;
	}
}
