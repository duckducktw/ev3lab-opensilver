using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableCaseDiagram : CaseDiagram
{
	public const double RightPaddingFlatCase = 1.0;

	public const double RightPaddingTabCase = 9.0;

	private const double LeftPadding = 0.0;

	private const double BuiltInBufferFromTop = 65.0;

	private const double BuiltInBufferFromBottom = 65.0;

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public SequenceNode LeftSequenceNode => (SequenceNode)Children.Where((Element t) => t is SequenceNode && ((SequenceNode)t).Direction == Direction.Output).FirstOrDefault();

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public SequenceNode RightSequenceNode => (SequenceNode)Children.Where((Element t) => t is SequenceNode && ((SequenceNode)t).Direction == Direction.Input).FirstOrDefault();

	public double DiagramWidthBasedOnLoopWidth
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			double width = Structure.Width;
			Thickness outerBorderThickness = Structure.OuterBorderThickness;
			double num = width - outerBorderThickness.Left;
			Thickness outerBorderThickness2 = Structure.OuterBorderThickness;
			return num - outerBorderThickness2.Right;
		}
	}

	public double RightPadding
	{
		get
		{
			if (Structure is ConfigurableFlatCaseStructure)
			{
				return 1.0;
			}
			return 9.0;
		}
	}

	public ConfigurableCaseStructure ConfigurableCaseStructure => Structure as ConfigurableCaseStructure;

	public ConfigurableCaseDiagram()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		MinimumSize = new Size(100.0, 160.0);
		Size minimumSize = MinimumSize;
		Width = minimumSize.Width;
		Size minimumSize2 = MinimumSize;
		Height = minimumSize2.Height;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public void CreateSequenceNodes()
	{
		if (LeftSequenceNode != null || RightSequenceNode != null)
		{
			throw new InvalidOperationException();
		}
		Children.Add(new SequenceNode(Direction.Output));
		Children.Add(new SequenceNode(Direction.Input));
	}

	public SequenceNode GetSequenceNode(Direction direction)
	{
		if (direction == Direction.Input)
		{
			return RightSequenceNode;
		}
		return LeftSequenceNode;
	}

	public void SnapSequenceNodesToCenter()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (LeftSequenceNode != null)
		{
			SequenceNode leftSequenceNode = LeftSequenceNode;
			double top = leftSequenceNode.Top;
			double num = Height / 2.0;
			Point point = LeftSequenceNode.SequenceTerminal.HotspotDiagramPoint.Point;
			leftSequenceNode.Top = top + Math.Round(num - point.Y);
		}
		if (RightSequenceNode != null)
		{
			SequenceNode rightSequenceNode = RightSequenceNode;
			double top2 = rightSequenceNode.Top;
			double num2 = Height / 2.0;
			Point point2 = RightSequenceNode.SequenceTerminal.HotspotDiagramPoint.Point;
			rightSequenceNode.Top = top2 + Math.Round(num2 - point2.Y);
		}
	}

	public void SnapBuiltInsToSides()
	{
		if (RightSequenceNode != null)
		{
			RightSequenceNode.Left = DiagramWidthBasedOnLoopWidth - RightSequenceNode.Width - RightPadding;
			KeepAwayFromTopAndBottom(RightSequenceNode);
		}
		if (LeftSequenceNode != null)
		{
			LeftSequenceNode.Left = 0.0;
			KeepAwayFromTopAndBottom(LeftSequenceNode);
		}
	}

	private void KeepAwayFromTopAndBottom(SequenceNode sequenceNode)
	{
		SetTopKeepingAwayFromTopAndBottom(sequenceNode, sequenceNode.Top);
	}

	private void SetTopKeepingAwayFromTopAndBottom(SequenceNode sequenceNode, double newTop)
	{
		newTop = Math.Max(newTop, 65.0);
		newTop = Math.Min(newTop, Height - sequenceNode.Height - 65.0);
		sequenceNode.Top = newTop;
	}

	public void SnapSidesToBuiltIns()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		double num = LeftSequenceNode.Left - 0.0;
		Rect bounds = RightSequenceNode.Bounds;
		double num2 = bounds.Right - DiagramWidthBasedOnLoopWidth + RightPadding;
		Structure.Left += num;
		CaseStructure structure = Structure;
		double width = structure.Width;
		double val = num - num2;
		double width2 = Width;
		Size minimumSize = MinimumSize;
		structure.Width = width - Math.Min(val, width2 - minimumSize.Width);
		SnapBuiltInsToSides();
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InLine", Justification = "TODO")]
	public void KeepSequenceTerminalsInLine()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (LeftSequenceNode != null && RightSequenceNode != null)
		{
			NodeTerminal masterSequenceTerminal = ConfigurableCaseStructure.GetMasterSequenceTerminal(LeftSequenceNode);
			if (masterSequenceTerminal != null)
			{
				Point val = masterSequenceTerminal.Node.TransformPoint(masterSequenceTerminal.ActualHotspot, this);
				double y = val.Y;
				SequenceNode leftSequenceNode = LeftSequenceNode;
				double num = LeftSequenceNode.Top + y;
				Point point = LeftSequenceNode.SequenceTerminal.HotspotDiagramPoint.Point;
				SetTopKeepingAwayFromTopAndBottom(leftSequenceNode, num - point.Y);
				SequenceNode rightSequenceNode = RightSequenceNode;
				double num2 = RightSequenceNode.Top + y;
				Point point2 = RightSequenceNode.SequenceTerminal.HotspotDiagramPoint.Point;
				SetTopKeepingAwayFromTopAndBottom(rightSequenceNode, num2 - point2.Y);
			}
		}
	}
}
