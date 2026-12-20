namespace NationalInstruments.SourceModel.Modeling.Parsing;

public abstract class InlineNode
{
	public int Start { get; private set; }

	public int End { get; private set; }

	protected InlineNode(int start, int end)
	{
		Start = start;
		End = end;
	}

	public abstract void AcceptVisitor(IInlineNodeVisitor visitor);
}
