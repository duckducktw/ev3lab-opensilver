using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class LeftShiftRegister : Tunnel
{
	private bool _deleting;

	public RightShiftRegister RightShiftRegister { get; set; }

	public override bool CanTrimCompositeWireJoint => false;

	public override bool RemoveOnDisconnected => false;

	public Loop Loop => Structure as Loop;

	public int HistoryDepth => Enumerable.Count(Terminals) / 2;

	public IEnumerable<TerminalPair> HistoryTerminals
	{
		get
		{
			List<TerminalPair> list = new List<TerminalPair>();
			for (int i = 0; i < BorderNodeTerminals.Count; i += 2)
			{
				list.Add(new TerminalPair
				{
					Outer = BorderNodeTerminals[i],
					Inner = BorderNodeTerminals[i + 1]
				});
			}
			return list;
		}
	}

	public LeftShiftRegister()
	{
		Relationship = BorderNodeRelationship.AncestorToDescendant;
		Multiplicity = BorderNodeMultiplicity.ManyToMany;
		Docking = BorderNodeDocking.Left;
	}

	public TerminalPair AddHistory()
	{
		int historyDepth = HistoryDepth;
		bool flag = Terminals.Count == 0;
		BorderNodeTerminal borderNodeTerminal = MakeOuterTerminal("o" + historyDepth.ToString(CultureInfo.InvariantCulture), string.Empty, Structure);
		BorderNodeTerminal borderNodeTerminal2 = MakeInnerTerminal("i" + historyDepth.ToString(CultureInfo.InvariantCulture), string.Empty, Structure.NestedDiagrams.Single());
		if (flag)
		{
			borderNodeTerminal.Primary = true;
			borderNodeTerminal2.Primary = true;
		}
		EnsureView();
		RightShiftRegister.EnsureView();
		TransactionRecruiter.EnlistPropertyChanged(this, "HistoryTerminals");
		return new TerminalPair
		{
			Outer = borderNodeTerminal,
			Inner = borderNodeTerminal2
		};
	}

	public void RemoveHistory()
	{
		if (Enumerable.Count(Terminals) <= 2)
		{
			throw new InvalidOperationException("Cannot remove history when only have one shift register.");
		}
		Terminals.Last().Delete();
		Terminals.Last().Delete();
		EnsureView();
		RightShiftRegister.EnsureView();
		TransactionRecruiter.EnlistPropertyChanged(this, "HistoryTerminals");
	}

	public override void EnsureView()
	{
		Left = 0.0;
		Docking = BorderNodeDocking.Left;
		EnsureTerminals();
		base.EnsureView();
	}

	protected override void OnDeleting()
	{
		if (!_deleting)
		{
			_deleting = true;
			base.OnDeleting();
			RightShiftRegister.Delete();
			_deleting = false;
		}
	}

	protected override void OnChildInserted(Element child)
	{
		base.OnChildInserted(child);
		int num = Children.IndexOf(child);
		if (child is BorderNodeTerminal borderNodeTerminal)
		{
			if (num % 2 == 0)
			{
				borderNodeTerminal.Direction = Direction.Input;
				borderNodeTerminal.Role = BorderNodeTerminalRole.Outer;
			}
			else
			{
				borderNodeTerminal.Direction = Direction.Output;
				borderNodeTerminal.Role = BorderNodeTerminalRole.Inner;
			}
		}
	}

	protected override void OnParentChanged(Element oldParent)
	{
		base.OnParentChanged(oldParent);
		if (Parent is Loop && Terminals.Count == 0)
		{
			AddHistory();
			EnsureView();
		}
	}

	protected override void OnParse(ContentState oldState)
	{
		base.OnParse(oldState);
		EnsureView();
	}

	private void EnsureTerminals()
	{
		foreach (TerminalPair historyTerminal in HistoryTerminals)
		{
			historyTerminal.Inner.Direction = Direction.Output;
			historyTerminal.Outer.Direction = Direction.Input;
			if (!Loop.Terminals.Contains(historyTerminal.Outer))
			{
				Loop.Terminals.AddAlias(historyTerminal.Outer);
			}
			if (!Loop.NestedDiagram.Terminals.Contains(historyTerminal.Inner))
			{
				Loop.NestedDiagram.Terminals.AddAlias(historyTerminal.Inner);
			}
		}
		UpdateTerminalGeometry();
	}

	private void UpdateTerminalGeometry()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<TerminalPair> historyTerminals = HistoryTerminals;
		Width = 14.0;
		Height = 14 * historyTerminals.Count();
		double num = 0.0;
		foreach (TerminalPair historyTerminal in HistoryTerminals)
		{
			historyTerminal.Outer.Bounds = new Rect(0.0, num, 7.0, 14.0);
			historyTerminal.Outer.RelativeHotspot = new Point(0.0, 0.5);
			historyTerminal.Inner.Bounds = new Rect(7.0, num, 7.0, 14.0);
			historyTerminal.Inner.RelativeHotspot = new Point(1.0, 0.5);
			num += 14.0;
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
			virtualInstrumentVisitor.VisitLeftShiftRegister(this);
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
}
