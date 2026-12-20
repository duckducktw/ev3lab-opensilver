using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class HideSelectionAdornerLock : IDisposable
{
	private SelectionTool _selectionTool;

	internal HideSelectionAdornerLock(SelectionTool selectionTool)
	{
		_selectionTool = selectionTool;
	}

	public void Dispose()
	{
		_selectionTool.UnlockShowSelectionAdorner();
	}
}
