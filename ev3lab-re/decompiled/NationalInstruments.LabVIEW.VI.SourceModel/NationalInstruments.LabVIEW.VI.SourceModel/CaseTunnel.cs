using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class CaseTunnel : Tunnel
{
	public CaseStructure CaseStructure
	{
		get
		{
			if (Parent != null)
			{
				return (CaseStructure)Parent;
			}
			return null;
		}
	}

	public override IEnumerable<Terminal> VisibleTerminals
	{
		get
		{
			List<Terminal> list = new List<Terminal>();
			list.Add(PrimaryOuterTerminal);
			list.Add(GetPrimaryTerminal(CaseStructure.SelectedCase));
			return list;
		}
	}

	public CaseTunnel()
	{
		Relationship = BorderNodeRelationship.AncestorToDescendant;
		Multiplicity = BorderNodeMultiplicity.OneToMany;
	}

	public Terminal AddInnerTerminal(NestedDiagram forDiagram)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		BorderNodeTerminal borderNodeTerminal = MakePrimaryInnerTerminal(forDiagram);
		borderNodeTerminal.Direction = Terminal.GetOppositeDirection(PrimaryOuterTerminal.Direction);
		if (borderNodeTerminal.Direction == Direction.Output)
		{
			borderNodeTerminal.Bounds = new Rect(7.0, 0.0, 7.0, 14.0);
			borderNodeTerminal.RelativeHotspot = new Point(1.0, 0.5);
		}
		else
		{
			borderNodeTerminal.Bounds = new Rect(0.0, 0.0, 7.0, 14.0);
			borderNodeTerminal.RelativeHotspot = new Point(0.0, 0.5);
		}
		return borderNodeTerminal;
	}

	public void RemoveInnerTerminal(Terminal terminal)
	{
		Terminals.Remove(terminal);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "VisibleTerminals", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		if ((context.State == ValidationState.PostCommit || context.State == ValidationState.PostParse) && File != null)
		{
			context.Assert(VisibleTerminals.Count() == 2, "no selected case or invalid return from VisibleTerminals.");
		}
		return CoreCheckModel(context);
	}

	protected bool CoreCheckModel(ValidationContext context)
	{
		if ((context.State == ValidationState.PostCommit || context.State == ValidationState.PostParse) && File != null)
		{
			context.Assert(PrimaryOuterTerminal != null, "missing outer terminal");
			context.Assert(PrimaryInnerTerminals.Count() == Structure.NestedDiagrams.Count, "missing inner terminals");
			context.Assert(PrimaryInnerTerminals.Count() + 1 == Terminals.Count, "extra terminals");
		}
		return base.CheckModel(context);
	}

	public override void EnsureModel(ValidationContext context)
	{
		if (Structure == null)
		{
			return;
		}
		if (PrimaryOuterTerminal == null)
		{
			MakePrimaryOuterTerminal(Structure);
		}
		foreach (NestedDiagram nestedDiagram in Structure.NestedDiagrams)
		{
			if (GetPrimaryTerminal(nestedDiagram) == null)
			{
				MakePrimaryInnerTerminal(nestedDiagram);
			}
		}
	}

	public override void EnsureView()
	{
		base.EnsureView();
		ArrangeTerminals();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitCaseTunnel(this);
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
