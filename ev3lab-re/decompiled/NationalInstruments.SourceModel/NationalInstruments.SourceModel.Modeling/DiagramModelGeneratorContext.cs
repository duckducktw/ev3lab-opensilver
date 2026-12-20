using System;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public sealed class DiagramModelGeneratorContext : IModelGeneratorContext, IDisposable
{
	private IDiagramModelGeneratorContextSite _site;

	private bool _disposed;

	public DiagramModelGeneratorContext(IDiagramModelGeneratorContextSite site)
	{
		_site = site;
	}

	public bool ShouldGenerateWireForTerminal(string wireId, string wireableId, string terminalId)
	{
		return true;
	}

	public bool ShouldGenerateJointForTerminal(string wireableId, string terminalId)
	{
		return true;
	}

	public string MapWireIdentifier(string wireId, string wireableId, string terminalId)
	{
		return wireId;
	}

	public Point MapWireStartPoint(string wireId, Point defaultStartPoint)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return defaultStartPoint;
	}

	public int MapWireStartJointIndex(string wireId, int defaultIndex)
	{
		return defaultIndex;
	}

	public string MapWirableIdentifier(Wireable wireable)
	{
		return wireable.Identifier;
	}

	public Rect MapViewElementBounds(IViewElement viewElement)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return viewElement.Bounds;
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			_site.EndDiagram(this);
		}
	}
}
