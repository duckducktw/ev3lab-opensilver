using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.ProjectExplorer;

public interface IProjectDragDropSupport
{
	bool CanDrag();

	void OnDrag(NationalInstruments.Core.Platform.Restricted.IDataObject dragData);

	bool CanDrop(NationalInstruments.Core.Platform.Restricted.IDataObject dropItemData);

	void OnDrop(NationalInstruments.Core.Platform.Restricted.IDataObject dropItemData);
}
