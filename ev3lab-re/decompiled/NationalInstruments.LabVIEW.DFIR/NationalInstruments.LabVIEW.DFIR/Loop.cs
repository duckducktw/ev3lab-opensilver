using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Loop", Justification = "TODO")]
public abstract class Loop : Structure
{
	private List<LeftShiftRegister> _leftShiftRegisters;

	public ReadOnlyCollection<LeftShiftRegister> LeftShiftRegisters => _leftShiftRegisters.AsReadOnly();

	public LoopCondition LoopCondition { get; private set; }

	public LoopIndex LoopIndex { get; private set; }

	public Diagram Diagram => Diagrams[0];

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Labview.DFIR.LoopIndex", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.LabVIEW.DFIR.LoopCondition", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.LabVIEW.DFIR.LoopIndex", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Labview.DFIR.LoopCondition", Justification = "TODO")]
	protected Loop(Diagram parentDiagram, LoopConditionType condition)
		: base(parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		_leftShiftRegisters = new List<LeftShiftRegister>();
		new LoopCondition(this, condition);
		new LoopIndex(this);
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Labview.DFIR.LoopIndex", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.LabVIEW.DFIR.LoopIndex", Justification = "TODO")]
	protected Loop(Diagram parentDiagram)
		: base(parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		_leftShiftRegisters = new List<LeftShiftRegister>();
		new LoopIndex(this);
	}

	protected Loop(Diagram newParentDiagram, Loop nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		_leftShiftRegisters = new List<LeftShiftRegister>(nodeToCopy.LeftShiftRegisters.Count);
	}

	internal void AssociateLeftShiftRegister(LeftShiftRegister leftShiftRegister)
	{
		leftShiftRegister.VerifyArgumentIsNotNull("leftShiftRegister");
		_leftShiftRegisters.Add(leftShiftRegister);
	}

	internal void AssociateLoopCondition(LoopCondition loopCondition)
	{
		loopCondition.VerifyArgumentIsNotNull("loopCondition");
		LoopCondition = loopCondition;
	}

	internal void AssociateLoopIndex(LoopIndex loopIndex)
	{
		loopIndex.VerifyArgumentIsNotNull("loopIndex");
		LoopIndex = loopIndex;
	}

	public LeftShiftRegister CreateShiftRegister(IDataType dataType, int historyDepth)
	{
		dataType.VerifyArgumentIsNotNull("dataType");
		historyDepth.Verify(historyDepth > 0, ExceptionGenerator.ArgumentOutOfRange, "historyDepth");
		LeftShiftRegister leftShiftRegister = new LeftShiftRegister(this, dataType, historyDepth);
		RightShiftRegister rightShiftRegister = (leftShiftRegister.AssociatedRightShiftRegister = new RightShiftRegister(this, dataType));
		rightShiftRegister.AssociatedLeftShiftRegister = leftShiftRegister;
		return leftShiftRegister;
	}
}
