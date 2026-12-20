using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Windows;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.App;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(BlockCollectionModel))]
public class BlockCollectionModel : IPartImportsSatisfiedNotification, IWeakEventListener
{
	public const string MyBlockModuleName = "MyBlockModuleName_C9740221-A4CD-4EB7-9EEB-E033EC89089A";

	private ObservableCollection<BlockDefinition> _blocks = new ObservableCollection<BlockDefinition>();

	private List<string> _displayBlockResourcePaths = new List<string>();

	private List<string> _soundBlockResourcePaths = new List<string>();

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	[Import]
	public BlockCollectionModelCore BlockCollectionModelCore { get; set; }

	[Import]
	public BlockCollectionParser BlockCollectionParser { get; set; }

	[Import]
	public IApplicationFeatureSet ApplicationFeatureSet { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IClient Client { get; set; }

	public ObservableCollection<BlockDefinition> Blocks => _blocks;

	public List<string> DisplayBlockResourcePaths
	{
		get
		{
			if (!_displayBlockResourcePaths.Any())
			{
				_displayBlockResourcePaths = Directory.EnumerateFiles(Path.Combine(Client.AbsolutizePath(Pseudopaths.BrickResourcesDirectory), "Images", "files"), "*", SearchOption.AllDirectories).ToList();
			}
			return _displayBlockResourcePaths;
		}
	}

	public List<string> SoundBlockResourcePaths
	{
		get
		{
			if (!_soundBlockResourcePaths.Any())
			{
				_soundBlockResourcePaths = Directory.EnumerateFiles(Path.Combine(Client.AbsolutizePath(Pseudopaths.BrickResourcesDirectory), "Sounds", "files"), "*", SearchOption.AllDirectories).ToList();
			}
			return _soundBlockResourcePaths;
		}
	}

	private PolyGroupManager PolyGroupManager { get; set; }

	public BlockCollectionModel()
	{
		PolyGroupManager = new PolyGroupManager();
		PolyGroupManager.CreateNewModule("MyBlockModuleName_C9740221-A4CD-4EB7-9EEB-E033EC89089A", Pseudopaths.MyBlocksDirectory);
	}

	public void OnImportsSatisfied()
	{
		DocumentManager.PropertyChanged += (object sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "ActiveProject")
			{
				WeakEventManagerBase<ITransactionManager, TransactionStateChangedEventManager>.AddListener(DocumentManager.ActiveProject.TransactionManager, this);
				RefreshMyBlocks();
			}
		};
		BlockCollectionModelCore.Blocks.CollectionChanged += CoreBlocks_CollectionChanged;
		_blocks.AddRange(BlockCollectionModelCore.Blocks);
	}

	public PolyGroup GetPolyGroup(string name)
	{
		PolyGroup polyGroup = PolyGroupManager.GetPolyGroup(name);
		if (polyGroup != null)
		{
			return polyGroup;
		}
		return BlockCollectionModelCore.GetPolyGroup(name);
	}

