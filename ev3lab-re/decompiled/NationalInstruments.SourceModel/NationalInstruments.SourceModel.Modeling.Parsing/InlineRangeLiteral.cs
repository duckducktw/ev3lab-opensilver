namespace NationalInstruments.SourceModel.Modeling.Parsing;

public class InlineRangeLiteral : InlineNode
{
	public InlineNode LowerBound { get; private set; }

	public InlineNode UpperBounds { get; private set; }

	public InlineRangeLiteral(int start, int end, InlineNode lowerBound, InlineNode upperBound)
		: base(start, end)
	{
		LowerBound = lowerBound;
		UpperBounds = upperBound;
	}

	public override void AcceptVisitor(IInlineNodeVisitor visitor)
	{
		visitor.VisitRangeLiteral(this);
	}
}
