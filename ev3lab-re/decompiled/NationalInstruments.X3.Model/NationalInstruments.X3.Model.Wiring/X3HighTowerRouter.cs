using System;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.WireRouting.HighTowerRouting;

namespace NationalInstruments.X3.Model.Wiring;

public class X3HighTowerRouter : HightowerRouter, IWireAutoRouter
{
	internal bool TopBottomWiring;

	private int _visualPlugOffset = 25;

	public X3HighTowerRouter()
	{
		ModifyOptionsDuringCreation();
	}

	private void ModifyOptionsDuringCreation()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		Options.BlockHorizontalCushion = 3;
		Options.BlockVerticalCushion = 3;
		Options.WireHorizontalCushion = 4;
		Options.WireVerticalCushion = 4;
		Options.OuterBoundsCushion = 30;
		Options.PreferMiddlePath = true;
		Options.Optimizations = false;
		Options.UseBackgroundWorker = false;
		Options.FollowUserDirection = false;
		Options.ForceFirstSegmentToStartDirection = true;
		Options.ForceLastSegmentToEndDirection = true;
		Options.ProvideSpaceForUnconnectedTerminals = false;
		Options.ConsiderJointPointsAsEndSeedPoints = false;
		Options.ConsiderJointPointsAsStartSeedPoints = false;
		HighTowerOptions options = Options;
		Size gridSize = Options.GridSize;
		options.WhiskerDistanceY = GetWhiskerDistacnce(gridSize.Height, Options.BlockVerticalCushion);
	}

	public new void InitializeRouter(Wire wire, WireSegment endingWireSegment, Point startPoint, Terminal startTerminal, Diagram startDiagram, WireRouteDirections startDirection, Point endPoint, Terminal endTerminal, Diagram endDiagram, WireRouteDirections endDirection, IWiringBehavior wiringBehaviour, bool forceRoute, WireRoutingPurpose purpose, WireRouteDirections userDirection, bool isBranchingOperation)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		ModifyOptionsDuringEachPreviewCall(startTerminal, endTerminal);
		endDirection = GetEndDirection(startTerminal, startPoint, endPoint);
		base.InitializeRouter(wire, endingWireSegment, startPoint, startTerminal, startDiagram, startDirection, endPoint, endTerminal, endDiagram, endDirection, wiringBehaviour, forceRoute, purpose, userDirection, isBranchingOperation);
		Options.ConsiderJointPointsAsStartSeedPoints = false;
		Options.ConsiderJointPointsAsEndSeedPoints = false;
		HighTowerOptions options = Options;
		Size gridSize = Options.GridSize;
		options.WhiskerDistanceY = GetWhiskerDistacnce(gridSize.Height, Options.BlockVerticalCushion);
	}

	private double GetWhiskerDistacnce(double gridSize, int cushion)
	{
		return Math.Ceiling((double)cushion / gridSize) * gridSize * 2.0;
	}

	private void ModifyOptionsDuringEachPreviewCall(Terminal startTerminal, Terminal endTerminal)
	{
		if (!Options.Optimizations)
		{
			WireableTerminal wireableTerminal = startTerminal as WireableTerminal;
			TopBottomWiring = wireableTerminal.Side == TerminalSide.Top || wireableTerminal.Side == TerminalSide.Bottom;
			Options.PreferMiddlePath = !TopBottomWiring;
		}
	}

	public override void ResetToDefaults(HighTowerOptions Options)
	{
		base.ResetToDefaults(Options);
		ModifyOptionsDuringCreation();
	}

	private WireRouteDirections GetEndDirection(Terminal startTerminal, Point startPoint, Point endPoint)
	{
		WireRouteDirections wireRouteDirections = WireRouteDirections.None;
		wireRouteDirections = GetEndDirectionBasedOnStartTerminal(startTerminal as WireableTerminal);
		if (TopBottomWiring)
		{
			if (startPoint.Y < endPoint.Y)
			{
				wireRouteDirections = WireRouteDirections.Horizontal;
				Options.PreferMiddlePath = true;
				return wireRouteDirections;
			}
		}
		else if (startPoint.X > endPoint.X)
		{
			return WireRouteDirections.Vertical;
		}
		return wireRouteDirections;
	}

	private WireRouteDirections GetEndDirectionBasedOnStartTerminal(WireableTerminal wireableTerminal)
	{
		WireRouteDirections result = WireRouteDirections.None;
		switch (wireableTerminal.Side)
		{
		case TerminalSide.Left:
			result = WireRouteDirections.East;
			break;
		case TerminalSide.Right:
			result = WireRouteDirections.West;
			break;
		case TerminalSide.Top:
			result = WireRouteDirections.North;
			break;
		case TerminalSide.Bottom:
			result = WireRouteDirections.South;
			break;
		}
		return result;
	}

	private WireRouteDirections GetOppositeDirection(WireRouteDirections startDirection)
	{
		WireRouteDirections result = WireRouteDirections.None;
		switch (startDirection)
		{
		case WireRouteDirections.North:
			result = WireRouteDirections.South;
			break;
		case WireRouteDirections.South:
			result = WireRouteDirections.North;
			break;
		case WireRouteDirections.East:
			result = WireRouteDirections.West;
			break;
		case WireRouteDirections.West:
			result = WireRouteDirections.East;
			break;
		case WireRouteDirections.Horizontal:
			result = WireRouteDirections.Vertical;
			break;
		case WireRouteDirections.Vertical:
			result = WireRouteDirections.Horizontal;
			break;
		}
		return result;
	}

	protected override void ForceStartAndEndPointsOnDirections(ref Point startPoint, ref Point endPoint, WireRouteDirections startDirection, WireRouteDirections endDirection)
	{
		if (EndTerminal == null)
		{
			if (TopBottomWiring)
			{
				endPoint.Y += (double)_visualPlugOffset;
			}
			else
			{
				endPoint.X -= (double)_visualPlugOffset;
			}
		}
		base.ForceStartAndEndPointsOnDirections(ref startPoint, ref endPoint, startDirection, endDirection);
	}
}