	private void CoreBlocks_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			_blocks.AddRange(e.NewItems.Cast<BlockDefinition>());
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			e.OldItems.Cast<BlockDefinition>().ForEach((BlockDefinition t) =>
			{
				_blocks.Remove(t);
			});
			return;
		}
		throw new InvalidOperationException("Unsupported CollectionChange in BlockCollectionModel");
	}

	public static string GetBlockDefinitionNameFromProgramName(string programName)
	{
		if (programName == null)
		{
			return null;
		}
		return programName + ".mbxml";
	}

	public static string GetProgramNameFromBlockDefinitionName(string blockDefinitionName)
	{
		if (Path.GetExtension(blockDefinitionName).Equals(".mbxml", StringComparison.OrdinalIgnoreCase))
		{
			return Path.GetFileNameWithoutExtension(blockDefinitionName);
		}
		throw new ArgumentException("not a blockdefinition file extension");
	}

	public static PortType GetPortTypeFromDirectives(IEnumerable<X3TerminalCompilerDirective> x3TerminalCompilerDirectives)
	{
		if (x3TerminalCompilerDirectives.Contains(X3TerminalCompilerDirective.OneOutputPort))
		{
			return PortType.OutputPort;
		}
		if (x3TerminalCompilerDirectives.Contains(X3TerminalCompilerDirective.OneInputPort))
		{
			return PortType.InputPort;
		}
		if (x3TerminalCompilerDirectives.Contains(X3TerminalCompilerDirective.TwoOutputPorts))
		{
			return PortType.DualOutputPort;
		}
		return PortType.None;
	}

	public BlockDefinition GetMyBlock(string blockName)
	{
		return Blocks.FirstOrDefault((BlockDefinition t) => t.LongDisplayName == blockName && t.PolyGroup.BlockFamily == BlockFamily.My);
	}

	public void RemoveMyBlock(BlockDefinition blockDefinition)
	{
		if (blockDefinition.BlockFamily == BlockFamily.My)
		{
			Blocks.Remove(blockDefinition);
			PolyGroupManager.RemoveMyBlock(blockDefinition);
		}
		else
		{
			X3Log.DebugLog.Assert(condition: false, " Can't remove block that isn't a MyBlock: " + blockDefinition.ReferenceName);
		}
	}

	public void RefreshMyBlocks()
	{
		List<BlockDefinition> list = Blocks.Where((BlockDefinition t) => t.BlockFamily == BlockFamily.My).ToList();
		list.ForEach((BlockDefinition t) =>
		{
			RemoveMyBlock(t);
		});
		IEnumerable<string> items = from t in ArbitraryFileHelper.GetFileNamesInProject()
			where Path.GetExtension(t).Equals(".mbxml", StringComparison.OrdinalIgnoreCase)
			select t;
		items.ForEach((string t) =>
		{
			MyBlockReadAndParseEditorDefinitions(t);
		});
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if (sender == DocumentManager.ActiveProject.TransactionManager)
		{
			HandleProjectTransactions((TransactionEventArgs)e);
		}
		return true;
	}

	private static bool HasVIExtension(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		string extension = Path.GetExtension(name);
		if (!extension.Equals(".ev3p", StringComparison.OrdinalIgnoreCase))
		{
			return extension.Equals(".vix", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void HandleProjectTransactions(TransactionEventArgs transactionEventArgs)
	{
		List<TransactionItem> list = transactionEventArgs.Transactions.Where((TransactionItem t) => t.TargetElement is SourceFileReference && HasVIExtension(((SourceFileReference)t.TargetElement).Name.Leaf) && t is TypedPropertyTransactionItem<QualifiedName> && ((TypedPropertyTransactionItem<QualifiedName>)t).PropertyName == "Name").ToList();
		List<TransactionItem> list2 = transactionEventArgs.Transactions.Where((TransactionItem t) => t.TargetElement is SourceFileReference && HasVIExtension(((SourceFileReference)t.TargetElement).Name.Leaf) && t is ParentChildTransactionItem && ((ParentChildTransactionItem)t).NewParent == null).ToList();
		foreach (TypedPropertyTransactionItem<QualifiedName> item in list)
		{
			string oldVIName = ((QualifiedName)item.OldValue).Leaf;
			string blockDefinitionNameFromProgramName = GetBlockDefinitionNameFromProgramName(oldVIName);
			string leaf = ((QualifiedName)item.NewValue).Leaf;
			string blockDefinitionNameFromProgramName2 = GetBlockDefinitionNameFromProgramName(leaf);
			if (ArbitraryFileHelper.DoesFileExistInProject(blockDefinitionNameFromProgramName))
			{
				using (MemoryStream memoryStream = ArbitraryFileHelper.ReadFileFromProject(blockDefinitionNameFromProgramName))
				{
					MemoryStream memoryStream2 = new MemoryStream();
					memoryStream.CopyTo(memoryStream2);
					ArbitraryFileHelper.AddFileToProject(blockDefinitionNameFromProgramName2, memoryStream2);
					ArbitraryFileHelper.DeleteFileFromProject(blockDefinitionNameFromProgramName);
				}
				BlockDefinition blockDefinition = Blocks.Where((BlockDefinition t) => BlockDefinitionMatch(t, oldVIName, requireEduRetailMatch: false)).FirstOrDefault();
				if (blockDefinition != null)
				{
					blockDefinition.ReferenceName = leaf;
					continue;
				}
				X3Log.DebugLog.Assert(condition: false, " Can't find block definition on VI rename from \"" + oldVIName + "\" to \"" + leaf + "\"");
			}
		}
		foreach (ParentChildTransactionItem item2 in list2)
		{
			string removedVIName = ((SourceFileReference)item2.TargetElement).Name.Leaf;
			string blockDefinitionNameFromProgramName3 = GetBlockDefinitionNameFromProgramName(removedVIName);
			ArbitraryFileHelper.DeleteFileFromProject(blockDefinitionNameFromProgramName3);
			BlockDefinition blockDefinition2 = Blocks.Where((BlockDefinition t) => BlockDefinitionMatch(t, removedVIName, requireEduRetailMatch: false)).FirstOrDefault();
			if (blockDefinition2 != null && blockDefinition2.BlockFamily == BlockFamily.My)
			{
				RemoveMyBlock(blockDefinition2);
			}
		}
	}

	public bool BlockDefinitionMatch(BlockDefinition t, ConfigurableMethodCall model)
	{
		return BlockDefinitionMatch(t, model.NameForBlockDefinition.ToString(), requireEduRetailMatch: false);
	}

	private bool BlockDefinitionMatch(BlockDefinition t, string name, bool requireEduRetailMatch)
	{
		if (t.ReferenceName == name.ToString() && (!requireEduRetailMatch || IsAvailableInThisEduRetailVersion(t)) && t.HardwarePageTreatment != HardwarePageTreatment.Only)
		{
			return t.ReferenceType == ReferenceType.VILib;
		}
		return false;
	}

	public void MyBlockReadAndParseEditorDefinitions(string filename)
	{
		BlockCollectionParser.MyBlockParseEditorDefinitions(filename, PolyGroupManager, out var blockList, out var hardwareList);
		foreach (BlockDefinition item in blockList)
		{
			_blocks.Add(item);
		}
		if (hardwareList.Any())
		{
			X3Log.DebugLog.Assert(condition: false, "You can't put hardware in a mbxml file");
		}
	}

	public bool IsCorrectTarget(BlockDefinition block)
	{
		string targetType = ((X3ApplicationFeatureSet)ApplicationFeatureSet).TargetType;
		if (block.Flags.Contains("NXTOnly"))
		{
			return targetType == "NXT";
		}
		if (block.Flags.Contains("PBROnly"))
		{
			return targetType == "PBR";
		}
		return true;
	}

	public bool IsAvailableInThisEduRetailVersion(BlockDefinition block)
	{
		if ((!ConfigTokens.EducationVersion || !block.Flags.Contains("RetailOnly")) && (ConfigTokens.EducationVersion || !block.Flags.Contains("EducationOnly")))
		{
			return IsAvailableInThisEduRetailVersion(block.PolyGroup);
		}
		return false;
	}

	public bool IsAvailableInThisEduRetailVersion(PolyGroup polyGroup)
	{
		if ((!ConfigTokens.EducationVersion || !polyGroup.Flags.Contains("RetailOnly")) && (ConfigTokens.EducationVersion || !polyGroup.Flags.Contains("EducationOnly")))
		{
			if (!ConfigTokens.DataloggingVersion)
			{
				return !(polyGroup.Name == "Datalogging");
			}
			return true;
		}
		return false;
	}

	public bool IsAvailableRespectingDeveloperOnly(BlockDefinition block)
	{
		if (!ConfigTokens.DeveloperMode)
		{
			return !block.Flags.Contains("DeveloperOnly");
		}
		return true;
	}

	public BlockDefinition GetBlockDefinition(ConfigurableMethodCall configurableMethodCall)
	{
		return _blocks.Where((BlockDefinition t) => BlockDefinitionMatch(t, configurableMethodCall)).FirstOrDefault();
	}
}
