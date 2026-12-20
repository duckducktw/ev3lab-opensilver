using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Aggregation;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(IModelParser))]
[ExportMetadata("ParserNamespace", "http://www.ni.com/DefaultTarget.xsd")]
public class DefaultTargetParser : IModelParser
{
	private XmlReader _xmlReader;

	private ModelParserResult _result;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ModelParserOptions _options;

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void Initialize(object o, ModelParserOptions options)
	{
		_options = options;
		if (o is XmlReader)
		{
			_xmlReader = (XmlReader)o;
		}
		else if (o is Stream)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			_xmlReader = XmlReader.Create((Stream)o, xmlReaderSettings);
			_xmlReader.Read();
		}
	}

	public ModelParserResult Parse()
	{
		_result = new ModelParserResult();
		_result.RootElement = Host.CreateInstance<DefaultTarget>();
		return _result;
	}
}
