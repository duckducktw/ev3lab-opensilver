using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.WireRouting.HighTowerRouting;

public class HighTowerOptions
{
	public int BlockHorizontalCushion { get; set; }

	public int BlockVerticalCushion { get; set; }

	public int WireHorizontalCushion { get; set; }

	public int WireVerticalCushion { get; set; }

	public int OuterBoundsCushion { get; set; }

	public int AlternateSeedPointPenalty { get; set; }

	public int BendCost { get; set; }

	public int CrossingCost { get; set; }

	public int MaxTimeToRun { get; set; }

	public int MaxExtrapolationCount { get; set; }

	public Size GridSize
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

	public bool SnapTunnelsToGrid { get; set; }

	public bool SnapWiresToGrid { get; set; }

	public bool PreferMiddlePath { get; set; }

	public bool FollowUserDirection { get; set; }

	public bool Optimizations { get; set; }

	public bool ConsiderJointPointsAsStartSeedPoints { get; set; }

	public bool ConsiderJointPointsAsEndSeedPoints { get; set; }

	public bool ForceFirstSegmentToStartDirection { get; set; }

	public bool ForceLastSegmentToEndDirection { get; set; }

	public int MaxNumberOfRoutesToBeFound { get; set; }

	public bool UseBackgroundWorker { get; set; }

	public bool PreventWireOverlap { get; set; }

	public bool ProvideSpaceForUnconnectedTerminals { get; set; }

	public double WhiskerDistanceX { get; set; }

	public double WhiskerDistanceY { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal int TranslucentObjectCrossingCost { get; set; }

	internal double HorizontalBackEdgePenalty { get; set; }

	internal double VerticalBackEdgePenalty { get; set; }

	internal int MaxNumberOfBendsDuringMerge { get; set; }

	internal int MaxNumberOfBendsDuringBranching { get; set; }

	internal double LastBendAffinityCushion { get; set; }

	internal int MaxTunnelEscapePoints { get; set; }

	internal bool AlgorithmWorksBackwards { get; set; }

	internal bool WaitTillWorkerThreadCompletes { get; set; }

	public HighTowerOptions()
	{
		InitializeToDefaults();
	}

	private void InitializeToDefaults()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		BlockHorizontalCushion = 3;
		BlockVerticalCushion = 3;
		WireHorizontalCushion = 2;
		WireVerticalCushion = 2;
		OuterBoundsCushion = 25;
		MaxTimeToRun = 200;
		MaxExtrapolationCount = 4;
		GridSize = new Size(7.0, 7.0);
		SnapWiresToGrid = false;
		SnapTunnelsToGrid = false;
		AlternateSeedPointPenalty = 0;
		BendCost = 90;
		CrossingCost = 3;
		TranslucentObjectCrossingCost = 15;
		HorizontalBackEdgePenalty = 10.0;
		VerticalBackEdgePenalty = 2.0;
		MaxNumberOfBendsDuringMerge = 3;
		MaxNumberOfBendsDuringBranching = 3;
		Size gridSize = GridSize;
		double val = gridSize.Width * 4.0;
		Size gridSize2 = GridSize;
		LastBendAffinityCushion = Math.Min(val, gridSize2.Height * 4.0);
		MaxTunnelEscapePoints = 1;
		MaxNumberOfRoutesToBeFound = 50;
		Optimizations = true;
		UseBackgroundWorker = true;
		FollowUserDirection = true;
		ConsiderJointPointsAsEndSeedPoints = true;
		ConsiderJointPointsAsEndSeedPoints = true;
		ForceFirstSegmentToStartDirection = false;
		ForceLastSegmentToEndDirection = false;
		WaitTillWorkerThreadCompletes = false;
		PreventWireOverlap = true;
		ProvideSpaceForUnconnectedTerminals = true;
	}
}
