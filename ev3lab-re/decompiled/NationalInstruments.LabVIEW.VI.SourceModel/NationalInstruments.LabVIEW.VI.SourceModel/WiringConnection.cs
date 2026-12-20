using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class WiringConnection
{
	private WireableTerminal _source;

	private Node _sourceNode;

	private string _sourceTermName;

	private WireableTerminal _dest;

	private Node _destNode;

	private string _destTermName;

	public WireableTerminal Source
	{
		get
		{
			if (_source != null)
			{
				return _source;
			}
			if (_sourceNode != null && _sourceTermName != null)
			{
				WireableTerminal terminal = null;
				_sourceNode.TryGetWireableTerminal(_sourceTermName, out terminal);
				return terminal;
			}
			return null;
		}
	}

	public WireableTerminal Dest
	{
		get
		{
			if (_dest != null)
			{
				return _dest;
			}
			if (_destNode != null && _destTermName != null)
			{
				WireableTerminal terminal = null;
				_destNode.TryGetWireableTerminal(_destTermName, out terminal);
				return terminal;
			}
			return null;
		}
	}

	public WiringConnection(WireableTerminal source, WireableTerminal dest)
	{
		_source = source;
		_dest = dest;
	}

	public WiringConnection(WireableTerminal source, Node destNode, string termName)
	{
		_source = source;
		_destNode = destNode;
		_destTermName = termName;
	}

	public WiringConnection(Node sourceNode, string termName, WireableTerminal dest)
	{
		_sourceNode = sourceNode;
		_sourceTermName = termName;
		_dest = dest;
	}

	public WiringConnection(Node sourceNode, string sourceTermName, Node destNode, string destTermName)
	{
		_sourceNode = sourceNode;
		_sourceTermName = sourceTermName;
		_destNode = destNode;
		_destTermName = destTermName;
	}

	public void CreateWire(RootDiagram rootDiagram)
	{
		WireableTerminal source = Source;
		WireableTerminal dest = Dest;
		if (rootDiagram != null && ((source != null) & (dest != null)))
		{
			try
			{
				rootDiagram.WireBetween(source, dest);
			}
			catch (InvalidOperationException)
			{
			}
		}
	}
}
