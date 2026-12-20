using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

public interface INodeVisitor
{
	void VisitArrayIndexNode(ArrayIndexNode arrayIndexNode);

	void VisitArraySubsetNode(ArraySubsetNode arraySubsetNode);

	void VisitBorderNode(BorderNode borderNode);

	void VisitBuildArrayNode(BuildArrayNode buildArrayNode);

	void VisitCaseSelector(CaseSelector caseSelector);

	void VisitCaseStructure(CaseStructure caseStructure);

	void VisitClumpEnd(ClumpEnd clumpEnd);

	void VisitClumpStart(ClumpStart clumpStart);

	void VisitConcatenateNode(ConcatenateNode concatenateNode);

	void VisitConstant(Constant constant);

	void VisitDataAccessor(DataAccessor dataAccessor);

	void VisitDecimate1DArrayNode(Decimate1DArrayNode decimateArrayNode);

	void VisitDeleteFromArrayNode(DeleteFromArrayNode deleteFromArrayNode);

	void VisitDiagram(Diagram diagram);

	void VisitFlatSequenceFrame(FlatSequenceFrame flatSequenceFrame);

	void VisitForLoop(ForLoop forLoop);

	void VisitFormatIntoStringNode(FormatIntoStringNode formatIntoStringNode);

	void VisitFrame(Frame frame);

	void VisitInitializeArrayNode(InitializeArrayNode initializeArrayNode);

	void VisitInsertIntoArrayNode(InsertIntoArrayNode insertIntoArrayNode);

	void VisitInterleaveArrayNode(InterleaveArrayNode interleaveArrayNode);

	void VisitLeftShiftRegister(LeftShiftRegister leftShiftRegister);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Loop", Justification = "TODO")]
	void VisitLoop(Loop loop);

	void VisitLoopCondition(LoopCondition loopCondition);

	void VisitLoopIndex(LoopIndex loopIndex);

	void VisitLoopMax(LoopMax loopMax);

	void VisitMethodCall(MethodCall methodCall);

	void VisitNode(Node node);

	void VisitPluginNode(PluginNode pluginNode);

	void VisitPrimitive(Primitive primitive);

	void VisitReshapeArrayNode(ReshapeArrayNode reshapeArrayNode);

	void VisitReplaceArraySubsetNode(ReplaceArraySubsetNode replaceArraySubsetNode);

	void VisitRightShiftRegister(RightShiftRegister rightShiftRegister);

	void VisitScanFromStringNode(ScanFromStringNode scanFromStringNode);

	void VisitSiblingTunnel(SiblingTunnel siblingTunnel);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Structure", Justification = "TODO")]
	void VisitStructure(Structure structure);

	void VisitTunnel(Tunnel tunnel);

	void VisitVirtualInstrument(VirtualInstrument virtualInstrument);

	void VisitWhileLoop(WhileLoop whileLoop);

	void VisitWire(Wire wire);

	void VisitConfigurableGlobal(ConfigurableGlobal configurableGlobal);
}
