using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ObsoleteMessage
{
	public const string SynchronizingObject = "Use SynchronizeCallbacks to specify that the object marshals callbacks across threads appropriately.";
}
