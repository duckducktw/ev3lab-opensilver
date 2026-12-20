using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.Compiler.Interfaces;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Optimization;

public class Inlining : IDFIRTransform
{
	private ICompileCache _compileCache;

	private ShouldInline _shouldInline;

	public Inlining(ICompileCache compileCache, ShouldInline shouldInline)
	{
		_compileCache = compileCache;
		_shouldInline = shouldInline;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal DataItem GetDataItemFromMethodCall(MethodCall caller, Terminal terminal, VirtualInstrument subVI)
	{
		int index = caller.GetCallIndexFromTerminal(terminal);
		DataItemConnectorPaneConfiguration config = ((terminal.Direction != Direction.Input) ? DataItemConnectorPaneConfiguration.Output : DataItemConnectorPaneConfiguration.Input);
		return subVI.DataItems.Find((DataItem di) => di.ConnectorPaneIndex == index && (di.ConnectorPaneConfiguration == DataItemConnectorPaneConfiguration.InputOutput || di.ConnectorPaneConfiguration == config));
	}

	internal Diagram Inline(MethodCall caller, VirtualInstrument subVI)
	{
		Frame frame = Frame.Create(caller.ParentDiagram);
		Frame frame2 = Frame.Create(caller.ParentDiagram);
		Frame frame3 = Frame.Create(caller.ParentDiagram);
		Node.CreateOrderConnection(frame, frame2);
		Node.CreateOrderConnection(frame2, frame3);
		NodeCopyInfo nodeCopyInfo = frame2.Diagram.CopyNodesFromDiagram(subVI.BlockDiagram);
		foreach (Terminal terminal in caller.Terminals)
		{
			DataItem dataItemFromMethodCall = GetDataItemFromMethodCall(caller, terminal, subVI);
			DataItem mappingFor = nodeCopyInfo.GetMappingFor(dataItemFromMethodCall);
			if (mappingFor != null)
			{
				if (terminal.IsConnected)
				{
					Diagram parentDiagram = ((terminal.Direction == Direction.Input) ? frame.Diagram : frame3.Diagram);
					DataAccessor dataAccessor = DataAccessor.Create(parentDiagram, mappingFor, terminal.Direction);
					Terminal connectedTerminal = terminal.ConnectedTerminal;
					connectedTerminal.Disconnect();
					connectedTerminal.WireTo(dataAccessor.Terminal);
				}
				else if (terminal.Direction == Direction.Input)
				{
					DataAccessor dataAccessor2 = DataAccessor.Create(frame.Diagram, mappingFor, Direction.Input);
					Constant constant = Constant.Create(frame.Diagram, mappingFor.DefaultValue ?? mappingFor.DataType.CreateDefaultValue());
					constant.OutputTerminal.WireTo(dataAccessor2.Terminal);
				}
			}
		}
		foreach (DataItem dataItem in subVI.VI.DataItems)
		{
			if (dataItem.ConnectorPaneIndex == -1)
			{
				DataItem mappingFor2 = nodeCopyInfo.GetMappingFor(dataItem);
				if (mappingFor2 != null)
				{
					DataAccessor dataAccessor3 = DataAccessor.Create(frame.Diagram, mappingFor2, Direction.Input);
					Constant constant2 = Constant.Create(frame.Diagram, mappingFor2.DefaultValue ?? mappingFor2.DataType.CreateDefaultValue());
					constant2.OutputTerminal.WireTo(dataAccessor3.Terminal);
				}
			}
		}
		caller.UnwireAndDestroy();
		return frame2.Diagram;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal bool IsInlineable(VirtualInstrument subVI)
	{
		return subVI?.IsReentrant ?? false;
	}

	public void Execute(VirtualInstrument dfirVI)
	{
		List<MethodCall> list = dfirVI.BlockDiagram.GetAllNodes().OfType<MethodCall>().ToList();
		for (int i = 0; i < list.Count; i++)
		{
			MethodCall methodCall = list[i];
			VirtualInstrument sourceDFIRFor = _compileCache.GetSourceDFIRFor(methodCall.TargetName.ToString());
			if (_shouldInline(methodCall) && IsInlineable(sourceDFIRFor))
			{
				Diagram diagram = Inline(methodCall, sourceDFIRFor);
				list.AddRange(diagram.GetAllNodes().OfType<MethodCall>());
			}
		}
	}
}
