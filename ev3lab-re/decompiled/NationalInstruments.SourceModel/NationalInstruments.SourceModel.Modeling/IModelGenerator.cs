using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface IModelGenerator
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "TODO")]
	void Initialize(object o, IModelGeneratorContext wireGeneratorContext);

	void Generate(Element model, PropertyContext propertyContext);
}
