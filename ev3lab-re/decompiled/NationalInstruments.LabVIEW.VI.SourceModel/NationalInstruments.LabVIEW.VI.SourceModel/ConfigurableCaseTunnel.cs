using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableCaseTunnel : CaseTunnel
{
	public ConfigurableCaseStructure ConfigurableCaseStructure => Structure as ConfigurableCaseStructure;

	public ConfigurableCaseTunnel()
	{
		Docking = BorderNodeDocking.Bottom;
		Width = 30.0;
		Height = 63.0;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitConfigurableCaseTunnel(this);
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
