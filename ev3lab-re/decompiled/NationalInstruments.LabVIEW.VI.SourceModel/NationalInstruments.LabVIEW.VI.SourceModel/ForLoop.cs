using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ForLoop : Loop
{
	private LoopCount _count;

	public LoopCount Count => _count;

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public ForLoop()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		OuterBorderThickness = new Thickness(1.0, 1.0, 6.0, 6.0);
		_count = CreateCount();
		if (_count != null)
		{
			Children.Add(_count);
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
			virtualInstrumentVisitor.VisitForLoop(this);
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

	protected virtual LoopCount CreateCount()
	{
		LoopCount loopCount = new LoopCount();
		Terminals.AddAlias(loopCount.PrimaryOuterTerminal);
		NestedDiagram.Terminals.AddAlias(loopCount.PrimaryInnerTerminals.FirstOrDefault());
		return loopCount;
	}

	protected override bool TryTransferToSiblingStructure(SimpleStructure destination)
	{
		if (destination is WhileLoop)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	protected override List<Mapping<WireableTerminal>> TransferBuiltIn(SimpleStructure destination, StructureBuiltIn sourceBuiltin)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		WhileLoop whileLoop = (WhileLoop)destination;
		if (sourceBuiltin is LoopIteration)
		{
			whileLoop.Iteration.Bounds = sourceBuiltin.Bounds;
			List<Mapping<WireableTerminal>> list = new List<Mapping<WireableTerminal>>();
			list.Add(new Mapping<WireableTerminal>(sourceBuiltin.NodeTerminals[0], whileLoop.Iteration.NodeTerminals[0]));
			return list;
		}
		_ = sourceBuiltin is LoopCondition;
		return new List<Mapping<WireableTerminal>>();
	}

	public WhileLoop ReplaceWithWhileLoop()
	{
		WhileLoop whileLoop = new WhileLoop();
		Diagram.Nodes.Add(whileLoop);
		TransferToSiblingStructure(whileLoop);
		Delete();
		return whileLoop;
	}
}
