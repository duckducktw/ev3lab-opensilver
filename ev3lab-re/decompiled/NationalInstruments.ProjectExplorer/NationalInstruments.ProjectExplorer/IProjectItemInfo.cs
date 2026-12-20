using System.Windows.Media;

namespace NationalInstruments.ProjectExplorer;

public interface IProjectItemInfo
{
	ImageSource Icon { get; }

	string DisplayName { get; }

	string FullPath { get; }

	bool CanHaveChildren { get; }

	bool CanAddChildren { get; }

	bool Hidden { get; }

	bool CanRename();

	void OnRename(string name);

	void OnExpanded(bool isExpanded);

	void EditDocument();
}
