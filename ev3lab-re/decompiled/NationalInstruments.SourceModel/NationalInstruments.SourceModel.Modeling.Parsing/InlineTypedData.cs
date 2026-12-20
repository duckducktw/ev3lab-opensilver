namespace NationalInstruments.SourceModel.Modeling.Parsing;

public class InlineTypedData : InlineNode
{
	public InlineNode Node { get; private set; }

	public InlineNode DataType { get; private set; }

	public InlineTypedData(int start, int end, InlineNode node, InlineNode dataType)
		: base(start, end)
	{
		Node = node;
		DataType = dataType;
	}

	public override void AcceptVisitor(IInlineNodeVisitor visitor)
	{
		visitor.VisitTyped(this);
	}
}
