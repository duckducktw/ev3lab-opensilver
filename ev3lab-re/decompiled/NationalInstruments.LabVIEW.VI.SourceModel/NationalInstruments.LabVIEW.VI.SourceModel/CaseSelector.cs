using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class CaseSelector : CaseTunnel
{
	public override bool CanDelete => false;

	public CaseSelector()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		BorderNodeTerminal borderNodeTerminal = MakePrimaryOuterTerminal(null);
		borderNodeTerminal.Direction = Direction.Input;
		borderNodeTerminal.DataType = BuiltinDataType.Boolean;
		borderNodeTerminal.Bounds = new Rect(0.0, 0.0, 7.0, 14.0);
		borderNodeTerminal.RelativeHotspotX = 0.0;
		borderNodeTerminal.RelativeHotspotY = 0.5;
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
			virtualInstrumentVisitor.VisitCaseSelector(this);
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
