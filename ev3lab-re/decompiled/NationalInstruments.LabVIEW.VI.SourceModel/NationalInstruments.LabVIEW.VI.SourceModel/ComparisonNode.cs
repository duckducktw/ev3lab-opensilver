using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public abstract class ComparisonNode : Node, IComparisonModeProperty
{
	private ComparisonMode _comparisonMode;

	public ComparisonMode ComparisonMode
	{
		get
		{
			return _comparisonMode;
		}
		set
		{
			ComparisonMode comparisonMode = _comparisonMode;
			_comparisonMode = value;
			TransactionRecruiter.EnlistPropertyItem(this, "ComparisonMode", comparisonMode, _comparisonMode, (ComparisonMode c, TransactionItemCallbackReason _) =>
			{
				_comparisonMode = c;
			}, TransactionHints.Semantic);
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitComparisonNode(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}
}
