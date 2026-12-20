using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class Constant : Node
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public IDataType DataType { get; private set; }

	public override bool IsYielding => false;

	public Terminal OutputTerminal { get; private set; }

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	public object Value { get; private set; }

	private Constant(Diagram parentDiagram, object value, IDataType dataType)
		: base(parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		dataType.VerifyArgumentIsNotNull("datatype");
		DataType = dataType;
		OutputTerminal = CreateTerminal(Direction.Output, DataType);
		Value = value;
	}

	private Constant(Diagram newParentDiagram, Constant nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		DataType = nodeToCopy.DataType;
		OutputTerminal = Terminals[nodeToCopy.OutputTerminal.Index];
		Value = DataServices.CopyData(nodeToCopy.Value);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new Constant((Diagram)newParentNode, this, copyInfo);
	}

	public static Constant Create(Diagram parentDiagram, object value)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new Constant(parentDiagram, value, value.GetDataType());
	}

	public static Constant Create(Diagram parentDiagram, object value, IDataType dataType)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new Constant(parentDiagram, value, dataType);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitConstant(this);
	}
}
