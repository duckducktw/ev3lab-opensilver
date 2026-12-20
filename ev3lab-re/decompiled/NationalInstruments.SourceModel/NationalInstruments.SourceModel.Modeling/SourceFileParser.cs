using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Resources;

namespace NationalInstruments.SourceModel.Modeling;

[Export(typeof(SourceFileParser))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class SourceFileParser
{
	private XmlReader _reader;

	private ModelParserOptions _options;

	private Version _version;

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IModelParser, IModelParserInfo>> ModelParsers { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "TODO")]
	public void Initialize(object o)
	{
		Initialize(o, default);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void Initialize(object o, ModelParserOptions options)
	{
		_options = options;
		if (o is Stream)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			_reader = XmlReader.Create((Stream)o, xmlReaderSettings);
		}
		else
		{
			if (!(o is XmlReader))
			{
				throw new ArgumentNullException("o", "unsupported parser object");
			}
			_reader = (XmlReader)o;
		}
	}

	public ModelParserResult ParseSourceFile(SourceFile sourceFile)
	{
		try
		{
			ModelParserResult modelParserResult = new ModelParserResult();
			_reader.Read();
			if (_reader.NodeType == XmlNodeType.XmlDeclaration)
			{
				_reader.Read();
			}
			if (!_reader.LocalName.Equals("SourceFile"))
			{
				throw new ModelParserException(ExceptionStrings.RootNotSourceFile);
			}
			if (_reader.MoveToFirstAttribute())
			{
				do
				{
					if (_reader.LocalName.Equals("Version"))
					{
						_version = new Version(_reader.Value);
						sourceFile.LoadedVersion = _version;
						_options.SourceFileVersion = _version;
					}
				}
				while (_reader.MoveToNextAttribute());
			}
			if (_version != null && _version > SourceFile.CurrentVersion)
			{
				throw new ModelFromFutureException();
			}
			if (!_reader.IsEmptyElement)
			{
				while (_reader.Read())
				{
					if (_reader.NodeType == XmlNodeType.EndElement)
					{
						if (sourceFile.Namespaces.Count == 0 && sourceFile.Children.OfType<Definition>().Count() == 0)
						{
							throw new ModelParserException(ExceptionStrings.EmptySourceFile);
						}
						return modelParserResult;
					}
					if (_reader.LocalName.Equals("Namespace"))
					{
						Namespace item = ParseNamespace(modelParserResult);
						sourceFile.Namespaces.Add(item);
					}
					else if (IsEmbeddedModel(_reader.NamespaceURI))
					{
						ModelParserResult modelParserResult2 = ParseEmbeddedModel(_reader.NamespaceURI, ModelParserBadWireHandling.FixAll);
						sourceFile.Children.Add(modelParserResult2.RootElement);
						modelParserResult.Merge(modelParserResult2);
					}
					else
					{
						modelParserResult.Messages.Add(sourceFile.ReportWarning("FileFormat", 22, new string[0]));
						_reader.Skip();
					}
				}
				return modelParserResult;
			}
			throw new ModelParserException(ExceptionStrings.EmptySourceFile);
		}
		catch (XmlException inner)
		{
			throw new ModelParserException(ExceptionStrings.InvalidSourceFile, inner);
		}
	}

	private Namespace ParseNamespace(ModelParserResult result)
	{
		Namespace obj = new Namespace();
		while (_reader.MoveToNextAttribute())
		{
			if (_reader.LocalName.Equals("Name"))
			{
				obj.Name = QualifiedName.Parse(_reader.Value);
			}
		}
		_reader.MoveToElement();
		if (_reader.IsEmptyElement)
		{
			throw new ModelParserException(ExceptionStrings.EmptyNamespace);
		}
		while (_reader.Read())
		{
			if (_reader.NodeType == XmlNodeType.EndElement)
			{
				if (_reader.LocalName != "Namespace")
				{
					throw new ModelParserException(ExceptionStrings.InvalidSourceFile);
				}
				if (obj.Definitions.Count == 0)
				{
					throw new ModelParserException(ExceptionStrings.EmptyNamespace);
				}
				return obj;
			}
			if (IsEmbeddedModel(_reader.NamespaceURI))
			{
				ModelParserResult modelParserResult = ParseEmbeddedModel(_reader.NamespaceURI, ModelParserBadWireHandling.FixAll);
				obj.Definitions.Add(modelParserResult.RootElement as Definition);
				result.Merge(modelParserResult);
				continue;
			}
			throw new ModelParserException(ExceptionStrings.UnknownContent);
		}
		return obj;
	}

	private ModelParserResult ParseEmbeddedModel(string ns, ModelParserBadWireHandling badWireHandling)
	{
		IModelParser parserByNamespace = GetParserByNamespace(ns);
		parserByNamespace.Initialize(_reader, new ModelParserOptions
		{
			LoadingLevel = _options.LoadingLevel,
			BadWireHandling = badWireHandling,
			Name = _options.Name,
			SourceFileVersion = _options.SourceFileVersion
		});
		ModelParserResult modelParserResult = parserByNamespace.Parse();
		if (!modelParserResult.RequiresRules)
		{
			modelParserResult.DiscardParseTransactionItems();
		}
		return modelParserResult;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "MergeData", Justification = "TODO")]
	public MergeScript ParseMergeScript()
	{
		MergeScript mergeScript = new MergeScript();
		MergeGroup mergeGroup = null;
		while (_reader.Read() && (_reader.NodeType != XmlNodeType.EndElement || !(_reader.Name == "MergeScript")))
		{
			if (!_reader.IsStartElement() || _reader.LocalName == "MergeScript")
			{
				continue;
			}
			if (_reader.LocalName == "MergeData")
			{
				if (!_reader.IsEmptyElement)
				{
					throw new InvalidOperationException("MergeData elements must be empty.");
				}
				string attribute = _reader.GetAttribute("Key");
				string attribute2 = _reader.GetAttribute("Value");
				mergeScript.MergeData.Add(attribute, attribute2);
			}
			else if (_reader.LocalName == "MergeGroup")
			{
				if (mergeGroup != null)
				{
					mergeScript.MergeGroups.Add(mergeGroup);
					mergeGroup = null;
				}
				mergeScript.MergeGroups.Add(ParseMergeGroup());
			}
			else if (_reader.LocalName == "MergeItem")
			{
				if (mergeGroup == null)
				{
					mergeGroup = new MergeGroup();
				}
				mergeGroup.ItemsToAdd.Add(ParseMergeItem());
			}
			else if (_reader.LocalName == "MergeParameter")
			{
				if (mergeGroup == null)
				{
					mergeGroup = new MergeGroup();
				}
				mergeGroup.Parameters.Add(ParseMergeParameter());
			}
			else
			{
				if (mergeGroup == null)
				{
					mergeGroup = new MergeGroup();
				}
				string mocCode = _reader.ReadOuterXml();
				MergeItem item = new MergeItem(DPath.Parse("."), mocCode, isPrimary: true);
				mergeGroup.ItemsToAdd.Add(item);
			}
		}
		if (mergeGroup != null)
		{
			mergeScript.MergeGroups.Add(mergeGroup);
		}
		return mergeScript;
	}

	private MergeGroup ParseMergeGroup()
	{
		string text = null;
		while (_reader.MoveToNextAttribute())
		{
			if (_reader.Name == "Path")
			{
				text = _reader.Value;
			}
		}
		MergeGroup mergeGroup = ((text != null) ? new MergeGroup(DPath.Parse(text)) : new MergeGroup());
		if (!_reader.IsEmptyElement)
		{
			while (_reader.Read() && (_reader.NodeType != XmlNodeType.EndElement || !(_reader.Name == "MergeGroup")))
			{
				if (_reader.IsStartElement())
				{
					if (_reader.Name == "MergeItem")
					{
						mergeGroup.ItemsToAdd.Add(ParseMergeItem());
					}
					else if (_reader.Name == "MergeParameter")
					{
						mergeGroup.Parameters.Add(ParseMergeParameter());
					}
				}
			}
		}
		return mergeGroup;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "MergeParameter", Justification = "TODO")]
	private MergeParameter ParseMergeParameter()
	{
		if (!_reader.IsEmptyElement)
		{
			throw new InvalidOperationException("A MergeParameter cannot have content.");
		}
		string replaceToken = null;
		string data = null;
		while (_reader.MoveToNextAttribute())
		{
			if (_reader.Name == "Replace")
			{
				replaceToken = _reader.Value;
			}
			else if (_reader.Name == "Data")
			{
				data = _reader.Value;
			}
		}
		return new MergeParameter(replaceToken, data);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "MergeItem", Justification = "TODO")]
	private MergeItem ParseMergeItem()
	{
		string text = null;
		bool isPrimary = true;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		while (_reader.MoveToNextAttribute())
		{
			if (_reader.Name == "Path")
			{
				text = _reader.Value;
			}
			else if (_reader.Name == "IsPrimary")
			{
				isPrimary = bool.Parse(_reader.Value);
			}
			else
			{
				dictionary.Add(_reader.Name, _reader.Value);
			}
		}
		string empty = string.Empty;
		_reader.MoveToElement();
		if (!_reader.IsEmptyElement)
		{
			_reader.Read();
			empty = _reader.ReadOuterXml();
			empty = empty.Replace("\r", "&#xD;");
			empty = empty.Replace("\n", "&#xA;");
			if (_reader.NodeType != XmlNodeType.EndElement || !(_reader.LocalName == "MergeItem"))
			{
				throw new ModelParserException("A MergeItem may only contain a single element.");
			}
			return new MergeItem(DPath.Parse(text ?? "."), empty, isPrimary, dictionary);
		}
		throw new InvalidOperationException("A MergeItem must have content.");
	}

	public bool IsEmbeddedModel(string ns)
	{
		if (ModelParsers != null)
		{
			foreach (Lazy<IModelParser, IModelParserInfo> modelParser in ModelParsers)
			{
				if (modelParser.Metadata.ParserNamespace == ns)
				{
					return true;
				}
			}
		}
		return false;
	}

	public IModelParser GetParserByNamespace(string ns)
	{
		if (ModelParsers != null)
		{
			foreach (Lazy<IModelParser, IModelParserInfo> modelParser in ModelParsers)
			{
				if (modelParser.Metadata.ParserNamespace == ns)
				{
					return modelParser.Value;
				}
			}
		}
		throw new ModelParserException(string.Format(CultureInfo.CurrentCulture, ExceptionStrings.NoParser, new object[1] { ns }));
	}

	internal ModelParserResult ParseTopLevelElement(string code)
	{
		using MemoryStream input = new MemoryStream(Encoding.UTF8.GetBytes(code));
		XmlReader xmlReader = XmlReader.Create(input);
		xmlReader.Read();
		string text = xmlReader.LookupNamespace(string.Empty);
		string namespaceURI = xmlReader.NamespaceURI;
		IModelParser parserByNamespace;
		if (IsEmbeddedModel(namespaceURI))
		{
			parserByNamespace = GetParserByNamespace(namespaceURI);
		}
		else
		{
			if (!IsEmbeddedModel(text))
			{
				throw new ModelParserException(string.Format(CultureInfo.CurrentCulture, "Cannot find parser for namespaces {0} or {1}.", new object[2] { namespaceURI, text }));
			}
			parserByNamespace = GetParserByNamespace(text);
		}
		parserByNamespace.Initialize(xmlReader, new ModelParserOptions
		{
			LoadingLevel = ModelLoadingLevel.PureModel,
			BadWireHandling = ModelParserBadWireHandling.None,
			Name = _options.Name
		});
		return parserByNamespace.Parse();
	}
}
