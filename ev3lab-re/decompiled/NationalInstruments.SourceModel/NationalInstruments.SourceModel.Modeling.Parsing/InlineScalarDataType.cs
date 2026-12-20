using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public class InlineScalarDataType : InlineNode
{
	public QualifiedName Name { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<InlineNode> GenericArguments { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public InlineScalarDataType(int start, int end, QualifiedName name, List<InlineNode> arguments)
		: base(start, end)
	{
		Name = name;
		GenericArguments = arguments;
	}

	public override void AcceptVisitor(IInlineNodeVisitor visitor)
	{
		visitor.VisitScalarDataType(this);
	}
}
