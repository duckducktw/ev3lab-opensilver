using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.Linq;
using System.Xml.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(PaletteModel))]
public class PaletteModel : IPartImportsSatisfiedNotification, IGoToPalette
{
	private const string SubCallIdPrefix = "n";

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public BlockCollectionModel BlocksModel { get; set; }

	[Import]
	public IApplicationFeatureSet ApplicationFeatureSet { get; set; }

	public List<PaletteElementCategory> RootCategories { get; private set; }

	public IUserInterface UI { get; set; }

	public event EventHandler<EventArgs> PaletteModelUpdated;

	public event EventHandler<GoToPaletteEventArgs> GoToPalette;

	public PaletteModel()
	{
		RootCategories = new List<PaletteElementCategory>
		{
			new PaletteElementCategory("Action", string.Empty, MessagesWarningsErrors.PaletteNameAction, "Action", 0.5),
			new PaletteElementCategory("Flow", string.Empty, MessagesWarningsErrors.PaletteNameFlow, "FlowControl", 0.5),
			new PaletteElementCategory("Sensor", string.Empty, MessagesWarningsErrors.PaletteNameSensor, "Sensor", 0.5),
			new PaletteElementCategory("Data", string.Empty, MessagesWarningsErrors.PaletteNameData, "DataOperations", 0.5),
			new PaletteElementCategory("Advanced", string.Empty, MessagesWarningsErrors.PaletteNameAdvanced, "Advanced", 0.5),
			new PaletteElementCategory("My Blocks", string.Empty, MessagesWarningsErrors.PaletteNameMyBlocks, "My", 0.5)
		};
	}

	public void RefreshPalettes()
	{
		foreach (PaletteElementCategory rootCategory in RootCategories)
		{
			rootCategory.Elements.Clear();
		}
		UpdatePaletteModel(BlocksModel.Blocks);
	}

	public void OnImportsSatisfied()
	{
		UI = Host.CompositionContainer.GetExportedValue<IUserInterface>();
		BlocksModel.Blocks.CollectionChanged += Blocks_CollectionChanged;
		RefreshPalettes();
	}

