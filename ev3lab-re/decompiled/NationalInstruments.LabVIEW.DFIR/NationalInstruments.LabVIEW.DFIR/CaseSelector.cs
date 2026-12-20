using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class CaseSelector : BorderNode
{
	private List<CaseSelectorRange> _ranges;

	private int _defaultDiagramIndex;

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public int DefaultDiagramIndex
	{
		get
		{
			return _defaultDiagramIndex;
		}
		set
		{
			value.Verify(value >= -1, ExceptionGenerator.ArgumentOutOfRange, "value");
			_defaultDiagramIndex = value;
		}
	}

	public override bool IsYielding => false;

	public ReadOnlyCollection<CaseSelectorRange> Ranges => _ranges.AsReadOnly();

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	internal CaseSelector(CaseStructure parentStructure)
		: base(parentStructure)
	{
		parentStructure.VerifyArgumentIsNotNull("parentStructure");
		_ranges = new List<CaseSelectorRange>();
		DefaultDiagramIndex = -1;
		CreateStandardTerminals(Direction.Input, 1, 1, BuiltinDataType.Void);
		parentStructure.AssociateCaseSelector(this);
	}

	private CaseSelector(CaseStructure newParentCaseStructure, CaseSelector nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentCaseStructure, nodeToCopy, copyInfo)
	{
		_ranges = new List<CaseSelectorRange>(nodeToCopy.Ranges.Count);
		for (int i = 0; i < nodeToCopy.Ranges.Count; i++)
		{
			CaseSelectorRange caseSelectorRange = nodeToCopy.Ranges[i];
			CaseSelectorRange item = new CaseSelectorRange(CopyDataRange(caseSelectorRange.Range), caseSelectorRange.DiagramIndex);
			_ranges.Add(item);
		}
		DefaultDiagramIndex = nodeToCopy.DefaultDiagramIndex;
		newParentCaseStructure.AssociateCaseSelector(this);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new CaseSelector((CaseStructure)newParentNode, this, copyInfo);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitCaseSelector(this);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private DataRange CopyDataRange(DataRange dataRange)
	{
		if (dataRange.IsBoundedRange)
		{
			return DataRange.CreateBoundedRange(dataRange.LowValue, dataRange.HighValue);
		}
		if (dataRange.IsRangeToNegativeInfinity)
		{
			return DataRange.CreateNegativelyUnboundedRange(dataRange.HighValue);
		}
		if (dataRange.IsRangeToPositiveInfinity)
		{
			return DataRange.CreatePositivelyUnboundedRange(dataRange.LowValue);
		}
		return DataRange.CreateSingleValueRange(dataRange.LowValue);
	}

	public CaseSelectorRange CreateRange(int diagramIndex, DataRange range)
	{
		diagramIndex.Verify(diagramIndex >= 0 && diagramIndex < ParentStructure.Diagrams.Count, ExceptionGenerator.ArgumentOutOfRange, "diagramIndex");
		range.VerifyArgumentIsNotNull("range");
		CaseSelectorRange caseSelectorRange = new CaseSelectorRange(range, diagramIndex);
		_ranges.Add(caseSelectorRange);
		return caseSelectorRange;
	}

	public void DestroyRange(int rangeIndex)
	{
		rangeIndex.Verify(rangeIndex >= 0 && rangeIndex < Ranges.Count, ExceptionGenerator.ArgumentOutOfRange, "rangeIndex");
		_ranges.RemoveAt(rangeIndex);
	}
}
