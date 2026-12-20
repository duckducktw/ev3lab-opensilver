using System.ComponentModel.Composition;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.X3.Model;

[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://www.ni.com/X3DocumentSettings.xsd")]
[Export(typeof(IModelParser))]
public class X3DocumentSettingsParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName == "X3DocumentSettings")
		{
			Result.RootElement = ParseX3DocumentSettings();
			if (Result.RootElement != null)
			{
				return true;
			}
		}
		return false;
	}

	private X3DocumentSettings ParseX3DocumentSettings()
	{
		X3DocumentSettings x3DocumentSettings = Host.CreateInstance<X3DocumentSettings>();
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				bool result3;
				if (XmlReader.LocalName == "ShowFileOnStartup")
				{
					if (X3Serialization.TryParseBoolean(XmlReader.Value, out var result))
					{
						x3DocumentSettings.ShowFileOnStartup = result;
					}
				}
				else if (XmlReader.LocalName == "IsTeacherOnlyFile" || XmlReader.LocalName == "TeacherOnlyFile")
				{
					if (X3Serialization.TryParseBoolean(XmlReader.Value, out var result2))
					{
						x3DocumentSettings.IsTeacherOnlyFile = result2;
					}
				}
				else if (XmlReader.LocalName == "IsHiddenDependency" && X3Serialization.TryParseBoolean(XmlReader.Value, out result3))
				{
					x3DocumentSettings.IsHiddenDependency = result3;
				}
			}
			while (XmlReader.MoveToNextAttribute());
			XmlReader.MoveToElement();
		}
		return x3DocumentSettings;
	}
}