	private void Blocks_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			UpdatePaletteModel(e.NewItems);
		}
		if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			RemoveItemsFromPalette(e.OldItems);
		}
	}

	private void UpdatePaletteModel(IList blocks)
	{
		foreach (BlockDefinition block in blocks)
		{
			if (block.BlockFamily != BlockFamily.Undefined)
			{
				CreateAndInsertPaletteItem(block);
			}
		}
		if (PaletteModelUpdated != null)
		{
			PaletteModelUpdated(this, null);
		}
	}

	private void CreateAndInsertPaletteItem(BlockDefinition block)
	{
		if (block != null && block.PaletteInfo != null && BlocksModel.IsAvailableInThisEduRetailVersion(block) && BlocksModel.IsAvailableRespectingDeveloperOnly(block))
		{
			X3Log.DebugLog.Assert(block.BlockFamily != BlockFamily.Undefined, "Warning: block.BlockFamily != BlockFamily.Undefined");
			X3PaletteElementLeaf x3PaletteElementLeaf = null;
			if (block.ReferenceType == ReferenceType.None)
			{
				throw new NotImplementedException();
			}
			x3PaletteElementLeaf = new X3PaletteElementLeaf(block);
			if (x3PaletteElementLeaf != null)
			{
				AddLeafToCorrectRootCategory(block.BlockFamily, x3PaletteElementLeaf);
			}
		}
	}

	private bool AddLeafToCorrectRootCategory(BlockFamily blockFamily, PaletteElementLeaf leaf)
	{
		foreach (PaletteElementCategory rootCategory in RootCategories)
		{
			if (rootCategory.UniqueId == blockFamily.ToString())
			{
				rootCategory.Elements.Add(leaf);
				return true;
			}
		}
		return false;
	}

	private void RemoveItemsFromPalette(IList blocks)
	{
		foreach (BlockDefinition block in blocks)
		{
			RemoveItemFromPalette(block);
		}
		if (PaletteModelUpdated != null)
		{
			PaletteModelUpdated(this, null);
		}
	}

	private void RemoveItemFromPalette(BlockDefinition block)
	{
		PaletteElementCategory paletteElementCategory = RootCategories.Where((PaletteElementCategory t) => t.UniqueId == block.BlockFamily.ToString()).FirstOrDefault();
		if (paletteElementCategory != null)
		{
			PaletteElement paletteElement = paletteElementCategory.Elements.Where((PaletteElement t) => t is X3PaletteElementLeaf && ((X3PaletteElementLeaf)t).BlockDefinition == block).FirstOrDefault();
			if (paletteElement != null)
			{
				paletteElementCategory.Elements.Remove(paletteElement);
			}
		}
	}

	internal static string CreateMergeScriptForLoop(BlockDefinition stopCondition)
	{
		string text = ((stopCondition != null) ? CreateMergeScriptCore(stopCondition, "n1", null, null) : "\r\n            <ConfigurableMethodCall Id=\"n1\" Bounds=\"109 41 73 91\" Target=\"StopNever\\.vix\">\r\n            <ConfigurableMethodTerminal ConfiguredValue=\"False\">\r\n                <Terminal Id=\"Result\" Direction=\"Output\" DataType=\"Boolean\" Hotspot=\"0.5 1\" Bounds=\"0 0 0 0\" />\r\n            </ConfigurableMethodTerminal>\r\n            <Terminal Id=\"SequenceIn\" Direction=\"Input\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 33 19 19\" />\r\n            <Terminal Id=\"SequenceOut\" Direction=\"Output\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"0 0 0 0\" />\r\n            </ConfigurableMethodCall>\r\n");
		return "<sdk:MergeScript xmlns:sdk=\"http://www.ni.com/SourceModel.xsd\">\r\n    <vi:ConfigurableWhileLoop Id=\"n2\" Bounds=\"507 603 216 176\" DiagramId=\"d0\" InterruptName=\"01\" xmlns:vi=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n        <Terminal Id=\"SequenceIn\" Direction=\"Input\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 84 19 19\" />\r\n        <Terminal Id=\"SequenceOut\" Direction=\"Output\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"197 84 19 19\" />\r\n        <ConfigurableWhileLoop.BuiltInMethod CallType=\"LoopIndex\">\r\n            <ConfigurableMethodCall Id=\"n0\" Bounds=\"0 41 50 91\" Target=\"LoopIndex\\.vix\">\r\n            <ConfigurableMethodTerminal ConfiguredValue=\"0\">\r\n                <Terminal Id=\"LoopIterationCount\" Direction=\"Input\" DataType=\"Int32\" Hotspot=\"0.5 1\" Bounds=\"0 0 0 0\" />\r\n            </ConfigurableMethodTerminal>\r\n            <ConfigurableMethodTerminal>\r\n                <Terminal Id=\"Loop\\ Index\" Direction=\"Output\" DataType=\"Single\" Hotspot=\"0.5 1\" Bounds=\"1 56 30 27\" />\r\n            </ConfigurableMethodTerminal>\r\n            <Terminal Id=\"SequenceIn\" Direction=\"Input\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 33 0 0\" />\r\n            <Terminal Id=\"SequenceOut\" Direction=\"Output\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"31 33 19 19\" />\r\n            </ConfigurableMethodCall>\r\n        </ConfigurableWhileLoop.BuiltInMethod>\r\n        <ConfigurableWhileLoop.BuiltInMethod CallType=\"StopCondition\">\r\n" + text + "\r\n\r\n        </ConfigurableWhileLoop.BuiltInMethod>\r\n    </vi:ConfigurableWhileLoop>\r\n</sdk:MergeScript>";
	}

	internal static string CreateMergeScriptForCase(BlockDefinition caseSelector)
	{
		string text = ((caseSelector != null) ? CreateMergeScriptCore(caseSelector, "n1", null, "PairedConfigurableMethodCall") : "\r\n            <vi:PairedConfigurableMethodCall Id=\"n1\" Bounds=\"439 615 84 91\" Target=\"TouchCompare\\.vix\" PairedStructure=\"n0\" xmlns:vi=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n                <ConfigurableMethodTerminal ConfiguredValue=\"1\">\r\n                    <Terminal Id=\"Port\" Direction=\"Input\" DataType=\"Single\" Hotspot=\"0.5 1\" Bounds=\"0 0 0 0\" />\r\n                </ConfigurableMethodTerminal>\r\n                <ConfigurableMethodTerminal ConfiguredValue=\"1\">\r\n                    <Terminal Id=\"Pressed\\,\\ Released\\ or\\ Bumped\" Direction=\"Input\" DataType=\"Single\" Hotspot=\"0.5 1\" Bounds=\"54 56 30 27\" />\r\n                </ConfigurableMethodTerminal>\r\n                <ConfigurableMethodTerminal ConfiguredValue=\"False\">\r\n                    <Terminal Id=\"Result\" Direction=\"Output\" DataType=\"Boolean\" Hotspot=\"0.5 1\" Bounds=\"0 0 0 0\" />\r\n                </ConfigurableMethodTerminal>\r\n                <ConfigurableMethodTerminal>\r\n                    <Terminal Id=\"Value\" Direction=\"Output\" DataType=\"Single\" Hotspot=\"0.5 1\" Bounds=\"0 0 0 0\" />\r\n                </ConfigurableMethodTerminal>\r\n                <Terminal Id=\"SequenceIn\" Direction=\"Input\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 33 19 19\" />\r\n                <Terminal Id=\"SequenceOut\" Direction=\"Output\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"0 0 0 0\" />\r\n            </vi:PairedConfigurableMethodCall>\r\n");
		XDocument xDocument = XDocument.Parse(text);
		xDocument.Root.SetAttributeValue("PairedStructure", "n0");
		string text2 = xDocument.ToString();
		return "\r\n<sdk:MergeScript xmlns:sdk=\"http://www.ni.com/SourceModel.xsd\" xmlns:vi=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n    <MergeGroup Path=\".\">\r\n        <MergeItem Path=\".\" IsPrimary=\"True\">\r\n" + text2 + "\r\n        </MergeItem>\r\n        <MergeItem Path=\".\" IsPrimary=\"True\">\r\n            <vi:ConfigurableCaseStructure Id=\"n0\" Bounds=\"997 478 220 173\" DataType=\"Boolean\" UserSelectorBounds=\"0 0 0 0\" Selected=\"D11\" Default=\"D11\" PairedConfigurableMethodCall=\"n1\" xmlns:vi=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n                <Terminal Id=\"SequenceOut\" Direction=\"Output\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"112 80 18 18\" />\r\n                <ConfigurableCaseStructure.Case Id=\"D11\" Bounds=\"10 4 200 165\" Pattern=\"True\">\r\n                    <SequenceNode Id=\"Output\" Bounds=\"0 76 18 18\">\r\n                        <Terminal Id=\"SequenceTerminal\" Direction=\"Output\" Wire=\"w3\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"0 0 18 18\" />\r\n                    </SequenceNode>\r\n                    <SequenceNode Id=\"Input\" Bounds=\"173 76 18 18\">\r\n                        <Terminal Id=\"SequenceTerminal\" Direction=\"Input\" Wire=\"w3\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 0 18 18\" />\r\n                    </SequenceNode>\r\n                    <Wire Id=\"w3\" Joints=\"N(Output:SequenceTerminal) N(Input:SequenceTerminal)\" />\r\n                </ConfigurableCaseStructure.Case>\r\n                <ConfigurableCaseStructure.Case Id=\"D12\" Bounds=\"10 4 110 165\" Pattern=\"False\">\r\n                    <SequenceNode Id=\"Output\" Bounds=\"0 76 18 18\">\r\n                        <Terminal Id=\"SequenceTerminal\" Direction=\"Output\" Wire=\"w3\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"0 0 18 18\" />\r\n                    </SequenceNode>\r\n                    <SequenceNode Id=\"Input\" Bounds=\"173 76 18 18\">\r\n                        <Terminal Id=\"SequenceTerminal\" Direction=\"Input\" Wire=\"w3\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 0 18 18\" />\r\n                    </SequenceNode>\r\n                    <Wire Id=\"w3\" Joints=\"N(Output:SequenceTerminal) N(Input:SequenceTerminal)\" />\r\n                </ConfigurableCaseStructure.Case>\r\n            </vi:ConfigurableCaseStructure>\r\n        </MergeItem>\r\n    </MergeGroup>\r\n</sdk:MergeScript>";
	}

	internal static string CreateMergeScriptForFlatCase(BlockDefinition caseSelector)
	{
		string text = ((caseSelector != null) ? CreateMergeScriptCore(caseSelector, "n1", null, "PairedConfigurableMethodCall") : "\r\n            <vi:PairedConfigurableMethodCall Id=\"n1\" Bounds=\"448 624 84 91\" Target=\"TouchCompare\\.vix\" PairedStructure=\"n0\" xmlns:vi=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n                <ConfigurableMethodTerminal ConfiguredValue=\"1\">\r\n                    <Terminal Id=\"Port\" Direction=\"Input\" DataType=\"Single\" Hotspot=\"0.5 1\" Bounds=\"0 0 0 0\" />\r\n                </ConfigurableMethodTerminal>\r\n                <ConfigurableMethodTerminal ConfiguredValue=\"1\">\r\n                    <Terminal Id=\"Pressed\\,\\ Released\\ or\\ Bumped\" Direction=\"Input\" DataType=\"Single\" Hotspot=\"0.5 1\" Bounds=\"54 56 30 27\" />\r\n                </ConfigurableMethodTerminal>\r\n                <ConfigurableMethodTerminal>\r\n                    <Terminal Id=\"Result\" Direction=\"Output\" DataType=\"Boolean\" Hotspot=\"0.5 1\" Bounds=\"0 0 0 0\" />\r\n                </ConfigurableMethodTerminal>\r\n                <ConfigurableMethodTerminal>\r\n                    <Terminal Id=\"Value\" Direction=\"Output\" DataType=\"Single\" Hotspot=\"0.5 1\" Bounds=\"0 0 0 0\" />\r\n                </ConfigurableMethodTerminal>\r\n                <Terminal Id=\"SequenceIn\" Direction=\"Input\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 33 19 19\" />\r\n                <Terminal Id=\"SequenceOut\" Direction=\"Output\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"0 0 0 0\" />\r\n            </vi:PairedConfigurableMethodCall>\r\n");
		XDocument xDocument = XDocument.Parse(text);
		xDocument.Root.SetAttributeValue("PairedStructure", "n0");
		string text2 = xDocument.ToString();
		return "\r\n<sdk:MergeScript xmlns:sdk=\"http://www.ni.com/SourceModel.xsd\" xmlns:vi=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n    <MergeGroup Path=\".\">\r\n        <MergeItem Path=\".\" IsPrimary=\"True\">\r\n" + text2 + "\r\n        </MergeItem>\r\n        <MergeItem Path=\".\" IsPrimary=\"True\">\r\n            <vi:ConfigurableFlatCaseStructure Id=\"n0\" Bounds=\"996 157 223 348\" DataType=\"Boolean\" UserSelectorBounds=\"0 0 0 0\" Default=\"D5\" PairedConfigurableMethodCall=\"n1\" xmlns:vi=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n                <Terminal Id=\"SequenceOut\" Direction=\"Output\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"205 162 18 18\" />\r\n                <ConfigurableFlatCaseStructure.Case Id=\"D5\" Bounds=\"10 4 103 164\" Pattern=\"True\">\r\n                    <SequenceNode Id=\"Output\" Bounds=\"0 73 18 18\">\r\n                        <Terminal Id=\"SequenceTerminal\" Direction=\"Output\" Wire=\"w3\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"0 0 18 18\" />\r\n                    </SequenceNode>\r\n                    <SequenceNode Id=\"Input\" Bounds=\"184 73 18 18\">\r\n                        <Terminal Id=\"SequenceTerminal\" Direction=\"Input\" Wire=\"w3\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 0 18 18\" />\r\n                    </SequenceNode>\r\n                    <Wire Id=\"w3\" Joints=\"N(Output:SequenceTerminal) N(Input:SequenceTerminal)\" />\r\n                </ConfigurableFlatCaseStructure.Case>\r\n                <ConfigurableFlatCaseStructure.Case Id=\"d1\" Bounds=\"10 175 103 169\" Pattern=\"False\">\r\n                    <SequenceNode Id=\"Output\" Bounds=\"0 75 18 18\">\r\n                        <Terminal Id=\"SequenceTerminal\" Direction=\"Output\" Wire=\"w3\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"0 0 18 18\" />\r\n                    </SequenceNode>\r\n                    <SequenceNode Id=\"Input\" Bounds=\"184 75 18 18\">\r\n                        <Terminal Id=\"SequenceTerminal\" Direction=\"Input\" Wire=\"w3\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 0 18 18\" />\r\n                    </SequenceNode>\r\n                    <Wire Id=\"w3\" Joints=\"N(Output:SequenceTerminal) N(Input:SequenceTerminal)\" />\r\n                </ConfigurableFlatCaseStructure.Case>\r\n            </vi:ConfigurableFlatCaseStructure>\r\n        </MergeItem>\r\n    </MergeGroup>\r\n</sdk:MergeScript>";
	}

	public static string EscapedTargetStringForMergescript(string toEscape)
	{
		return new QualifiedName(toEscape.Split(new char[1] { ':' })).ToEncodedString();
	}

	private static string CreateMergeScriptCore(BlockDefinition block, string identifier, IEnumerable<BlockDefinition> subDefinitions, string nodeString)
	{
		string empty = string.Empty;
		string referenceName = block.ReferenceName;
		if (nodeString == null)
		{
			ReferenceSubType referenceSubType = block.ReferenceSubType;
			if (referenceSubType != ReferenceSubType.None)
			{
				nodeString = referenceSubType.ToString();
			}
			else
			{
				X3Log.DebugLog.Assert(condition: false, " ReferenceSubType is None?");
				nodeString = ReferenceSubType.ConfigurableMethodCall.ToString();
			}
		}
		if (string.IsNullOrEmpty(referenceName))
		{
			return empty;
		}
		if (string.IsNullOrEmpty(identifier))
		{
			X3Log.DebugLog.Assert(condition: false, " Identifier for node not specified... constructing a GUID");
			identifier = Guid.NewGuid().ToString();
		}
		string text = empty;
		empty = text + "<vi:" + nodeString + " Id=\"" + QualifiedName.EncodeIdentifier(identifier) + "\" Target=\"" + EscapedTargetStringForMergescript(referenceName) + "\" xmlns:vi=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n";
		if (referenceName.Contains("X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogMaster"))
		{
			if (subDefinitions != null && subDefinitions.Any())
			{
				int i = 1;
				foreach (BlockDefinition subDefinition in subDefinitions)
				{
					for (; "n" + i == nodeString; i++)
					{
					}
					empty += CreateMergeScriptCore(subDefinition, "n" + i, null, null);
					i++;
				}
			}
			else
			{
				empty += "<ConfigurableMethodCall Id=\"n2\" Bounds=\"112 34 101 91\" Target=\"GyroRate\\.vix\" xmlns=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n                    <ConfigurableMethodTerminal ConfiguredValue=\"2\"><Terminal Id=\"Port\" Direction=\"Input\" DataType=\"Single\" Hotspot=\"0.5 1\" Bounds=\"0 0 0 0\" /></ConfigurableMethodTerminal>\r\n                    <ConfigurableMethodTerminal><Terminal Id=\"Rate\" Direction=\"Output\" DataType=\"Single\" Hotspot=\"0.5 1\" Bounds=\"54 56 30 27\" /></ConfigurableMethodTerminal>\r\n                    <Terminal Id=\"SequenceIn\" Direction=\"Input\" Wire=\"w3\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\" Bounds=\"0 33 18 18\" />\r\n                    <Terminal Id=\"SequenceOut\" Direction=\"Output\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\" Bounds=\"83 33 18 18\" />\r\n                    </ConfigurableMethodCall>";
			}
		}
		foreach (ParamInfo paramInfo in block.ParamInfoList)
		{
			if ((paramInfo.Direction == TerminalDirection.Input && paramInfo.DefaultValue == null) || paramInfo.Direction == TerminalDirection.Unknown || string.IsNullOrEmpty(paramInfo.DataType))
			{
				X3Log.DebugLog.Assert(condition: false, " Every parameter must supply Direction and DataType in xml file; every input parameter must also supply DefaultValue");
				continue;
			}
			XElement xElement = new XElement("ConfigurableMethodTerminal");
			if (paramInfo.DefaultValue != null)
			{
				xElement.Add(new XAttribute("ConfiguredValue", paramInfo.DefaultValue));
			}
			XElement xElement2 = new XElement("Terminal");
			xElement.Add(xElement2);
			xElement2.Add(new XAttribute("Id", QualifiedName.EncodeIdentifier(paramInfo.Name)), new XAttribute("Direction", paramInfo.Direction.ToString()), new XAttribute("DataType", paramInfo.DataType));
			empty += xElement.ToString();
		}
		if (!block.Flags.Contains("NoSequenceIn"))
		{
			empty += "    <Terminal Id=\"SequenceIn\" Direction=\"Input\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"0 0.5\"/>\r\n";
		}
		if (!block.Flags.Contains("NoSequenceOut"))
		{
			empty += "    <Terminal Id=\"SequenceOut\" Direction=\"Output\" DataType=\"NationalInstruments:SourceModel:DataTypes:X3SequenceWireDataType\" Hotspot=\"1 0.5\"/>\r\n";
		}
		return empty + "</vi:" + nodeString + ">\r\n";
	}

	internal static string CreateMergeScriptForDatalogBlock(BlockDefinition datalogDefinition, IEnumerable<BlockDefinition> subDefinitions)
	{
		if (datalogDefinition.ReferenceType == ReferenceType.VILib && datalogDefinition.ReferenceName != null && datalogDefinition.ReferenceName.Contains("X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogMaster"))
		{
			return "<sdk:MergeScript xmlns:sdk=\"http://www.ni.com/SourceModel.xsd\">\r\n" + CreateMergeScriptCore(datalogDefinition, "n1", subDefinitions, null) + "</sdk:MergeScript>";
		}
		throw new ArgumentException("Incorrect block definitions for Datalog block");
	}

	internal static string CreateMergeScript(BlockDefinition block, ReferenceSubType? referenceSubType)
	{
		string text = string.Empty;
		switch (block.ReferenceType)
		{
		case ReferenceType.VILib:
		{
			text += "<sdk:MergeScript xmlns:sdk=\"http://www.ni.com/SourceModel.xsd\">\r\n";
			string nodeString = ((!referenceSubType.HasValue) ? null : referenceSubType.ToString());
			text += CreateMergeScriptCore(block, "n1", null, nodeString);
			text += "</sdk:MergeScript>";
			break;
		}
		case ReferenceType.ConfigurableWhileLoop:
			text = CreateMergeScriptForLoop(null);
			break;
		case ReferenceType.ConfigurableCaseStructure:
			text = CreateMergeScriptForCase(null);
			break;
		case ReferenceType.ConfigurableFlatCaseStructure:
			text = CreateMergeScriptForFlatCase(null);
			break;
		case ReferenceType.Comment:
			text += "<sdk:MergeScript xmlns:sdk=\"http://www.ni.com/SourceModel.xsd\" xmlns:vi=\"http://www.ni.com/VirtualInstrument.xsd\">\r\n    <MergeGroup Path=\".\">\r\n        <MergeItem Path=\".\" IsPrimary=\"True\"><Comment Bounds=\"189 79 203 91\" SizeMode=\"User\"  AttachStyle=\"Free\" xmlns=\"http://www.ni.com/VirtualInstrument.xsd\"><Content></Content></Comment></MergeItem>\r\n    </MergeGroup>\r\n</sdk:MergeScript>";
			break;
		}
		return text;
	}

	public void OnGoToPaletteEvent(string paletteItemName)
	{
		if (paletteItemName != null)
		{
			GoToPalette?.Invoke(this, new GoToPaletteEventArgs(paletteItemName));
		}
	}
}
