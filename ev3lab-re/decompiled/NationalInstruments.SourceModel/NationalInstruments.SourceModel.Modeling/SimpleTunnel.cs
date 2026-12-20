using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "TODO")]
public class SimpleTunnel : Tunnel
{
	public BorderNodeTerminal InnerTerminal => PrimaryInnerTerminals.FirstOrDefault();

	public SimpleStructure SimpleStructure
	{
		get
		{
			if (Parent != null)
			{
				return (SimpleStructure)Parent;
			}
			return null;
		}
	}

	public SimpleTunnel()
	{
		Relationship = BorderNodeRelationship.AncestorToDescendant;
		Multiplicity = BorderNodeMultiplicity.OneToOne;
		MakePrimaryOuterTerminal(null);
		MakePrimaryInnerTerminal(null);
	}

	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Multiplicity == BorderNodeMultiplicity.OneToOne, "invalid multiplicity");
		context.Assert((OuterTerminals.Count() == 1 && InnerTerminals.Count() == 1) || SiblingTerminals.Count() == 2, "invalid terminal count");
		context.Assert((PrimaryOuterTerminal != null && PrimaryInnerTerminals.Count() == 1) || PrimarySiblingTerminals.Count() == 2, "invalid primary terminal count");
		return base.CheckModel(context);
	}

	protected internal override void OnChildInserted(Element child)
	{
		base.OnChildInserted(child);
		if (child is BorderNodeTerminal borderNodeTerminal)
		{
			borderNodeTerminal.Primary = true;
		}
	}

	protected internal override void OnParentChanged(Element oldParent)
	{
		base.OnParentChanged(oldParent);
		if (SimpleStructure != null)
		{
			SimpleStructure.AddSimpleTunnel(this);
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitSimpleTunnel(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}
}
