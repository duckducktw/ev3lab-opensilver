using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public interface ITreeElementViewModel : INotifyPropertyChanged
{
	object Element { get; }

	string Name { get; }

	FrameworkElement Visual { get; }

	ITreeElementViewModel Parent { get; }

	ObservableCollection<ITreeElementViewModel> Children { get; }

	ObservableCollection<TreeElementViewModelStats> CollectedStats { get; }

	void ComputeStats();

	bool IsElement(object elementQuery);

	ObservableCollection<TreeBookmark> GenerateBookmarks();

	ObservableCollection<ITreeElementViewModel> SearchForTreeElement(string substring);

	FrameworkElement TryGetMoreAccurateVisual(FrameworkElement visual);

	ITreeElementViewModel CreateNewViewModel(string name, object element);
}
