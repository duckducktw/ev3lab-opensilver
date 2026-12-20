using System;
using System.ComponentModel.Composition;
using System.IO;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

[Export]
public class DefinitionParser
{
	[Import]
	public IClient Client { get; set; }

	[Import]
	public IX3Editor X3Editor { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public ValueDisplayDefinition ParseValueDisplayDefinition(string pathToDefinition)
	{
		return ParseCore(pathToDefinition, forConfiguration: false);
	}

	public ValueDisplayDefinition ParseConfigurationDefinition(string pathToDefinition)
	{
		return ParseCore(pathToDefinition, forConfiguration: true);
	}

	private ValueDisplayDefinition ParseCore(string pathToDefinition, bool forConfiguration)
	{
		ValueDisplayDefinition valueDisplayDefinition = null;
		try
		{
			if (string.IsNullOrEmpty(pathToDefinition))
			{
				valueDisplayDefinition = new ValueDisplayDefinition(DefinitionType.Static, pathToDefinition, null, null);
				valueDisplayDefinition.Entries.Add(new ValueDisplayDefault(null));
			}
			else if (!Path.GetExtension(pathToDefinition).Equals(".xml", StringComparison.OrdinalIgnoreCase))
			{
				valueDisplayDefinition = new ValueDisplayDefinition(DefinitionType.Static, pathToDefinition, null, null);
				valueDisplayDefinition.Entries.Add(new ValueDisplayStatic());
			}
			else
			{
				using Stream input = Client.OpenRead(pathToDefinition);
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.IgnoreWhitespace = true;
				xmlReaderSettings.IgnoreComments = true;
				XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
				xmlReader.Read();
				if (!xmlReader.IsEmptyElement)
				{
					while (xmlReader.Read())
					{
						if (xmlReader.LocalName == "Definition")
						{
							valueDisplayDefinition = ParseDefinition(pathToDefinition, forConfiguration, null, xmlReader);
							break;
						}
					}
				}
			}
		}
		catch (Exception)
		{
			valueDisplayDefinition = new ValueDisplayDefinition(DefinitionType.Static, pathToDefinition, null, null);
			if (!forConfiguration)
			{
				valueDisplayDefinition.Entries.Add(new ValueDisplayDefault(null));
			}
		}
		return valueDisplayDefinition;
	}

	private ValueDisplayDefinition ParseDefinition(string pathToDefinition, bool forConfiguration, string imageNameBase, XmlReader xmlReader)
	{
		string attribute = xmlReader.GetAttribute("Type");
		string attribute2 = xmlReader.GetAttribute("TerminalName");
		string attribute3 = xmlReader.GetAttribute("ImageNameBase");
		if (imageNameBase == null)
		{
			imageNameBase = ((attribute3 != null) ? attribute3 : (string.IsNullOrEmpty(pathToDefinition) ? string.Empty : Path.GetFileNameWithoutExtension(pathToDefinition)));
		}
		else if (attribute3 != null)
		{
			X3Log.DebugLog.Assert(condition: false, " Can only specify ImageNameBase in top-level definition");
		}
		if (!Enum.TryParse<DefinitionType>(attribute, out var result))
		{
			throw new InvalidParseException("Invalid definition type");
		}
		ValueDisplayDefinition valueDisplayDefinition = new ValueDisplayDefinition(result, pathToDefinition, imageNameBase, attribute2);
		ValueDisplayStringHelper valueDisplayStringHelper = new ValueDisplayStringHelper(pathToDefinition, Client, X3Editor);
		xmlReader.Read();
		while (xmlReader.NodeType != XmlNodeType.EndElement)
		{
			ValueDisplayEntry valueDisplayEntry = null;
			string attribute4 = xmlReader.GetAttribute("ImageSuffix");
			if (xmlReader.LocalName == "Range")
			{
				if (forConfiguration)
				{
					throw new InvalidParseException("Unsupported entry type");
				}
				string attribute5 = xmlReader.GetAttribute("Start");
				string attribute6 = xmlReader.GetAttribute("StartInclusive");
				string attribute7 = xmlReader.GetAttribute("End");
				string attribute8 = xmlReader.GetAttribute("EndInclusive");
				valueDisplayEntry = result switch
				{
					DefinitionType.Double => (ValueDisplayEntry)new ValueDisplayRangeDouble(attribute5, attribute6, attribute7, attribute8, attribute4), 
					DefinitionType.Integer => new ValueDisplayRangeInt(attribute5, attribute6, attribute7, attribute8, attribute4), 
					_ => throw new ArgumentException("Unsupported range type"), 
				};
			}
			else if (xmlReader.LocalName == "Point")
			{
				string attribute9 = xmlReader.GetAttribute("Value");
				string attribute10 = xmlReader.GetAttribute("Name");
				string attribute11 = xmlReader.GetAttribute("IgnoreImageInAdorner");
				string text = null;
				if (attribute10 != null)
				{
					text = valueDisplayStringHelper.GetString(attribute10);
				}
				ValueDisplayPoint valueDisplayPoint = null;
				valueDisplayPoint = result switch
				{
					DefinitionType.Double => (ValueDisplayPoint)new ValueDisplayPointDouble(attribute9, attribute4), 
					DefinitionType.Integer => new ValueDisplayPointInt(attribute9, attribute4), 
					DefinitionType.Boolean => new ValueDisplayPointBoolean(attribute9, attribute4), 
					DefinitionType.String => new ValueDisplayPointString(attribute9, attribute4), 
					_ => throw new ArgumentException("Unsupported point type"), 
				};
				if (text == null)
				{
					if (result == DefinitionType.Boolean)
					{
						ValueDisplayPointBoolean valueDisplayPointBoolean = (ValueDisplayPointBoolean)valueDisplayPoint;
						text = ((!valueDisplayPointBoolean.ParsedValue) ? Blocks.BooleanFalse : Blocks.BooleanTrue);
					}
					else
					{
						text = valueDisplayPoint.StringValue;
					}
				}
				valueDisplayPoint.DisplayName = text;
				if (!string.IsNullOrEmpty(attribute11) && X3Serialization.TryParseBoolean(attribute11, out var result2))
				{
					valueDisplayPoint.IgnoreImageInAdorner = result2;
				}
				valueDisplayEntry = valueDisplayPoint;
			}
			else if (xmlReader.LocalName == "Wired")
			{
				valueDisplayEntry = new ValueDisplayWired(attribute4);
			}
			else if (xmlReader.LocalName == "Default")
			{
				if (forConfiguration)
				{
					throw new InvalidParseException("Unsupported entry type");
				}
				valueDisplayEntry = new ValueDisplayDefault(attribute4);
			}
			if (valueDisplayEntry != null)
			{
				valueDisplayDefinition.Entries.Add(valueDisplayEntry);
				if (xmlReader.IsEmptyElement)
				{
					xmlReader.Read();
					continue;
				}
				xmlReader.Read();
				if (xmlReader.LocalName == "Definition")
				{
					valueDisplayEntry.SubDefinition = ParseDefinition(pathToDefinition, forConfiguration: false, imageNameBase, xmlReader);
				}
				xmlReader.Read();
			}
			else
			{
				xmlReader.Read();
			}
		}
		xmlReader.Read();
		return valueDisplayDefinition;
	}
}
