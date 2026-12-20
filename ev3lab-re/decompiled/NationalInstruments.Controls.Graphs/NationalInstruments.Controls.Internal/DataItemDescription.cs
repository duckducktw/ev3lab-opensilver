using System;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal abstract class DataItemDescription<TPipeline> : IIndicateDisposed, IDisposable where TPipeline : GraphPipelineBase
{
	private object _dataSource;

	public IGraphBase Owner { get; private set; }

	public int DataIndex { get; private set; }

	public object DataSource
	{
		get
		{
			return _dataSource;
		}
		set
		{
			if (!object.ReferenceEquals(_dataSource, value))
			{
				_dataSource = value;
				OnDataSourceChanged();
			}
		}
	}

	public Type DataType { get; private set; }

	public TPipeline Pipeline { get; private set; }

	public bool IsDisposed { get; private set; }

	protected DataItemDescription(IGraphBase owner, int dataIndex)
	{
		owner.GuardParam("owner").NotNull();
		dataIndex.GuardParam("dataIndex").NonNegative();
		Owner = owner;
		DataIndex = dataIndex;
	}

	public void ReplacePipeline(TPipeline pipeline)
	{
		DisposePipeline();
		Pipeline = pipeline;
		DataType = DataSource.GetValueOrDefault((object d) => d.GetType());
	}

	protected virtual void OnDataSourceChanged()
	{
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected void Dispose(bool disposing)
	{
		if (disposing && !IsDisposed)
		{
			DisposeCore();
			IsDisposed = true;
		}
	}

	protected virtual void DisposeCore()
	{
		DisposePipeline();
	}

	private void DisposePipeline()
	{
		if (Pipeline != null)
		{
			TPipeline pipeline = Pipeline;
			pipeline.Dispose();
		}
	}
}
