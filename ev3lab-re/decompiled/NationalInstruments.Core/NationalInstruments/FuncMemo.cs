using System;

namespace NationalInstruments;

public class FuncMemo<TKey, TData> : Memo<TKey, TData>
{
	private Func<TKey, TData> _computeData;

	public FuncMemo(Func<TKey, TData> computeData)
	{
		_computeData = computeData;
	}

	protected override TData Compute(TKey key)
	{
		return _computeData(key);
	}
}
