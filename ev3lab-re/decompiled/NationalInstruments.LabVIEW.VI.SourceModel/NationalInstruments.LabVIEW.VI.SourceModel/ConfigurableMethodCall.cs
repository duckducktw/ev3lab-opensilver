using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Export]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class ConfigurableMethodCall : MethodCall, IPartImportsSatisfiedNotification
{
	public const string PlaceholderPrefix = "X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A";

	public const string MathEquationTargetName = "X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_MathEquation.vix";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalog", Justification = "No")]
	public const string DatalogTargetName = "X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogMaster";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalog", Justification = "No")]
	public const string DatalogStopTargetName = "X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogStop.vix";

	public const string StopName = "StopBlock.vix";

	public const string CommentBlockName = "CommentBlock.vix";

	public const string GlobalReadTargetLeafPrefix = "GlobalGet";

	public const string GlobalWriteTargetLeafPrefix = "GlobalSet";

	public const string GlobalConstTargetLeafPrefix = "GlobalConst";

	public const string GetInterruptGlobalName = "GetInterruptGlobal";

	public const string SetInterruptGlobalName = "SetInterruptGlobal";

	public const string GlobalTargetNamespace = "X3.Lib";

	private const double DefaultHeight = 20.0;

	private const double DefaultOffset = 50.0;

	private bool _importsSatisfied;

	private TypeFilteredCollection<ConfigurableMethodTerminal, Terminal> _configurableMethodTerminals;

	private bool _freshlyCreatedMyBlock;

	private string _commentText = string.Empty;

	private BlockInfoForDFIR _blockInfoForDFIR;

	public TypeFilteredCollection<ConfigurableMethodTerminal, Terminal> ConfigurableMethodTerminals => _configurableMethodTerminals;

	public virtual QualifiedName NameForBlockDefinition => Name;

	public NodeTerminal SequenceInTerminal { get; private set; }

	public NodeTerminal SequenceOutTerminal { get; private set; }

	public TypeFilteredCollection<ConfigurableMethodCall, Element> SensorReadSubVIs { get; private set; }

	public bool FreshlyPasted { get; set; }

	public bool FreshlyDroppedFromPalette { get; set; }

	public bool PolyGroupChangedByUser { get; set; }

	public bool TargetChangedByUser { get; set; }

	public bool FreshlyCreatedMyBlock
	{
		get
		{
			return _freshlyCreatedMyBlock;
		}
		set
		{
			if (_freshlyCreatedMyBlock != value)
			{
				bool freshlyCreatedMyBlock = _freshlyCreatedMyBlock;
				_freshlyCreatedMyBlock = value;
				TransactionRecruiter.EnlistPropertyItem(this, "FreshlyCreatedMyBlock", freshlyCreatedMyBlock, _freshlyCreatedMyBlock, (bool t, TransactionItemCallbackReason _) =>
				{
					_freshlyCreatedMyBlock = t;
				}, TransactionHints.Visual);
			}
		}
	}

	public string CommentText
	{
		get
		{
			return _commentText;
		}
		set
		{
			if (value != _commentText)
			{
				TransactionRecruiter.EnlistPropertyItem(this, "CommentText", _commentText, value, (string val, TransactionItemCallbackReason _) =>
				{
					_commentText = val;
				}, TransactionHints.Visual);
				_commentText = value;
			}
		}
	}

	public BlockInfoForDFIR BlockInfoForDFIR => _blockInfoForDFIR;

	public string GlobalConstantValue => ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Name == "valueIn" && t.Direction == Direction.Input).FirstOrDefault()?.ConfiguredValue;

	public virtual bool NoTargetInDFIR
	{
		get
		{
			if (!Target.Leaf.StartsWith("X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A", StringComparison.Ordinal))
			{
				return IsGlobal;
			}
			return true;
		}
	}

	public bool IsMathEquation => Target.Leaf.Equals("X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_MathEquation.vix");

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalog", Justification = "No")]
	public bool IsDatalog => Target.Leaf.Contains("X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogMaster");

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalog", Justification = "No")]
	public bool IsDatalogStop => Target.Leaf.Equals("X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogStop.vix");

	public bool IsStop => Target.Leaf.Equals("StopBlock.vix", StringComparison.Ordinal);

	public bool IsCommentBlock => Target.Leaf.Equals("CommentBlock.vix", StringComparison.Ordinal);

	public bool IsGlobal
	{
		get
		{
			if (Target.HasTail && (Target.Leaf.StartsWith("GlobalGet", StringComparison.Ordinal) || Target.Leaf.StartsWith("GlobalSet", StringComparison.Ordinal) || Target.Leaf.StartsWith("GlobalConst", StringComparison.Ordinal) || Target.Leaf.Equals("GetInterruptGlobal") || Target.Leaf.Equals("SetInterruptGlobal")))
			{
				return Target.Branch.Leaf.Equals("X3.Lib");
			}
			return false;
		}
	}

	public bool IsConstantGlobal
	{
		get
		{
			if (!IsUserVisibleGlobal)
			{
				return false;
			}
			return Target.Leaf.StartsWith("GlobalConst", StringComparison.Ordinal);
		}
	}

	public IDataType GlobalDataType
	{
		get
		{
			if (!IsUserVisibleGlobal)
			{
				throw new InvalidOperationException("not a user visible global");
			}
			string text = Target.Leaf.Replace("GlobalGet", string.Empty).Replace("GlobalSet", string.Empty).Replace("GlobalConst", string.Empty);
			return text switch
			{
				"String" => BuiltinDataType.String, 
				"Boolean" => BuiltinDataType.Boolean, 
				"Single" => BuiltinDataType.Single, 
				"NumericArray" => BuiltinDataType.SingleArray1D, 
				"BooleanArray" => BuiltinDataType.BooleanArray1D, 
				_ => throw new InvalidOperationException("Unrecognized named global data suffix: " + text), 
			};
		}
	}

	public bool IsUserVisibleGlobal
	{
		get
		{
			if (Target.HasTail && (Target.Leaf.StartsWith("GlobalGet", StringComparison.Ordinal) || Target.Leaf.StartsWith("GlobalSet", StringComparison.Ordinal) || Target.Leaf.StartsWith("GlobalConst", StringComparison.Ordinal)))
			{
				return Target.Branch.Leaf.Equals("X3.Lib");
			}
			return false;
		}
	}

	public ConfigurableMethodTerminal GlobalNameTerminal
	{
		get
		{
			if (!IsGlobal)
			{
				throw new InvalidOperationException("not a global");
			}
			return ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Name == "name").FirstOrDefault();
		}
	}

	protected override bool ParentIsAcceptableType
	{
		get
		{
			if (!base.ParentIsAcceptableType)
			{
				return Parent is ConfigurableMethodCall;
			}
			return true;
		}
	}

	[ImportMany]
	public IEnumerable<IConfigureTerminalsForX3> ConfigureTerminalsForX3 { get; set; }

	[Import(AllowDefault = true)]
	public IConfigureTerminalDefaultValuesForX3 ConfigureTerminalDefaultValuesForX3 { get; set; }

	[Import(AllowDefault = true)]
	public IProvideBlockInfoForDFIR ProvideBlockInfoForDFIR { get; set; }

	[Import(AllowDefault = true)]
	public IConfigurableNamedGlobalDataProvider ConfigurableNamedGlobalDataProvider { get; set; }

	[Import(AllowDefault = true)]
	public IConfigurableMethodCallMutationInfoProvider ConfigurableMethodCallMutationInfoProvider { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public static T Create<T>(ICompositionHost host) where T : ConfigurableMethodCall, new()
	{
		return host.CompositionContainer.CreateInstance<T>();
	}

	public static T CreateForParse<T>(ICompositionHost host) where T : ConfigurableMethodCall, new()
	{
		T result = Create<T>(host);
		result.UseUnattachedRecruiter = false;
		return result;
	}

	public void OnImportsSatisfied()
	{
		_importsSatisfied = true;
		RefreshBlockInfoForDFIR();
	}

	private void RefreshBlockInfoForDFIR()
	{
		if (_importsSatisfied)
		{
			if (ProvideBlockInfoForDFIR == null)
			{
				throw new InvalidOperationException("_provideBlockInfoForDFIR is null");
			}
			_blockInfoForDFIR = ProvideBlockInfoForDFIR.GetBlockInfoForDFIR(this);
		}
	}

	protected override void TargetNameChanged()
	{
		base.TargetNameChanged();
		RefreshBlockInfoForDFIR();
	}

	public ConfigurableMethodCall()
	{
		SensorReadSubVIs = new TypeFilteredCollection<ConfigurableMethodCall, Element>(Children);
		_configurableMethodTerminals = new TypeFilteredCollection<ConfigurableMethodTerminal, Terminal>(Terminals);
	}

	public override void ParseComplete(Version loadedFromVersion)
	{
		base.ParseComplete(loadedFromVersion);
		RefreshBlockInfoForDFIR();
		DoMutation(loadedFromVersion);
	}

	private void DoMutation(Version loadedFromVersion)
	{
		if (ConfigurableMethodCallMutationInfoProvider == null || loadedFromVersion == null || loadedFromVersion == SourceFile.CurrentVersion)
		{
			return;
		}
		foreach (ConfigurableMethodCallTerminalMutationEntry entry in ConfigurableMethodCallMutationInfoProvider.TerminalMutationEntries)
		{
			if (!(loadedFromVersion < entry.VersionMutationOccurred) || (!entry.MutateAllVIs && !FileName.Equals(entry.VIFileName, StringComparison.Ordinal)))
			{
				continue;
			}
			List<Terminal> list = Terminals.Where((Terminal t) => t.Identifier.Equals(entry.OldTerminalName, StringComparison.Ordinal)).ToList();
			foreach (Terminal item in list)
			{
				item.Identifier = entry.NewTerminalName;
				item.Name = entry.NewTerminalName;
				if (entry.NewTerminalDataType != null)
				{
					item.DataType = entry.NewTerminalDataType;
				}
			}
			if ((list.Any() || !entry.MutateAllVIs) && entry.NewVIFileName != null)
			{
				Target = new QualifiedName(entry.NewVIFileName);
			}
		}
	}

	protected override void OnParentChanged(Element oldParent)
	{
		base.OnParentChanged(oldParent);
		Diagram ancestorDiagram = Connectable.GetAncestorDiagram(oldParent);
		if (ancestorDiagram == AncestorDiagram)
		{
			return;
		}
		if (ancestorDiagram != null)
		{
			foreach (ConfigurableMethodCall sensorReadSubVI in SensorReadSubVIs)
			{
				ancestorDiagram.RemoveDiagramDescendant(sensorReadSubVI);
			}
		}
		if (AncestorDiagram == null)
		{
			return;
		}
		foreach (ConfigurableMethodCall sensorReadSubVI2 in SensorReadSubVIs)
		{
			Diagram.AddDiagramDescendant(sensorReadSubVI2);
		}
	}

	protected override void ChangeTargetHelper(QualifiedName newTargetName, QualifiedName oldTargetName)
	{
		base.ChangeTargetHelper(newTargetName, oldTargetName);
		if (!IsDatalog && SensorReadSubVIs.Count != 0)
		{
			List<ConfigurableMethodCall> list = SensorReadSubVIs.ToList();
			list.ForEach((ConfigurableMethodCall t) =>
			{
				t.Delete();
			});
		}
		if (IsDatalog && !oldTargetName.Equals(QualifiedName.Empty) && SensorReadSubVIs.Count == 0)
		{
			ConfigurableMethodCall configurableMethodCall = Create<ConfigurableMethodCall>(Host);
			configurableMethodCall.Target = new QualifiedName("GyroDegrees.vix");
			configurableMethodCall.FreshlyDroppedFromPalette = true;
			SensorReadSubVIs.Add(configurableMethodCall);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	protected override void OnChildInserted(Element child)
	{
		base.OnChildInserted(child);
		if (child is WireableTerminal && ((WireableTerminal)child).DataType == X3SequenceWireDataType.DataType && ((WireableTerminal)child).Direction == Direction.Input)
		{
			SequenceInTerminal = (NodeTerminal)child;
		}
		if (child is WireableTerminal && ((WireableTerminal)child).DataType == X3SequenceWireDataType.DataType && ((WireableTerminal)child).Direction == Direction.Output)
		{
			SequenceOutTerminal = (NodeTerminal)child;
		}
	}

	protected override void OnChildRemoved(Element child, int index)
	{
		base.OnChildRemoved(child, index);
		if (child == SequenceInTerminal)
		{
			SequenceInTerminal = null;
		}
		if (child == SequenceOutTerminal)
		{
			SequenceOutTerminal = null;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "owner", Justification = "TODO")]
	public static void ValidateSequenceTerminalPositioning(ValidationContext context, Node owner, WireableTerminal sequenceInTerminal, WireableTerminal sequenceOutTerminal)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (context.State != ValidationState.PostCommit && context.State != ValidationState.PostParse)
		{
			return;
		}
		if (sequenceInTerminal != null)
		{
			Rect bounds = sequenceInTerminal.Bounds;
			if (bounds.Width > 0.0)
			{
				Rect bounds2 = sequenceInTerminal.Bounds;
				_ = bounds2.Height;
				_ = 0.0;
			}
		}
		if (sequenceOutTerminal != null)
		{
			Rect bounds3 = sequenceOutTerminal.Bounds;
			if (bounds3.Width > 0.0)
			{
				Rect bounds4 = sequenceOutTerminal.Bounds;
				_ = bounds4.Height;
				_ = 0.0;
			}
		}
	}

	public override bool CheckModel(ValidationContext context)
	{
		ValidateSequenceTerminalPositioning(context, this, SequenceInTerminal, SequenceOutTerminal);
		return base.CheckModel(context);
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
		if (TransactionManager.ActiveCompositeTransaction.GetTag(PlacementHelper.TransactionPaletteDropKey) != null)
		{
			FreshlyDroppedFromPalette = true;
		}
		if (TransactionManager.ActiveCompositeTransaction.GetTag("Paste") != null)
		{
			FreshlyPasted = true;
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitConfigurableMethodCall(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	protected override void GetBoundsAndHotspotForParameter(IParameterInfo parameter, List<NodeTerminal> terminals, out Rect bounds, out Point hotspot)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		WireableTerminal wireableTerminal = (WireableTerminal)Terminals.FirstOrDefault((Terminal t) => t is WireableTerminal && t.Name == parameter.Name && ((t.Direction == Direction.Input && parameter.IsIn) || (t.Direction == Direction.Output && parameter.IsOut)));
		if (wireableTerminal != null)
		{
			bounds = wireableTerminal.Bounds;
			hotspot = wireableTerminal.RelativeHotspot;
		}
		else
		{
			base.GetBoundsAndHotspotForParameter(parameter, terminals, out bounds, out hotspot);
		}
	}

	protected override NodeTerminal CreateTerminal(Direction direction, IDataType dataType, string identifier, string name, Rect bounds, Point hotPoint)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		NodeTerminal nodeTerminal = null;
		if (!dataType.Equals(X3SequenceWireDataType.DataType))
		{
			return new ConfigurableMethodTerminal(direction, dataType, identifier, name, bounds, hotPoint);
		}
		return new NodeTerminal(direction, dataType, identifier, name, bounds, hotPoint);
	}

	internal override void LayoutMethodCall(MethodCallSignatureChangeReason reason)
	{
		UpdateTerminals(reason);
	}

	protected override void DoResolveSideEffects(IQualifiedObject matchingObject, MethodCallSignatureChangeReason reason)
	{
		RefreshBlockInfoForDFIR();
		base.DoResolveSideEffects(matchingObject, reason);
		if (ConfigureTerminalDefaultValuesForX3 != null)
		{
			ConfigureTerminalDefaultValuesForX3.SetDefaultsForUnconfiguredTerminals(this);
		}
		if (FreshlyPasted)
		{
			ConfigureTerminalDefaultValuesForX3.FixPastedBlocksWithFileNames(this);
			FreshlyPasted = false;
		}
		if (!FreshlyDroppedFromPalette && !PolyGroupChangedByUser && !TargetChangedByUser)
		{
			return;
		}
		if (ConfigureTerminalsForX3 != null)
		{
			ConfigureTerminalsForX3.ForEach((IConfigureTerminalsForX3 t) =>
			{
				t.Configure(this);
			});
		}
		FreshlyDroppedFromPalette = false;
		PolyGroupChangedByUser = false;
		TargetChangedByUser = false;
	}
}
