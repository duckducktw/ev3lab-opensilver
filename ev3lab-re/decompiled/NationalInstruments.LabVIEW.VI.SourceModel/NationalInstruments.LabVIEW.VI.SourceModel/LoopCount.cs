using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class LoopCount : SimpleTunnel
{
	public override bool Selectable => false;

	public override bool Resizable => false;

	public override bool CanDelete => false;

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public LoopCount()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		Docking = BorderNodeDocking.Left;
		PrimaryOuterTerminal.Direction = Direction.Input;
		PrimaryOuterTerminal.DataType = BuiltinDataType.Int32;
		PrimaryOuterTerminal.Bounds = new Rect(0.0, 0.0, 7.0, 14.0);
		PrimaryOuterTerminal.RelativeHotspot = new Point(0.0, 0.5);
		InnerTerminal.Direction = Direction.Output;
		InnerTerminal.DataType = BuiltinDataType.Int32;
		InnerTerminal.Bounds = new Rect(7.0, 0.0, 7.0, 14.0);
		InnerTerminal.RelativeHotspot = new Point(1.0, 0.5);
		EnsureView();
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "realtionship", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Relationship == BorderNodeRelationship.AncestorToDescendant && Multiplicity == BorderNodeMultiplicity.OneToOne, "invalid realtionship");
		context.Assert(Terminals.Count == 2, "invalid terminal count");
		context.Assert(PrimaryOuterTerminal != null && PrimaryInnerTerminals.Count() == 1, "invalid inner or outer terminals");
		context.Assert(PrimaryOuterTerminal.Direction == Direction.Input, "invalid outer terminal direction");
		context.Assert(InnerTerminal.Direction == Direction.Output, "invalid inner terminal direction");
		return base.CheckModel(context);
	}

	public override void EnsureView()
	{
		Left = 0.0;
		Top = 1.0;
		Docking = BorderNodeDocking.Left;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitLoopCount(this);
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
