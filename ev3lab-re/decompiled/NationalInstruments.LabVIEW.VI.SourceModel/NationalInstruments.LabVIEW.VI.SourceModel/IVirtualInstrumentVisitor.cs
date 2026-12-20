using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.Modeling;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public interface IVirtualInstrumentVisitor : IElementVisitor
{
	void VisitVirtualInstrument(VirtualInstrument vi);

	void VisitFrontPanel(FrontPanel frontPanel);

	void VisitBlockDiagram(BlockDiagram blockDiagram);

	void VisitIcon(Icon icon);

	void VisitWhileLoop(WhileLoop whileLoop);

	void VisitConfigurableWhileLoop(ConfigurableWhileLoop whileLoop);

	void VisitCaseStructure(CaseStructure caseStructure);

	void VisitConfigurableCaseStructure(ConfigurableCaseStructure caseStructure);

	void VisitConfigurableFlatCaseStructure(ConfigurableFlatCaseStructure flatCaseStructure);

	void VisitDataAccessor(DataAccessor dataAccessor);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Loop", Justification = "This is an acceptable name")]
	void VisitLoop(Loop loop);

	void VisitLoopTunnel(LoopTunnel loopTunnel);

	void VisitConfigurableLoopTunnel(ConfigurableLoopTunnel configurableLoopTunnel);

	void VisitConfigurableCaseTunnel(ConfigurableCaseTunnel configurableCaseTunnel);

	void VisitLoopCondition(LoopCondition loopCondition);

	void VisitLoopCount(LoopCount loopCount);

	void VisitLoopIteration(LoopIteration loopIteration);

	void VisitLiteral(Literal literal);

	void VisitMethodCall(MethodCall callStatic);

	void VisitConfigurableMegaAccessor(ConfigurableMegaAccessor configurableMegaAccessor);

	void VisitInterruptsToListenForDataItem(InterruptsToListenForDataItem interruptsToListenForDataItem);

	void VisitConfigurableMethodCall(ConfigurableMethodCall callStatic);

	void VisitConfigurableWaitFor(ConfigurableWaitFor callStatic);

	void VisitConfigurableMethodTerminal(ConfigurableMethodTerminal callStatic);

	void VisitBuiltInConfigurableMethodCall(BuiltInConfigurableMethodCall callStatic);

	void VisitPairedConfigurableMethodCall(PairedConfigurableMethodCall callStatic);

	void VisitSequenceNode(SequenceNode sequenceNode);

	void VisitDataItem(DataItem dataItem);

	void VisitPrimitive(Primitive primitive);

	void VisitVINode(VINode viNode);

	void VisitArrayIndex(ArrayIndex arrayIndex);

	void VisitReplaceArraySubset(ReplaceArraySubset replaceArraySubset);

	void VisitInsertIntoArray(InsertIntoArray insertIntoArray);

	void VisitInitializeArray(InitializeArray initializeArray);

	void VisitBuildArray(BuildArray buildArray);

	void VisitReshapeArray(ReshapeArray reshapeArray);

	void VisitInterleaveArray(InterleaveArray interleaveArray);

	void VisitDecimateArray(DecimateArray decimateArray);

	void VisitDeleteFromArray(DeleteFromArray deleteFromArray);

	void VisitArraySubset(ArraySubset arraySubset);

	void VisitBundle(Bundle bundle);

	void VisitUnbundle(Unbundle unbundle);

	void VisitConcatenateStrings(ConcatenateStrings concatenateStrings);

	void VisitFormatIntoString(FormatIntoString formatIntoString);

	void VisitScanFromString(ScanFromString scanFromString);

	void VisitScanValue(ScanValue scanValue);

	void VisitToMoreSpecificClass(ToMoreSpecificClass toMoreSpecificClass);

	void VisitForLoop(ForLoop forLoop);

	void VisitFlatSequence(FlatSequence flatSequence);

	void VisitCaseSelector(CaseSelector caseSelector);

	void VisitCaseTunnel(CaseTunnel caseTunnel);

	void VisitFlatSequenceTunnel(FlatSequenceTunnel tunnel);

	void VisitCaseDiagram(CaseDiagram caseDiagram);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "register", Justification = "TODO")]
	void VisitRightShiftRegister(RightShiftRegister register);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "register", Justification = "TODO")]
	void VisitLeftShiftRegister(LeftShiftRegister register);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ms", Justification = "TODO")]
	void VisitWaitMs(WaitMs waitMs);

	void VisitComment(Comment comment);

	void VisitComparisonNode(ComparisonNode comparisonNode);

	void VisitIsEqual(IsEqual isEqual);

	void VisitIsNotEqual(IsNotEqual isNotEqual);

	void VisitIsGreater(IsGreater isGreater);

	void VisitIsLess(IsLess isLess);

	void VisitIsGreaterOrEqual(IsGreaterOrEqual isGreaterOrEqual);

	void VisitIsLessOrEqual(IsLessOrEqual isLessOrEqual);

	void VisitMaxAndMin(MaxAndMin maxAndMin);

	void VisitInRangeAndCoerce(InRangeAndCoerce inRangeAndCoerce);

	void VisitJoinNumbers(JoinNumbers joinNumbers);

	void VisitSplitNumber(SplitNumber splitNumber);

	void VisitStartBlock(StartBlock startBlock);
}
