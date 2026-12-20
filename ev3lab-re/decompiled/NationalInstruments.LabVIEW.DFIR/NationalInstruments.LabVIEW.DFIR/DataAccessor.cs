using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class DataAccessor : Node
{
	public override bool CausesRuntimeSideEffects => true;

	public override bool CausesVIInvariantSideEffects => false;

	public DataItem DataItem { get; private set; }

	public override bool IsYielding => false;

	public Terminal Terminal { get; private set; }

	public override bool ReliesOnRuntimeState => true;

	public override bool ReliesOnVIInvariantState => false;

	private DataAccessor(Diagram parentDiagram, DataItem dataItem, Direction direction)
		: base(parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		DataItem = dataItem;
		if (dataItem == null)
		{
			Terminal = CreateTerminal(direction, BuiltinDataType.Void);
		}
		else
		{
			Terminal = CreateTerminal(direction, dataItem.DataType);
		}
	}

	private DataAccessor(Diagram newParentDiagram, DataAccessor nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		if (nodeToCopy.DataItem != null)
		{
			DataItem newDataItem;
			if (nodeToCopy.VI == newParentDiagram.VI)
			{
				DataItem = nodeToCopy.DataItem;
			}
			else if (!copyInfo.TryGetMappingFor(nodeToCopy.DataItem, out newDataItem))
			{
				DataItem = CloneDataItemToNewVI(newParentDiagram.VI, nodeToCopy.DataItem);
				copyInfo.AddOldToNewMapping(nodeToCopy.DataItem, DataItem);
			}
			else
			{
				DataItem = newDataItem;
			}
		}
		Terminal = Terminals[nodeToCopy.Terminal.Index];
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private DataItem CloneDataItemToNewVI(VirtualInstrument newVI, DataItem dataItemToCopy)
	{
		return new DataItem(newVI, dataItemToCopy.Name, dataItemToCopy.DataType, DataServices.CopyData(dataItemToCopy.DefaultValue), dataItemToCopy.AdaptToDiagramType, dataItemToCopy.BufferSize, dataItemToCopy.IsLatched, new List<DataItemBindingInfo>(), DataItemConnectorPaneConfiguration.None, -1);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new DataAccessor((Diagram)newParentNode, this, copyInfo);
	}

	public static DataAccessor Create(Diagram parentDiagram, DataItem dataItem, Direction direction)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new DataAccessor(parentDiagram, dataItem, direction);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitDataAccessor(this);
	}
}
