using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Export]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class BuiltInConfigurableMethodCall : ConfigurableMethodCall, IStructureBuiltIn, IHaveSequenceTerminalMaster
{
	private StructureBuiltInHelper _structureBuiltInHelper;

	private BuiltInConfigurableMethodCallType _callType;

	public BuiltInConfigurableMethodCallType CallType => _callType;

	public override bool CanDelete => StructureBuiltInHelper.CanDelete;

	public override bool Reparentable => StructureBuiltInHelper.Reparentable;

	public StructureBuiltInHelper StructureBuiltInHelper => _structureBuiltInHelper;

	public bool DoHandleNestedDiagramBoundsChangeVertical => true;

	public bool DoHandleNestedDiagramBoundsChangeHorizontal => false;

	public bool DoHandleOverlappingStructures => false;

	public bool DoHandleViewElement => false;

	public bool DoVerticalAdjustmentForStructureResize => false;

	public bool DoHorizontalAdjustmentForStructureResize => false;

	public ConfigurableWhileLoop ConfigurableWhileLoop => (ConfigurableWhileLoop)StructureBuiltInHelper.Structure;

	public NodeTerminal MasterSequenceTerminal => ConfigurableWhileLoop.GetMasterSequenceTerminal(this);

	public BuiltInConfigurableMethodCall()
	{
		_structureBuiltInHelper = new StructureBuiltInHelper(this);
	}

	public void Initialize(BuiltInConfigurableMethodCallType callType)
	{
		_callType = callType;
	}

	public override void EnsureView()
	{
		base.EnsureView();
		StructureBuiltInHelper.EnsureViewVertical();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitBuiltInConfigurableMethodCall(this);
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
