using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(IWireAutoRouter))]
[WiringMetadata("PlatformFrameworkManhattanRouter", 0)]
public class HightowerRouter : IWireAutoRouter
{
	private enum WorkerThreadPurpose
	{
		SameDiagram,
		ChangeInDiagram
	}

	private bool _forceRoutePending;

	private WireRouteDirections _originalStartDirection;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private bool _userDirectionChanged;

	private bool _multipleDiagramRouteToBeFound;

	private bool _diagramChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	internal int SessionId;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	internal object RoutedBendPointsUpdationLock = new object();

	private object _lockObject;

	private int _sameDiagramCountAfterSwitch = -1;

	private bool _endingWireSegmentChanged;

	private List<Rect> _lastRoutedSegmentRects;

	public HighTowerOptions Options { get; private set; }

	internal HightowerRoutingAlgorithm RoutingAlgorithm { get; private set; }

	internal List<Point> RoutedBendPoints { get; set; }

	internal List<Point> LastRoutedBendPoints { get; private set; }

	private List<Point> BaseBendPointsForExtension { get; set; }

	public WireInfo StartWire { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal WireSegmentInfo StartWireSegment { get; private set; }

	public Point StartPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal WireRouteDirections StartDirection { get; private set; }

	internal Terminal StartTerminal { get; private set; }

	public Diagram StartDiagram { get; set; }

	internal Point NewStartPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal Point StartDiagramOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal Point StartTerminalHotPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal bool ReUseSourceRoutingLines { get; set; }

	internal WireInfo EndWire { get; private set; }

	internal WireSegmentInfo EndWireSegment { get; private set; }

	public Point EndPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal WireRouteDirections EndDirection { get; private set; }

	protected internal Terminal EndTerminal { get; private set; }

	public Diagram EndDiagram { get; set; }

	internal Point NewEndPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal Point EndDiagramOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal Point EndTerminalHotPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal WireRouteDirections UserDirection { get; private set; }

	public WireRoutingPurpose Purpose { get; private set; }

	internal bool ObstaclesEvaluated { get; set; }

	private bool ForceRoute { get; set; }

	internal bool IsBranchingOperation { get; set; }

	internal int ExtrapolatedIteration { get; set; }

	internal BackgroundWorker Worker { get; private set; }

	internal Thread BackGroundWorkerThread { get; private set; }

	private DoWorkEventArgs BackGroundWorkerEventArgs { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal DateTime LastRoutedTime { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Behaviour", Justification = "TODO")]
	public IWiringBehavior WiringBehaviour { get; private set; }

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newEndPoint", Justification = "TODO")]
	private bool TogglingRequired(Point newEndPoint, WireRouteDirections newUserDirection)
	{
		if ((newUserDirection & UserDirection) == 0)
		{
			return LastRoutedBendPoints.Count > 0;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public HightowerRouter()
	{
		ObstaclesEvaluated = false;
		RoutedBendPoints = new List<Point>();
		LastRoutedBendPoints = new List<Point>();
		BaseBendPointsForExtension = new List<Point>();
		Options = new HighTowerOptions();
		ResetToDefaults(Options);
		LastRoutedTime = DateTime.UtcNow;
	}

	public IList<Point> RouteWire()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		ManhattanWiringBehavior manhattanWiringBehavior = WiringBehaviour as ManhattanWiringBehavior;
		if (LastRoutedBendPoints.Count > 1 && Purpose == WireRoutingPurpose.PreviewTryRetainPreviousRoute)
		{
			list.AddRange(LastRoutedBendPoints);
			if (RoutingAlgorithm == null)
			{
				RoutingAlgorithm = (HightowerRoutingAlgorithm)manhattanWiringBehavior.GetRoutingAlgorithm(this);
				RoutingAlgorithm.InitializeAlgorithm(this);
			}
			if (!ObstaclesEvaluated)
			{
				RoutingAlgorithm.EvaluateObstacles();
				ObstaclesEvaluated = true;
			}
			ExtendPoints(list, EndPoint);
			RoutedBendPoints.AddRange(BaseBendPointsForExtension);
		}
		else
		{
			Point newStartPoint = NewStartPoint;
			double y = newStartPoint.Y;
			Point newEndPoint = NewEndPoint;
			double num = Math.Abs(y - newEndPoint.Y);
			Size gridSize = Options.GridSize;
			if (num < gridSize.Height * 4.0)
			{
				Point newStartPoint2 = NewStartPoint;
				double x = newStartPoint2.X;
				Point newEndPoint2 = NewEndPoint;
				double num2 = Math.Abs(x - newEndPoint2.X);
				Size gridSize2 = Options.GridSize;
				if (num2 < gridSize2.Width * 4.0)
				{
					Point newStartPoint3 = NewStartPoint;
					Point newEndPoint3 = NewEndPoint;
					WireRouteDirections startDirection = StartDirection;
					WireRouteDirections endDirection = EndDirection;
					Size gridSize3 = Options.GridSize;
					double width = gridSize3.Width;
					Size gridSize4 = Options.GridSize;
					CalcualtePathsIfStartAndEndPointWithinGridLimits(list, newStartPoint3, newEndPoint3, startDirection, endDirection, width, gridSize4.Height);
					RoutedBendPoints.AddRange(BaseBendPointsForExtension);
					_forceRoutePending |= ForceRoute;
					goto IL_0250;
				}
			}
			if (manhattanWiringBehavior != null)
			{
				RoutingAlgorithm = (HightowerRoutingAlgorithm)manhattanWiringBehavior.GetRoutingAlgorithm(this);
				if (_forceRoutePending)
				{
					ForceRoute = true;
					_forceRoutePending = false;
				}
				if (!ForceRoute)
				{
					ExtrapolatedIteration++;
					if (ExtrapolatedIteration >= Options.MaxExtrapolationCount)
					{
						ExtrapolatedIteration = 0;
					}
				}
				else
				{
					ExtrapolatedIteration = 0;
				}
				RoutingAlgorithm.SessionId = SessionId;
				if (ForceRoute)
				{
					RunAlgorithm(list, null);
				}
				else
				{
					WorkerThreadPurpose workerPurpose = (_diagramChanged ? WorkerThreadPurpose.ChangeInDiagram : WorkerThreadPurpose.SameDiagram);
					if (!ObstaclesEvaluated)
					{
						RoutingAlgorithm.InitializeAlgorithm(this);
						RoutingAlgorithm.EvaluateObstacles();
					}
					RunWorkerThread(list, workerPurpose);
				}
			}
		}
		goto IL_0250;
		IL_0250:
		LastRoutedBendPoints.Clear();
		if (Purpose != WireRoutingPurpose.CleanUp)
		{
			list.Insert(0, NewStartPoint);
			list.Insert(list.Count, NewEndPoint);
			list.NormalizeBends();
		}
		LastRoutedBendPoints.AddRange(list);
		LastRoutedTime = DateTime.UtcNow;
		return list;
	}

	public void BeginWiring()
	{
		StartWire = null;
		StartTerminal = null;
		StartDiagram = null;
		EndWire = null;
		EndTerminal = null;
		EndWireSegment = null;
		EndDiagram = null;
		if (Worker != null && Worker.IsBusy)
		{
			StopBackgroundWorker();
		}
		Purpose = WireRoutingPurpose.Invalid;
		ResetToDefaults(Options);
		ExtrapolatedIteration = 0;
		lock (RoutedBendPointsUpdationLock)
		{
			if (Options.UseBackgroundWorker)
			{
				SessionId++;
			}
			RoutedBendPoints.Clear();
		}
		LastRoutedBendPoints.Clear();
		BaseBendPointsForExtension.Clear();
		LastRoutedTime = DateTime.UtcNow;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Options", Justification = "TODO")]
	public virtual void ResetToDefaults(HighTowerOptions Options)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		Options.BlockHorizontalCushion = 3;
		Options.BlockVerticalCushion = 3;
		Options.WireHorizontalCushion = 2;
		Options.WireVerticalCushion = 2;
		Options.OuterBoundsCushion = 25;
		Options.MaxTimeToRun = 200;
		Options.MaxExtrapolationCount = 4;
		Options.GridSize = new Size(7.0, 7.0);
		Options.SnapWiresToGrid = false;
		Options.SnapTunnelsToGrid = false;
		Options.AlternateSeedPointPenalty = 0;
		Options.BendCost = 90;
		Options.CrossingCost = 3;
		Options.TranslucentObjectCrossingCost = 15;
		Options.HorizontalBackEdgePenalty = 10.0;
		Options.VerticalBackEdgePenalty = 2.0;
		Options.MaxNumberOfBendsDuringMerge = 3;
		Options.MaxNumberOfBendsDuringBranching = 3;
		Size gridSize = Options.GridSize;
		double val = gridSize.Width * 4.0;
		Size gridSize2 = Options.GridSize;
		Options.LastBendAffinityCushion = Math.Min(val, gridSize2.Height * 4.0);
		Options.MaxTunnelEscapePoints = 1;
		Options.MaxNumberOfRoutesToBeFound = 50;
		Options.Optimizations = true;
		Options.UseBackgroundWorker = true;
		Options.FollowUserDirection = true;
		Options.ConsiderJointPointsAsEndSeedPoints = true;
		Options.ConsiderJointPointsAsEndSeedPoints = true;
		Options.ForceFirstSegmentToStartDirection = false;
		Options.ForceLastSegmentToEndDirection = false;
		Options.AlgorithmWorksBackwards = true;
		Options.WaitTillWorkerThreadCompletes = true;
		Size gridSize3 = Options.GridSize;
		Options.WhiskerDistanceX = HighTowerHelper.GetWhiskerDistance(gridSize3.Width, Options.BlockHorizontalCushion);
		Size gridSize4 = Options.GridSize;
		Options.WhiskerDistanceY = HighTowerHelper.GetWhiskerDistance(gridSize4.Height, Options.BlockVerticalCushion);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "13#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "9#", Justification = "TODO")]
	public void InitializeRouter(Wire wire, WireSegment endingWireSegment, Point startPoint, Terminal startTerminal, Diagram startDiagram, WireRouteDirections startDirection, Point endPoint, Terminal endTerminal, Diagram endDiagram, WireRouteDirections endDirection, IWiringBehavior wiringBehaviour, bool forceRoute, WireRoutingPurpose purpose, WireRouteDirections userDirection, bool isBranchingOperation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		NewStartPoint = startPoint;
		NewEndPoint = endPoint;
		if (endTerminal != null)
		{
			forceRoute = true;
		}
		ForceStartAndEndPointsOnDirections(ref startPoint, ref endPoint, startDirection, endDirection);
		StopBackgroundWorker();
		_lastRoutedSegmentRects = null;
		if (!Options.PreferMiddlePath)
		{
			endDirection = WireRouteDirections.Any;
		}
		forceRoute |= RoutedBendPoints.Count == 0 || !Options.Optimizations;
		BaseBendPointsForExtension.Clear();
		_originalStartDirection = startDirection;
		if (Options.FollowUserDirection && purpose != WireRoutingPurpose.CleanUp)
		{
			startDirection = userDirection;
		}
		if (TogglingRequired(endPoint, userDirection) && purpose != WireRoutingPurpose.CleanUp)
		{
			purpose = WireRoutingPurpose.PreviewToggle;
		}
		if (LastRoutedBendPoints.Count > 0 && LastRoutedBendPoints.Last() == NewEndPoint && purpose != WireRoutingPurpose.CleanUp && startDirection == StartDirection)
		{
			purpose = WireRoutingPurpose.PreviewTryRetainPreviousRoute;
		}
		if (startDirection != StartDirection)
		{
			forceRoute = true;
		}
		BaseBendPointsForExtension.AddRange(RoutedBendPoints);
		Point offsetDiagram = default;
		Point offsetDiagram2 = default;
		ValidateDiagram(ref offsetDiagram2, ref startDiagram, startTerminal, ref startPoint);
		ValidateDiagram(ref offsetDiagram, ref endDiagram, endTerminal, ref endPoint);
		EndDiagramOffset = offsetDiagram;
		StartDiagramOffset = offsetDiagram2;
		Initialize(wire, endingWireSegment, startPoint, startDiagram, startDirection, startTerminal, endPoint, endDiagram, endDirection, endTerminal, userDirection, purpose, wiringBehaviour, forceRoute);
		IsBranchingOperation = isBranchingOperation;
		Options.ConsiderJointPointsAsStartSeedPoints = Purpose == WireRoutingPurpose.CleanUp || (Options.ConsiderJointPointsAsStartSeedPoints && IsBranchingOperation);
		Options.ConsiderJointPointsAsEndSeedPoints &= EndWire != null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "EndPoints", Justification = "StartPoint and EndPoint are valid.")]
	protected virtual void ForceStartAndEndPointsOnDirections(ref Point startPoint, ref Point endPoint, WireRouteDirections startDirection, WireRouteDirections endDirection)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (Options.ForceFirstSegmentToStartDirection)
		{
			startPoint = HighTowerHelper.MovePoint(startDirection, startPoint, Options.GridSize);
		}
		if (Options.ForceLastSegmentToEndDirection)
		{
			endPoint = HighTowerHelper.MovePoint(endDirection, endPoint, Options.GridSize);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void CheckForConflictsInOptions()
	{
		if (!Options.ForceFirstSegmentToStartDirection)
		{
			_ = Options.ForceLastSegmentToEndDirection;
		}
		_ = Options.UseBackgroundWorker;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void CalcualtePathsIfStartAndEndPointWithinGridLimits(List<Point> newPoints, Point startPoint, Point endPoint, WireRouteDirections startDirection, WireRouteDirections endDirection, double xStub, double yStub)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		double num = startPoint.X - endPoint.X;
		double num2 = startPoint.Y - endPoint.Y;
		bool flag = startDirection.IsWireDirectionHorizontal() && !startDirection.IsWireDirectionVertical();
		bool flag2 = endDirection.IsWireDirectionHorizontal() && !endDirection.IsWireDirectionVertical();
		bool flag3 = startDirection.IsWireDirectionVertical() && !startDirection.IsWireDirectionHorizontal();
		bool flag4 = endDirection.IsWireDirectionVertical() && !endDirection.IsWireDirectionHorizontal();
		Point val = startPoint;
		Point val2 = endPoint;
		if (flag || flag2)
		{
			int num3 = ((num != 0.0) ? Math.Sign(num) : ((startDirection == endDirection) ? ((startDirection != WireRouteDirections.East) ? 1 : (-1)) : 0));
			xStub *= (double)num3;
			val.X -= (flag ? xStub : 0.0);
			val2.X += ((!flag2) ? 0.0 : ((num == 0.0) ? (0.0 - xStub) : xStub));
			double value = val.X - val2.X;
			if (Math.Sign(num) != Math.Sign(value))
			{
				int num4 = (flag ? 1 : 0) + (flag2 ? 1 : 0);
				val.X = startPoint.X - (flag ? (num / (double)num4) : 0.0);
				val2.X = endPoint.X + (flag2 ? (num / (double)num4) : 0.0);
			}
		}
		else if (flag3 || flag4)
		{
			int num5 = ((num2 != 0.0) ? Math.Sign(num2) : ((startDirection == endDirection) ? ((startDirection != WireRouteDirections.South) ? 1 : (-1)) : 0));
			yStub *= (double)num5;
			val.Y -= (flag3 ? yStub : 0.0);
			val2.Y += ((!flag4) ? 0.0 : ((num2 == 0.0) ? (0.0 - yStub) : yStub));
			double value2 = val.Y - val2.Y;
			if (Math.Sign(num2) != Math.Sign(value2))
			{
				int num6 = (flag3 ? 1 : 0) + (flag4 ? 1 : 0);
				val.Y = startPoint.Y - (flag3 ? (num2 / (double)num6) : 0.0);
				val2.Y = endPoint.Y + (flag4 ? (num2 / (double)num6) : 0.0);
			}
		}
		if (val != startPoint)
		{
			newPoints.Add(startPoint);
		}
		DrawL(newPoints, val, val2, StartDirection.IsWireDirectionHorizontal());
		if (endPoint != val2)
		{
			newPoints.Add(endPoint);
		}
	}

	private void ExtendPoints(List<Point> newPoints, Point newEndPoint)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (newPoints.Count < 2)
		{
			DrawL(newPoints, newPoints[0], newEndPoint, firstSegmentHorizontal: false);
			return;
		}
		if (newPoints.Count > 2)
		{
			TuneAlgorithmToPreviousIteration(newPoints, newEndPoint);
			newPoints.NormalizeBends();
		}
		if (newPoints.Last() != newEndPoint)
		{
			ConnectToEndPointFromPreviousIterationPath(newPoints, newEndPoint);
		}
	}

	private bool StopBackgroundWorker()
	{
		if (Worker == null || !Worker.IsBusy)
		{
			return false;
		}
		if (Options.WaitTillWorkerThreadCompletes)
		{
			WaitForWorkerToFinish(Worker);
		}
		else
		{
			Worker.CancelAsync();
			if (BackGroundWorkerEventArgs != null)
			{
				BackGroundWorkerEventArgs.Cancel = true;
			}
			WaitForWorkerToFinish(Worker);
			RoutedBendPoints.Clear();
			RoutedBendPoints.AddRange(BaseBendPointsForExtension);
		}
		return true;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void Initialize(Wire wire, WireSegment endingWireSegment, Point startPoint, Diagram startDiagram, WireRouteDirections startDirection, Terminal startTerminal, Point endPoint, Diagram endDiagram, WireRouteDirections endDirection, Terminal endTerminal, WireRouteDirections userDirection, WireRoutingPurpose purpose, IWiringBehavior wiringBehaviour, bool forceRoute)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		Wire wire2 = null;
		if (endingWireSegment != null)
		{
			wire2 = endingWireSegment.Wire;
		}
		else if (endTerminal != null && endTerminal is WireableTerminal { ConnectedTerminal: WireTerminal connectedTerminal } && connectedTerminal.Wire != wire)
		{
			wire2 = connectedTerminal.Wire;
		}
		WireSegment wireSegment = ((EndWireSegment != null) ? EndWireSegment.OriginalSegment : null);
		Wire wire3 = ((EndWire != null) ? EndWire.OriginalWire : null);
		_endingWireSegmentChanged = endingWireSegment != wireSegment;
		if (wire3 != wire2)
		{
			forceRoute = true;
			EndWire = ((wire2 != null) ? new WireInfo(wire2) : null);
		}
		EndWireSegment = ((endingWireSegment != null && EndWire != null) ? new WireSegmentInfo(endingWireSegment, EndWire) : null);
		Wire wire4 = ((StartWire != null) ? StartWire.OriginalWire : null);
		ForceRoute = forceRoute || ForceRouteRequired(endDiagram);
		RoutedBendPoints.Clear();
		if (purpose != Purpose)
		{
			Options.MaxTimeToRun = ((purpose == WireRoutingPurpose.CleanUp) ? 200 : 30);
		}
		ReUseSourceRoutingLines = false;
		if (wire != wire4 || StartPoint != startPoint)
		{
			LastRoutedBendPoints.Clear();
		}
		if (wire4 != wire || purpose == WireRoutingPurpose.CleanUp)
		{
			StartWire = ((wire == null) ? null : new WireInfo(wire));
		}
		Purpose = purpose;
		WiringBehaviour = wiringBehaviour;
		bool flag = ForceRoute || purpose == WireRoutingPurpose.CleanUp || purpose != Purpose || wire == null || wire != wire4 || endDiagram != EndDiagram || startPoint != StartPoint || RoutingAlgorithm == null;
		ObstaclesEvaluated &= !flag && RoutingAlgorithm.Obstacles != null;
		_diagramChanged = startDiagram != StartDiagram || endDiagram != EndDiagram;
		StartDiagram = startDiagram;
		StartPoint = startPoint;
		StartTerminal = startTerminal;
		StartDirection = startDirection;
		InitializeWithTerminalInfo(startTerminal, source: true);
		EndDiagram = endDiagram;
		EndPoint = endPoint;
		EndTerminal = endTerminal;
		EndDirection = endDirection;
		InitializeWithTerminalInfo(endTerminal, source: false);
		_userDirectionChanged = userDirection != UserDirection;
		UserDirection = userDirection;
		Options.GridSize = WiringBehaviour.SnapToGridSize;
		if (WiringBehaviour.SnapToGridLine)
		{
			Options.SnapWiresToGrid = true;
			Options.SnapTunnelsToGrid = true;
		}
		_multipleDiagramRouteToBeFound = StartDiagram != EndDiagram;
	}

	private bool ForceRouteRequired(Diagram endDiagram)
	{
		if (StartDiagram != null && EndDiagram != null && StartDiagram.IsDiagramSiblingOf(EndDiagram))
		{
			return endDiagram.IsAncestorOf(EndDiagram);
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void InitializeWithTerminalInfo(Terminal terminal, bool source)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (terminal == null)
		{
			return;
		}
		Point val = default;
		if (terminal is WireableTerminal)
		{
			val = ((WireableTerminal)terminal).TransformActualHotspot(terminal.Diagram);
		}
		else if (terminal is WireTerminal)
		{
			val = ((WireTerminal)terminal).Joint.Point;
			Diagram diagram = terminal.Diagram;
			Point val2 = diagram.TransformPoint(default, diagram.RootDiagram);
			val2.X += val.X;
			val2.Y += val.Y;
			if (source)
			{
				StartPoint = val2;
			}
			else
			{
				EndPoint = val2;
			}
		}
		if (source)
		{
			StartTerminalHotPoint = val;
		}
		else
		{
			EndTerminalHotPoint = val;
		}
	}

	private void RunAlgorithm(List<Point> newPoints, BackgroundWorker worker)
	{
		if (RoutingAlgorithm != null)
		{
			RoutingAlgorithm.InitializeAlgorithm(this);
			RoutingAlgorithm.Worker = worker;
			RoutedBendPoints = newPoints;
			RoutingAlgorithm.RouteWire();
		}
	}

	private void RunWorkerThread(List<Point> newPoints, WorkerThreadPurpose workerPurpose)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (workerPurpose == WorkerThreadPurpose.SameDiagram && _sameDiagramCountAfterSwitch > 0)
		{
			_sameDiagramCountAfterSwitch++;
		}
		else if (workerPurpose == WorkerThreadPurpose.ChangeInDiagram)
		{
			_sameDiagramCountAfterSwitch = 1;
		}
		List<Point> list = new List<Point>();
		list.AddRange(BaseBendPointsForExtension);
		newPoints.Clear();
		newPoints.AddRange(list);
		Point startPoint = ((newPoints.Count > 0) ? newPoints.Last() : StartPoint);
		bool flag = true;
		int count = newPoints.Count;
		if (newPoints.Count > 1)
		{
			flag = !TuneAlgorithmToPreviousIteration(newPoints, EndPoint);
			newPoints.NormalizeBends();
			flag = flag || newPoints.Count > count || _sameDiagramCountAfterSwitch >= 2;
			if (flag && newPoints.Last() != EndPoint)
			{
				ConnectToEndPointFromPreviousIterationPath(newPoints, EndPoint);
			}
		}
		else
		{
			DrawL(newPoints, startPoint, EndPoint, StartDirection.IsWireDirectionHorizontal());
		}
		if (flag && workerPurpose == WorkerThreadPurpose.ChangeInDiagram)
		{
			RunAlgorithm(newPoints, null);
			_sameDiagramCountAfterSwitch = -1;
			return;
		}
		newPoints.NormalizeBends();
		if (flag && (Worker == null || !Worker.IsBusy))
		{
			if (Worker == null)
			{
				_lockObject = new object();
				Worker = new BackgroundWorker();
				Worker.WorkerReportsProgress = false;
				Worker.WorkerSupportsCancellation = true;
				Worker.DoWork += BackGroundWorkersDoWork;
				Worker.ProgressChanged += Worker_ProgressChanged;
			}
			_sameDiagramCountAfterSwitch = -1;
			Worker.RunWorkerAsync();
		}
		else
		{
			if (Worker != null && Worker.IsBusy)
			{
				Worker.CancelAsync();
			}
			if (flag)
			{
				RoutedBendPoints.AddRange(list);
			}
			else
			{
				RoutedBendPoints.AddRange(newPoints);
			}
		}
	}

	private void Worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<System.Windows.Point>", Justification = "TODO")]
	private bool TuneAlgorithmToPreviousIteration(List<Point> newPoints, Point endPoint)
	{
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		if (EndWireSegment != null && !_endingWireSegmentChanged && newPoints.Count > 0)
		{
			Point val = newPoints.Last();
			if (WireJoint.JointEqual(val.X, endPoint.X) || WireJoint.JointEqual(val.Y, endPoint.Y))
			{
				bool flag = newPoints.Count == 0;
				if (!flag)
				{
					Point val2 = newPoints[newPoints.Count - 2];
					flag = WireJoint.JointEqual(val2.X, endPoint.X) || WireJoint.JointEqual(val2.Y, endPoint.Y);
				}
				if (flag)
				{
					newPoints.RemoveAt(newPoints.Count - 1);
				}
				newPoints.Add(endPoint);
			}
			else
			{
				RunAlgorithm(newPoints, null);
			}
			return true;
		}
		int num = 1;
		if (Purpose == WireRoutingPurpose.PreviewTryRetainPreviousRoute && newPoints.Count > 2)
		{
			num = newPoints.Count - 2;
			while (true)
			{
				Point val3 = newPoints[num];
				double x = val3.X;
				Point val4 = newPoints[num + 1];
				double num2 = Math.Abs(x - val4.X);
				Size gridSize = Options.GridSize;
				if (!(num2 <= gridSize.Width))
				{
					break;
				}
				Point val5 = newPoints[num];
				double y = val5.Y;
				Point val6 = newPoints[num + 1];
				double num3 = Math.Abs(y - val6.Y);
				Size gridSize2 = Options.GridSize;
				if (!(num3 <= gridSize2.Height) || num <= 1 || !_multipleDiagramRouteToBeFound)
				{
					break;
				}
				num--;
			}
		}
		_ = newPoints.Count;
		List<Point> list = new List<Point>(newPoints);
		List<Point> list2 = new List<Point>(newPoints);
		if (EndDirection.IsWireDirectionHorizontal())
		{
			bool flag2 = (EndDirection & WireRouteDirections.East) > WireRouteDirections.None;
			bool flag3 = (EndDirection & WireRouteDirections.West) > WireRouteDirections.None;
			if (!CalculateAdditionalPath(list, endPoint, num, horizontal: true) && (flag2 ^ flag3))
			{
				Point newEndPoint = new Point(flag2 ? (endPoint.X + 7.0) : (endPoint.X - 7.0), endPoint.Y);
				if (CalculateAdditionalPath(list, newEndPoint, num, horizontal: false))
				{
					list.Add(endPoint);
				}
			}
			else if (flag2 && flag3 && Options.SnapWiresToGrid && _multipleDiagramRouteToBeFound && Purpose != WireRoutingPurpose.PreviewTryRetainPreviousRoute)
			{
				new List<Point>();
				double x2 = endPoint.X;
				double y2 = endPoint.Y;
				Size gridSize3 = Options.GridSize;
				double num4 = Math.Floor(y2 / gridSize3.Height);
				Size gridSize4 = Options.GridSize;
				Point val7 = new Point(x2, num4 * gridSize4.Height);
				double x3 = endPoint.X;
				double y3 = endPoint.Y;
				Size gridSize5 = Options.GridSize;
				double num5 = Math.Ceiling(y3 / gridSize5.Height);
				Size gridSize6 = Options.GridSize;
				Point val8 = new Point(x3, num5 * gridSize6.Height);
				List<Point> list3 = new List<Point>(list);
				List<Point> list4 = new List<Point>(list);
				bool flag4 = true;
				if (val7 != endPoint && CalculateAdditionalPath(list3, val7, num, horizontal: true))
				{
					list3.Add(endPoint);
					Point val9 = list3[list3.Count - 3];
					double x4 = val9.X;
					Point val10 = list3[list3.Count - 2];
					double num6 = Math.Abs(x4 - val10.X);
					Size gridSize7 = Options.GridSize;
					flag4 = num6 > gridSize7.Width;
				}
				if (val8 != endPoint && CalculateAdditionalPath(list4, val8, num, horizontal: true))
				{
					list4.Add(endPoint);
					bool flag5 = flag4;
					Point val11 = list4[list4.Count - 3];
					double x5 = val11.X;
					Point val12 = list4[list4.Count - 2];
					double num7 = Math.Abs(x5 - val12.X);
					Size gridSize8 = Options.GridSize;
					flag4 = flag5 & (num7 > gridSize8.Width);
				}
				if (flag4)
				{
					list = ChooseBetterPath(list4, list3, endPoint, num);
				}
			}
		}
		if (EndDirection.IsWireDirectionVertical())
		{
			bool flag6 = (EndDirection & WireRouteDirections.North) > WireRouteDirections.None;
			bool flag7 = (EndDirection & WireRouteDirections.South) > WireRouteDirections.None;
			if (!CalculateAdditionalPath(list2, endPoint, num, horizontal: false) && (flag6 ^ flag7))
			{
				Point newEndPoint2 = new Point(endPoint.X, flag6 ? (endPoint.Y - 7.0) : (endPoint.Y + 7.0));
				if (CalculateAdditionalPath(list2, newEndPoint2, num, horizontal: true))
				{
					list2.Add(endPoint);
				}
			}
			else if (flag6 && flag7 && Options.SnapWiresToGrid && _multipleDiagramRouteToBeFound && Purpose != WireRoutingPurpose.PreviewTryRetainPreviousRoute)
			{
				new List<Point>();
				double x6 = endPoint.X;
				Size gridSize9 = Options.GridSize;
				double num8 = Math.Floor(x6 / gridSize9.Width);
				Size gridSize10 = Options.GridSize;
				Point val13 = new Point(num8 * gridSize10.Width, endPoint.Y);
				double x7 = endPoint.X;
				Size gridSize11 = Options.GridSize;
				double num9 = Math.Ceiling(x7 / gridSize11.Width);
				Size gridSize12 = Options.GridSize;
				Point val14 = new Point(num9 * gridSize12.Width, endPoint.Y);
				List<Point> list5 = new List<Point>(list2);
				List<Point> list6 = new List<Point>(list2);
				bool flag8 = true;
				if (val13 != endPoint && CalculateAdditionalPath(list5, val13, num, horizontal: false))
				{
					list5.Add(endPoint);
					Point val15 = list5[list5.Count - 3];
					double y4 = val15.Y;
					Point val16 = list5[list5.Count - 2];
					double num10 = Math.Abs(y4 - val16.Y);
					Size gridSize13 = Options.GridSize;
					flag8 = num10 > gridSize13.Width;
				}
				if (val14 != endPoint && CalculateAdditionalPath(list6, val14, num, horizontal: false))
				{
					list6.Add(endPoint);
					bool flag9 = flag8;
					Point val17 = list6[list6.Count - 3];
					double y5 = val17.Y;
					Point val18 = list6[list6.Count - 2];
					double num11 = Math.Abs(y5 - val18.Y);
					Size gridSize14 = Options.GridSize;
					flag8 = flag9 & (num11 > gridSize14.Width);
				}
				if (flag8)
				{
					list2 = ChooseBetterPath(list6, list5, endPoint, num);
				}
			}
		}
		newPoints.Clear();
		newPoints.AddRange(ChooseBetterPath(list, list2, endPoint, 0));
		return newPoints.Last() == endPoint;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private List<Point> ChooseBetterPath(List<Point> newPoints1, List<Point> newPoints2, Point endPoint, int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		if ((newPoints1.Last() != endPoint && newPoints2.Last() == endPoint) || (newPoints2.Last() == endPoint && newPoints1.Last() == endPoint && newPoints1.Count > newPoints2.Count))
		{
			return newPoints2;
		}
		if ((newPoints2.Last() != endPoint && newPoints1.Last() == endPoint) || (newPoints2.Last() != endPoint && newPoints1.Last() != endPoint) || (newPoints2.Last() == endPoint && newPoints1.Last() == endPoint && newPoints1.Count < newPoints2.Count))
		{
			return newPoints1;
		}
		double num = 0.0;
		double num2 = 0.0;
		for (int i = ((index == 0) ? 1 : index); i < newPoints1.Count; i++)
		{
			double num3 = num;
			Point val = newPoints1[i - 1];
			double x = val.X;
			Point val2 = newPoints1[i];
			double num4 = Math.Abs(x - val2.X);
			Point val3 = newPoints1[i - 1];
			double y = val3.Y;
			Point val4 = newPoints1[i];
			num = num3 + (num4 + Math.Abs(y - val4.Y));
			double num5 = num2;
			Point val5 = newPoints2[i - 1];
			double x2 = val5.X;
			Point val6 = newPoints2[i];
			double num6 = Math.Abs(x2 - val6.X);
			Point val7 = newPoints2[i - 1];
			double y2 = val7.Y;
			Point val8 = newPoints2[i];
			num2 = num5 + (num6 + Math.Abs(y2 - val8.Y));
		}
		if (num > num2)
		{
			return newPoints2;
		}
		return newPoints1;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private bool CalculateAdditionalPath(List<Point> newPoints, Point newEndPoint, int counter, bool horizontal)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		Point generatingPoint = RoutingAlgorithm.AdjustSeedPointOverlapWithObstacle(newEndPoint);
		RoutingLineSegment routingLineSegment = CreateRoutingLineSegment(generatingPoint, horizontal, newEndPoint, newEndPoint);
		for (int i = counter; i < newPoints.Count; i++)
		{
			Point lineStartPoint = newPoints[i - 1];
			Point lineEndPoint = newPoints[i];
			bool flag = lineStartPoint.Y == lineEndPoint.Y;
			if ((i == 1 && flag != StartDirection.IsWireDirectionHorizontal()) || horizontal == flag)
			{
				continue;
			}
			flag.OrderLinePoints(ref lineStartPoint, ref lineEndPoint);
			if ((horizontal && HighTowerHelper.Intersects(routingLineSegment.StartPoint, routingLineSegment.EndPoint, lineStartPoint, lineEndPoint)) || (!horizontal && HighTowerHelper.Intersects(lineStartPoint, lineEndPoint, routingLineSegment.StartPoint, routingLineSegment.EndPoint)))
			{
				Point val2;
				if (!horizontal)
				{
					Point generationPoint = routingLineSegment.GenerationPoint;
					double x = generationPoint.X;
					Point val = newPoints[i];
					val2 = new Point(x, val.Y);
				}
				else
				{
					Point val3 = newPoints[i];
					double x2 = val3.X;
					Point generationPoint2 = routingLineSegment.GenerationPoint;
					val2 = new Point(x2, generationPoint2.Y);
				}
				Point value = val2;
				newPoints.RemoveRange(i + 1, newPoints.Count - i - 1);
				newPoints[i] = value;
				if (newPoints[i] != routingLineSegment.GenerationPoint)
				{
					newPoints.Add(routingLineSegment.GenerationPoint);
				}
				if (routingLineSegment.GenerationPoint != newEndPoint)
				{
					newPoints.Add(newEndPoint);
				}
				break;
			}
			Point generatingPoint2 = new Point((lineStartPoint.X + lineEndPoint.X) / 2.0, (lineStartPoint.Y + lineEndPoint.Y) / 2.0);
			if (lineStartPoint.CoordinateDistanceBetweenPointsDoesNotExceedLength(lineEndPoint, 8.0))
			{
				if (i != 1 || ((flag.GetDirection(newPoints[0], newPoints[1]) & _originalStartDirection) == 0 && newPoints[0] != newPoints[1]))
				{
					continue;
				}
				generatingPoint2 = (((StartDirection & WireRouteDirections.East) > WireRouteDirections.None || (StartDirection & WireRouteDirections.South) > WireRouteDirections.None) ? lineEndPoint : lineStartPoint);
			}
			RoutingLineSegment routingLineSegment2 = CreateRoutingLineSegment(generatingPoint2, flag, newEndPoint, newEndPoint);
			if ((!horizontal || !HighTowerHelper.Intersects(routingLineSegment.StartPoint, routingLineSegment.EndPoint, routingLineSegment2.StartPoint, routingLineSegment2.EndPoint)) && (horizontal || !HighTowerHelper.Intersects(routingLineSegment2.StartPoint, routingLineSegment2.EndPoint, routingLineSegment.StartPoint, routingLineSegment.EndPoint)))
			{
				continue;
			}
			Point val5;
			if (!horizontal)
			{
				Point generationPoint3 = routingLineSegment.GenerationPoint;
				double x3 = generationPoint3.X;
				Point val4 = newPoints[i];
				val5 = new Point(x3, val4.Y);
			}
			else
			{
				Point val6 = newPoints[i];
				double x4 = val6.X;
				Point generationPoint4 = routingLineSegment.GenerationPoint;
				val5 = new Point(x4, generationPoint4.Y);
			}
			Point val7 = val5;
			RoutingLineSegment routingLineSegment3 = CreateRoutingLineSegment(val7, !horizontal, val7, val7);
			if (horizontal)
			{
				Point generationPoint5 = routingLineSegment2.GenerationPoint;
				double y = generationPoint5.Y;
				Point startPoint = routingLineSegment3.StartPoint;
				double y2 = startPoint.Y;
				Point endPoint = routingLineSegment3.EndPoint;
				if (!y.IsInBetween(y2, endPoint.Y))
				{
					continue;
				}
			}
			if (!horizontal)
			{
				Point generationPoint6 = routingLineSegment2.GenerationPoint;
				double x5 = generationPoint6.X;
				Point startPoint2 = routingLineSegment3.StartPoint;
				double x6 = startPoint2.X;
				Point endPoint2 = routingLineSegment3.EndPoint;
				if (!x5.IsInBetween(x6, endPoint2.X))
				{
					continue;
				}
			}
			newPoints.RemoveRange(i + 1, newPoints.Count - i - 1);
			newPoints[i] = val7;
			if (newPoints[i] != routingLineSegment.GenerationPoint)
			{
				newPoints.Add(routingLineSegment.GenerationPoint);
			}
			if (routingLineSegment.GenerationPoint != newEndPoint)
			{
				newPoints.Add(newEndPoint);
			}
			break;
		}
		return newPoints.Last() == newEndPoint;
	}

	internal RoutingLineSegment CreateRoutingLineSegment(Point generatingPoint, bool horizontal, Point checkStartPoint, Point checkEndPoint)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		RoutingLineSegment routingLineSegment = new RoutingLineSegment();
		routingLineSegment.ScoreData.Initialized = false;
		routingLineSegment.GenerationPoint = generatingPoint;
		routingLineSegment.GenerationLineIndex = -2;
		routingLineSegment.SelfList = LineListType.DestinationHorizontal;
		List<CrossingCoordinate> list = (routingLineSegment.ForwardCrossingsList = new List<CrossingCoordinate>());
		List<CrossingCoordinate> crossingsList = list;
		List<CrossingCoordinate> list3 = (routingLineSegment.BackCrossingsList = new List<CrossingCoordinate>());
		List<CrossingCoordinate> crossingsList2 = list3;
		int obstacleIndex = 0;
		int obstacleIndex2 = 0;
		if (horizontal)
		{
			routingLineSegment.StartPoint = RoutingAlgorithm.Obstacles.RayLeft(routingLineSegment.GenerationPoint, ref obstacleIndex, crossingsList2);
			if (obstacleIndex <= 0)
			{
				double x = checkStartPoint.X;
				Point startPoint = routingLineSegment.StartPoint;
				routingLineSegment.StartPoint = new Point(Math.Min(x, startPoint.X), generatingPoint.Y);
			}
			routingLineSegment.EndPoint = RoutingAlgorithm.Obstacles.RayRight(routingLineSegment.GenerationPoint, ref obstacleIndex2, crossingsList);
			if (obstacleIndex2 >= RoutingAlgorithm.Obstacles.LeftFaces.Count - 1)
			{
				double x2 = checkEndPoint.X;
				Point endPoint = routingLineSegment.EndPoint;
				routingLineSegment.EndPoint = new Point(Math.Max(x2, endPoint.X), generatingPoint.Y);
			}
			routingLineSegment.SelfList = LineListType.DestinationHorizontal;
		}
		else
		{
			routingLineSegment.StartPoint = RoutingAlgorithm.Obstacles.RayUp(routingLineSegment.GenerationPoint, ref obstacleIndex, crossingsList2);
			if (obstacleIndex <= 0)
			{
				double x3 = generatingPoint.X;
				double y = checkStartPoint.Y;
				Point startPoint2 = routingLineSegment.StartPoint;
				routingLineSegment.StartPoint = new Point(x3, Math.Min(y, startPoint2.Y));
			}
			routingLineSegment.EndPoint = RoutingAlgorithm.Obstacles.RayDown(routingLineSegment.GenerationPoint, ref obstacleIndex2, crossingsList);
			if (obstacleIndex2 >= RoutingAlgorithm.Obstacles.TopFaces.Count - 1)
			{
				double x4 = generatingPoint.X;
				double y2 = checkEndPoint.Y;
				Point endPoint2 = routingLineSegment.EndPoint;
				routingLineSegment.EndPoint = new Point(x4, Math.Max(y2, endPoint2.Y));
			}
			routingLineSegment.SelfList = LineListType.DestinationVertical;
		}
		return routingLineSegment;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private bool IsRandomCall()
	{
		return LastRoutedTime.ElapsedMilliseconds() > 200;
	}

	private void ConnectToEndPointFromPreviousIterationPath(List<Point> newPoints, Point newEndPoint)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		Point val = newPoints[newPoints.Count - 1];
		Point val2 = newPoints[newPoints.Count - 2];
		RayDirection rayType = val.GetRayType(val2);
		bool flag = rayType.NeedsToBeExtended(val, newEndPoint) || rayType.NeedsToBeExtended(val2, newEndPoint);
		newPoints.RemoveAt(newPoints.Count - 1);
		if (flag && rayType != RayDirection.Invalid)
		{
			Point item = default;
			if (rayType == RayDirection.Left || rayType == RayDirection.Right)
			{
				item.Y = val2.Y;
				item.X = newEndPoint.X;
			}
			else
			{
				item.Y = newEndPoint.Y;
				item.X = val2.X;
			}
			newPoints.Add(item);
			newPoints.Add(newEndPoint);
		}
		else
		{
			DrawL(newPoints, val2, newEndPoint, firstSegmentHorizontal: false);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void DrawL(List<Point> newPoints, Point startPoint, Point endPoint, bool firstSegmentHorizontal)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (newPoints.Count == 0 || newPoints.Last() != startPoint)
		{
			newPoints.Add(startPoint);
		}
		Point val = (firstSegmentHorizontal ? new Point(endPoint.X, startPoint.Y) : new Point(startPoint.X, endPoint.Y));
		if (newPoints.Last() != val)
		{
			newPoints.Add(val);
		}
		if (newPoints.Last() != endPoint)
		{
			newPoints.Add(endPoint);
		}
	}

	private void BackGroundWorkersDoWork(object sender, DoWorkEventArgs e)
	{
		BackgroundWorker worker = sender as BackgroundWorker;
		BackGroundWorkerEventArgs = e;
		BackGroundWorkerThread = Thread.CurrentThread;
		lock (_lockObject)
		{
			RunAlgorithm(RoutedBendPoints, worker);
		}
	}

	private void WaitForWorkerToFinish(BackgroundWorker Worker)
	{
		if (Worker != null)
		{
			lock (_lockObject)
			{
			}
		}
	}

	internal List<Rect> GetLastRoutedSegmentRects(double cushion)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (_lastRoutedSegmentRects != null)
		{
			return _lastRoutedSegmentRects;
		}
		_lastRoutedSegmentRects = new List<Rect>();
		for (int i = 1; i < LastRoutedBendPoints.Count; i++)
		{
			Point val = LastRoutedBendPoints[i - 1];
			double x = val.X;
			Point val2 = LastRoutedBendPoints[i];
			double num = Math.Min(x, val2.X) - cushion;
			Point val3 = LastRoutedBendPoints[i - 1];
			double x2 = val3.X;
			Point val4 = LastRoutedBendPoints[i];
			double num2 = Math.Max(x2, val4.X) + cushion;
			Point val5 = LastRoutedBendPoints[i - 1];
			double y = val5.Y;
			Point val6 = LastRoutedBendPoints[i];
			double num3 = Math.Min(y, val6.Y) - cushion;
			Point val7 = LastRoutedBendPoints[i - 1];
			double y2 = val7.Y;
			Point val8 = LastRoutedBendPoints[i];
			double num4 = Math.Max(y2, val8.Y) + cushion;
			_lastRoutedSegmentRects.Add(new Rect(num, num3, num2 - num, num4 - num3));
		}
		return _lastRoutedSegmentRects;
	}

	private void ValidateDiagram(ref Point offsetDiagram, ref Diagram diagram, Terminal terminal, ref Point point)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (terminal != null)
		{
			diagram = terminal.Diagram;
			WireableTerminal wireableTerminal = terminal as WireableTerminal;
			if (wireableTerminal == null)
			{
				wireableTerminal = (terminal as WireTerminal).ConnectedWireableTerminal;
			}
			point = wireableTerminal.HotspotDiagramPoint.TransformTo(diagram.RootDiagram).Point;
		}
		Diagram diagram2 = diagram;
		offsetDiagram = diagram.TransformPoint(offsetDiagram, diagram.RootDiagram);
		if (RecalculateDiagram(ref diagram2, point))
		{
			diagram = diagram2;
			offsetDiagram = diagram.TransformPoint(default, diagram.RootDiagram);
		}
		if (diagram != diagram.RootDiagram)
		{
			Point val = new Point(point.X - offsetDiagram.X, point.Y - offsetDiagram.Y);
			val.X += offsetDiagram.X;
			val.Y += offsetDiagram.Y;
			point = val;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool RecalculateDiagram(ref Diagram diagram, Point point)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Diagram diagram2 = diagram.RootDiagram.PointToVisibleDiagram(point);
		if (diagram != diagram2)
		{
			if (diagram2.IsAncestorOf(diagram))
			{
				Structure structure = diagram.Parent as Structure;
				Diagram diagram3 = structure.Diagram;
				Point val = diagram.RootDiagram.TransformPoint(point, diagram3);
				Rect bounds = structure.Bounds;
				if (!bounds.Contains(val))
				{
					diagram = diagram2;
					return true;
				}
			}
			else if (diagram2.IsDescendantOf(diagram))
			{
				diagram = diagram2;
				return true;
			}
		}
		return false;
	}
}
