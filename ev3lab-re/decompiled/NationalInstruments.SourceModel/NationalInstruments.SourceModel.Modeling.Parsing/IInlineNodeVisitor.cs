using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public interface IInlineNodeVisitor
{
	void VisitTyped(InlineTypedData typed);

	void VisitScalarLiteral(InlineScalarLiteral literal);

	void VisitRangeLiteral(InlineRangeLiteral range);

	void VisitListLiteral(InlineListLiteral list);

	void VisitArrayLiteral(InlineArrayLiteral array);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiDimensional", Justification = "TODO")]
	void VisitMultiDimensionalArrayLiteral(InlineMultiDimensionalArrayLiteral array);

	void VisitScalarDataType(InlineScalarDataType scalarDataType);

	void VisitArrayDataType(InlineArrayDataType arrayDataType);
}
