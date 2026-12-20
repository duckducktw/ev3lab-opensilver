using System.Collections.Generic;

namespace NationalInstruments.Controls.LabVIEW.Design;

public sealed class CursorCollection : List<Cursor>
{
	public CursorCollection()
	{
	}

	public CursorCollection(IEnumerable<Cursor> cursors)
		: base(cursors)
	{
	}
}
