using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

public abstract class NodeVisitor : INodeVisitor
{
	protected virtual void VisitConfigurableGlobal(ConfigurableGlobal configurableGlobal)
	{
		VisitNode(configurableGlobal);
	}

	protected abstract void VisitNode(Node node);

	protected virtual void VisitArrayIndexNode(ArrayIndexNode arrayIndexNode)
	{
		VisitNode(arrayIndexNode);
	}

	protected virtual void VisitArraySubsetNode(ArraySubsetNode arraySubsetNode)
	{
		VisitNode(arraySubsetNode);
	}

	protected virtual void VisitBorderNode(BorderNode borderNode)
	{
		VisitNode(borderNode);
	}

	protected virtual void VisitBuildArrayNode(BuildArrayNode buildArrayNode)
	{
		VisitNode(buildArrayNode);
	}

	protected virtual void VisitCaseSelector(CaseSelector caseSelector)
	{
		VisitBorderNode(caseSelector);
	}

	protected virtual void VisitCaseStructure(CaseStructure caseStructure)
	{
		VisitStructure(caseStructure);
	}

	protected virtual void VisitClumpEnd(ClumpEnd clumpEnd)
	{
		VisitNode(clumpEnd);
	}

	protected virtual void VisitClumpStart(ClumpStart clumpStart)
	{
		VisitNode(clumpStart);
	}

	protected virtual void VisitConcatenateNode(ConcatenateNode concatenateNode)
	{
		VisitNode(concatenateNode);
	}

	protected virtual void VisitConstant(Constant constant)
	{
		VisitNode(constant);
	}

	protected virtual void VisitDataAccessor(DataAccessor dataAccessor)
	{
		VisitNode(dataAccessor);
	}

	protected virtual void VisitDecimate1DArrayNode(Decimate1DArrayNode decimateArrayNode)
	{
		VisitNode(decimateArrayNode);
	}

	protected virtual void VisitDeleteFromArrayNode(DeleteFromArrayNode deleteFromArrayNode)
	{
		VisitNode(deleteFromArrayNode);
	}

	protected virtual void VisitDiagram(Diagram diagram)
	{
		VisitNode(diagram);
	}

	protected virtual void VisitFlatSequenceFrame(FlatSequenceFrame flatSequenceFrame)
	{
		VisitFrame(flatSequenceFrame);
	}

	protected virtual void VisitForLoop(ForLoop forLoop)
	{
		VisitLoop(forLoop);
	}

	protected virtual void VisitFormatIntoStringNode(FormatIntoStringNode formatIntoStringNode)
	{
		VisitNode(formatIntoStringNode);
	}

	protected virtual void VisitFrame(Frame frame)
	{
		VisitStructure(frame);
	}

	protected virtual void VisitInitializeArrayNode(InitializeArrayNode initializeArrayNode)
	{
		VisitNode(initializeArrayNode);
	}

	protected virtual void VisitInsertIntoArrayNode(InsertIntoArrayNode insertIntoArrayNode)
	{
		VisitNode(insertIntoArrayNode);
	}

	protected virtual void VisitInterleaveArrayNode(InterleaveArrayNode interleaveArrayNode)
	{
		VisitNode(interleaveArrayNode);
	}

