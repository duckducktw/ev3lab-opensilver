using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiDimensional", Justification = "TODO")]
public class InlineMultiDimensionalArrayLiteral : InlineArrayLiteral
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<InlineNode> Dimensions { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public InlineMultiDimensionalArrayLiteral(int start, int end, List<InlineNode> dimensions, List<InlineNode> nodes)
		: base(start, end, nodes)
	{
		Dimensions = dimensions;
		Rank = dimensions.Count;
	}

	public override void AcceptVisitor(IInlineNodeVisitor visitor)
	{
		visitor.VisitMultiDimensionalArrayLiteral(this);
	}
}
