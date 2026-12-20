using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class BlockDiagram : RootDiagram, IMergeTarget
{
	public VirtualInstrument ParentVirtualInstrument => (VirtualInstrument)Parent;

	public BlockDiagram()
	{
		Identifier = "bd";
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitBlockDiagram(this);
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

	public override MergeResult Merge(MergeScriptResolver resolver, IEnumerable<Element> toMerge)
	{
		return base.Merge(resolver, toMerge);
	}
}
