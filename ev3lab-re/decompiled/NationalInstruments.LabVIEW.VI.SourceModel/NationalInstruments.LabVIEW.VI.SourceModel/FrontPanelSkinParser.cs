using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportMetadata("ParserNamespace", "http://www.ni.com/FrontPanelSkin.xsd")]
[Export(typeof(IModelParser))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class FrontPanelSkinParser : IModelParser
{
	private XmlReader _reader;

	[Import]
	public ICompositionHost Host { get; set; }

	public ModelParserOptions Options { get; private set; }

	public ModelParserResult Result { get; private set; }

	public FrontPanelSkinParser()
	{
		Result = new ModelParserResult();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void Initialize(object o, ModelParserOptions options)
	{
		Options = options;
		if (o is XmlReader)
		{
			_reader = (XmlReader)o;
		}
	}

	public ModelParserResult Parse()
	{
		if (_reader.NodeType == XmlNodeType.Element && _reader.LocalName == "FrontPanelSkin")
		{
			string attribute = _reader.GetAttribute("Name");
			string.IsNullOrEmpty(attribute);
			FrontPanelSkin frontPanelSkin = Host.CreateInstance<FrontPanelSkin>();
			frontPanelSkin.SkinName = attribute;
			Result.RootElement = frontPanelSkin;
		}
		return Result;
	}
}
