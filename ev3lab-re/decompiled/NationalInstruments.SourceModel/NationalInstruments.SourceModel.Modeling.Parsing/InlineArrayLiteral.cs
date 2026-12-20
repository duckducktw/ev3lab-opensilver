using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public class InlineArrayLiteral : InlineNode
{
	public int Rank { get; protected set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<InlineNode> Nodes { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public InlineArrayLiteral(int start, int end, List<InlineNode> nodes)
		: base(start, end)
	{
		Nodes = nodes;
		Rank = 1;
	}

	public override void AcceptVisitor(IInlineNodeVisitor visitor)
	{
		visitor.VisitArrayLiteral(this);
	}
}
