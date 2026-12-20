namespace NationalInstruments.SourceModel.Modeling.Parsing;

public class InlineArrayDataType : InlineNode
{
	public InlineNode ScalarDataType { get; private set; }

	public int Rank { get; private set; }

	public InlineArrayDataType(int start, int end, InlineNode scalarDataType, int rank)
		: base(start, end)
	{
		ScalarDataType = scalarDataType;
		Rank = rank;
	}

	public override void AcceptVisitor(IInlineNodeVisitor visitor)
	{
		visitor.VisitArrayDataType(this);
	}
}
