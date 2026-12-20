using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.LauncherShared;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

[Export(typeof(IConfigurableMethodCallMutationInfoProvider))]
[Export(typeof(BlockCollectionModelCore))]
[PartMetadata("ForRootCatalog", null)]
public class BlockCollectionModelCore : IPartImportsSatisfiedNotification, IConfigurableMethodCallMutationInfoProvider
{
	public const string BlocksMappingPrefix = "blocks";

	public const string EditorMappingPrefix = "editor";

	private ObservableCollection<BlockDefinition> _blocks = new ObservableCollection<BlockDefinition>();

	private List<ConfigurableMethodCallTerminalMutationEntry> _terminalMutationEntries;

	private ReadOnlyCollection<ConfigurableMethodCallTerminalMutationEntry> _readOnlyTerminalMutationEntries;

	private ObservableCollection<HardwareDefinition> _hardwares = new ObservableCollection<HardwareDefinition>();

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public BlockCollectionParserCore BlockCollectionParserCore { get; set; }

	public ObservableCollection<BlockDefinition> Blocks => _blocks;

	public IEnumerable<ConfigurableMethodCallTerminalMutationEntry> TerminalMutationEntries => _readOnlyTerminalMutationEntries;

	private PolyGroupManager PolyGroupManager { get; set; }

	public ObservableCollection<HardwareDefinition> Hardwares => _hardwares;

	public ReadOnlyCollection<PolyGroup> PolyGroups => PolyGroupManager.PolyGroups;

	public BlockCollectionModelCore()
	{
		_terminalMutationEntries = new List<ConfigurableMethodCallTerminalMutationEntry>();
		_readOnlyTerminalMutationEntries = new ReadOnlyCollection<ConfigurableMethodCallTerminalMutationEntry>(_terminalMutationEntries);
		PolyGroupManager = new PolyGroupManager();
	}

	public void OnImportsSatisfied()
	{
		try
		{
			LoadEditorDefinitions();
		}
		catch (Exception ex)
		{
			throw new Exception("BlockCollectionModelCore.LoadEditorDefinitions EX: " + ex);
		}
	}

	public PolyGroup GetPolyGroup(string name)
	{
		return PolyGroupManager.GetPolyGroup(name);
	}

	private void LoadEditorDefinitions()
	{
		List<string> list = null;
		string text;
		if (Application.Current.IsRunningOutOfBrowser)
		{
			string path = Client.AbsolutizePath(Pseudopaths.BlocksDirectory);
			list = Directory.EnumerateDirectories(path).ToList();
			int count = list.Count;
			list.DeleteWhere((string t) => Path.GetFileName(t) == "LEGO");
			text = Client.AbsolutizePath(Pseudopaths.LEGOBlocksDirectory);
			list.Insert(0, text);
			if (count != list.Count)
			{
				throw new InvalidOperationException("Couldn't find LEGO directory for editor definitions!");
			}
			if (!ConfigTokens.DeveloperMode)
			{
				list.DeleteWhere((string t) => Path.GetFileName(t).Equals("ThirdPartySample", StringComparison.Ordinal));
			}
		}
		else
		{
			text = Pseudopaths.LEGOBlocksDirectory;
			list = new List<string>();
			list.Insert(0, Pseudopaths.LEGOBlocksDirectory);
		}
		List<string> list2 = list.Select((string t) => Path.Combine(t, "blocks.xml")).ToList();
		List<string> list3 = list.Select((string t) => Path.Combine(t, "blocksmutation.xml")).ToList();
		foreach (string filePath in list2)
		{
			Action tryAction = () =>
			{
				ReadAndParseEditorDefinitions(filePath);
			};
			Helpers.ConditionalCatch(tryAction, (Exception e) =>
			{
				X3Log.DebugLog.ReportError(e, "Exception loading add-on definition at: " + filePath);
			}, null, !Path.GetDirectoryName(filePath).Equals(text, StringComparison.Ordinal));
		}
		foreach (string filePath2 in list3)
		{
			Action tryAction2 = () =>
			{
				ReadAndParseMutationDefinitions(filePath2);
			};
			Helpers.ConditionalCatch(tryAction2, (Exception e) =>
			{
				X3Log.DebugLog.ReportError(e, "Exception loading add-on mutation definition at: " + filePath2);
			}, null, !Path.GetDirectoryName(filePath2).Equals(text, StringComparison.Ordinal));
		}
		List<WebServerLocalizedMapping> list4 = (from t in PolyGroupManager.GenerateModuleNameDirectoryDictionaryCopy()
			select new WebServerLocalizedMapping
			{
				WebServerRoot = "blocks/" + t.Key,
				LocalRoot = Path.Combine(t.Value, "help")
			}).ToList();
		string localRoot = Client.AbsolutizePath(Pseudopaths.EditorHelpDirectory);
		list4.Add(new WebServerLocalizedMapping
		{
			WebServerRoot = "editor",
			LocalRoot = localRoot
		});
		Client.IssueRequest(new DeliverWebServerLocalizedMappingsRequest
		{
			WebServerLocalizedMappings = list4
		}, null);
		string allBlocksXml = GenerateAllBlocksXml();
		Client.IssueRequest(new UpdateAllBlocksXmlRequest
		{
			AllBlocksXml = allBlocksXml
		}, null);
	}

	private void ReadAndParseEditorDefinitions(string filePath)
	{
		BlockCollectionParserCore.ParseEditorDefinitions(filePath, PolyGroupManager, out var blockList, out var hardwareList);
		foreach (BlockDefinition item in blockList)
		{
			_blocks.Add(item);
		}
		foreach (HardwareDefinition item2 in hardwareList)
		{
			Hardwares.Add(item2);
		}
	}

	private void ReadAndParseMutationDefinitions(string filePath)
	{
		BlockCollectionParserCore.ParseMutationDefinitions(filePath, out var terminalMutationEntries);
		if (terminalMutationEntries != null && terminalMutationEntries.Any())
		{
			_terminalMutationEntries.AddRange(terminalMutationEntries);
			IComparerAroundComparison<ConfigurableMethodCallTerminalMutationEntry> comparer = new IComparerAroundComparison<ConfigurableMethodCallTerminalMutationEntry>((ConfigurableMethodCallTerminalMutationEntry a, ConfigurableMethodCallTerminalMutationEntry b) => a.VersionMutationOccurred.CompareTo(b.VersionMutationOccurred));
			_terminalMutationEntries.Sort(comparer);
		}
	}

	private string GenerateAllBlocksXml()
	{
		XDocument allBlocksXml = new XDocument();
		allBlocksXml.Add(new XElement("Blocks"));
		PolyGroupManager.PolyGroups.ForEach((PolyGroup t) =>
		{
			string name = t.Name;
			string displayName = t.DisplayName;
			string moduleName = t.ModuleName;
			string value = t.BlockFamily.ToString();
			XElement xElement = new XElement("Block");
			xElement.Add(new XAttribute("Name", name), new XAttribute("DisplayName", displayName), new XAttribute("Module", moduleName), new XAttribute("MenuParent", value));
			allBlocksXml.Root.Add(xElement);
		});
		using MemoryStream memoryStream = new MemoryStream();
		using (XmlWriter writer = XmlWriter.Create(memoryStream, new XmlWriterSettings
		{
			Indent = true
		}))
		{
			allBlocksXml.WriteTo(writer);
		}
		byte[] array = memoryStream.ToArray();
		return Encoding.UTF8.GetString(array, 0, array.Length);
	}
}
