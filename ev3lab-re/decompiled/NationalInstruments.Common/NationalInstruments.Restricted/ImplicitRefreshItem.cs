using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public abstract class ImplicitRefreshItem
{
	public abstract void Refresh();
}
