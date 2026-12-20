using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class DataProcessedEventArgs : EventArgs
{
	private ReadOnlyCollection<int> _updatedPlots;

	public ReadOnlyCollection<int> UpdatedPlots => _updatedPlots;

	public DataProcessedEventArgs(IEnumerable<int> updatedPlots)
	{
		updatedPlots.GuardParam("updatedPlots").NotNull();
		int[] array = updatedPlots.ToArray();
		array.GuardParam("updatedPlots").NotEmpty();
		_updatedPlots = array.ToReadOnlyCollection();
	}
}
