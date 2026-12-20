using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

[DebuggerDisplay("VirtualInstrument: Name={Name}, IsReentrant={IsReentrant}")]
public sealed class VirtualInstrument : Structure
{
	private List<DataItem> _dataItems;

	private int _nextDataItemUniqueId;

	private int _nextTerminalUniqueId;

	private int _nextUniqueId;

	internal AttributeDictionary AttributeDictionary { get; private set; }

	public ReadOnlyCollection<DataItem> DataItems => _dataItems.AsReadOnly();

	public bool IsReentrant { get; set; }

	public override bool IsYielding => false;

	public string Name { get; set; }

	public Diagram BlockDiagram => Diagrams[0];

	private VirtualInstrument()
		: base(null)
	{
		_nextUniqueId = 1;
		_nextTerminalUniqueId = 0;
		_nextDataItemUniqueId = 0;
		AttributeDictionary = new AttributeDictionary();
		_dataItems = new List<DataItem>();
		BlockDiagram.UniqueId = GetNextUniqueId();
	}

	public static VirtualInstrument Create()
	{
		return new VirtualInstrument();
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitVirtualInstrument(this);
	}

	internal void AssociateDataItem(DataItem dataItem)
	{
		dataItem.VerifyArgumentIsNotNull("dataItem");
		_dataItems.Add(dataItem);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		throw new NotSupportedException();
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "This is needed for a factory method")]
	public AttributeToken<T> CreateAttributeToken<T>() where T : new()
	{
		return new AttributeToken<T>(this, null);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "This is needed for a factory method")]
	public AttributeToken<T> CreateAttributeToken<T>(string name) where T : new()
	{
		return new AttributeToken<T>(this, name);
	}

	public DataItem CreateDataItem(string name, IDataType dataType)
	{
		return new DataItem(this, name, dataType, null, adaptToType: false, 0, isLatched: false, new DataItemBindingInfo[0], DataItemConnectorPaneConfiguration.None, -1);
	}

	public DataItem CreateDataItem(string name, IDataType dataType, object defaultValue, bool adaptToType, int bufferSize, bool isLatched, IList<DataItemBindingInfo> bindingInfo)
	{
		return new DataItem(this, name, dataType, defaultValue, adaptToType, bufferSize, isLatched, bindingInfo, DataItemConnectorPaneConfiguration.None, -1);
	}

	public DataItem CreateDataItem(string name, IDataType dataType, object defaultValue, bool adaptToType, int bufferSize, bool isLatched, IList<DataItemBindingInfo> bindingInfo, DataItemConnectorPaneConfiguration configuration, int connectorPaneIndex)
	{
		return new DataItem(this, name, dataType, defaultValue, adaptToType, bufferSize, isLatched, bindingInfo, configuration, connectorPaneIndex);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "This is needed for a factory method")]
	public SparseAttributeToken<T> CreateSparseAttributeToken<T>() where T : new()
	{
		return new SparseAttributeToken<T>(this, null);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "This is needed for a factory method")]
	public SparseAttributeToken<T> CreateSparseAttributeToken<T>(string name) where T : new()
	{
		return new SparseAttributeToken<T>(this, name);
	}

	internal T GetAttribute<T>(AttributeToken<T> index, Node node) where T : new()
	{
		return AttributeDictionary.GetAttribute(index, node.UniqueId, AttributeBin.NodeBin);
	}

	internal T GetAttribute<T>(AttributeToken<T> index, DataItem dataItem) where T : new()
	{
		return AttributeDictionary.GetAttribute(index, dataItem.UniqueId, AttributeBin.DataItemBin);
	}

	internal T GetAttribute<T>(AttributeToken<T> index, Terminal terminal) where T : new()
	{
		return AttributeDictionary.GetAttribute(index, terminal.UniqueId, AttributeBin.TerminalBin);
	}

	internal T GetAttribute<T>(SparseAttributeToken<T> index, Node node) where T : new()
	{
		return AttributeDictionary.GetAttribute(index, node.UniqueId, AttributeBin.NodeBin);
	}

	internal T GetAttribute<T>(SparseAttributeToken<T> index, DataItem dataItem) where T : new()
	{
		return AttributeDictionary.GetAttribute(index, dataItem.UniqueId, AttributeBin.DataItemBin);
	}

	internal T GetAttribute<T>(SparseAttributeToken<T> index, Terminal terminal) where T : new()
	{
		return AttributeDictionary.GetAttribute(index, terminal.UniqueId, AttributeBin.TerminalBin);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Easier to do it this way then force everyone to cast")]
	public AttributeToken<T> GetNamedAttributeToken<T>(string name) where T : new()
	{
		return AttributeDictionary.GetNamedAttributeToken<T>(name);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Easier to do it this way then force everyone to cast")]
	public SparseAttributeToken<T> GetNamedSparseAttributeToken<T>(string name) where T : new()
	{
		return AttributeDictionary.GetNamedSparseAttributeToken<T>(name);
	}

	internal int GetNewAttribute()
	{
		return AttributeDictionary.NewAttribute();
	}

	internal int GetNextDataItemUniqueId()
	{
		return _nextDataItemUniqueId++;
	}

	internal int GetNextTerminalUniqueId()
	{
		return _nextTerminalUniqueId++;
	}

	internal int GetNextUniqueId()
	{
		return _nextUniqueId++;
	}

	public AttributeToken<T> GetOrCreateNamedAttributeToken<T>(string name) where T : new()
	{
		if (HasNamedBaseAttributeToken(name))
		{
			return GetNamedAttributeToken<T>(name);
		}
		return CreateAttributeToken<T>(name);
	}

	public SparseAttributeToken<T> GetOrCreateNamedSparseAttributeToken<T>(string name) where T : new()
	{
		if (HasNamedBaseAttributeToken(name))
		{
			return GetNamedSparseAttributeToken<T>(name);
		}
		return CreateSparseAttributeToken<T>(name);
	}

	internal bool HasAttribute<T>(AttributeToken<T> index, Node node) where T : new()
	{
		return AttributeDictionary.HasAttribute(index, node.UniqueId, AttributeBin.NodeBin);
	}

	internal bool HasAttribute<T>(AttributeToken<T> index, DataItem dataItem) where T : new()
	{
		return AttributeDictionary.HasAttribute(index, dataItem.UniqueId, AttributeBin.DataItemBin);
	}

	internal bool HasAttribute<T>(AttributeToken<T> index, Terminal terminal) where T : new()
	{
		return AttributeDictionary.HasAttribute(index, terminal.UniqueId, AttributeBin.TerminalBin);
	}

	internal bool HasAttribute<T>(SparseAttributeToken<T> index, Node node) where T : new()
	{
		return AttributeDictionary.HasAttribute(index, node.UniqueId, AttributeBin.NodeBin);
	}

	internal bool HasAttribute<T>(SparseAttributeToken<T> index, DataItem dataItem) where T : new()
	{
		return AttributeDictionary.HasAttribute(index, dataItem.UniqueId, AttributeBin.DataItemBin);
	}

	internal bool HasAttribute<T>(SparseAttributeToken<T> index, Terminal terminal) where T : new()
	{
		return AttributeDictionary.HasAttribute(index, terminal.UniqueId, AttributeBin.TerminalBin);
	}

	public bool HasNamedBaseAttributeToken(string name)
	{
		return AttributeDictionary.HasNamedBaseAttributeToken(name);
	}

	internal void SetAttribute<T>(AttributeToken<T> index, Node node, T value) where T : new()
	{
		AttributeDictionary.SetAttribute(index, node.UniqueId, AttributeBin.NodeBin, value);
	}

	internal void SetAttribute<T>(AttributeToken<T> index, DataItem dataItem, T value) where T : new()
	{
		AttributeDictionary.SetAttribute(index, dataItem.UniqueId, AttributeBin.DataItemBin, value);
	}

	internal void SetAttribute<T>(AttributeToken<T> index, Terminal terminal, T value) where T : new()
	{
		AttributeDictionary.SetAttribute(index, terminal.UniqueId, AttributeBin.TerminalBin, value);
	}

	internal void SetAttribute<T>(SparseAttributeToken<T> index, Node node, T value) where T : new()
	{
		AttributeDictionary.SetAttribute(index, node.UniqueId, AttributeBin.NodeBin, value);
	}

	internal void SetAttribute<T>(SparseAttributeToken<T> index, DataItem dataItem, T value) where T : new()
	{
		AttributeDictionary.SetAttribute(index, dataItem.UniqueId, AttributeBin.DataItemBin, value);
	}

	internal void SetAttribute<T>(SparseAttributeToken<T> index, Terminal terminal, T value) where T : new()
	{
		AttributeDictionary.SetAttribute(index, terminal.UniqueId, AttributeBin.TerminalBin, value);
	}
}
