using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

[Export]
[PartMetadata("ForRootCatalog", null)]
public class BlockCollectionParserCore
{
	public const string SchemaUri = "http://www.ni.com/X3Block.xsd";

	public const string BuiltinPrefix = "builtin://";

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public X3LanguageProvider X3LanguageProvider { get; set; }

	[Import]
	public EditorStringsModel EditorStringsModel { get; set; }

	public void ParseEditorDefinitions(string filePath, PolyGroupManager polyGroupManager, out List<BlockDefinition> blockList, out List<HardwareDefinition> hardwareList)
	{
		string text = Path.Combine(new string[4]
		{
			Path.GetDirectoryName(filePath),
			"strings",
			X3LanguageProvider.LanguageString,
			Path.GetFileName(filePath)
		});
		try
		{
			EditorStringsModel.Add(text);
		}
		catch (Exception exception)
		{
			X3Log.DebugLog.ReportError(exception, "Error loading string at: " + text);
		}
		blockList = new List<BlockDefinition>();
		hardwareList = new List<HardwareDefinition>();
		using Stream stream = Client.OpenRead(filePath);
		ParseEditorDefinitionsCore(stream, filePath, polyGroupManager, null, blockList, hardwareList);
	}

	public void ParseEditorDefinitionsCore(Stream stream, string filePath, PolyGroupManager polyGroupManager, string implicitModuleName, List<BlockDefinition> blockList, List<HardwareDefinition> hardwareList)
	{
		if (stream == null || stream.Length == 0)
		{
			return;
		}
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreComments = true;
		using XmlReader xmlReader = XmlReader.Create(stream, xmlReaderSettings);
		xmlReader.Read();
		if (xmlReader.IsEmptyElement)
		{
			return;
		}
		while (xmlReader.Read())
		{
			if (!(xmlReader.LocalName == "EditorDefinitions") || xmlReader.IsEmptyElement)
			{
				continue;
			}
			while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (xmlReader.LocalName == "PolyGroups")
				{
					string text = null;
					if (implicitModuleName != null)
					{
						text = implicitModuleName;
					}
					else
					{
						text = xmlReader.GetAttribute("ModuleName");
						polyGroupManager.CreateNewModule(text, Path.GetDirectoryName(filePath));
					}
					TryParsePolyGroups(xmlReader, Path.GetFileName(filePath), text, polyGroupManager, blockList);
				}
				else if (xmlReader.LocalName == "PolyGroupsToRemoveVersionRestriction")
				{
					string attribute = xmlReader.GetAttribute("ModuleName");
					TryParsePolyGroupsToRemoveVersionRestriction(xmlReader, attribute, polyGroupManager);
				}
				else if (xmlReader.LocalName == "Hardwares")
				{
					TryParseHardwares(xmlReader, hardwareList);
				}
			}
		}
	}

	private bool TryParsePolyGroupsToRemoveVersionRestriction(XmlReader xmlReader, string moduleName, PolyGroupManager polyGroupManager)
	{
		if (!xmlReader.IsEmptyElement)
		{
			while (xmlReader.Read())
			{
				if (xmlReader.NodeType == XmlNodeType.EndElement)
				{
					X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("PolyGroupsToRemoveVersionRestriction"), "Warning: xmlReader.LocalName != 'PolyGroupsToRemoveVersionRestriction'");
					break;
				}
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					if (xmlReader.LocalName.Equals("PolyGroup"))
					{
						string attribute = xmlReader.GetAttribute("Name");
						PolyGroup polyGroup = polyGroupManager.GetPolyGroup(attribute);
						if (polyGroup == null)
						{
							X3Log.DebugLog.Assert(condition: false, string.Concat(" Cannot find PolyGroup ", polyGroup, " to show in Retail."));
						}
						else
						{
							polyGroup.Flags.RemoveAll((string t) => t.Equals("EducationOnly", StringComparison.Ordinal) || t.Equals("RetailOnly", StringComparison.Ordinal));
						}
					}
					if (!xmlReader.IsEmptyElement)
					{
						xmlReader.Read();
						if (xmlReader.NodeType != XmlNodeType.EndElement)
						{
							xmlReader.Read();
						}
					}
					continue;
				}
				return false;
			}
		}
		return true;
	}

	private bool TryParseBlocks(XmlReader xmlReader, string xmlFileName, PolyGroup polyGroup, List<BlockDefinition> blocks)
	{
		return TryParseBlocksCore(xmlReader, xmlFileName, polyGroup, blocks, new Stack<CategoryInfo>());
	}

	private bool TryParseBlocksCore(XmlReader xmlReader, string xmlFileName, PolyGroup polyGroup, List<BlockDefinition> blocks, Stack<CategoryInfo> categoryStack)
	{
		Stack<CategoryInfo> categoryStack2 = new Stack<CategoryInfo>(categoryStack);
		if (!xmlReader.IsEmptyElement)
		{
			while (xmlReader.Read())
			{
				if (xmlReader.NodeType == XmlNodeType.EndElement)
				{
					X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("PolyGroup") || xmlReader.LocalName.Equals("Category"), "Warning xmlReader.LocalName != 'PolyGroup' or 'Category'");
					break;
				}
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					if (xmlReader.LocalName.Equals("Parameter"))
					{
						ParamInfo paramInfo = ParseParamInfo(xmlReader, polyGroup, sanityCheckParameter: true);
						if (paramInfo != null)
						{
							polyGroup.AddParamInfo(paramInfo);
						}
						continue;
					}
					if (xmlReader.LocalName.Equals("Block"))
					{
						if (TryParseBlock(xmlReader, xmlFileName, categoryStack2, polyGroup, out var block))
						{
							blocks.Add(block);
							continue;
						}
						return false;
					}
					if (xmlReader.LocalName.Equals("Category"))
					{
						string attribute = xmlReader.GetAttribute("Name");
						Stack<string> stack = new Stack<string>(categoryStack.Select((CategoryInfo t) => t.Name));
						stack.Push(attribute);
						string displayNameForCategory = EditorStringsModel.GetDisplayNameForCategory(polyGroup.ModuleName, polyGroup.Name, stack);
						categoryStack.Push(new CategoryInfo(attribute, displayNameForCategory));
						TryParseBlocksCore(xmlReader, xmlFileName, polyGroup, blocks, categoryStack);
						categoryStack.Pop();
						continue;
					}
					if (xmlReader.LocalName.Equals("Hardware"))
					{
						if (NEWTryParseHardware(xmlReader, out var hardware))
						{
							polyGroup.Hardware = hardware;
							continue;
						}
						return false;
					}
					if (xmlReader.LocalName.Equals("Flags"))
					{
						if (!xmlReader.IsEmptyElement)
						{
							xmlReader.Read();
							if (xmlReader.NodeType != XmlNodeType.EndElement)
							{
								string value = xmlReader.Value;
								xmlReader.Read();
								char[] separator = new char[2] { ',', ' ' };
								polyGroup.Flags.AddRange(value.Split(separator, StringSplitOptions.RemoveEmptyEntries));
							}
						}
						continue;
					}
					return false;
				}
				return false;
			}
		}
		return true;
	}

	private string GetImageAbsolutePathAllowingBuiltin(string xmlFilePath, string fileName)
	{
		if (fileName != null && fileName.StartsWith("builtin://"))
		{
			return Client.AbsolutizePath(Path.Combine(Pseudopaths.BuiltinBlockImagesDirectory, fileName.Substring("builtin://".Length)));
		}
		if (xmlFilePath != null && fileName != null)
		{
			return GetImageAbsolutePathNoBuiltin(xmlFilePath, fileName);
		}
		return null;
	}

	internal static string GetImageAbsolutePathNoBuiltin(string xmlFilePath, string fileName)
	{
		return Path.Combine(Path.GetDirectoryName(xmlFilePath), "images", fileName);
	}

	private bool TryParseBlock(XmlReader xmlReader, string xmlFileName, Stack<CategoryInfo> categoryStack, PolyGroup polyGroup, out BlockDefinition block)
	{
		block = new BlockDefinition(polyGroup);
		if (!xmlReader.IsEmptyElement && xmlReader.Read())
		{
			if (xmlReader.NodeType == XmlNodeType.EndElement)
			{
				X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("Block"), "Warning: xmlReader.LocalName != Block");
			}
			else
			{
				if (xmlReader.NodeType != XmlNodeType.Element)
				{
					return false;
				}
				while (xmlReader.NodeType != XmlNodeType.EndElement)
				{
					if (xmlReader.LocalName.Equals("Mode"))
					{
						block.Mode = xmlReader.ReadElementContentAsString();
						block.DisplayName = EditorStringsModel.GetDisplayNameForBlock(block.PolyGroup.ModuleName, block.PolyGroup.Name, block.Mode);
						block.ShortDisplayName = EditorStringsModel.GetShortDisplayNameForBlock(block.PolyGroup.ModuleName, block.PolyGroup.Name, block.Mode);
						block.LinkOverride = EditorStringsModel.GetLinkOverrideForBlock(block.PolyGroup.ModuleName, block.PolyGroup.Name, block.Mode);
						if (block.BlockFamily != BlockFamily.My)
						{
							block.Description = EditorStringsModel.GetDescriptionForBlock(block.PolyGroup.ModuleName, block.PolyGroup.Name, block.Mode);
						}
					}
					else if (block.BlockFamily == BlockFamily.My && xmlReader.LocalName.Equals("Description"))
					{
						block.Description = xmlReader.ReadElementContentAsString();
					}
					else if (xmlReader.LocalName.Equals("RedundantDisplayName"))
					{
						if (!xmlReader.IsEmptyElement)
						{
							xmlReader.Read();
						}
						xmlReader.Read();
						block.RedundantDisplayName = true;
					}
					else if (xmlReader.LocalName.Equals("Reference"))
					{
						X3Log.DebugLog.Assert(xmlReader.IsEmptyElement, "Warning: xmlReader.IsEmptyElement not an empty element");
						string attribute = xmlReader.GetAttribute("Type");
						if (attribute != null && Enum.TryParse<ReferenceType>(attribute, out var result))
						{
							block.ReferenceType = result;
						}
						if (block.ReferenceType == ReferenceType.VILib)
						{
							string attribute2 = xmlReader.GetAttribute("SubType");
							if (attribute2 != null && Enum.TryParse<ReferenceSubType>(attribute2, out var result2))
							{
								block.ReferenceSubType = result2;
							}
							else
							{
								block.ReferenceSubType = ReferenceSubType.ConfigurableMethodCall;
							}
						}
						if (block.BlockFamily == BlockFamily.My)
						{
							block.ReferenceName = Path.GetFileNameWithoutExtension(xmlFileName);
						}
						else
						{
							block.ReferenceName = xmlReader.GetAttribute("Name");
						}
						xmlReader.Read();
					}
					else if (xmlReader.LocalName.Equals("Flags"))
					{
						string text = xmlReader.ReadElementContentAsString();
						char[] separator = new char[2] { ',', ' ' };
						block.Flags.AddRange(text.Split(separator, StringSplitOptions.RemoveEmptyEntries));
					}
					else if (xmlReader.LocalName.Equals("BlockIcon"))
					{
						string attribute3 = xmlReader.GetAttribute("Path");
						if (!string.IsNullOrEmpty(attribute3))
						{
							block.SetNonDefaultBlockIconPath(GetImageAbsolutePathNoBuiltin(polyGroup.DefiningEditorDefinitionPath, attribute3));
						}
						xmlReader.Read();
					}
					else if (xmlReader.LocalName.Equals("PaletteInfo"))
					{
						block.PaletteInfo = new PaletteInfo();
						string attribute4 = xmlReader.GetAttribute("IconPath");
						block.PaletteInfo.IconPath = attribute4;
						string attribute5 = xmlReader.GetAttribute("Weight");
						if (X3Serialization.TryParseDouble(attribute5, out var result3))
						{
							block.PaletteInfo.Weight = result3;
						}
						string attribute6 = xmlReader.GetAttribute("HelpId");
						if (!string.IsNullOrEmpty(attribute6))
						{
							block.PaletteInfo.HelpId = attribute6;
						}
						xmlReader.Read();
					}
					else if (xmlReader.LocalName.Equals("ParameterReference"))
					{
						string name = xmlReader.GetAttribute("Name");
						ParamInfo paramInfo = polyGroup.ParamInfoList.Where((ParamInfo t) => t.Name.Equals(name, StringComparison.Ordinal)).FirstOrDefault();
						if (paramInfo != null)
						{
							if (paramInfo.ModeCanSpecifyProperties)
							{
								paramInfo = paramInfo.CloneForMode(GetDefaultValueRespectingEduRetail(xmlReader), xmlReader.GetAttribute("DataType"), xmlReader.GetAttribute("CompilerDirectives"), xmlReader.GetAttribute("Direction"), GetImageAbsolutePathAllowingBuiltin(polyGroup.DefiningEditorDefinitionPath, xmlReader.GetAttribute("Identification")), GetImageAbsolutePathAllowingBuiltin(polyGroup.DefiningEditorDefinitionPath, xmlReader.GetAttribute("Configuration")));
							}
							if (paramInfo != null)
							{
								block.ParamInfoList.Add(paramInfo);
							}
						}
						else
						{
							X3Log.DebugLog.Assert(condition: false, " Cannot find ParameterReference: " + name);
						}
						xmlReader.Read();
					}
					else if (xmlReader.LocalName.Equals("ParamInfo"))
					{
						ParamInfo paramInfo2 = ParseParamInfo(xmlReader, polyGroup, sanityCheckParameter: false);
						xmlReader.Read();
						if (paramInfo2 != null)
						{
							block.ParamInfoList.Add(paramInfo2);
						}
					}
					else if (xmlReader.LocalName.Equals("BlockInterface"))
					{
						string text2 = xmlReader.ReadElementContentAsString();
						if (text2 != null && Enum.TryParse<BlockInterface>(text2, out var result4))
						{
							block.BlockInterface = result4;
						}
					}
					else if (xmlReader.LocalName.Equals("HardwarePageTreatment"))
					{
						string text3 = xmlReader.ReadElementContentAsString();
						if (text3 != null && Enum.TryParse<HardwarePageTreatment>(text3, out var result5))
						{
							block.HardwarePageTreatment = result5;
						}
					}
					else if (xmlReader.LocalName.Equals("Hardware"))
					{
						block.Hardware = xmlReader.ReadElementContentAsString();
					}
					else if (xmlReader.LocalName.Equals("HardwareModeInfo"))
					{
						NEWHardwareModeInfo hardwareModeInfo = null;
						string attribute7 = xmlReader.GetAttribute("Name");
						string attribute8 = xmlReader.GetAttribute("AlternativeName");
						string attribute9 = xmlReader.GetAttribute("ID");
						string attribute10 = xmlReader.GetAttribute("Unit");
						string attribute11 = xmlReader.GetAttribute("Range");
						double[] array = ParseRangeScale(attribute11);
						X3Serialization.TryParseBoolean(xmlReader.GetAttribute("IsAccumulator"), out var result6);
						if (!string.IsNullOrEmpty(attribute7) && X3Serialization.TryParseInt32(attribute9, out var result7))
						{
							if (!X3Serialization.TryParseInt32(xmlReader.GetAttribute("DataloggingModeID"), out var result8))
							{
								result8 = result7;
							}
							if (!X3Serialization.TryParseInt32(xmlReader.GetAttribute("DataloggingDatasetIndex"), out var result9))
							{
								result9 = 0;
							}
							hardwareModeInfo = new NEWHardwareModeInfo(attribute7, attribute8, result7, attribute10, array[0], array[1], result6, result8, result9);
						}
						block.HardwareModeInfo = hardwareModeInfo;
						xmlReader.Read();
					}
					else
					{
						xmlReader.Read();
					}
				}
				block.FlowContextHelp = EditorStringsModel.GetFlowContextHelp(block);
				polyGroup.AddBlock(block);
				block.CategoryStack = categoryStack;
				X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("Block"), "Warning: xmlReader.LocalName != 'Block'");
			}
		}
		return true;
	}

	private ParamInfo ParseParamInfo(XmlReader xmlReader, PolyGroup polyGroup, bool sanityCheckParameter)
	{
		string attribute = xmlReader.GetAttribute("Name");
		string displayNameForParameter = EditorStringsModel.GetDisplayNameForParameter(polyGroup.ModuleName, polyGroup.Name, attribute);
		string linkingNameForParameter = EditorStringsModel.GetLinkingNameForParameter(polyGroup.ModuleName, polyGroup.Name, attribute);
		string descriptionForParameter = EditorStringsModel.GetDescriptionForParameter(polyGroup.ModuleName, polyGroup.Name, attribute);
		string attribute2 = xmlReader.GetAttribute("Visibility");
		string attribute3 = xmlReader.GetAttribute("ConfigurationType");
		string attribute4 = xmlReader.GetAttribute("Identification");
		string imageAbsolutePathAllowingBuiltin = GetImageAbsolutePathAllowingBuiltin(polyGroup.DefiningEditorDefinitionPath, attribute4);
		string attribute5 = xmlReader.GetAttribute("Configuration");
		string imageAbsolutePathAllowingBuiltin2 = GetImageAbsolutePathAllowingBuiltin(polyGroup.DefiningEditorDefinitionPath, attribute5);
		string attribute6 = xmlReader.GetAttribute("ValueDisplay");
		string imageAbsolutePathAllowingBuiltin3 = GetImageAbsolutePathAllowingBuiltin(polyGroup.DefiningEditorDefinitionPath, attribute6);
		string attribute7 = xmlReader.GetAttribute("DataType");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string attribute8 = xmlReader.GetAttribute("Direction");
		string defaultValueRespectingEduRetail = GetDefaultValueRespectingEduRetail(xmlReader);
		string attribute9 = xmlReader.GetAttribute("MinValue");
		string attribute10 = xmlReader.GetAttribute("MaxValue");
		string attribute11 = xmlReader.GetAttribute("CompilerDirectives");
		List<X3TerminalCompilerDirective> compilerDirectives = ParseCompilerDirectives(attribute11);
		bool result = false;
		string attribute12 = xmlReader.GetAttribute("ModeCanSpecifyProperties");
		if (attribute12 != null && !X3Serialization.TryParseBoolean(attribute12, out result))
		{
			result = false;
		}
		string attribute13 = xmlReader.GetAttribute("MaxInputLength");
		string attribute14 = xmlReader.GetAttribute("SpecialTerminalIsBrickFileName");
		xmlReader.MoveToElement();
		while (xmlReader.MoveToNextAttribute())
		{
			dictionary[xmlReader.Name] = xmlReader.Value;
		}
		xmlReader.MoveToElement();
		ParamInfo result2 = null;
		if (attribute != null)
		{
			try
			{
				result2 = new ParamInfo(attribute, displayNameForParameter, linkingNameForParameter, descriptionForParameter, attribute2, imageAbsolutePathAllowingBuiltin, imageAbsolutePathAllowingBuiltin2, imageAbsolutePathAllowingBuiltin3, attribute7, defaultValueRespectingEduRetail, attribute9, attribute10, attribute8, attribute3, attribute13, attribute14, compilerDirectives, dictionary, result, sanityCheckParameter);
			}
			catch (ArgumentException)
			{
				X3Log.DebugLog.Assert(condition: false, " Failure constructing ParamInfo");
			}
		}
		return result2;
	}

	internal static List<X3TerminalCompilerDirective> ParseCompilerDirectives(string compilerDirectivesString)
	{
		List<X3TerminalCompilerDirective> list = new List<X3TerminalCompilerDirective>();
		if (compilerDirectivesString != null)
		{
			char[] separator = new char[2] { ',', ' ' };
			string[] array = compilerDirectivesString.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (Enum.TryParse<X3TerminalCompilerDirective>(text, ignoreCase: false, out var result))
				{
					list.Add(result);
				}
				else
				{
					X3Log.DebugLog.Assert(condition: false, " Unrecognized directive string: " + text);
				}
			}
		}
		return list;
	}

	private string GetDefaultValueRespectingEduRetail(XmlReader xmlReader)
	{
		string attribute = xmlReader.GetAttribute("EducationDefaultValue");
		string attribute2 = xmlReader.GetAttribute("RetailDefaultValue");
		if (ConfigTokens.EducationVersion && attribute != null)
		{
			return attribute;
		}
		if (!ConfigTokens.EducationVersion && attribute2 != null)
		{
			return attribute2;
		}
		return xmlReader.GetAttribute("DefaultValue");
	}

	private bool TryParsePolyGroups(XmlReader xmlReader, string xmlFileName, string moduleName, PolyGroupManager polyGroupManager, List<BlockDefinition> blocks)
	{
		if (!xmlReader.IsEmptyElement)
		{
			while (xmlReader.Read())
			{
				if (xmlReader.NodeType == XmlNodeType.EndElement)
				{
					X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("PolyGroups"), "Warning: xmlReader.LocalName != 'PolyGroups'");
					break;
				}
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					if (xmlReader.LocalName.Equals("PolyGroup"))
					{
						string attribute = xmlReader.GetAttribute("BlockFamily");
						if (attribute != null && Enum.TryParse<BlockFamily>(attribute, out var result))
						{
							string text = xmlReader.GetAttribute("Name");
							if (string.IsNullOrEmpty(text) && result == BlockFamily.My)
							{
								text = "MyBlockPolyGroupTemporaryName_80169500-4BF0-48B5-A440-0E53A1BACD44";
							}
							if (!string.IsNullOrEmpty(text))
							{
								PolyGroup polyGroup = polyGroupManager.GetPolyGroup(text);
								X3Log.DebugLog.Assert(polyGroup == null, "Warning: Cannot define PolyGroup in more than one file.");
								if (polyGroup == null)
								{
									string nonDefaultPolyGroupIconBaseName = null;
									if (result == BlockFamily.My)
									{
										nonDefaultPolyGroupIconBaseName = xmlReader.GetAttribute("IconBaseName");
									}
									string displayNameForPolyGroup = EditorStringsModel.GetDisplayNameForPolyGroup(moduleName, text);
									string displayNamePrefixForPolyGroup = EditorStringsModel.GetDisplayNamePrefixForPolyGroup(moduleName, text);
									PolyGroup polyGroup2 = polyGroupManager.AddPolyGroup(text, displayNameForPolyGroup, displayNamePrefixForPolyGroup, result, moduleName, nonDefaultPolyGroupIconBaseName);
									TryParseBlocks(xmlReader, xmlFileName, polyGroup2, blocks);
									continue;
								}
								X3Log.DebugLog.Assert(condition: false, " Unknown block family");
							}
						}
					}
					if (!xmlReader.IsEmptyElement)
					{
						xmlReader.Skip();
					}
					continue;
				}
				return false;
			}
		}
		return true;
	}

	private static bool TryParseHardwares(XmlReader xmlReader, List<HardwareDefinition> hardwares)
	{
		if (!xmlReader.IsEmptyElement)
		{
			while (xmlReader.Read())
			{
				if (xmlReader.NodeType == XmlNodeType.EndElement)
				{
					X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("Hardwares"), "Warning: xmlReader.LocalName != 'Hardwares'");
					break;
				}
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					if (xmlReader.LocalName.Equals("Hardware"))
					{
						if (TryParseHardware(xmlReader, out var hardware))
						{
							hardwares.Add(hardware);
							continue;
						}
						return false;
					}
					return false;
				}
				return false;
			}
		}
		return true;
	}

	private static bool TryParseHardware(XmlReader xmlReader, out HardwareDefinition hardware)
	{
		hardware = new HardwareDefinition();
		if (!xmlReader.IsEmptyElement && xmlReader.Read())
		{
			if (xmlReader.NodeType == XmlNodeType.EndElement)
			{
				X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("Hardware"), "Warning: xmlReader.LocalName != 'Hardware'");
			}
			else
			{
				if (xmlReader.NodeType != XmlNodeType.Element)
				{
					return false;
				}
				while (xmlReader.NodeType != XmlNodeType.EndElement)
				{
					if (xmlReader.LocalName.Equals("Name"))
					{
						hardware.Name = xmlReader.ReadElementContentAsString();
					}
					else if (xmlReader.LocalName.Equals("Label"))
					{
						hardware.Label = xmlReader.ReadElementContentAsString();
					}
					else if (xmlReader.LocalName.Equals("Target"))
					{
						hardware.Target = xmlReader.ReadElementContentAsString();
					}
					else if (xmlReader.LocalName.Equals("Direction"))
					{
						hardware.Direction = xmlReader.ReadElementContentAsString();
					}
					else if (xmlReader.LocalName.Equals("AutoID"))
					{
						hardware.AutoID = xmlReader.ReadElementContentAsString();
					}
					else if (xmlReader.LocalName.Equals("ColorHEX"))
					{
						hardware.Color = ColorHelper.ConvertHexStringToSolidColorBrush(xmlReader.ReadElementContentAsString());
					}
					else if (xmlReader.LocalName.Equals("RangeScale"))
					{
						double[] array = ParseRangeScale(xmlReader.ReadElementContentAsString());
						hardware.RangeScaleMin = array[0];
						hardware.RangeScaleMax = array[1];
					}
					else if (xmlReader.LocalName.Equals("HardwareIcon"))
					{
						string attribute = xmlReader.GetAttribute("Path");
						if (attribute != null)
						{
							hardware.HardwareIconPath = attribute;
						}
						xmlReader.Read();
					}
					else if (xmlReader.LocalName.Equals("Mode"))
					{
						string attribute2 = xmlReader.GetAttribute("Name");
						string attribute3 = xmlReader.GetAttribute("ID");
						string attribute4 = xmlReader.GetAttribute("Unit");
						if (X3Serialization.TryParseInt32(attribute3, out var result) && attribute2 != null)
						{
							hardware.ModeInfoList.Add(new HardwareModeInfo(attribute2, result, attribute4));
						}
						xmlReader.Read();
					}
					else
					{
						xmlReader.Read();
					}
				}
				X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("Hardware"), "Warning: xmlReader.LocalName != 'Hardware'");
			}
		}
		return true;
	}

	private static bool NEWTryParseHardware(XmlReader xmlReader, out NEWHardwareDefinition hardware)
	{
		hardware = new NEWHardwareDefinition();
		if (!xmlReader.IsEmptyElement && xmlReader.Read())
		{
			if (xmlReader.NodeType == XmlNodeType.EndElement)
			{
				X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("Hardware"), "Warning: xmlReader.LocalName != 'Hardware'");
			}
			else
			{
				if (xmlReader.NodeType != XmlNodeType.Element)
				{
					return false;
				}
				while (xmlReader.NodeType != XmlNodeType.EndElement)
				{
					if (xmlReader.LocalName.Equals("Direction"))
					{
						if (Enum.TryParse<PortDirection>(xmlReader.ReadElementContentAsString(), out var result))
						{
							hardware.Direction = result;
						}
					}
					else if (xmlReader.LocalName.Equals("EV3AutoID"))
					{
						hardware.EV3AutoID = xmlReader.ReadElementContentAsString();
					}
					else if (xmlReader.LocalName.Equals("OtherAutoID"))
					{
						hardware.OtherAutoIDs.Add(xmlReader.ReadElementContentAsString());
					}
					else if (xmlReader.LocalName.Equals("EV3PlotColor"))
					{
						hardware.EV3PlotColor = xmlReader.ReadElementContentAsString().ToUpper();
					}
					else if (xmlReader.LocalName.Equals("NXTPlotColor"))
					{
						hardware.NXTPlotColor = xmlReader.ReadElementContentAsString().ToUpper();
					}
					else if (xmlReader.LocalName.Equals("AlternativePolyGroupName"))
					{
						hardware.AlternativePolyGroupNames.Add(xmlReader.ReadElementContentAsString());
					}
					else if (xmlReader.LocalName.Equals("Unit"))
					{
						hardware.Units.Add(xmlReader.ReadElementContentAsString());
					}
					else if (xmlReader.LocalName.Equals("DefaultPort"))
					{
						hardware.DefaultPort = xmlReader.ReadElementContentAsString();
					}
					else
					{
						xmlReader.Read();
					}
				}
				X3Log.DebugLog.Assert(xmlReader.LocalName.Equals("Hardware"), "Warning: xmlReader.LocalName != 'Hardware'");
			}
		}
		return true;
	}

	private static double[] ParseRangeScale(string rangeScale)
	{
		string[] array = rangeScale.Split(new char[1] { ',' });
		double[] array2 = new double[array.Length];
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			if (X3Serialization.TryParseDouble(array[i], out var result))
			{
				array2[i] = result;
				continue;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			return array2;
		}
		return new double[2] { 0.0, 1.0 };
	}

	public static bool TryParseDataType(string text, out IDataType dataType)
	{
		dataType = null;
		try
		{
			if (text != null)
			{
				dataType = MixedInlineConverter.ToDataType(text);
			}
		}
		catch (Exception)
		{
		}
		return dataType != null;
	}

	internal void ParseMutationDefinitions(string filePath, out List<ConfigurableMethodCallTerminalMutationEntry> terminalMutationEntries)
	{
		terminalMutationEntries = new List<ConfigurableMethodCallTerminalMutationEntry>();
		if (!Client.FileExists(filePath))
		{
			return;
		}
		using Stream stream = Client.OpenRead(filePath);
		XDocument xDocument = XDocument.Load(stream);
		IEnumerable<XElement> enumerable = xDocument.Element("BlocksMutation").Elements("TerminalMutation");
		foreach (XElement item in enumerable)
		{
			string text = (string)item.Attribute("VIFileName");
			bool flag = ((bool?)item.Attribute("MutateAllVIs")) ?? false;
			string text2 = (string)item.Attribute("OldTerminalName");
			string text3 = (string)item.Attribute("NewTerminalName");
			string newVIFileName = (string)item.Attribute("NewVIFileName");
			string input = (string)item.Attribute("VersionMutationOccurred");
			string text4 = (string)item.Attribute("NewTerminalDataType");
			IDataType dataType = null;
			Version versionMutationOccurred = Version.Parse(input);
			if ((text4 == null || TryParseDataType(text4, out dataType)) && (flag || !string.IsNullOrEmpty(text)) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
			{
				terminalMutationEntries.Add(new ConfigurableMethodCallTerminalMutationEntry(text, flag, text2, text3, newVIFileName, versionMutationOccurred, dataType));
				continue;
			}
			throw new InvalidParseException("something inconsistent parsing terminalMutation");
		}
	}
}
