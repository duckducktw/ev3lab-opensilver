using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class InterruptsToListenForDataItem : DataItem
{
	public static InterruptsToListenForDataItem Create(VirtualInstrument vi)
	{
		InterruptsToListenForDataItem interruptsToListenForDataItem = DataItem.Create<InterruptsToListenForDataItem>(vi, "InterruptsToListenFor_16B03592_CD76_4D58_8DC3_E3C3091E327A", BuiltinDataType.Int32, isInput: true, 0, 0);
		interruptsToListenForDataItem.IsSelfSustaining = true;
		interruptsToListenForDataItem.CallDirection = ParameterCallDirection.Input;
		interruptsToListenForDataItem.EnsureCallState();
		return interruptsToListenForDataItem;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitInterruptsToListenForDataItem(this);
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