	protected virtual void VisitLeftShiftRegister(LeftShiftRegister leftShiftRegister)
	{
		VisitBorderNode(leftShiftRegister);
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Loop", Justification = "TODO")]
	protected virtual void VisitLoop(Loop loop)
	{
		VisitStructure(loop);
	}

	protected virtual void VisitLoopCondition(LoopCondition loopCondition)
	{
		VisitBorderNode(loopCondition);
	}

	protected virtual void VisitLoopIndex(LoopIndex loopIndex)
	{
		VisitBorderNode(loopIndex);
	}

	protected virtual void VisitLoopMax(LoopMax loopMax)
	{
		VisitBorderNode(loopMax);
	}

	protected virtual void VisitMethodCall(MethodCall methodCall)
	{
		VisitNode(methodCall);
	}

	protected virtual void VisitPluginNode(PluginNode pluginNode)
	{
		VisitNode(pluginNode);
	}

	protected virtual void VisitPrimitive(Primitive primitive)
	{
		VisitNode(primitive);
	}

	protected virtual void VisitReshapeArrayNode(ReshapeArrayNode reshapeArrayNode)
	{
		VisitNode(reshapeArrayNode);
	}

	protected virtual void VisitReplaceArraySubsetNode(ReplaceArraySubsetNode replaceArraySubsetNode)
	{
		VisitNode(replaceArraySubsetNode);
	}

	protected virtual void VisitRightShiftRegister(RightShiftRegister rightShiftRegister)
	{
		VisitBorderNode(rightShiftRegister);
	}

	protected virtual void VisitScanFromStringNode(ScanFromStringNode scanFromStringNode)
	{
		VisitNode(scanFromStringNode);
	}

	protected virtual void VisitSiblingTunnel(SiblingTunnel siblingTunnel)
	{
		VisitTunnel(siblingTunnel);
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Structure", Justification = "TODO")]
	protected virtual void VisitStructure(Structure structure)
	{
		VisitNode(structure);
	}

	protected virtual void VisitTunnel(Tunnel tunnel)
	{
		VisitBorderNode(tunnel);
	}

	protected virtual void VisitVirtualInstrument(VirtualInstrument virtualInstrument)
	{
		VisitStructure(virtualInstrument);
	}

	protected virtual void VisitWhileLoop(WhileLoop whileLoop)
	{
		VisitLoop(whileLoop);
	}

	protected virtual void VisitWire(Wire wire)
	{
		VisitNode(wire);
	}

	void INodeVisitor.VisitNode(Node node)
	{
		VisitNode(node);
	}

	void INodeVisitor.VisitArrayIndexNode(ArrayIndexNode arrayIndexNode)
	{
		VisitArrayIndexNode(arrayIndexNode);
	}

	void INodeVisitor.VisitArraySubsetNode(ArraySubsetNode arraySubsetNode)
	{
		VisitArraySubsetNode(arraySubsetNode);
	}

	void INodeVisitor.VisitBorderNode(BorderNode borderNode)
	{
		VisitBorderNode(borderNode);
	}

	void INodeVisitor.VisitBuildArrayNode(BuildArrayNode buildArrayNode)
	{
		VisitBuildArrayNode(buildArrayNode);
	}

	void INodeVisitor.VisitCaseSelector(CaseSelector caseSelector)
	{
		VisitCaseSelector(caseSelector);
	}

	void INodeVisitor.VisitCaseStructure(CaseStructure caseStructure)
	{
		VisitCaseStructure(caseStructure);
	}

	void INodeVisitor.VisitClumpEnd(ClumpEnd clumpEnd)
	{
		VisitClumpEnd(clumpEnd);
	}

	void INodeVisitor.VisitClumpStart(ClumpStart clumpStart)
	{
		VisitClumpStart(clumpStart);
	}

	void INodeVisitor.VisitConcatenateNode(ConcatenateNode concatenateNode)
	{
		VisitConcatenateNode(concatenateNode);
	}

	void INodeVisitor.VisitConstant(Constant constant)
	{
		VisitConstant(constant);
	}

	void INodeVisitor.VisitDataAccessor(DataAccessor dataAccessor)
	{
		VisitDataAccessor(dataAccessor);
	}

	void INodeVisitor.VisitDecimate1DArrayNode(Decimate1DArrayNode decimateArrayNode)
	{
		VisitDecimate1DArrayNode(decimateArrayNode);
	}

	void INodeVisitor.VisitDeleteFromArrayNode(DeleteFromArrayNode deleteFromArrayNode)
	{
		VisitDeleteFromArrayNode(deleteFromArrayNode);
	}

	void INodeVisitor.VisitDiagram(Diagram diagram)
	{
		VisitDiagram(diagram);
	}

	void INodeVisitor.VisitFlatSequenceFrame(FlatSequenceFrame flatSequenceFrame)
	{
		VisitFlatSequenceFrame(flatSequenceFrame);
	}

	void INodeVisitor.VisitForLoop(ForLoop forLoop)
	{
		VisitForLoop(forLoop);
	}

	void INodeVisitor.VisitFormatIntoStringNode(FormatIntoStringNode formatIntoStringNode)
	{
		VisitFormatIntoStringNode(formatIntoStringNode);
	}

	void INodeVisitor.VisitFrame(Frame frame)
	{
		VisitFrame(frame);
	}

	void INodeVisitor.VisitInitializeArrayNode(InitializeArrayNode initializeArrayNode)
	{
		VisitInitializeArrayNode(initializeArrayNode);
	}

	void INodeVisitor.VisitInsertIntoArrayNode(InsertIntoArrayNode insertIntoArrayNode)
	{
		VisitInsertIntoArrayNode(insertIntoArrayNode);
	}

	void INodeVisitor.VisitInterleaveArrayNode(InterleaveArrayNode interleaveArrayNode)
	{
		VisitInterleaveArrayNode(interleaveArrayNode);
	}

	void INodeVisitor.VisitLeftShiftRegister(LeftShiftRegister leftShiftRegister)
	{
		VisitLeftShiftRegister(leftShiftRegister);
	}

	void INodeVisitor.VisitLoop(Loop loop)
	{
		VisitLoop(loop);
	}

	void INodeVisitor.VisitLoopCondition(LoopCondition loopCondition)
	{
		VisitLoopCondition(loopCondition);
	}

	void INodeVisitor.VisitLoopIndex(LoopIndex loopIndex)
	{
		VisitLoopIndex(loopIndex);
	}

	void INodeVisitor.VisitLoopMax(LoopMax loopMax)
	{
		VisitLoopMax(loopMax);
	}

	void INodeVisitor.VisitMethodCall(MethodCall methodCall)
	{
		VisitMethodCall(methodCall);
	}

	void INodeVisitor.VisitPluginNode(PluginNode plugInNode)
	{
		VisitPluginNode(plugInNode);
	}

	void INodeVisitor.VisitPrimitive(Primitive primitive)
	{
		VisitPrimitive(primitive);
	}

	void INodeVisitor.VisitReshapeArrayNode(ReshapeArrayNode reshapeArrayNode)
	{
		VisitReshapeArrayNode(reshapeArrayNode);
	}

	void INodeVisitor.VisitReplaceArraySubsetNode(ReplaceArraySubsetNode replaceArraySubsetNode)
	{
		VisitReplaceArraySubsetNode(replaceArraySubsetNode);
	}

	void INodeVisitor.VisitRightShiftRegister(RightShiftRegister rightShiftRegister)
	{
		VisitRightShiftRegister(rightShiftRegister);
	}

	void INodeVisitor.VisitSiblingTunnel(SiblingTunnel siblingTunnel)
	{
		VisitSiblingTunnel(siblingTunnel);
	}

	void INodeVisitor.VisitScanFromStringNode(ScanFromStringNode scanFromStringNode)
	{
		VisitScanFromStringNode(scanFromStringNode);
	}

	void INodeVisitor.VisitStructure(Structure structure)
	{
		VisitStructure(structure);
	}

	void INodeVisitor.VisitTunnel(Tunnel tunnel)
	{
		VisitTunnel(tunnel);
	}

	void INodeVisitor.VisitVirtualInstrument(VirtualInstrument virtualInstrument)
	{
		VisitVirtualInstrument(virtualInstrument);
	}

	void INodeVisitor.VisitWhileLoop(WhileLoop whileLoop)
	{
		VisitWhileLoop(whileLoop);
	}

	void INodeVisitor.VisitWire(Wire wire)
	{
		VisitWire(wire);
	}

	void INodeVisitor.VisitConfigurableGlobal(ConfigurableGlobal configurableGlobal)
	{
		VisitConfigurableGlobal(configurableGlobal);
	}
}
