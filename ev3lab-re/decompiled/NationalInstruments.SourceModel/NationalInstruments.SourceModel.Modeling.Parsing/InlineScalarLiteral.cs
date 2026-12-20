using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public class InlineScalarLiteral : InlineNode
{
	public string Text { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flags", Justification = "TODO")]
	public InlineScalarHints Flags { get; private set; }

	public InlineScalarLiteral(int start, int end, string text)
		: base(start, end)
	{
		Text = text;
		Flags = InlineScalarHints.None;
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "flags", Justification = "TODO")]
	public InlineScalarLiteral(int start, int end, string text, InlineScalarHints flags)
		: base(start, end)
	{
		Text = text;
		Flags = flags;
	}

	public override void AcceptVisitor(IInlineNodeVisitor visitor)
	{
		visitor.VisitScalarLiteral(this);
	}
}
