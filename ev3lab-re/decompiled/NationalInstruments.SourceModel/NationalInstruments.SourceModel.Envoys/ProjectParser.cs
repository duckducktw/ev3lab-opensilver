using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(IModelParser))]
[ExportMetadata("ParserNamespace", "http://www.ni.com/Project.xsd")]
public sealed class ProjectParser : IModelParser
{
	private delegate Element ParseDelegate();

	private XmlReader _xmlReader;

	private Dictionary<string, ParseDelegate> _parseTable;

	private ModelParserResult _result;

	private ModelParserOptions _options;

	private Project _project;

	[Import]
	public ICompositionHost Host { get; set; }

	public ProjectParser()
	{
		_parseTable = new Dictionary<string, ParseDelegate>();
		_parseTable.Add("Project", ParseProject);
		_parseTable.Add("ProjectGroup", ParseProjectGroup);
		_parseTable.Add("Target", ParseTarget);
		_parseTable.Add("ProjectItem", ParseSourceFileReference);
		_parseTable.Add("SourceFileReference", ParseSourceFileReference);
		_parseTable.Add("ProjectReference", ParseAssemblyReference);
		_parseTable.Add("ProjectSettings", ParseProjectSettings);
		_parseTable.Add("DefinitionReference", ParseProjectReference);
	}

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

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "version", Justification = "TODO")]
	private bool IsSourceFileVersionLessThan(Version version)
	{
		if (_options.SourceFileVersion != null && version != null)
		{
			return _options.SourceFileVersion < version;
		}
		return false;
	}

	public ModelParserResult Parse()
	{
		_result = new ModelParserResult();
		ParseDelegate value = null;
		if (_xmlReader.NodeType == XmlNodeType.Element && _parseTable.TryGetValue(_xmlReader.LocalName, out value))
		{
			_result.RootElement = value();
		}
		return _result;
	}

	private Element ParseElement()
	{
		if (_xmlReader.LocalName == "Project")
		{
			return ParseProject();
		}
		if (_xmlReader.LocalName == "ProjectGroup")
		{
			return ParseProjectGroup();
		}
		if (_xmlReader.LocalName == "Envoy")
		{
			return ParseSourceFileReference();
		}
		if (_xmlReader.LocalName == "SourceFileReference")
		{
			return ParseSourceFileReference();
		}
		if (_xmlReader.LocalName == "ProjectDocument")
		{
			return ParseSourceFileReference();
		}
		if (_xmlReader.LocalName == "ProjectReference")
		{
			return ParseAssemblyReference();
		}
		if (_xmlReader.LocalName == "ProjectSettings")
		{
			return ParseProjectSettings();
		}
		return ParseChildElement();
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ProjectGroup", Justification = "TODO")]
	private Project ParseProject()
	{
		if (IsSourceFileVersionLessThan(SourceFile.CurrentVersion))
		{
			_result.RequiresDirtying = true;
		}
		int depth = _xmlReader.Depth;
		_project = Host.CreateInstance<Project>();
		_project.Children.Clear();
		while (_xmlReader.Read() && (_xmlReader.NodeType != XmlNodeType.EndElement || _xmlReader.Depth != depth))
		{
			if (!_xmlReader.IsStartElement())
			{
				continue;
			}
			if (_xmlReader.Name == "ProjectGroup")
			{
				if (_project.DefaultTarget == null)
				{
					_project.CreateDefaultTarget(forParsing: true);
				}
				ParseProjectGroup();
			}
			else if (_xmlReader.Name == "Target")
			{
				_project.Children.Add(ParseTarget());
			}
			else
			{
				if (!(_xmlReader.Name == "ProjectSettings"))
				{
					throw new InvalidOperationException("Only ProjectGroup elements are allowed under Project: encountered " + _xmlReader.Name);
				}
				_project.Children.Add(ParseProjectSettings());
			}
		}
		return _project;
	}

	[Obsolete]
	private Envoy ParseProjectGroup()
	{
		if (_project.DefaultTarget == null)
		{
			_project.CreateDefaultTarget(forParsing: true);
		}
		if (!_xmlReader.IsEmptyElement)
		{
			ParseChildren(_project.DefaultTarget);
		}
		return null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string MutateDocumentTypeIdentifier(string documentTypeIdentifier)
	{
		if (!string.IsNullOrEmpty(documentTypeIdentifier))
		{
			documentTypeIdentifier = documentTypeIdentifier.Replace("Labview", "LabVIEW");
		}
		return documentTypeIdentifier;
	}

	private void ParseEnvoyAttributes(Envoy item)
	{
		string attribute = _xmlReader.GetAttribute("DocumentTypeIdentifier");
		item.DocumentTypeIdentifier = MutateDocumentTypeIdentifier(attribute);
		string attribute2 = _xmlReader.GetAttribute("Name");
		if (!string.IsNullOrEmpty(attribute2))
		{
			item.Name = QualifiedName.Parse(attribute2);
		}
		string attribute3 = _xmlReader.GetAttribute("Bindings");
		if (!string.IsNullOrEmpty(attribute3))
		{
			item.AddBindingKeywords(attribute3, immediate: true);
		}
	}

	private void ParseDefinitionAttributes(DefinitionReference item)
	{
		string attribute = _xmlReader.GetAttribute("OverridingDocumentTypeIdentifier");
		attribute = MutateDocumentTypeIdentifier(attribute);
		item.SetOverridingModelDefinitionType(attribute);
		ParseEnvoyAttributes(item);
	}

	private EmbeddedProjectReference ParseProjectReference()
	{
		EmbeddedProjectReference embeddedProjectReference = Host.CreateInstance<EmbeddedProjectReference>();
		ParseDefinitionAttributes(embeddedProjectReference);
		if (!_xmlReader.IsEmptyElement)
		{
			ParseChildren(embeddedProjectReference);
		}
		return embeddedProjectReference;
	}

	private TargetEnvoy ParseTarget()
	{
		TargetEnvoy targetEnvoy = Host.CreateInstance<TargetEnvoy>();
		ParseDefinitionAttributes(targetEnvoy);
		if (!_xmlReader.IsEmptyElement)
		{
			ParseChildren(targetEnvoy);
		}
		if (_project.DefaultTarget == null)
		{
			_project.DefaultTarget = targetEnvoy;
		}
		return targetEnvoy;
	}

	private SourceFileReference ParseSourceFileReference()
	{
		string attribute = _xmlReader.GetAttribute("StoragePath");
		string attribute2 = _xmlReader.GetAttribute("RelativeStoragePath");
		string.IsNullOrEmpty(attribute);
		SourceFileReference sourceFileReference = Host.CreateInstance<SourceFileReference>();
		ParseDefinitionAttributes(sourceFileReference);
		sourceFileReference.InitializeToPath(attribute, attribute2, null);
		if (!_xmlReader.IsEmptyElement)
		{
			ParseChildren(sourceFileReference);
		}
		return sourceFileReference;
	}

	private AssemblyReference ParseAssemblyReference()
	{
		string attribute = _xmlReader.GetAttribute("ReferencePath");
		string.IsNullOrEmpty(attribute);
		string text = _xmlReader.GetAttribute("ReferenceName");
		string.IsNullOrEmpty(text);
		if (!text.Contains("Version="))
		{
			text += ", Version=0.0.0.0";
		}
		AssemblyReference assemblyReference = Host.CreateInstance<AssemblyReference>();
		assemblyReference.Initialize(text, attribute);
		return assemblyReference;
	}

	private ProjectSettings ParseProjectSettings()
	{
		ProjectSettings projectSettings = Host.CreateInstance<ProjectSettings>();
		if (!_xmlReader.IsEmptyElement)
		{
			ParseChildren(projectSettings);
		}
		return projectSettings;
	}

	private void ParseChildren(Element item)
	{
		int depth = _xmlReader.Depth;
		while (_xmlReader.Read() && (_xmlReader.NodeType != XmlNodeType.EndElement || _xmlReader.Depth != depth))
		{
			item.Children.Add(ParseElement());
		}
	}

	private Element ParseChildElement()
	{
		IModelParser modelParser = CreateParser(_xmlReader.NamespaceURI);
		if (modelParser != null)
		{
			modelParser.Initialize(_xmlReader, _options);
			ModelParserResult modelParserResult = modelParser.Parse();
			_result.Merge(modelParserResult);
			return modelParserResult.RootElement;
		}
		throw new InvalidOperationException("Encountered bad project file element: " + _xmlReader.Name);
	}

	private IModelParser CreateParser(string ns)
	{
		IEnumerable<Lazy<IModelParser, IModelParserInfo>> exports = Host.CompositionContainer.GetExports<IModelParser, IModelParserInfo>();
		return exports.Where((Lazy<IModelParser, IModelParserInfo> e) => e.Metadata.ParserNamespace == ns).Single().Value;
	}
}
