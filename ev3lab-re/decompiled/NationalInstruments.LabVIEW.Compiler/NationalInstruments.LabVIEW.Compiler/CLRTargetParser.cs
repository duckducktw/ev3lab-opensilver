using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://www.ni.com/InProcessCLRTarget.xsd")]
[Export(typeof(IModelParser))]
public class CLRTargetParser : IModelParser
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
		_result.RootElement = Host.CreateInstance<CLRTargetDefinition>();
		return _result;
	}
}
