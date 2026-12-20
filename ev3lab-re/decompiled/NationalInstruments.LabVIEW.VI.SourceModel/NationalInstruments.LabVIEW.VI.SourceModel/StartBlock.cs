using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class StartBlock : ConfigurableWaitFor
{
	public bool OnGraphProgrammingDiagram { get; set; }

	public override bool CanDelete => !OnGraphProgrammingDiagram;

	public override bool Reparentable => false;

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitStartBlock(this);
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

	public StartBlock()
	{
		Target = new QualifiedName(new string[2] { "X3.Lib", "StartBlockTest" });
	}
}
