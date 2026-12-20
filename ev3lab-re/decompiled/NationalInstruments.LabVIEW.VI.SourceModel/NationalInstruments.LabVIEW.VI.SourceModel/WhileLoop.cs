using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class WhileLoop : Loop
{
	public WhileLoop()
		: this(createBuiltIns: true)
	{
	}

	protected internal WhileLoop(bool createBuiltIns)
		: base(createBuiltIns)
	{
		if (createBuiltIns)
		{
			Condition = new LoopCondition();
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
			virtualInstrumentVisitor.VisitWhileLoop(this);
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

	protected override bool TryTransferToSiblingStructure(SimpleStructure destination)
	{
		if (destination is ForLoop)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	protected override List<Mapping<WireableTerminal>> TransferBuiltIn(SimpleStructure destination, StructureBuiltIn sourceBuiltin)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ForLoop forLoop = (ForLoop)destination;
		if (sourceBuiltin is LoopIteration)
		{
			forLoop.Iteration.Bounds = sourceBuiltin.Bounds;
			List<Mapping<WireableTerminal>> list = new List<Mapping<WireableTerminal>>();
			list.Add(new Mapping<WireableTerminal>(sourceBuiltin.NodeTerminals[0], forLoop.Iteration.NodeTerminals[0]));
			return list;
		}
		_ = sourceBuiltin is LoopCondition;
		return new List<Mapping<WireableTerminal>>();
	}

	public ForLoop ReplaceWithForLoop()
	{
		ForLoop forLoop = new ForLoop();
		Diagram.Nodes.Add(forLoop);
		TransferToSiblingStructure(forLoop);
		Delete();
		return forLoop;
	}
}
