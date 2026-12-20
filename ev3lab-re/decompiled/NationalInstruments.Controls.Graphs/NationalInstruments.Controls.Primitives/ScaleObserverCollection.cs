using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class ScaleObserverCollection : ReadOnlyNotifyingCollection<IScaleObserver>
{
	public ScaleObserverCollection(NotifyingCollection<IScaleObserver> collection)
		: base(collection)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1061:DoNotHideBaseClassMethods", Justification = "Provides more general functionality than base class member.")]
	public bool Contains(IScale scale)
	{
		int num = IndexOf(scale);
		return num >= 0;
	}

	[SuppressMessage("Microsoft.Design", "CA1061:DoNotHideBaseClassMethods", Justification = "Provides more general functionality than base class member.")]
	public int IndexOf(IScale scale)
	{
		return Items.IndexOf((IScaleObserver r) => r.Equals(scale));
	}
}
