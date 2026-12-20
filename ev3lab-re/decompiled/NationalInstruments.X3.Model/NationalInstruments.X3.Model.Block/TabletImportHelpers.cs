using System.Collections.Generic;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model.Wiring;

namespace NationalInstruments.X3.Model.Block;

public static class TabletImportHelpers
{
	private static bool IsTabletImport(VirtualInstrument vi)
	{
		return vi.Description == "TabletImport";
	}

	public static void CleanupTabletImportPrograms(IEnumerable<VirtualInstrument> vis)
	{
		foreach (VirtualInstrument vi in vis)
		{
			if (!IsTabletImport(vi))
			{
				continue;
			}
			using IActiveTransaction activeTransaction = vi.TransactionManager.BeginTransaction("Cleanup Wires", TransactionPurpose.NonUser);
			vi.Description = VirtualInstrument.DefaultDescription;
			foreach (Wire item in vi.BlockDiagram.GetDescendantsBreadthFirst(null).OfType<Wire>())
			{
				if (!X3WireHelper.IsWireSnapped(item))
				{
					item.GetWiringBehavior().CleanUpWire(item);
				}
			}
			activeTransaction.Commit();
		}
	}
}
