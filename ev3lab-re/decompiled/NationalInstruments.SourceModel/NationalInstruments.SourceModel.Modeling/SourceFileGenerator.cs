using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Xml;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Modeling;

[Export(typeof(SourceFileGenerator))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class SourceFileGenerator
{
	private Stream _stream;

	private XmlWriter _writer;

	[Import]
	public ICompositionHost Host { get; set; }

	public void Initialize(Stream stream)
	{
		_stream = stream;
	}

	public void GenerateSourceFile(SourceFile sourceFile)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "    ";
		xmlWriterSettings.OmitXmlDeclaration = false;
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
		_writer = XmlWriter.Create(_stream, xmlWriterSettings);
		_writer.WriteStartDocument();
		_writer.WriteStartElement("SourceFile", "http://www.ni.com/SourceModel.xsd");
		_writer.WriteAttributeString("Version", SourceFile.CurrentVersion.ToString());
		foreach (Namespace @namespace in sourceFile.Namespaces)
		{
			_writer.WriteStartElement("Namespace");
			if (@namespace.Name != null)
			{
				_writer.WriteAttributeString("Name", @namespace.Name.ToEncodedString());
			}
			foreach (Definition definition in @namespace.Definitions)
			{
				IModel model = definition as IModel;
				IModelGenerator modelGenerator = model.CreateGenerator();
				modelGenerator.Initialize(_writer, null);
				modelGenerator.Generate(definition, PropertyContext.EmptyContext);
			}
			_writer.WriteEndElement();
		}
		foreach (Definition item in sourceFile.Children.OfType<Definition>())
		{
			IModel model2 = item as IModel;
			IModelGenerator modelGenerator2 = model2.CreateGenerator();
			modelGenerator2.Initialize(_writer, null);
			modelGenerator2.Generate(item, PropertyContext.EmptyContext);
		}
		_writer.WriteEndElement();
		_writer.WriteEndDocument();
		_writer.Flush();
		_stream.Flush();
	}
}
