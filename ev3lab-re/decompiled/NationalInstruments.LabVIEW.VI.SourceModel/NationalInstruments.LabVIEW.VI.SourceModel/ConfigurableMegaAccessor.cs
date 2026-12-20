using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableMegaAccessor : ConfigurableMethodCall
{
	private const string ForceDeletingPropertyName = "ForceDeleting";

	private bool _forceDeleting;

	public ConfigurableMegaAccessorType ConfigurableMegaAccessorType { get; set; }

	public override QualifiedName NameForBlockDefinition
	{
		get
		{
			VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
			if (virtualInstrument != null)
			{
				return virtualInstrument.Name;
			}
			return QualifiedName.Empty;
		}
	}

	public bool ForceDeleting
	{
		get
		{
			return _forceDeleting;
		}
		set
		{
			if (value != _forceDeleting)
			{
				_forceDeleting = value;
				TransactionRecruiter.EnlistPropertyItem(this, "ForceDeleting", !_forceDeleting, _forceDeleting, (bool t, TransactionItemCallbackReason _) =>
				{
					_forceDeleting = t;
				}, TransactionHints.Visual);
			}
		}
	}

	public override bool CanDelete => ForceDeleting;

	public override bool Reparentable => false;

	protected override IMethodBase MethodInfoForTerminals
	{
		get
		{
			VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
			if (virtualInstrument != null)
			{
				return virtualInstrument;
			}
			return null;
		}
	}

	public override bool NoTargetInDFIR => true;

	public ConfigurableMegaAccessor()
	{
		Target = new QualifiedName(new string[2] { "X3.Lib", "ConfigurableMegaAccessor" });
	}

	public void ForceDelete()
	{
		ForceDeleting = true;
		Delete();
	}

	protected override NodeTerminal CreateTerminal(Direction direction, IDataType dataType, string identifier, string name, Rect bounds, Point hotPoint)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (dataType != X3SequenceWireDataType.DataType && identifier != "InterruptsToListenFor_16B03592_CD76_4D58_8DC3_E3C3091E327A" && ((direction == Direction.Input && ConfigurableMegaAccessorType == ConfigurableMegaAccessorType.Input) || (direction == Direction.Output && ConfigurableMegaAccessorType == ConfigurableMegaAccessorType.Output)))
		{
			return base.CreateTerminal((direction != Direction.Input) ? Direction.Input : Direction.Output, dataType, identifier, name, bounds, hotPoint);
		}
		return null;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitConfigurableMegaAccessor(this);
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
