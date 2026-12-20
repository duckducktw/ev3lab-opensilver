namespace NationalInstruments.SourceModel.Modeling.Parsing;

public class InlineEmptyNode : InlineNode
{
	public InlineEmptyNode(int start, int end)
		: base(start, end)
	{
	}

	public override void AcceptVisitor(IInlineNodeVisitor visitor)
	{
	}
}
