using System;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableCaseSwitcherToTabbed : ConfigurableCaseSwitcher
{
	private double MaxSpaceAboveSequenceHotspot { get; set; }

	private double MaxSpaceBelowSequenceHotspot { get; set; }

	protected override double Shift => 8.0;

	public ConfigurableCaseSwitcherToTabbed(PairedConfigurableMethodCall oldPairedMethodCall)
		: base(oldPairedMethodCall)
	{
	}

	protected override ConfigurableCaseStructure InstantiateNewCaseStructure()
	{
		return new ConfigurableCaseStructure();
	}

	protected override void RemoveBorderNodesFromOldCaseStructure()
	{
		OldCaseStructure.BorderNodes.Any();
	}

	protected override void ComputeVerticalSizingInformation()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Point actualHotspot = NewPairedMethodCall.SequenceInTerminal.ActualHotspot;
		double num = actualHotspot.Y + 35.0;
		Thickness outerBorderThickness = NewCaseStructure.OuterBorderThickness;
		MaxSpaceAboveSequenceHotspot = num - outerBorderThickness.Top;
		double height = NewPairedMethodCall.Height;
		Point actualHotspot2 = NewPairedMethodCall.SequenceInTerminal.ActualHotspot;
		double num2 = height - actualHotspot2.Y + 35.0;
		Thickness outerBorderThickness2 = NewCaseStructure.OuterBorderThickness;
		MaxSpaceBelowSequenceHotspot = num2 - outerBorderThickness2.Bottom;
		foreach (ConfigurableCaseDiagram newDiagram in NewDiagrams)
		{
			Point val = newDiagram.LeftSequenceNode.SequenceTerminal.TransformActualHotspot(newDiagram);
			double y = val.Y;
			MaxSpaceAboveSequenceHotspot = Math.Max(MaxSpaceAboveSequenceHotspot, y);
			MaxSpaceBelowSequenceHotspot = Math.Max(MaxSpaceBelowSequenceHotspot, newDiagram.Height - y);
		}
		NewDiagramHeight = MaxSpaceAboveSequenceHotspot + MaxSpaceBelowSequenceHotspot;
	}

	protected override double ComputeDesiredNewCaseStructureHeight()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		double newDiagramHeight = NewDiagramHeight;
		Thickness outerBorderThickness = NewCaseStructure.OuterBorderThickness;
		double num = newDiagramHeight + outerBorderThickness.Top;
		Thickness outerBorderThickness2 = NewCaseStructure.OuterBorderThickness;
		return num + outerBorderThickness2.Bottom;
	}

	protected override void ShiftDiagramContentsVerticallyIfNecessary(ConfigurableCaseDiagram newDiagram)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Point val = newDiagram.LeftSequenceNode.SequenceTerminal.TransformActualHotspot(newDiagram);
		double y = val.Y;
		double num = MaxSpaceAboveSequenceHotspot - y;
		foreach (Node node in newDiagram.Nodes)
		{
			node.Top += num;
		}
		foreach (Wire wire in newDiagram.Wires)
		{
			wire.OffsetJoints(0.0, num);
		}
	}

	protected override void PositionNewCaseStructureVertically()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ConfigurableCaseStructure newCaseStructure = NewCaseStructure;
		Point val = NewPairedMethodCall.SequenceInTerminal.TransformActualHotspot(ContainingDiagram);
		double num = val.Y - MaxSpaceAboveSequenceHotspot;
		Thickness outerBorderThickness = NewCaseStructure.OuterBorderThickness;
		newCaseStructure.Top = num - outerBorderThickness.Top;
	}
}
