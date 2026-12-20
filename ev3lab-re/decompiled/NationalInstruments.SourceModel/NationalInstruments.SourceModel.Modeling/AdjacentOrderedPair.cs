namespace NationalInstruments.SourceModel.Modeling;

public class AdjacentOrderedPair<T>
{
	public T Current { get; private set; }

	public T Previous { get; private set; }

	public bool IsStart
	{
		get
		{
			if (Previous != null)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsEnd { get; private set; }

	public bool IsBranch { get; private set; }

	public bool DidBranch { get; private set; }

	public bool IsCycle { get; private set; }

	internal AdjacentOrderedPair(T current, T previous, bool isBranch, bool isCycle, bool singleAdjacent, bool didBranch)
	{
		Current = current;
		Previous = previous;
		IsBranch = isBranch;
		IsCycle = isCycle;
		IsEnd = singleAdjacent && !IsStart;
		DidBranch = didBranch;
	}
}
