using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableCaseStructure : CaseStructure, IMergeSource, ISlaveSequenceTerminals
{
	public const double PairedNodeBufferFromTop = 35.0;

	public const double PairedNodeBufferFromBottom = 35.0;

	private Point _sequenceInDimensions;

	private Point _sequenceOutDimensions;

	private IDataType _selectorType = BuiltinDataType.Void;

	public string PairedConfigurableMethodCallIdentifierForParse { get; set; }

	public PairedConfigurableMethodCall PairedConfigurableMethodCall { get; set; }

	public NodeTerminal SequenceOutTerminal { get; set; }

	public override bool PutDefaultInPattern => false;

	public override IDataType SelectorType
	{
		get
		{
			return _selectorType;
		}
		set
		{
			if (_selectorType != value)
			{
				IDataType selectorType = _selectorType;
				_selectorType = value;
				TransactionRecruiter.EnlistPropertyItem(this, "SelectorType", selectorType, _selectorType, (IDataType t, TransactionItemCallbackReason _) =>
				{
					_selectorType = t;
				}, TransactionHints.Semantic);
			}
		}
	}

	public IEnumerable<Element> ItemsToAddToSelection => Enumerable.Empty<Element>();

	public IEnumerable<Element> ItemsToAddToBuilder => Enumerable.Empty<Element>();

	public ConfigurableCaseStructure()
		: base(createCaseSelector: false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		MinimumSize = new Size(128.0, 169.0);
		Size minimumSize = MinimumSize;
		Width = minimumSize.Width;
		Size minimumSize2 = MinimumSize;
		Height = minimumSize2.Height;
		OuterBorderThickness = new Thickness(10.0, 4.0, 10.0, 3.0);
	}

	public override Tunnel MakeDefaultTunnel(Diagram startDiagram, Diagram endDiagram, Wire wire)
	{
		return MakeDefaultTunnelCore<ConfigurableCaseTunnel>(startDiagram, endDiagram, wire);
	}

	public override IBorderNodeGuide GetGuide(BorderNode borderNode)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		return new ConfigurableStructureGuide(new Rect(0.0, 0.0, Width, Height), OuterBorderThickness);
	}

	private Point GetSequenceDimensions(Direction direction)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (direction == Direction.Input)
		{
			return _sequenceInDimensions;
		}
		return _sequenceOutDimensions;
	}

	private void SetSequenceDimensions(Point dimensions, Direction direction)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (direction == Direction.Input)
		{
			_sequenceInDimensions = dimensions;
		}
		else
		{
			_sequenceOutDimensions = dimensions;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool ChangingNodeNeedsUpdate(SequenceNode changingNode, Point dimensions)
	{
		if (changingNode.Width == dimensions.X)
		{
			return changingNode.Height != dimensions.Y;
		}
		return true;
	}

	public void ApplySequenceDimensions(SequenceNode changingNode)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UpdateSequenceDimensions(GetSequenceDimensions(changingNode.Direction), changingNode);
	}

	public void UpdateSequenceDimensions(Point dimensions, SequenceNode changingNode)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (dimensions.X == 0.0 || dimensions.Y == 0.0)
		{
			return;
		}
		Point sequenceDimensions = GetSequenceDimensions(changingNode.Direction);
		SetSequenceDimensions(dimensions, changingNode.Direction);
		if (!(dimensions != sequenceDimensions) && !ChangingNodeNeedsUpdate(changingNode, dimensions))
		{
			return;
		}
		using IActiveTransaction activeTransaction = ((TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? TransactionManager.BeginTransaction("SizeAndPlaceTerminals", TransactionPurpose.NonUser) : null);
		if (dimensions != sequenceDimensions)
		{
			foreach (NestedDiagram nestedDiagram in NestedDiagrams)
			{
				((ConfigurableCaseDiagram)nestedDiagram).GetSequenceNode(changingNode.Direction).UpdateDimensions(dimensions);
			}
		}
		else
		{
			changingNode.UpdateDimensions(dimensions);
		}
		activeTransaction?.Commit();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Compelling reason")]
	protected void SetPairedTopKeepingAwayFromTopAndBottom(PairedConfigurableMethodCall paired, double desiredTop)
	{
		double val = Math.Max(desiredTop, Top + 35.0);
		val = Math.Min(val, Top + Height - paired.Height - 35.0);
		paired.Top = Math.Round(val);
	}

	public void SnapPairedNodeToSide()
	{
		if (PairedConfigurableMethodCall != null)
		{
			PairedConfigurableMethodCall.Left = Left - PairedConfigurableMethodCall.Width;
			SetPairedTopKeepingAwayFromTopAndBottom(PairedConfigurableMethodCall, PairedConfigurableMethodCall.Top);
		}
	}

	public void SnapSideToPairedNode()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (PairedConfigurableMethodCall != null)
		{
			Rect bounds = PairedConfigurableMethodCall.Bounds;
			Left = bounds.Right;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InLine", Justification = "two words here!")]
	public virtual void KeepSequenceTerminalsInLine()
	{
		KeepSequenceTerminalsInLineCore();
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InLine", Justification = "two words here!")]
	public void KeepSequenceTerminalsInLineCore()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		NodeTerminal masterSequenceTerminal = GetMasterSequenceTerminal(this);
		if (masterSequenceTerminal != null)
		{
			Point val = masterSequenceTerminal.Node.TransformPoint(masterSequenceTerminal.ActualHotspot, Diagram);
			double y = val.Y;
			if (SequenceOutTerminal != null)
			{
				NodeTerminal sequenceOutTerminal = SequenceOutTerminal;
				double top = sequenceOutTerminal.Top;
				Point point = SequenceOutTerminal.HotspotDiagramPoint.Point;
				sequenceOutTerminal.Top = top + (y - point.Y);
				SequenceOutTerminal.Left = Width - SequenceOutTerminal.Width;
			}
		}
		foreach (NestedDiagram nestedDiagram in NestedDiagrams)
		{
			((ConfigurableCaseDiagram)nestedDiagram).KeepSequenceTerminalsInLine();
		}
	}

	public void SnapBuiltInsToSides()
	{
		foreach (NestedDiagram nestedDiagram in NestedDiagrams)
		{
			((ConfigurableCaseDiagram)nestedDiagram).SnapBuiltInsToSides();
		}
	}

	public void SnapSidesToBuiltIns(ConfigurableCaseDiagram configurableCaseDiagram)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		double left = configurableCaseDiagram.LeftSequenceNode.Left;
		Rect bounds = configurableCaseDiagram.RightSequenceNode.Bounds;
		double num = bounds.Right + configurableCaseDiagram.RightPadding - configurableCaseDiagram.DiagramWidthBasedOnLoopWidth;
		Left += left;
		double width = Width;
		double val = left - num;
		double width2 = Width;
		Size minimumSize = MinimumSize;
		Width = width - Math.Min(val, width2 - minimumSize.Width);
		SnapBuiltInsToSides();
	}

	public override bool CheckModel(ValidationContext context)
	{
		ConfigurableMethodCall.ValidateSequenceTerminalPositioning(context, this, null, SequenceOutTerminal);
		return base.CheckModel(context);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitConfigurableCaseStructure(this);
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

	public void AddFusedParameters(MergeScriptBuilder builder)
	{
	}

	public void ProcessItem(MergeScriptResolver resolver, IMergeTarget target)
	{
		if (Diagram == null && PairedConfigurableMethodCall == null)
		{
			ParsedMergeItem parsedMergeItem = resolver.ParsedElements.SingleOrDefault((ParsedMergeItem item) => item.Element is PairedConfigurableMethodCall && ((PairedConfigurableMethodCall)item.Element).Identifier == PairedConfigurableMethodCallIdentifierForParse);
			if (parsedMergeItem != null)
			{
				SetPairedConfigurableMethodCall((PairedConfigurableMethodCall)parsedMergeItem.Element);
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private void SetPairedConfigurableMethodCall(PairedConfigurableMethodCall pairedConfigurableMethodCall)
	{
		PairedConfigurableMethodCall = pairedConfigurableMethodCall;
		if (PairedConfigurableMethodCall.PairedStructureIdentifierForParse != Identifier)
		{
			throw new InvalidOperationException("paired nodes disagree about pairing");
		}
		PairedConfigurableMethodCall.PairedStructure = this;
		PairedConfigurableMethodCallIdentifierForParse = null;
		PairedConfigurableMethodCall.PairedStructureIdentifierForParse = null;
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
		if (PairedConfigurableMethodCall == null && Diagram.TryGetConnectable(PairedConfigurableMethodCallIdentifierForParse, out var connectable))
		{
			SetPairedConfigurableMethodCall((PairedConfigurableMethodCall)connectable);
		}
	}

	public override NestedDiagram CreateNestedDiagram()
	{
		ConfigurableCaseDiagram configurableCaseDiagram = new ConfigurableCaseDiagram();
		configurableCaseDiagram.CreateSequenceNodes();
		return configurableCaseDiagram;
	}

	public virtual NodeTerminal GetMasterSequenceTerminal(Node n)
	{
		if (PairedConfigurableMethodCall != null)
		{
			return PairedConfigurableMethodCall.SequenceInTerminal;
		}
		return null;
	}
}
