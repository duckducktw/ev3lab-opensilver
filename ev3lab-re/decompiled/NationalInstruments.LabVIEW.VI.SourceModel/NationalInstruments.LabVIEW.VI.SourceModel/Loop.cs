using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Loop", Justification = "This is an acceptable name")]
public abstract class Loop : SimpleStructure
{
	public static string ReplaceTag => "replace loop";

	public LoopIteration Iteration
	{
		get
		{
			return NestedDiagram.Nodes.FirstOrDefault((Node t) => t is LoopIteration) as LoopIteration;
		}
		internal set
		{
			if (Iteration != null)
			{
				Iteration.Remove();
			}
			if (value != null)
			{
				NestedDiagram.Nodes.Add(value);
			}
		}
	}

	public LoopCondition Condition
	{
		get
		{
			return NestedDiagram.Nodes.FirstOrDefault((Node t) => t is LoopCondition) as LoopCondition;
		}
		internal set
		{
			if (Condition != null)
			{
				Condition.Remove();
			}
			if (value != null)
			{
				NestedDiagram.Nodes.Add(value);
			}
		}
	}

	protected Loop()
		: this(createIteration: true)
	{
	}

	protected Loop(bool createIteration)
	{
		if (createIteration)
		{
			Iteration = new LoopIteration();
		}
	}

	public override Tunnel MakeDefaultTunnel(Diagram startDiagram, Diagram endDiagram, Wire wire)
	{
		return MakeDefaultTunnelCore<LoopTunnel>(startDiagram, endDiagram, wire);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "No")]
	protected Tunnel MakeDefaultTunnelCore<T>(Diagram startDiagram, Diagram endDiagram, Wire wire) where T : LoopTunnel, new()
	{
		return MakeSimpleTunnel<T>();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override IBorderNodeGuide GetGuide(BorderNode borderNode)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (borderNode is RightShiftRegister rightShiftRegister)
		{
			List<BorderNode> list = new List<BorderNode>();
			list.Add(rightShiftRegister.LeftShiftRegister);
			list.Add(rightShiftRegister);
			return new RightShiftRegisterGuide(new Rect(0.0, 0.0, Width, Height), borderNode as RightShiftRegister, OuterBorderThickness, BorderNodes.Except(list).Select((BorderNode node) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return node.Bounds;
			}));
		}
		if (borderNode is LeftShiftRegister)
		{
			return null;
		}
		return base.GetGuide(borderNode);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitLoop(this);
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
	protected override List<Mapping<WireableTerminal>> TransferBorderNodes(SimpleStructure destination, IList<BorderNode> sourceBorderNodes)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		List<Mapping<WireableTerminal>> list = new List<Mapping<WireableTerminal>>();
		Loop loop = (Loop)destination;
		foreach (LoopTunnel item in sourceBorderNodes.OfType<LoopTunnel>())
		{
			LoopTunnel loopTunnel = loop.MakeSimpleTunnel<LoopTunnel>();
			loopTunnel.Bounds = item.Bounds;
			loopTunnel.EnsureView();
			list.Add(new Mapping<WireableTerminal>(item.PrimaryOuterTerminal, loopTunnel.PrimaryOuterTerminal));
			list.Add(new Mapping<WireableTerminal>(item.PrimaryInnerTerminals.Single(), loopTunnel.PrimaryInnerTerminals.Single()));
		}
		foreach (RightShiftRegister item2 in sourceBorderNodes.OfType<RightShiftRegister>())
		{
			LeftShiftRegister leftShiftRegister = item2.LeftShiftRegister;
			RightShiftRegister rightShiftRegister = loop.MakeShiftRegisters();
			LeftShiftRegister leftShiftRegister2 = rightShiftRegister.LeftShiftRegister;
			TransferRightShiftRegisterProperties(item2, rightShiftRegister);
			List<Mapping<WireableTerminal>> collection = TransferLeftShiftRegisterProperties(leftShiftRegister, leftShiftRegister2);
			list.AddRange(collection);
			list.Add(new Mapping<WireableTerminal>(item2.PrimaryOuterTerminal, rightShiftRegister.PrimaryOuterTerminal));
			list.Add(new Mapping<WireableTerminal>(item2.PrimaryInnerTerminals.Single(), rightShiftRegister.PrimaryInnerTerminals.Single()));
		}
		return list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private List<Mapping<WireableTerminal>> TransferLeftShiftRegisterProperties(LeftShiftRegister leftShiftRegister, LeftShiftRegister destinationLeftShiftRegister)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		List<Mapping<WireableTerminal>> list = new List<Mapping<WireableTerminal>>();
		destinationLeftShiftRegister.Bounds = leftShiftRegister.Bounds;
		foreach (TerminalPair historyTerminal in leftShiftRegister.HistoryTerminals)
		{
			TerminalPair terminalPair = ((!(historyTerminal == leftShiftRegister.HistoryTerminals.First())) ? destinationLeftShiftRegister.AddHistory() : destinationLeftShiftRegister.HistoryTerminals.First());
			list.Add(new Mapping<WireableTerminal>(historyTerminal.Inner, terminalPair.Inner));
			list.Add(new Mapping<WireableTerminal>(historyTerminal.Outer, terminalPair.Outer));
		}
		destinationLeftShiftRegister.EnsureView();
		return list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void TransferRightShiftRegisterProperties(RightShiftRegister rightShiftRegister, RightShiftRegister destinationRightShiftRegister)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		destinationRightShiftRegister.Bounds = rightShiftRegister.Bounds;
		destinationRightShiftRegister.EnsureView();
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MakeShift", Justification = "TODO")]
	public RightShiftRegister MakeShiftRegisters()
	{
		RightShiftRegister rightShiftRegister = MakeSimpleTunnel<RightShiftRegister>();
		LeftShiftRegister leftShiftRegister = new LeftShiftRegister();
		leftShiftRegister.RightShiftRegister = rightShiftRegister;
		rightShiftRegister.LeftShiftRegister = leftShiftRegister;
		BorderNodes.Add(leftShiftRegister);
		return rightShiftRegister;
	}
}
