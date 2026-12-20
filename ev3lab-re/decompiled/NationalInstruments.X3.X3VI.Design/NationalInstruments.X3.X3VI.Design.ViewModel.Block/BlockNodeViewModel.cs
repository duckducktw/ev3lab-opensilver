using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.App;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Behavior;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Model.Wiring;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.Block;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class BlockNodeViewModel : ElementBoundsViewModel, IWeakEventListener, IShiftableViewModel
{
	private class UpdateTerminalsDelayer : IDisposable
	{
		private bool _originalUpdatingTerminalsDisabled;

		private BlockNodeViewModel _blockNodeViewModel;

		public UpdateTerminalsDelayer(BlockNodeViewModel blockNodeViewModel)
		{
			_blockNodeViewModel = blockNodeViewModel;
			_originalUpdatingTerminalsDisabled = blockNodeViewModel._updatingTerminalsDisabled;
			_blockNodeViewModel._updatingTerminalsDisabled = true;
		}

		public void Dispose()
		{
			_blockNodeViewModel._updatingTerminalsDisabled = _originalUpdatingTerminalsDisabled;
			if (!_blockNodeViewModel._updatingTerminalsDisabled && _blockNodeViewModel._updateTerminalsRequested)
			{
				_blockNodeViewModel._updateTerminalsRequested = false;
				_blockNodeViewModel.UpdateTerminals();
			}
		}
	}

	public class ImageUriCreatorHelper
	{
		private BlockNodeViewModel _viewModel;

		public Uri BackgroundRightHidden => X3ViewHelper.AssemblyLocationAndNameToUri(AssemblyLocation, TransformName("background-right-hidden"));

		public ImageUriCreatorHelper(BlockNodeViewModel viewModel)
		{
			_viewModel = viewModel;
		}

		private string TransformName(string name)
		{
			name = X3ViewHelper.AppendIfTrue(name, "-selected", _viewModel.IsSelected);
			return name;
		}
	}

	public const string ImageUriCreatorPropertyName = "ImageUriCreator";

	public const string SequenceOutTerminalConnectedPropertyName = "SequenceOutTerminalConnected";

	public const string HideRightBlockPartPropertyName = "HideRightBlockPart";

	public const string HeadBarDotsUriPropertyName = "HeadBarDotsUri";

	public const string HeadBarDotsAlwaysNoSlantUriPropertyName = "HeadBarDotsAlwaysNoSlantUri";

	public const string HeadBarLeftUriPropertyName = "HeadBarLeftUri";

	public const string HeadBarMiddleUriPropertyName = "HeadBarMiddleUri";

	public const string HeadBarRightUriPropertyName = "HeadBarRightUri";

	public const string DotsMarginPropertyName = "DotsMargin";

	public const string IsDatalogPropertyName = "IsDatalog";

	public const string ShowUnresolvedIndicatorPropertyName = "ShowUnresolvedIndicator";

	public const string IsSelectedPropertyName = "IsSelected";

	public const string IsDisabledPropertyName = "IsDisabled";

	public const string ShowTargetTypeWarningPropertyName = "ShowTargetTypeWarning";

	public const string TargetTypeWarningImagePathPropertyName = "TargetTypeWarningImagePath";

	public const string ShowLastTerminalLineForWhenRightHiddenPropertyName = "ShowLastTerminalLineForWhenRightHidden";

	public const string TerminalsPropertyName = "Terminals";

	public const string DatalogSensorsPropertyName = "DatalogSensors";

	public const string HasDatalogSensorsPropertyName = "HasDatalogSensors";

	public const string BlockFileNameWithoutExtensionPropertyName = "BlockFileNameWithoutExtension";

	public const string BlockNamePropertyName = "BlockName";

	public const string BlockHelpIdName = "BlockHelpId";

	public const string BlockFamilyName = "BlockFamily";

	public const string HasPolyGroupPropertyName = "HasPolyGroup";

	public const string HasSubPolyGroupPropertyName = "HasSubPolyGroup";

	public const string BlockFamilyPropertyName = "BlockFamily";

	public const string PolyGroupPropertyName = "PolyGroup";

	public const string PolyGroupIconPropertyName = "PolyGroupIcon";

	public const string PolyGroupIconToolTipPropertyName = "PolyGroupIconToolTip";

	public const string SubPolyGroupIconPropertyName = "SubPolyGroupIcon";

	public const string DisplayAdornerButtonVisibilityPropertyName = "DisplayAdornerButtonVisibility";

	public const string MyBlockAdornerButtonVisibilityPropertyName = "MyBlockAdornerButtonVisibility";

	public const string BlockModeIconPropertyName = "BlockModeIcon";

	public const string BlockDefinitionPropertyName = "BlockDefinition";

	public const string ExecutingPropertyName = "Executing";

	public const string ModelPropertyName = "Model";

	public const string AllTerminalsConfiguredValuePropertyName = "AllTerminalsConfiguredValue";

	public const string IsAccessorPropertyName = "IsAccessor";

	private const string SpecialTerminalVisibilityPropertyName = "SpecialTerminalVisibility";

	private const string SpecialTerminalViewModelPropertyName = "SpecialTerminalViewModel";

	private const string HasVisibleTerminalsPropertyName = "HasVisibleTerminals";

	private const string HasVisibleTerminalsOrIsCommentBlockPropertyName = "HasVisibleTerminalsOrIsCommentBlock";

	private const double MaxSpecialTerminalWidthForZeroTerminals = 36.0;

	public const string MaxSpecialTerminalWidthPropertyName = "MaxSpecialTerminalWidth";

	public const string NumberOfVisibleTerminalsPropertyName = "NumberOfVisibleTerminals";

	private const string ShowLeftSelectionPropertyName = "ShowLeftSelection";

	public const string IsDatalogWithNoVisibleParamsPropertyName = "IsDatalogWithNoVisibleParams";

	private const string ShowWholeBlockNoParamsPropertyName = "ShowWholeBlockNoParams";

	public const string NoParamsNoRightNoDatalogPropertyName = "NoParamsNoRightNoDatalog";

	private const int MaxNumberOfDatalogSensors = 8;

	private bool _isDatalog;

	private bool _isSelected;

	private bool _isDisabled;

	private bool _showTargetTypeWarning;

	private string _targetTypeWarningImagePath;

	private bool _isStopBlock;

	private List<BlockTerminalViewModel> _terminals = new List<BlockTerminalViewModel>();

	private List<DatalogSensorViewModel> _datalogSensors;

	private bool _mouseOver;

	private Visibility _displayAdornerButtonVisibility;

	private Visibility _myBlockAdornerButtonVisibility;

	private BlockDefinition _blockDefinition;

	private bool _executing;

	private double _canvasOffsetLeft;

	private double _canvasOffsetTop;

	private ConfigurableMethodCall _model;

	private Dictionary<string, string> _allTerminalsConfiguredValue;

	private bool _updatingTerminalsDisabled;

	private bool _updateTerminalsRequested;

	private BlockTerminalViewModel _specialTerminalViewModel;

	private bool _hasVisibleTerminals;

	private double _maxSpecialTerminalWidth = 36.0;

	private int _numberOfVisibleTerminals;

	public MEFPerformanceCache MEFPerformanceCache { get; set; }

	public IClient Client { get; set; }

	public ICompositionHost Host { get; set; }

	public BlockCollectionModel BlocksModel { get; set; }

	public ModeSelectorModel ModeSelectorModel { get; set; }

	public IApplicationFeatureSet ApplicationFeatureSet { get; set; }

	public DeviceModel DeviceModel { get; set; }

	public ConfigTokens ConfigTokens { get; set; }

	public BlockHelpSupport BlockHelpSupport { get; set; }

	public PortClaimerModel PortClaimerModel { get; set; }

	public BlockTerminalViewModelComparer BlockTerminalViewModelComparer { get; set; }

	public AdobeAnalyticsLogger Logger { get; set; }

	public ImageUriCreatorHelper ImageUriCreator { get; private set; }

	public bool? SequenceOutTerminalConnected
	{
		get
		{
			if (Model != null && Model.SequenceOutTerminal != null)
			{
				return Model.SequenceOutTerminal.Connected;
			}
			return null;
		}
	}

	public bool HideSequenceIn
	{
		get
		{
			if (!IsStartBlock)
			{
				return IsAccessor;
			}
			return true;
		}
	}

	public bool HideSequenceOut
	{
		get
		{
			if (!IsBuiltInStopCondition && !IsCaseStructureSelector && !IsStopBlock)
			{
				return IsAccessor;
			}
			return true;
		}
	}

	public bool HideLeftBlockPart
	{
		get
		{
			if (!IsStartBlock)
			{
				return IsBuiltInLoopIndex;
			}
			return true;
		}
	}

	public bool HideRightBlockPart
	{
		get
		{
			if (!IsBuiltInStopCondition && !IsCaseStructureSelector && !IsStopBlock)
			{
				return IsDatalog;
			}
			return true;
		}
	}

	private static string AssemblyLocation => "/NationalInstruments.X3.X3VI.Design;component/View/Block/";

	public Uri HeadBarDotsUri
	{
		get
		{
			string part = (IsCaseStructureSelector ? "DotsNoSlant" : "Dots");
			return X3ViewHelper.AssemblyLocationAndNameToUri(AssemblyLocation, GetHeadBarImagePart(part));
		}
	}

	public Uri HeadBarDotsAlwaysNoSlantUri
	{
		get
		{
			string part = "DotsNoSlant";
			return X3ViewHelper.AssemblyLocationAndNameToUri(AssemblyLocation, GetHeadBarImagePart(part));
		}
	}

	public Uri HeadBarLeftUri => X3ViewHelper.AssemblyLocationAndNameToUri(AssemblyLocation, GetHeadBarImagePart("Left"));

	public Uri HeadBarMiddleUri => X3ViewHelper.AssemblyLocationAndNameToUri(AssemblyLocation, GetHeadBarImagePart("Middle"));

	public Uri HeadBarRightUri => X3ViewHelper.AssemblyLocationAndNameToUri(AssemblyLocation, GetHeadBarImagePart("Right"));

	public Thickness DotsMargin
	{
		get
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			if (IsDatalog)
			{
				return new Thickness(0.0, 0.0, 0.0, 0.0);
			}
			if (!HideRightBlockPart)
			{
				return new Thickness(0.0, 0.0, 0.0, 0.0);
			}
			return new Thickness(0.0, 0.0, 0.0, 0.0);
		}
	}

	public Thickness SpecialTerminalMargin
	{
		get
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			if (IsDatalog)
			{
				return new Thickness(0.0, 2.0, 3.0, 0.0);
			}
			if (!HideRightBlockPart)
			{
				return new Thickness(3.0, 2.0, 1.0, 0.0);
			}
			return new Thickness(3.0, 2.0, 3.0, 0.0);
		}
	}

	public bool IsDatalog
	{
		get
		{
			return _isDatalog;
		}
		private set
		{
			if (value != _isDatalog)
			{
				_isDatalog = value;
				NotifyPropertyChanged("IsDatalog");
				NotifyPropertyChanged("HideRightBlockPart");
				NotifyPropertyChanged("ShowLeftSelection");
				NotifyPropertyChanged("DotsMargin");
				NotifyPropertyChanged("ShowLastTerminalLineForWhenRightHidden");
				NotifyPropertyChanged("IsDatalogWithNoVisibleParams");
				NotifyPropertyChanged("NoParamsNoRightNoDatalog");
			}
		}
	}

	public HorizontalAlignment SpecialTerminalHorizontalAlignment
	{
		get
		{
			if (IsDatalog)
			{
				return (HorizontalAlignment)0;
			}
			return (HorizontalAlignment)2;
		}
	}

	public double SpecialTerminalColumn => IsDatalog ? 1 : 3;

	public Thickness BackgroundMiddleMargin
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			double num = ((!HideLeftBlockPart) ? (-1) : 0);
			double num2 = ((!HideRightBlockPart) ? (-1) : 0);
			return new Thickness(num, 0.0, num2, 0.0);
		}
	}

	public Thickness TerminalListMargin
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			double num = ((!HideLeftBlockPart) ? (-3) : 0);
			double num2 = -1.0;
			return new Thickness(num, 0.0, num2, 0.0);
		}
	}

	public bool ShowUnresolvedIndicator
	{
		get
		{
			if (ConfigTokens.DeveloperMode)
			{
				return Model.SelectedMethod == null;
			}
			return false;
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (_isSelected != value)
			{
				_isSelected = value;
				NotifyPropertyChanged("IsSelected");
				NotifyPropertyChanged("ImageUriCreator");
			}
		}
	}

	public bool IsDisabled
	{
		get
		{
			return _isDisabled;
		}
		set
		{
			if (_isDisabled != value)
			{
				_isDisabled = value;
				NotifyPropertyChanged("IsDisabled");
				NotifyPropertyChanged("ImageUriCreator");
			}
		}
	}

	public bool ShowTargetTypeWarning
	{
		get
		{
			return _showTargetTypeWarning;
		}
		set
		{
			if (_showTargetTypeWarning != value)
			{
				_showTargetTypeWarning = value;
				NotifyPropertyChanged("ShowTargetTypeWarning");
			}
		}
	}

	public string TargetTypeWarningImagePath
	{
		get
		{
			return _targetTypeWarningImagePath;
		}
		set
		{
			if (!(_targetTypeWarningImagePath == value))
			{
				_targetTypeWarningImagePath = value;
				NotifyPropertyChanged("TargetTypeWarningImagePath");
			}
		}
	}

	public bool IsStartBlock => Model is StartBlock;

	public bool IsStopBlock
	{
		get
		{
			return _isStopBlock;
		}
		set
		{
			_isStopBlock = value;
		}
	}

	public bool IsStartOrStopBlock
	{
		get
		{
			if (!IsStartBlock)
			{
				return IsStopBlock;
			}
			return true;
		}
	}

	public bool IsConfigurableWaitForBlock
	{
		get
		{
			if (Model is ConfigurableWaitFor)
			{
				return !IsStartBlock;
			}
			return false;
		}
	}

	public bool IsStartOrConfigurableWaitForBlock
	{
		get
		{
			if (!IsStartBlock)
			{
				return IsConfigurableWaitForBlock;
			}
			return true;
		}
	}

	public bool IsBuiltInLoopIndex
	{
		get
		{
			if (Model is BuiltInConfigurableMethodCall)
			{
				return ((BuiltInConfigurableMethodCall)Model).CallType == BuiltInConfigurableMethodCallType.LoopIndex;
			}
			return false;
		}
	}

	public bool ShowLastTerminalLineForWhenRightHidden
	{
		get
		{
			if (HideRightBlockPart && HasVisibleTerminals && !IsStopBlock)
			{
				return !IsDatalog;
			}
			return false;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public List<BlockTerminalViewModel> Terminals
	{
		get
		{
			return _terminals;
		}
		set
		{
			if (_terminals != value)
			{
				_terminals = value;
				NotifyPropertyChanged("Terminals");
				RefreshVisibleTerminalsStuff();
			}
		}
	}

	public List<DatalogSensorViewModel> DatalogSensors
	{
		get
		{
			return _datalogSensors;
		}
		set
		{
			if (_datalogSensors != value)
			{
				_datalogSensors = value;
				NotifyPropertyChanged("DatalogSensors");
				NotifyPropertyChanged("HasDatalogSensors");
				NotifyPropertyChanged("ShowWholeBlockNoParams");
			}
		}
	}

	public bool HasDatalogSensors
	{
		get
		{
			if (DatalogSensors != null)
			{
				return DatalogSensors.Count != 0;
			}
			return false;
		}
	}

	public string BlockFileNameWithoutExtension => Path.GetFileNameWithoutExtension(Model.FileName);

	public string BlockModeIndicatorTooltip
	{
		get
		{
			if (BlockDefinition != null)
			{
				if (BlockVariantSupportsSubPolyGroups && HasSubPolyGroup)
				{
					return BlockDefinition.LongDisplayName;
				}
				return BlockDefinition.LongDisplayNameWithoutPolyGroup;
			}
			return string.Empty;
		}
	}

	public string BlockName
	{
		get
		{
			if (BlockDefinition == null)
			{
				return string.Empty;
			}
			return BlockDefinition.DisplayName;
		}
	}

	public string LinkingPolyGroupName
	{
		get
		{
			if (IsConfigurableWaitForBlock)
			{
				return "Wait";
			}
			if (IsBuiltInStopCondition)
			{
				return "LoopCondition";
			}
			if (IsCaseStructureSelector)
			{
				return "CaseSelector";
			}
			return null;
		}
	}

	public string BlockHelpId => BlockHelpSupport.CreateBlockHelpInfoId(BlockDefinition, LinkingPolyGroupName);

	public bool IsCommentBlock => Model.IsCommentBlock;

	private bool BlockVariantSupportsSubPolyGroups
	{
		get
		{
			if (!IsCaseStructureSelector && !IsConfigurableWaitForBlock)
			{
				return IsBuiltInStopCondition;
			}
			return true;
		}
	}

	public bool HasPolyGroup => !IsCommentBlock;

	public bool HasSubPolyGroup
	{
		get
		{
			if (BlockVariantSupportsSubPolyGroups && PolyGroup != BlockDefinitionPolyGroup)
			{
				return !IsCommentBlock;
			}
			return false;
		}
	}

	public BlockFamily BlockFamily
	{
		get
		{
			if (PolyGroup == null)
			{
				return BlockFamily.My;
			}
			return PolyGroup.BlockFamily;
		}
	}

	public bool IsMyBlock => BlockFamily == BlockFamily.My;

	private PolyGroup BlockDefinitionPolyGroup
	{
		get
		{
			if (BlockDefinition == null)
			{
				return null;
			}
			return BlockDefinition.PolyGroup;
		}
	}

	public PolyGroup SubPolyGroup
	{
		get
		{
			if (HasSubPolyGroup)
			{
				return BlockDefinitionPolyGroup;
			}
			return null;
		}
	}

	protected virtual string ModeSelectorRootCategoryName
	{
		get
		{
			if (PolyGroup == null)
			{
				return null;
			}
			return PolyGroup.Name;
		}
	}

	public ModeSelectorCategory ModeSelectorRootCategory => ModeSelectorModel.ModeSelectorCategories.Where((ModeSelectorCategory t) => t.Name == ModeSelectorRootCategoryName).FirstOrDefault();

	public PolyGroup PolyGroup
	{
		get
		{
			if (BlockVariantSupportsSubPolyGroups)
			{
				string text = null;
				if (IsConfigurableWaitForBlock)
				{
					text = BlockVariant.Wait.ToString();
				}
				else if (IsCaseStructureSelector)
				{
					text = BlockVariant.CaseSelector.ToString();
				}
				else if (IsBuiltInStopCondition)
				{
					text = BlockVariant.LoopCondition.ToString();
				}
				PolyGroup polyGroup = BlocksModel.GetPolyGroup(text);
				X3Log.DebugLog.Assert(polyGroup != null, "Warning: Built in PolyGroup missing: " + text);
				return polyGroup;
			}
			return BlockDefinitionPolyGroup;
		}
	}

	public bool MouseOver
	{
		get
		{
			return _mouseOver;
		}
		set
		{
			if (value != _mouseOver)
			{
				_mouseOver = value;
				NotifyPropertyChanged("BlockModeIcon");
			}
		}
	}

	public Uri PolyGroupIcon
	{
		get
		{
			if (PolyGroup != null)
			{
				string diagramIconPath = PolyGroup.GetDiagramIconPath();
				if (Client.FileExistsCached(diagramIconPath))
				{
					return Client.GetUriForFileRead(diagramIconPath);
				}
			}
			return new Uri("/NationalInstruments.X3.X3VI.Design;component/View/Block/Resources/UnknownPolyGroupIcon.png", UriKind.Relative);
		}
	}

	public string PolyGroupIconToolTip
	{
		get
		{
			if (PolyGroup != null)
			{
				if (BlockVariantSupportsSubPolyGroups && HasSubPolyGroup && BlockDefinition != null)
				{
					return string.Join(Blocks.BlockLongDisplayNameSeparator, new string[2]
					{
						PolyGroup.DisplayName,
						BlockDefinition.PolyGroup.DisplayName
					});
				}
				return PolyGroup.DisplayName;
			}
			return MessagesWarningsErrors.Blocks_BlockMissingTooltipAndContextHelpTitle;
		}
	}

	public Uri SubPolyGroupIcon
	{
		get
		{
			if (SubPolyGroup != null)
			{
				string diagramIconPath = SubPolyGroup.GetDiagramIconPath();
				if (Client.FileExistsCached(diagramIconPath))
				{
					return Client.GetUriForFileRead(diagramIconPath);
				}
			}
			return new Uri("/NationalInstruments.X3.X3VI.Design;component/View/Block/Resources/UnknownPolyGroupIcon.png", UriKind.Relative);
		}
	}

	public bool IsBuiltInStopCondition
	{
		get
		{
			if (Model is BuiltInConfigurableMethodCall)
			{
				return ((BuiltInConfigurableMethodCall)Model).CallType == BuiltInConfigurableMethodCallType.StopCondition;
			}
			return false;
		}
	}

	public bool IsCaseStructureSelector => Model is PairedConfigurableMethodCall;

	public bool IsFlatCaseStructure
	{
		get
		{
			if (IsCaseStructureSelector && Model is PairedConfigurableMethodCall)
			{
				PairedConfigurableMethodCall pairedConfigurableMethodCall = (PairedConfigurableMethodCall)Model;
				return pairedConfigurableMethodCall.PairedStructure is ConfigurableFlatCaseStructure;
			}
			return false;
		}
	}

	public Visibility MyBlockModeReplacementVisibility
	{
		get
		{
			if (IsMyBlock && !IsAccessor)
			{
				return (Visibility)0;
			}
			return (Visibility)1;
		}
	}

	public Visibility BlockModeIndicatorVisibility
	{
		get
		{
			if (!IsMyBlock && !IsCommentBlock && !IsStartOrStopBlock)
			{
				return (Visibility)0;
			}
			return (Visibility)1;
		}
	}

	public Visibility DisplayAdornerButtonVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _displayAdornerButtonVisibility;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (value != _displayAdornerButtonVisibility)
			{
				_displayAdornerButtonVisibility = value;
				NotifyPropertyChanged("DisplayAdornerButtonVisibility");
			}
		}
	}

	public Visibility MyBlockAdornerButtonVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _myBlockAdornerButtonVisibility;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (value != _myBlockAdornerButtonVisibility)
			{
				_myBlockAdornerButtonVisibility = value;
				NotifyPropertyChanged("MyBlockAdornerButtonVisibility");
			}
		}
	}

	public ImageSource BlockModeIcon
	{
		get
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected Obj, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected Obj, but got Unknown
			if (BlockDefinition != null)
			{
				string text = BlockDefinition.BlockIconPath;
				if (MouseOver)
				{
					text = BlockImageHelpers.ConstructMouseOverImagePath(text);
				}
				if (Client.FileExistsCached(text))
				{
					return (ImageSource)new BitmapImage(Client.GetUriForFileRead(text));
				}
			}
			return (ImageSource)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/View/Block/Resources/UnknownPolyGroupIcon.png", UriKind.Relative));
		}
	}

	public BlockDefinition BlockDefinition
	{
		get
		{
			return _blockDefinition;
		}
		set
		{
			if (_blockDefinition == value)
			{
				return;
			}
			if (value != null && !BlocksModel.BlockDefinitionMatch(value, Model))
			{
				Model.TargetChangedByUser = true;
				PolyGroup polyGroup = ((_blockDefinition != null) ? _blockDefinition.PolyGroup : null);
				PolyGroup polyGroup2 = value.PolyGroup;
				if (polyGroup != polyGroup2)
				{
					Model.PolyGroupChangedByUser = true;
				}
				if (Model.TransactionManager != null)
				{
					using (IActiveTransaction transaction = ((Model.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? Model.TransactionManager.BeginTransaction("SetTarget", TransactionPurpose.NonUser) : null))
					{
						Model.Target = QualifiedName.Parse(PaletteModel.EscapedTargetStringForMergescript(value.ReferenceName));
						transaction.CheckNullCommit();
					}
				}
			}
			else
			{
				_blockDefinition = value;
				NotifyPropertyChanged("BlockDefinition");
				NotifyPropertyChanged("BlockFamily");
				NotifyPropertyChanged("HeadBarDotsUri");
				NotifyPropertyChanged("HeadBarDotsAlwaysNoSlantUri");
				NotifyPropertyChanged("HeadBarLeftUri");
				NotifyPropertyChanged("HeadBarMiddleUri");
				NotifyPropertyChanged("HeadBarRightUri");
				NotifyPropertyChanged("PolyGroup");
				NotifyPropertyChanged("BlockName");
				NotifyPropertyChanged("PolyGroupIcon");
				NotifyPropertyChanged("PolyGroupIconToolTip");
				NotifyPropertyChanged("SubPolyGroupIcon");
				NotifyPropertyChanged("HasSubPolyGroup");
				NotifyPropertyChanged("BlockModeIcon");
				UpdateTerminals();
				RefreshDisplayAdornerButtonVisibility();
				RefreshMyBlockAdornerButtonVisibility();
				RefreshShowTargetTypeWarning();
				RefreshTargetTypeWarningImagePath();
			}
		}
	}

	public bool Executing
	{
		get
		{
			return _executing;
		}
		set
		{
			if (_executing != value)
			{
				_executing = value;
				NotifyPropertyChanged("Executing");
			}
		}
	}

	public double CanvasOffsetLeft
	{
		get
		{
			return _canvasOffsetLeft;
		}
		set
		{
			if (value != _canvasOffsetLeft)
			{
				_canvasOffsetLeft = value;
				NotifyPropertyChanged("CanvasOffsetLeft");
			}
		}
	}

	public double CanvasOffsetTop
	{
		get
		{
			return _canvasOffsetTop;
		}
		set
		{
			if (value != _canvasOffsetTop)
			{
				_canvasOffsetTop = value;
				NotifyPropertyChanged("CanvasOffsetTop");
			}
		}
	}

	public ConfigurableMethodCall Model
	{
		get
		{
			return _model;
		}
		private set
		{
			if (_model != value)
			{
				_model = value;
				NotifyPropertyChanged("Model");
			}
		}
	}

	public Dictionary<string, string> AllTerminalsConfiguredValue
	{
		get
		{
			return _allTerminalsConfiguredValue;
		}
		private set
		{
			if (_allTerminalsConfiguredValue != value)
			{
				_allTerminalsConfiguredValue = value;
				NotifyPropertyChanged("AllTerminalsConfiguredValue");
				RefreshDisplayAdornerButtonVisibility();
			}
		}
	}

	public bool IsAccessor => Model is ConfigurableMegaAccessor;

	public Visibility SpecialTerminalVisibility
	{
		get
		{
			if (SpecialTerminalViewModel != null)
			{
				return (Visibility)0;
			}
			return (Visibility)1;
		}
	}

	public BlockTerminalViewModel SpecialTerminalViewModel
	{
		get
		{
			return _specialTerminalViewModel;
		}
		private set
		{
			if (value != _specialTerminalViewModel)
			{
				_specialTerminalViewModel = value;
				NotifyPropertyChanged("SpecialTerminalViewModel");
				NotifyPropertyChanged("SpecialTerminalVisibility");
			}
		}
	}

	public bool HasVisibleTerminals
	{
		get
		{
			return _hasVisibleTerminals;
		}
		private set
		{
			if (value != _hasVisibleTerminals)
			{
				_hasVisibleTerminals = value;
				NotifyPropertyChanged("HasVisibleTerminals");
				NotifyPropertyChanged("ShowLeftSelection");
				NotifyPropertyChanged("ShowWholeBlockNoParams");
				NotifyPropertyChanged("ShowLastTerminalLineForWhenRightHidden");
				NotifyPropertyChanged("IsDatalogWithNoVisibleParams");
				NotifyPropertyChanged("NoParamsNoRightNoDatalog");
				NotifyPropertyChanged("ImageUriCreator");
				NotifyPropertyChanged("HasVisibleTerminalsOrIsCommentBlock");
			}
		}
	}

	public bool HasVisibleTerminalsOrIsCommentBlock
	{
		get
		{
			if (!HasVisibleTerminals)
			{
				return IsCommentBlock;
			}
			return true;
		}
	}

	public double MaxSpecialTerminalWidth
	{
		get
		{
			return _maxSpecialTerminalWidth;
		}
		set
		{
			if (_maxSpecialTerminalWidth != value)
			{
				_maxSpecialTerminalWidth = value;
				NotifyPropertyChanged("MaxSpecialTerminalWidth");
			}
		}
	}

	public int NumberOfVisibleTerminals
	{
		get
		{
			return _numberOfVisibleTerminals;
		}
		private set
		{
			if (_numberOfVisibleTerminals != value)
			{
				_numberOfVisibleTerminals = value;
				NotifyPropertyChanged("NumberOfVisibleTerminals");
				RefreshHasVisibleTerminals();
			}
		}
	}

	public bool ShowLeftSelection
	{
		get
		{
			if (HasVisibleTerminals || !HideRightBlockPart)
			{
				return !HideLeftBlockPart;
			}
			return false;
		}
	}

	public bool IsDatalogWithNoVisibleParams
	{
		get
		{
			if (IsDatalog)
			{
				return !HasVisibleTerminals;
			}
			return false;
		}
	}

	public bool ShowWholeBlockNoParams
	{
		get
		{
			if (!HasVisibleTerminals && !IsStartOrStopBlock && !HasDatalogSensors)
			{
				return !IsCommentBlock;
			}
			return false;
		}
	}

	public bool NoParamsNoRightNoDatalog
	{
		get
		{
			if (!HasVisibleTerminals && HideRightBlockPart)
			{
				return !IsDatalog;
			}
			return false;
		}
	}

	public override bool CanCopy
	{
		get
		{
			if (Model is StartBlock)
			{
				return true;
			}
			return base.CanCopy;
		}
	}

	private void InitializeFromMEFPerformanceCache(MEFPerformanceCache mefPerformanceCache)
	{
		MEFPerformanceCache = mefPerformanceCache;
		Client = MEFPerformanceCache.Client;
		Host = MEFPerformanceCache.Host;
		BlocksModel = MEFPerformanceCache.BlocksModel;
		ModeSelectorModel = MEFPerformanceCache.ModeSelectorModel;
		ApplicationFeatureSet = MEFPerformanceCache.ApplicationFeatureSet;
		DeviceModel = MEFPerformanceCache.DeviceModel;
		ConfigTokens = MEFPerformanceCache.ConfigTokens;
		BlockHelpSupport = MEFPerformanceCache.BlockHelpSupport;
		PortClaimerModel = MEFPerformanceCache.PortClaimerModel;
		BlockTerminalViewModelComparer = MEFPerformanceCache.BlockTerminalViewModelComparer;
		Logger = MEFPerformanceCache.Logger;
	}

	private string GetHeadBarImagePart(string part)
	{
		return "HeadBar_" + (IsAccessor ? "Accessor" : BlockFamily.ToString()) + "_" + part;
	}

	private void RefreshTargetDeterminedBlockType()
	{
		IsDatalog = Model.IsDatalog;
		IsStopBlock = Model.IsStop;
	}

	private void RefreshDisplayAdornerButtonVisibility()
	{
		bool flag = false;
		foreach (BlockTerminalViewModel terminal in Terminals)
		{
			if (terminal.Name == "Filename")
			{
				flag = BlockTerminalViewModel.ConfiguredValueIndicatesWireable(terminal.ConfiguredValue);
				break;
			}
		}
		DisplayAdornerButtonVisibility = ((flag || BlockDefinitionPolyGroup == null || !(BlockDefinitionPolyGroup.Name == "Display") || !(BlockFileNameWithoutExtension != "DisplayClear")) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void RefreshMyBlockAdornerButtonVisibility()
	{
		if (BlockDefinition != null)
		{
			MyBlockAdornerButtonVisibility = ((BlockDefinition.BlockFamily != BlockFamily.My || IsAccessor) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public BlockNodeViewModel(MEFPerformanceCache mefPerformanceCache, Element viewElement)
		: base(viewElement)
	{
		ImageUriCreator = new ImageUriCreatorHelper(this);
		InitializeFromMEFPerformanceCache(mefPerformanceCache);
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(BlocksModel.Blocks, this);
		Initialize(null, viewElement);
		if (ConfigTokens.EducationVersion)
		{
			TryImportDefaultBlockResources();
		}
	}

	private void TryImportDefaultBlockResources()
	{
		if (!(Model.BlockInfoForDFIR.PolyGroupName == "Display") && !(Model.BlockInfoForDFIR.PolyGroupName == "Sound"))
		{
			return;
		}
		foreach (ConfigurableMethodTerminal configurableMethodTerminal in Model.ConfigurableMethodTerminals)
		{
			if (configurableMethodTerminal.Name == "Filename")
			{
				ArbitraryFileHelper exportedValue = Host.GetExportedValue<ArbitraryFileHelper>();
				string text = configurableMethodTerminal.ConfiguredValue + ".rgf";
				if (exportedValue.DoesFileExistInProject(text))
				{
					continue;
				}
				bool flag = false;
				foreach (string displayBlockResourcePath in BlocksModel.DisplayBlockResourcePaths)
				{
					if (Path.GetFileName(displayBlockResourcePath) == text)
					{
						if (Path.HasExtension(exportedValue.ImportFileIntoProject(displayBlockResourcePath)))
						{
							flag = true;
						}
						break;
					}
				}
				if (!flag)
				{
					using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("SetTerminalValue", TransactionPurpose.NonUser);
					configurableMethodTerminal.InMemoryConfiguredValue = string.Empty;
					activeTransaction.Commit();
				}
			}
			else
			{
				if (!(configurableMethodTerminal.Name == "Name"))
				{
					continue;
				}
				ArbitraryFileHelper exportedValue2 = Host.GetExportedValue<ArbitraryFileHelper>();
				string text2 = configurableMethodTerminal.ConfiguredValue + ".rsf";
				if (exportedValue2.DoesFileExistInProject(text2))
				{
					continue;
				}
				bool flag2 = false;
				foreach (string soundBlockResourcePath in BlocksModel.SoundBlockResourcePaths)
				{
					if (Path.GetFileName(soundBlockResourcePath) == text2)
					{
						if (Path.HasExtension(exportedValue2.ImportFileIntoProject(soundBlockResourcePath)))
						{
							flag2 = true;
						}
						break;
					}
				}
				if (!flag2)
				{
					using IActiveTransaction activeTransaction2 = Model.TransactionManager.BeginTransaction("SetTerminalValue", TransactionPurpose.NonUser);
					configurableMethodTerminal.InMemoryConfiguredValue = string.Empty;
					activeTransaction2.Commit();
				}
			}
		}
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		base.Rebind(oldElement, newElement);
		Initialize(oldElement, newElement);
		NotifyPropertyChanged(null);
	}

	public void Initialize(Element oldElement, Element newElement)
	{
		if (oldElement != null)
		{
			ConfigurableMethodCall configurableMethodCall = (ConfigurableMethodCall)oldElement;
			if (configurableMethodCall.SequenceOutTerminal != null)
			{
				PropertyChangedEventManager.RemoveListener(configurableMethodCall.SequenceOutTerminal, this, "Connected");
			}
			PropertyChangedEventManager.RemoveListener((X3ApplicationFeatureSet)ApplicationFeatureSet, this, "TargetType");
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(configurableMethodCall.SensorReadSubVIs, this);
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(Model.Messages, this);
		}
		if (newElement != null)
		{
			Model = (ConfigurableMethodCall)newElement;
			if (Model.SequenceOutTerminal != null)
			{
				PropertyChangedEventManager.AddListener(Model.SequenceOutTerminal, this, "Connected");
			}
			PropertyChangedEventManager.AddListener((X3ApplicationFeatureSet)ApplicationFeatureSet, this, "TargetType");
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(Model.SensorReadSubVIs, this);
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(Model.Messages, this);
			using (new UpdateTerminalsDelayer(this))
			{
				RefreshBlockPresentationInfo();
				UpdateTerminals();
			}
			RefreshDatalogSensors();
			RefreshIsDisabled();
			RefreshTargetDeterminedBlockType();
			RefreshShowTargetTypeWarning();
			RefreshTargetTypeWarningImagePath();
			_ = Model.BlockInfoForDFIR.PolyGroupName != "StartBlock";
		}
	}

	private void RefreshBlockPresentationInfo()
	{
		BlockDefinition blockDefinition = BlocksModel.Blocks.Where((BlockDefinition t) => BlocksModel.BlockDefinitionMatch(t, Model)).FirstOrDefault();
		if (blockDefinition != null)
		{
			BlockDefinition = blockDefinition;
		}
		else
		{
			BlockDefinition = null;
		}
	}

	private void Blocks_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add && BlockDefinition == null)
		{
			foreach (object newItem in e.NewItems)
			{
				BlockDefinition blockDefinition = (BlockDefinition)newItem;
				if (BlocksModel.BlockDefinitionMatch(blockDefinition, Model))
				{
					BlockDefinition = blockDefinition;
					break;
				}
			}
		}
		if (e.Action != NotifyCollectionChangedAction.Remove || BlockDefinition == null)
		{
			return;
		}
		foreach (object oldItem in e.OldItems)
		{
			if (BlockDefinition == oldItem)
			{
				BlockDefinition = null;
			}
		}
	}

	public void UpdateLayout(double width, double height, IDictionary<Terminal, Rect> configurableTerminals, Rect? sequenceInTerminal, Rect? sequenceOutTerminal)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		if (Model.TransactionManager == null || !(width > 0.0) || !(height > 0.0))
		{
			return;
		}
		bool flag = false;
		using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Size", TransactionPurpose.NonUser))
		{
			double width2 = Model.Width;
			bool sequenceOutWasSnapped = false;
			if (width > 0.0)
			{
				Model.Width = width;
			}
			if (height > 0.0)
			{
				Model.Height = height;
			}
			foreach (ConfigurableMethodTerminal configurableMethodTerminal in Model.ConfigurableMethodTerminals)
			{
				Point actualHotspot = configurableMethodTerminal.ActualHotspot;
				if (configurableTerminals.ContainsKey(configurableMethodTerminal))
				{
					Rect val = configurableTerminals[configurableMethodTerminal];
					configurableMethodTerminal.Left = val.Left;
					configurableMethodTerminal.Top = val.Top;
					configurableMethodTerminal.Width = val.Width;
					configurableMethodTerminal.Height = val.Height;
				}
				else
				{
					configurableMethodTerminal.Left = 0.0;
					configurableMethodTerminal.Top = 0.0;
					configurableMethodTerminal.Width = 0.0;
					configurableMethodTerminal.Height = 0.0;
				}
				configurableMethodTerminal.RelativeHotspotX = 0.5;
				configurableMethodTerminal.RelativeHotspotY = 1.0;
				flag |= !WireJoint.ArePointsEqual(configurableMethodTerminal.ActualHotspot, actualHotspot);
			}
			if (Model.SequenceInTerminal != null && Model.SequenceInTerminal.Direction == Direction.Input)
			{
				Point actualHotspot2 = Model.SequenceInTerminal.ActualHotspot;
				NodeTerminal sequenceInTerminal2 = Model.SequenceInTerminal;
				Rect value = sequenceInTerminal.Value;
				sequenceInTerminal2.Left = value.Left;
				NodeTerminal sequenceInTerminal3 = Model.SequenceInTerminal;
				Rect value2 = sequenceInTerminal.Value;
				sequenceInTerminal3.Top = value2.Top;
				NodeTerminal sequenceInTerminal4 = Model.SequenceInTerminal;
				Rect value3 = sequenceInTerminal.Value;
				sequenceInTerminal4.Width = value3.Width;
				NodeTerminal sequenceInTerminal5 = Model.SequenceInTerminal;
				Rect value4 = sequenceInTerminal.Value;
				sequenceInTerminal5.Height = value4.Height;
				Model.SequenceInTerminal.RelativeHotspotX = 0.0;
				Model.SequenceInTerminal.RelativeHotspotY = 0.5;
				flag |= !WireJoint.ArePointsEqual(Model.SequenceInTerminal.ActualHotspot, actualHotspot2);
			}
			if (Model.SequenceOutTerminal != null && Model.SequenceOutTerminal.Direction == Direction.Output)
			{
				Wire wire = null;
				if (Model.SequenceOutTerminal.Connected)
				{
					wire = (Wire)Model.SequenceOutTerminal.ConnectedTerminal.Parent;
					sequenceOutWasSnapped = X3WireHelper.IsWireSnapped(wire);
				}
				Point actualHotspot3 = Model.SequenceOutTerminal.ActualHotspot;
				NodeTerminal sequenceOutTerminal2 = Model.SequenceOutTerminal;
				Rect value5 = sequenceOutTerminal.Value;
				sequenceOutTerminal2.Left = value5.Left;
				NodeTerminal sequenceOutTerminal3 = Model.SequenceOutTerminal;
				Rect value6 = sequenceOutTerminal.Value;
				sequenceOutTerminal3.Top = value6.Top;
				NodeTerminal sequenceOutTerminal4 = Model.SequenceOutTerminal;
				Rect value7 = sequenceOutTerminal.Value;
				sequenceOutTerminal4.Width = value7.Width;
				NodeTerminal sequenceOutTerminal5 = Model.SequenceOutTerminal;
				Rect value8 = sequenceOutTerminal.Value;
				sequenceOutTerminal5.Height = value8.Height;
				Model.SequenceOutTerminal.RelativeHotspotX = 1.0;
				Model.SequenceOutTerminal.RelativeHotspotY = 0.5;
				flag |= !WireJoint.ArePointsEqual(Model.SequenceOutTerminal.ActualHotspot, actualHotspot3);
				Model.SequenceOutTerminal.DiagramHotspot();
			}
			if (!WireJoint.JointEqual(Model.Width, width2))
			{
				X3BehaviorHelper.MoveNodeChainRecursiveFirstNodeDone(Model, Model.Width - width2, 0.0, sequenceOutWasSnapped);
			}
			activeTransaction.Commit();
		}
		if (!flag || !Model.FreshlyCreatedMyBlock)
		{
			return;
		}
		using IActiveTransaction activeTransaction2 = Model.TransactionManager.BeginTransaction("Wire Cleanup", TransactionPurpose.NonUser);
		Model.FreshlyCreatedMyBlock = false;
		IWiringBehavior defaultWiringBehavior = Model.Model.DefaultWiringBehavior;
		foreach (ConfigurableMethodTerminal configurableMethodTerminal2 in Model.ConfigurableMethodTerminals)
		{
			if (configurableMethodTerminal2.ConnectedWireTerminal != null && defaultWiringBehavior != null)
			{
				Wire wire2 = configurableMethodTerminal2.ConnectedWireTerminal.Wire;
				defaultWiringBehavior.CleanUpWire(wire2);
			}
		}
		activeTransaction2.Commit();
	}

	public void OpenTarget(DependencyObject control)
	{
		if (DocumentEditSite.DoNotUseMe(control))
		{
			return;
		}
		ToolTipHelper.ResetToolTip(control);
		DocumentEditSite site = DocumentEditSite.GetEditSite(control);
		if (site == null)
		{
			return;
		}
		GetDocument((Document document) =>
		{
			if (document != null)
			{
				IDocumentManager documentManager = site.Host.CompositionContainer.GetExportedValue<IDocumentManager>();
				control.Dispatcher.BeginInvoke((Action)(() =>
				{
					documentManager.EditDocument(document, activateExisting: true);
				}));
			}
		}, control);
	}

	public void GetDocument(Action<Document> getComplete, DependencyObject control)
	{
		Document obj = null;
		if (DocumentEditSite.DoNotUseMe(control))
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite(control);
		Element element = Model.SelectedMethod as Element;
		if (editSite != null && element != null)
		{
			IDocumentManager exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IDocumentManager>();
			try
			{
				obj = exportedValue.BindDocument(element.File);
			}
			catch (ArgumentException)
			{
			}
		}
		getComplete(obj);
	}

	private void RefreshAllTerminalsConfiguredValue()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (BlockTerminalViewModel terminal in Terminals)
		{
			if (terminal.Direction == TerminalDirection.Input && !string.IsNullOrEmpty(terminal.Name))
			{
				dictionary[terminal.Name] = terminal.ConfiguredValue;
			}
		}
		AllTerminalsConfiguredValue = dictionary;
	}

	private void RefreshVisibleTerminalsStuff()
	{
		IEnumerable<BlockTerminalViewModel> source = ((Terminals != null) ? Terminals.Where((BlockTerminalViewModel t) => !t.Hidden) : Enumerable.Empty<BlockTerminalViewModel>());
		BlockTerminalViewModel firstVisibleTerminal = ((Terminals != null) ? Terminals.Where((BlockTerminalViewModel t) => !t.Hidden).FirstOrDefault() : null);
		NumberOfVisibleTerminals = source.Count();
		if (firstVisibleTerminal != null)
		{
			firstVisibleTerminal.IsFirstVisibleTerminal = true;
			Terminals.Where((BlockTerminalViewModel t) => t != firstVisibleTerminal).ForEach((BlockTerminalViewModel t) =>
			{
				t.IsFirstVisibleTerminal = false;
			});
		}
	}

	private void UpdateTerminals()
	{
		if (_updatingTerminalsDisabled)
		{
			_updateTerminalsRequested = true;
			return;
		}
		List<BlockTerminalViewModel> list = new List<BlockTerminalViewModel>();
		BlockTerminalViewModel specialTerminalViewModel = null;
		foreach (ConfigurableMethodTerminal terminal in Model.ConfigurableMethodTerminals)
		{
			if (BlockDefinition == null)
			{
				continue;
			}
			if (!(Model is ConfigurableMegaAccessor))
			{
				_ = terminal.Direction;
			}
			else
			{
				_ = terminal.Direction;
			}
			ParamInfo paramInfo = BlockDefinition.ParamInfoList.Where((ParamInfo t) =>
			{
				bool flag = t.Name == terminal.Name && t.ParsedDataType == terminal.DataType;
				bool flag2 = ((!(Model is ConfigurableMegaAccessor)) ? (t.SourceModelDirection == terminal.Direction) : ((((ConfigurableMegaAccessor)Model).ConfigurableMegaAccessorType != ConfigurableMegaAccessorType.Input) ? (terminal.Direction == Direction.Input && t.SourceModelDirection == Direction.Output) : (terminal.Direction == Direction.Output && t.SourceModelDirection == Direction.Input)));
				return flag && flag2;
			}).FirstOrDefault();
			if (paramInfo != null)
			{
				BlockTerminalViewModel blockTerminalViewModel = new BlockTerminalViewModel(MEFPerformanceCache);
				blockTerminalViewModel.Initialize(terminal, this, paramInfo);
				PropertyChangedEventManager.AddListener(blockTerminalViewModel, this, string.Empty);
				if (blockTerminalViewModel.Special)
				{
					specialTerminalViewModel = blockTerminalViewModel;
				}
				list.Add(blockTerminalViewModel);
			}
		}
		if (ConfigTokens.BlocksXmlForTheWin)
		{
			list.Sort(BlockTerminalViewModelComparer);
		}
		SpecialTerminalViewModel = specialTerminalViewModel;
		foreach (BlockTerminalViewModel terminal2 in Terminals)
		{
			terminal2.Dispose();
		}
		Terminals = list;
		RefreshAllTerminalsConfiguredValue();
		RefreshDisplayAdornerButtonVisibility();
		RefreshMaxSpecialTerminalWidth();
	}

	private void RefreshHasVisibleTerminals()
	{
		HasVisibleTerminals = NumberOfVisibleTerminals != 0;
	}

	private void RefreshMaxSpecialTerminalWidth()
	{
		if (!IsCaseStructureSelector && !IsBuiltInStopCondition && !IsBuiltInLoopIndex && NumberOfVisibleTerminals == 0 && SpecialTerminalViewModel != null && SpecialTerminalViewModel.PortType != PortType.None)
		{
			MaxSpecialTerminalWidth = 57.0;
		}
		else if (NumberOfVisibleTerminals == 0 && SpecialTerminalViewModel == null)
		{
			MaxSpecialTerminalWidth = 51.0;
		}
		else
		{
			MaxSpecialTerminalWidth = 36.0 + (double)(NumberOfVisibleTerminals * 30);
		}
	}

	public override bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (sender == Model)
			{
				if (propertyName == "Target")
				{
					RefreshBlockPresentationInfo();
					RefreshTargetDeterminedBlockType();
					NotifyPropertyChanged("BlockFileNameWithoutExtension");
					NotifyPropertyChanged("ShowUnresolvedIndicator");
				}
				if (propertyName == "SelectedMethod")
				{
					NotifyPropertyChanged("ShowUnresolvedIndicator");
				}
				if (propertyName == "Unresolve")
				{
					NotifyPropertyChanged("ShowUnresolvedIndicator");
				}
				if (propertyName == "TargetNameChangeNotificationHack")
				{
					NotifyPropertyChanged("BlockFileNameWithoutExtension");
				}
				if (propertyName == "AnyRealTerminalChange")
				{
					UpdateTerminals();
				}
			}
			if (sender == Model.SequenceOutTerminal && propertyName == "Connected")
			{
				NotifyPropertyChanged("SequenceOutTerminalConnected");
			}
			if (sender is BlockTerminalViewModel)
			{
				if (propertyName == "ConfiguredValue")
				{
					RefreshAllTerminalsConfiguredValue();
				}
				if (propertyName == "Hidden")
				{
					RefreshVisibleTerminalsStuff();
				}
			}
			if (sender is X3ApplicationFeatureSet && propertyName == "TargetType")
			{
				RefreshShowTargetTypeWarning();
				RefreshTargetTypeWarningImagePath();
			}
		}
		else if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			if (sender == BlocksModel.Blocks)
			{
				Blocks_CollectionChanged(sender, (NotifyCollectionChangedEventArgs)e);
			}
			if (sender == Model.SensorReadSubVIs)
			{
				RefreshDatalogSensors();
			}
			if (sender == Model.Messages)
			{
				RefreshIsDisabled();
			}
		}
		return base.ReceiveWeakEvent(managerType, sender, e);
	}

	private void RefreshIsDisabled()
	{
		IsDisabled = Model.Messages.Where((Message a) => a.FormattedText == "UnwiredSequence").Any() || ShowTargetTypeWarning;
	}

	private void RefreshShowTargetTypeWarning()
	{
		if (_blockDefinition != null)
		{
			ShowTargetTypeWarning = !BlocksModel.IsCorrectTarget(_blockDefinition);
			RefreshIsDisabled();
		}
	}

	private void RefreshTargetTypeWarningImagePath()
	{
		if (_blockDefinition != null)
		{
			switch (((X3ApplicationFeatureSet)ApplicationFeatureSet).TargetType)
			{
			case "PBR":
				TargetTypeWarningImagePath = "/NationalInstruments.X3.X3VI.Design;component/View/Block/Resources/not-EV3-compatible.png";
				break;
			case "NXT":
				TargetTypeWarningImagePath = "/NationalInstruments.X3.X3VI.Design;component/View/Block/Resources/not-nxt-compatible.png";
				break;
			default:
				TargetTypeWarningImagePath = "/NationalInstruments.X3.X3VI.Design;component/View/Block/Resources/not-tgt-compatible.png";
				break;
			}
		}
	}

	private void RefreshDatalogSensors()
	{
		List<DatalogSensorViewModel> list = new List<DatalogSensorViewModel>();
		foreach (ConfigurableMethodCall sensorReadSubVI in Model.SensorReadSubVIs)
		{
			DatalogSensorViewModel datalogSensorViewModel = new DatalogSensorViewModel(MEFPerformanceCache, sensorReadSubVI, this);
			list.Add(datalogSensorViewModel);
			datalogSensorViewModel.AllowDelete = Model.SensorReadSubVIs.Count > 1;
			if (Model.SensorReadSubVIs.Count < 8 && sensorReadSubVI == Model.SensorReadSubVIs[Model.SensorReadSubVIs.Count - 1])
			{
				datalogSensorViewModel.ShowAdd = true;
			}
			if (sensorReadSubVI == Model.SensorReadSubVIs[Model.SensorReadSubVIs.Count - 1])
			{
				datalogSensorViewModel.IsLastSensor = true;
			}
			if (sensorReadSubVI == Model.SensorReadSubVIs[0])
			{
				datalogSensorViewModel.IsFirstSensor = true;
			}
		}
		DatalogSensors = list;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public string GetModelIdentifier()
	{
		return Model.IdentifierPath;
	}

	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores", Justification = "Go away")]
	public void StartBlockButton_Click()
	{
		if (Model != null && Model.File != null && Model.File.Envoy != null && Model.File.Envoy.Name != null)
		{
			DeviceModel.StartBlockTrigger(Model.File.Envoy.Name.ToString() + ":" + Model.IdentifierPath);
		}
	}

	public void SwitchCaseTypeButton_Click()
	{
		PairedConfigurableMethodCall pairedConfigurableMethodCall = (PairedConfigurableMethodCall)Model;
		if (pairedConfigurableMethodCall.PairedStructure.BorderNodes.Any())
		{
			MessageDialog.ShowWarning(MessagesWarningsErrors.CaseTypeSwitchWillDeleteTunnelsWarning, GeneralEditor.OkButton, () =>
			{
				DoSwitchCaseType();
			}, GeneralEditor.CancelButton, null, null);
		}
		else
		{
			DoSwitchCaseType();
		}
	}

	private void DoSwitchCaseType()
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("SwitchCaseType", TransactionPurpose.User);
		PairedConfigurableMethodCall pairedConfigurableMethodCall = (PairedConfigurableMethodCall)Model;
		bool flag = pairedConfigurableMethodCall.PairedStructure is ConfigurableFlatCaseStructure;
		Wire wireIfConnected = pairedConfigurableMethodCall.PairedStructure.SequenceOutTerminal.GetWireIfConnected();
		bool sequenceOutWasSnapped = wireIfConnected != null && X3WireHelper.IsWireSnapped(wireIfConnected);
		PairedConfigurableMethodCall pairedConfigurableMethodCall2 = (Model as PairedConfigurableMethodCall).SwitchCaseType();
		if (wireIfConnected != null)
		{
			double deltaX = (double)(flag ? 1 : (-1)) * 8.0;
			X3BehaviorHelper.MoveNodeChainRecursiveFirstNodeDone(pairedConfigurableMethodCall2.PairedStructure, deltaX, 0.0, sequenceOutWasSnapped);
		}
		activeTransaction.Commit();
	}
}
