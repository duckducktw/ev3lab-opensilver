using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling.Persistence;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Modeling;

[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://schemas.microsoft.com/winfx/2006/xaml/presentation")]
[Export(typeof(IModelParser))]
[Export(typeof(XamlModelParser))]
public class XamlModelParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	public bool IsPureModel { get; set; }

	public XamlElement TopLevelProxy { get; set; }

	public XamlModelParser()
	{
		IsPureModel = false;
		TopLevelProxy = null;
	}

	protected override bool OnParse()
	{
		TypelessXamlModelParser typelessXamlModelParser = Host.CompositionContainer.CreateInstance<TypelessXamlModelParser>();
		typelessXamlModelParser.Initialize(XmlReader);
		TypelessXamlElement rootElement = typelessXamlModelParser.Parse();
		TypelessToPureModelVisitor exportedValue = Host.GetExportedValue<TypelessToPureModelVisitor>();
		exportedValue.TopLevelProxy = TopLevelProxy;
		XamlElement rootElement2 = exportedValue.TransformTypelessRoot(rootElement);
		Result.RootElement = rootElement2;
		return true;
	}

	public XamlElement ParseXamlElement()
	{
		ModelParserResult modelParserResult = Parse();
		return modelParserResult.RootElement as XamlElement;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Rule doesn't like that stream is disposed by XmlModelParser inside Initialize")]
	public void Initialize(string xml)
	{
		Initialize(new MemoryStream(Encoding.UTF8.GetBytes(xml)), new ModelParserOptions
		{
			LoadingLevel = ModelLoadingLevel.PureModel
		});
	}
}
