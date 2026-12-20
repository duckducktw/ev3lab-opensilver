using System;
using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public sealed class BatchLoadContext : IDisposable
{
	private EmbeddedQualifiedScopeBase _scope;

	private bool _disposed;

	private List<EmbeddedQualifiedScopeWork> _batchedWork = new List<EmbeddedQualifiedScopeWork>();

	public BatchLoadContext(EmbeddedQualifiedScopeBase scope)
	{
		_scope = scope;
	}

	public void EndBatchLoad()
	{
		Dispose();
	}

	internal void BatchRelationshipWork(EmbeddedQualifiedScopeWork work)
	{
		_batchedWork.Add(work);
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			_scope.EndBatchLoad(this, _batchedWork);
		}
	}
}
