using System;
using System.Text;
using System.Xml;

namespace NationalInstruments.SourceModel.Modeling;

public static class IModelHelpers
{
	public static string GenerateElementToString(this IModel model, Element element, PropertyContext propertyContext, IModelGeneratorContext wireContext)
	{
		StringBuilder stringBuilder = new StringBuilder();
		IModelGenerator modelGenerator = model.CreateGenerator();
		if (modelGenerator == null)
		{
			throw new InvalidOperationException("Generator for element cannot be null.");
		}
		using (XmlWriter o = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			OmitXmlDeclaration = true,
			ConformanceLevel = ConformanceLevel.Fragment
		}))
		{
			modelGenerator.Initialize(o, wireContext);
			modelGenerator.Generate(element, propertyContext);
		}
		return stringBuilder.ToString();
	}
}
