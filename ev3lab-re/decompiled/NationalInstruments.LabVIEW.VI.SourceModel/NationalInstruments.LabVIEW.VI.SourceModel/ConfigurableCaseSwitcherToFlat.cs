using System;
using System.Linq;
using System.Windows;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableCaseSwitcherToFlat : ConfigurableCaseSwitcher
{
	protected override double Shift => -8.0;

	public ConfigurableCaseSwitcherToFlat(PairedConfigurableMethodCall oldPairedMethodCall)
		: base(oldPairedMethodCall)
	{
	}

	protected override ConfigurableCaseStructure InstantiateNewCaseStructure()
	{
		return new ConfigurableFlatCaseStructure();
	}

	protected override void ComputeVerticalSizingInformation()
	{
		NewDiagramHeight = NewDiagrams.Select((ConfigurableCaseDiagram t) => t.Height).Max();
		NewDiagramHeight = Math.Max(NewDiagramHeight, 35.0);
		NewDiagramHeight = Math.Max(NewDiagramHeight, 35.0);
	}

	protected override double ComputeDesiredNewCaseStructureHeight()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Thickness outerBorderThickness = NewCaseStructure.OuterBorderThickness;
		double top = outerBorderThickness.Top;
		Thickness outerBorderThickness2 = NewCaseStructure.OuterBorderThickness;
		return top + outerBorderThickness2.Bottom + NewDiagramHeight * (double)NewDiagrams.Count() + NewCaseStructure.InnerBorderThickness * (double)(NewDiagrams.Count() - 1);
	}

	protected override void ShiftDiagramContentsVerticallyIfNecessary(ConfigurableCaseDiagram newDiagram)
	{
	}

	protected override void PositionNewCaseStructureVertically()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		double newDiagramHeight = NewDiagramHeight;
		Thickness outerBorderThickness = NewCaseStructure.OuterBorderThickness;
		double num = newDiagramHeight + outerBorderThickness.Top + (double)(Convert.ToInt32(NewCaseStructure.InnerBorderThickness) / 2);
		ConfigurableCaseStructure newCaseStructure = NewCaseStructure;
		Point val = NewPairedMethodCall.SequenceInTerminal.TransformActualHotspot(ContainingDiagram);
		newCaseStructure.Top = val.Y - num;
	}
}
