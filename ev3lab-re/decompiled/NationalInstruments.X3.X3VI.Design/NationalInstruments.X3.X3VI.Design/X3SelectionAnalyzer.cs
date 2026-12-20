using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Model.Wiring;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design;

public class X3SelectionAnalyzer
{
	[Import]
	public ICompositionHost Host { get; set; }

	private IUserInterface UserInterface => Host.CompositionContainer.GetExportedValue<IUserInterface>();

	private DesignerEditControl ActiveDesigner
	{
		get
		{
			if (UserInterface != null && UserInterface.ActiveDocumentEditor != null)
			{
				return UserInterface.ActiveDocumentEditor.Designer;
			}
			return null;
		}
	}

	protected X3SelectionTool SelectionTool => NationalInstruments.SourceModel.Designer.SelectionTool.GetSelectionTool((DependencyObject)(object)ActiveDesigner) as X3SelectionTool;

	public bool VerifySelectionIsNonEmpty()
	{
		if (SelectionTool == null)
		{
			return false;
		}
		if (SelectionTool.SelectedElements.Count() == 0)
		{
			return false;
		}
		if (SelectionTool.SelectedElements.OfType<Wire>().Count() == SelectionTool.SelectedElements.Count())
		{
			return false;
		}
		return true;
	}

	public bool VerifyNoStartBlock()
	{
		return !SelectionTool.SelectedElements.Where((Element a) => a is StartBlock).Any();
	}

	public bool VerifyNoMegaAccessor()
	{
		return !SelectionTool.SelectedElements.Where((Element a) => a is ConfigurableMegaAccessor).Any();
	}

	public bool VerifySingleDiagram()
	{
		return SelectionTool.SelectedElements.Select((Element a) => a.Parent).Distinct().Count() == 1;
	}

	public bool VerifyNoParallelSideEffects()
	{
		bool flag = SelectionTool.SelectedElements.OfType<Node>().Where((Node a) =>
		{
			if (a is PairedConfigurableMethodCall)
			{
				return false;
			}
			WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(a, Direction.Output);
			return nodeSequenceTerminal == null || !nodeSequenceTerminal.Connected;
		}).Any();
		int num = SelectionTool.SelectedElements.OfType<Node>().Where((Node a) =>
		{
			if (a is PairedConfigurableMethodCall)
			{
				return false;
			}
			WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(a, Direction.Output);
			if (nodeSequenceTerminal != null && nodeSequenceTerminal.Connected)
			{
				Wire wire = nodeSequenceTerminal.ConnectedWireTerminal.Wire;
				IEnumerable<WireTerminal> wireSequenceTerminals = X3WireHelper.GetWireSequenceTerminals(wire, Direction.Output);
				foreach (WireTerminal item in wireSequenceTerminals)
				{
					if (item.Connected && !SelectionTool.SelectedElements.Contains(item.ConnectedTerminal.Parent))
					{
						return true;
					}
				}
			}
			return false;
		}).Count();
		if (!flag || num != 0)
		{
			if (!flag)
			{
				return num == 1;
			}
			return false;
		}
		return true;
	}

	public bool VerifySelectionTree()
	{
		Node node = null;
		foreach (Node item in SelectionTool.SelectedElements.OfType<Node>())
		{
			Node node2 = item;
			WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(node2, Direction.Input);
			while (SelectionTool.SelectedElements.Contains(node2) && nodeSequenceTerminal != null && nodeSequenceTerminal.Connected && !(node2 is ConfigurableCaseStructure))
			{
				Wire wire = nodeSequenceTerminal.ConnectedWireTerminal.Wire;
				WireTerminal wireSequenceTerminal = X3WireHelper.GetWireSequenceTerminal(wire, Direction.Input);
				X3Log.DebugLog.Assert(wireSequenceTerminal.Connected, "Warning: There should NEVER be an unconnected wire in VerifySelectionTree()");
				node2 = (Node)wireSequenceTerminal.ConnectedTerminal.Parent;
				nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(node2, Direction.Input);
			}
			if (!(node2 is ConfigurableCaseStructure))
			{
				if (node == null)
				{
					node = node2;
				}
				else if (node != node2)
				{
					return false;
				}
			}
		}
		return true;
	}
}
