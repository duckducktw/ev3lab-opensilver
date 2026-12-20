using System;

namespace NationalInstruments.X3.Base.View;

public class RowItemEventArgs : EventArgs
{
	public object RowItem { get; private set; }

	public RowItemEventArgs(object rowItem)
	{
		RowItem = rowItem;
	}
}
