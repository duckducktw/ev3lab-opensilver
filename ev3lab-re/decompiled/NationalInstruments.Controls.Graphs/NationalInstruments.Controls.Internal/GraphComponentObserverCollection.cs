using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class GraphComponentObserverCollection<T, R> : NotifyingCollection<T> where T : class where R : T, IGraphComponentObserver
{
	public new R this[int index] => base[index].AssertType<R>(new string[0]);

	public override string ToString()
	{
		return "AllPlotsCollection: Count={0}".FormatWithCurrentCulture(Count);
	}
}
