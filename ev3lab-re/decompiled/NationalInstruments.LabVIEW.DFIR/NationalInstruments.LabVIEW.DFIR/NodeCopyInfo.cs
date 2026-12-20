using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.DFIR;

public class NodeCopyInfo
{
	private Dictionary<Terminal, Terminal> TerminalMap { get; set; }

	private Dictionary<Node, Node> NodeMap { get; set; }

	private Dictionary<DataItem, DataItem> DataItemMap { get; set; }

	public NodeCopyInfo()
	{
		TerminalMap = new Dictionary<Terminal, Terminal>();
		NodeMap = new Dictionary<Node, Node>();
		DataItemMap = new Dictionary<DataItem, DataItem>();
	}

	public void AddOldToNewMapping(Node oldNode, Node newNode)
	{
		oldNode.VerifyArgumentIsNotNull("oldNode");
		newNode.VerifyArgumentIsNotNull("newNode");
		NodeMap.Add(oldNode, newNode);
	}

	public void AddOldToNewMapping(Terminal oldTerminal, Terminal newTerminal)
	{
		oldTerminal.VerifyArgumentIsNotNull("oldTerminal");
		newTerminal.VerifyArgumentIsNotNull("newTerminal");
		TerminalMap.Add(oldTerminal, newTerminal);
	}

	public void AddOldToNewMapping(DataItem oldDataItem, DataItem newDataItem)
	{
		oldDataItem.VerifyArgumentIsNotNull("oldDataItem");
		newDataItem.VerifyArgumentIsNotNull("newDataItem");
		DataItemMap.Add(oldDataItem, newDataItem);
	}

	public bool IsMapped(Node oldNode)
	{
		oldNode.VerifyArgumentIsNotNull("oldNode");
		return NodeMap.ContainsKey(oldNode);
	}

	public bool IsMapped(Terminal oldTerminal)
	{
		oldTerminal.VerifyArgumentIsNotNull("oldTerminal");
		return TerminalMap.ContainsKey(oldTerminal);
	}

	public bool IsMapped(DataItem oldDataItem)
	{
		oldDataItem.VerifyArgumentIsNotNull("oldDataItem");
		return DataItemMap.ContainsKey(oldDataItem);
	}

	public Node GetMappingFor(Node oldNode)
	{
		oldNode.VerifyArgumentIsNotNull("oldNode");
		NodeMap.TryGetValue(oldNode, out var value);
		return value;
	}

	public Terminal GetMappingFor(Terminal oldTerminal)
	{
		oldTerminal.VerifyArgumentIsNotNull("oldTerminal");
		TerminalMap.TryGetValue(oldTerminal, out var value);
		return value;
	}

	public DataItem GetMappingFor(DataItem oldDataItem)
	{
		oldDataItem.VerifyArgumentIsNotNull("oldDataItem");
		DataItemMap.TryGetValue(oldDataItem, out var value);
		return value;
	}

	public bool TryGetMappingFor(Node oldNode, out Node newNode)
	{
		oldNode.VerifyArgumentIsNotNull("oldNode");
		return NodeMap.TryGetValue(oldNode, out newNode);
	}

	public bool TryGetMappingFor(Terminal oldTerminal, out Terminal newTerminal)
	{
		oldTerminal.VerifyArgumentIsNotNull("oldTerminal");
		return TerminalMap.TryGetValue(oldTerminal, out newTerminal);
	}

	public bool TryGetMappingFor(DataItem oldDataItem, out DataItem newDataItem)
	{
		oldDataItem.VerifyArgumentIsNotNull("oldDataItem");
		return DataItemMap.TryGetValue(oldDataItem, out newDataItem);
	}
}
