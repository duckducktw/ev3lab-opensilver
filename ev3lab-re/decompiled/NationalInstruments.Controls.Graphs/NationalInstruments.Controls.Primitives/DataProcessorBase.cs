using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class DataProcessorBase
{
	private IGraphBase _owner;

	public IGraphBase Owner
	{
		get
		{
			return _owner;
		}
		internal set
		{
			_owner = value;
			OnOwnerInitialized();
		}
	}

	public abstract bool IsProcessingData { get; }

	public IEnumerable<object> SplitDataSource(object dataSource)
	{
		dataSource.GuardParam("dataSource").NotNull();
		return SplitDataSourceCore(dataSource);
	}

	public abstract void ClearDataSource();

	public void ProcessData(IDictionary<int, object> changedData)
	{
		changedData.GuardParam("changedData").NotNull();
		if (changedData.Count > 0)
		{
			ProcessDataCore(changedData);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Indices", Justification = "TODO")]
	public bool RemapData(ICollection<int> dataIndices)
	{
		dataIndices.GuardParam("dataIndices").NotNull();
		if (dataIndices.Count > 0)
		{
			return RemapDataCore(dataIndices);
		}
		return false;
	}

	protected void OnDataSourceChanged(IEnumerable<object> plotSources)
	{
		_owner.Data.OnDataSourceChanged(plotSources);
	}

	public abstract bool Invalidate();

	protected virtual void OnOwnerInitialized()
	{
	}

	protected abstract IEnumerable<object> SplitDataSourceCore(object dataSource);

	protected abstract void ProcessDataCore(IDictionary<int, object> changedData);

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Indices", Justification = "TODO")]
	protected abstract bool RemapDataCore(ICollection<int> dataIndices);
}
