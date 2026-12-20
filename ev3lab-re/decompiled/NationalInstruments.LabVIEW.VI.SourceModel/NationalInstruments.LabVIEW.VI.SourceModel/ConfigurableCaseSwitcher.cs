using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public abstract class ConfigurableCaseSwitcher
{
	protected Diagram ContainingDiagram { get; private set; }

	protected PairedConfigurableMethodCall OldPairedMethodCall { get; private set; }

	protected ConfigurableCaseStructure OldCaseStructure { get; private set; }

	protected IEnumerable<ConfigurableCaseDiagram> OldDiagrams { get; private set; }

	protected PairedConfigurableMethodCall NewPairedMethodCall { get; private set; }

	protected ConfigurableCaseStructure NewCaseStructure { get; private set; }

	protected IEnumerable<ConfigurableCaseDiagram> NewDiagrams { get; private set; }

	protected double NewDiagramWidth { get; private set; }

	protected double NewDiagramHeight { get; set; }

	protected abstract double Shift { get; }

	protected ConfigurableCaseSwitcher(PairedConfigurableMethodCall oldPairedMethodCall)
	{
		OldPairedMethodCall = oldPairedMethodCall;
		ContainingDiagram = OldPairedMethodCall.Diagram;
		OldCaseStructure = OldPairedMethodCall.PairedStructure;
		OldDiagrams = OldCaseStructure.NestedDiagrams.Cast<ConfigurableCaseDiagram>();
	}

	protected virtual void RemoveBorderNodesFromOldCaseStructure()
	{
		List<BorderNode> list = OldCaseStructure.BorderNodes.ToList();
		foreach (BorderNode item in list)
		{
			item.Delete();
		}
	}

	protected abstract ConfigurableCaseStructure InstantiateNewCaseStructure();

	private void CreateNewStuff()
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		List<ConfigurableCaseDiagram> list = new List<ConfigurableCaseDiagram>();
		foreach (NestedDiagram nestedDiagram in OldCaseStructure.NestedDiagrams)
		{
			ConfigurableCaseDiagram item = (ConfigurableCaseDiagram)nestedDiagram.Clone().Element;
			list.Add(item);
		}
		NewDiagrams = list;
		NewPairedMethodCall = OldPairedMethodCall.Clone().Element as PairedConfigurableMethodCall;
		NewPairedMethodCall.Top = OldPairedMethodCall.Top;
		NewPairedMethodCall.Left = OldPairedMethodCall.Left;
		NewCaseStructure = InstantiateNewCaseStructure();
		NewCaseStructure.SequenceOutTerminal = new NodeTerminal(Direction.Output, X3SequenceWireDataType.DataType, "SequenceOut", new TerminalGeometry(new Rect(0.0, 0.0, 14.0, 14.0), new Point(1.0, 0.5)));
		NewCaseStructure.Terminals.Add(NewCaseStructure.SequenceOutTerminal);
		NewCaseStructure.PairedConfigurableMethodCall = NewPairedMethodCall;
		NewPairedMethodCall.PairedStructure = NewCaseStructure;
		NewCaseStructure.SnapSideToPairedNode();
		NewCaseStructure.SelectorType = OldCaseStructure.SelectorType;
		NewCaseStructure.NestedDiagrams.AddRange(NewDiagrams);
		foreach (KeyValuePair<ConfigurableCaseDiagram, ConfigurableCaseDiagram> item2 in OldDiagrams.Zip(NewDiagrams))
		{
			ConfigurableCaseDiagram key = item2.Key;
			ConfigurableCaseDiagram value = item2.Value;
			value.Pattern = key.Pattern;
			if (key.IsDefault)
			{
				NewCaseStructure.DefaultCase = value;
			}
		}
		ContainingDiagram.Children.Add(NewCaseStructure);
		ContainingDiagram.Children.Add(NewPairedMethodCall);
	}

	protected abstract void ComputeVerticalSizingInformation();

	private void ComputeSizingInformation()
	{
		ComputeVerticalSizingInformation();
		NewDiagramWidth = NewDiagrams.Select((ConfigurableCaseDiagram t) => t.Width).Max() + Shift;
	}

	protected abstract double ComputeDesiredNewCaseStructureHeight();

	protected abstract void ShiftDiagramContentsVerticallyIfNecessary(ConfigurableCaseDiagram newDiagram);

	private void SizeNewStuff()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ConfigurableCaseStructure newCaseStructure = NewCaseStructure;
		double width = NewCaseStructure.Width;
		double newDiagramWidth = NewDiagramWidth;
		Thickness outerBorderThickness = NewCaseStructure.OuterBorderThickness;
		double num = newDiagramWidth + outerBorderThickness.Left;
		Thickness outerBorderThickness2 = NewCaseStructure.OuterBorderThickness;
		newCaseStructure.Width = Math.Max(width, num + outerBorderThickness2.Right);
		NewCaseStructure.Height = Math.Max(NewCaseStructure.Height, ComputeDesiredNewCaseStructureHeight());
		foreach (KeyValuePair<ConfigurableCaseDiagram, ConfigurableCaseDiagram> item in OldDiagrams.Zip(NewDiagrams))
		{
			_ = item.Key;
			ConfigurableCaseDiagram value = item.Value;
			value.Height = NewDiagramHeight;
			value.Width = NewDiagramWidth;
			ShiftDiagramContentsVerticallyIfNecessary(value);
		}
	}

	protected abstract void PositionNewCaseStructureVertically();

	private void PositionNewStuffVertically()
	{
		PositionNewCaseStructureVertically();
		NewCaseStructure.KeepSequenceTerminalsInLineCore();
	}

	private void TransferWiresFromOldToNew()
	{
		IEnumerable<NodeTerminal> enumerable = (from t in OldPairedMethodCall.Terminals.Concat(OldCaseStructure.Terminals)
			where t.Connected && t is NodeTerminal
			select t).Cast<NodeTerminal>();
		Dictionary<Node, Node> dictionary = new Dictionary<Node, Node>();
		dictionary.Add(OldPairedMethodCall, NewPairedMethodCall);
		dictionary.Add(OldPairedMethodCall.PairedStructure, NewCaseStructure);
		foreach (NodeTerminal terminal in enumerable)
		{
			Node node = dictionary[terminal.Node];
			IParentChildCollection<Terminal> terminals = node.Terminals;
			Func<Terminal, bool> predicate = (Terminal t) => t.Identifier == terminal.Identifier;
			Terminal terminal2 = terminals.Where(predicate).Single();
			WireTerminal connectedWireTerminal = terminal.ConnectedWireTerminal;
			terminal2.ConnectedTerminal = connectedWireTerminal;
		}
	}

	private void DeleteOldStuff()
	{
		OldCaseStructure.Delete();
		OldPairedMethodCall.Delete();
	}

	public PairedConfigurableMethodCall DoSwitch()
	{
		RemoveBorderNodesFromOldCaseStructure();
		CreateNewStuff();
		ComputeSizingInformation();
		SizeNewStuff();
		PositionNewStuffVertically();
		TransferWiresFromOldToNew();
		DeleteOldStuff();
		return NewPairedMethodCall;
	}
}
