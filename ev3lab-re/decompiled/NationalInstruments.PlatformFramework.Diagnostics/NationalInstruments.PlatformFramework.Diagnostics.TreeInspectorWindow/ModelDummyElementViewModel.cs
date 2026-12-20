using System.Collections.ObjectModel;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

public class ModelDummyElementViewModel : ModelTreeElementViewModel
{
	private ObservableCollection<ITreeElementViewModel> _children;

	private string _name;

	public override ITreeElementViewModel Parent => null;

	public override ObservableCollection<ITreeElementViewModel> Children => _children;

	public override string Name => _name;

	public ModelDummyElementViewModel(Element element, string name, ObservableCollection<ITreeElementViewModel> children)
		: base(element)
	{
		_name = name;
		_children = children;
	}

	public override ObservableCollection<ITreeElementViewModel> SearchForTreeElement(string substring)
	{
		ObservableCollection<ITreeElementViewModel> observableCollection = new ObservableCollection<ITreeElementViewModel>();
		SearchForTreeElementRecursively(observableCollection, this, substring);
		return observableCollection;
	}

	public override void ComputeStats()
	{
		ObservableCollection<TreeElementViewModelStats> observableCollection = new ObservableCollection<TreeElementViewModelStats>();
		observableCollection.Add(new TreeElementViewModelStats("Tree Size:", 0));
		foreach (ITreeElementViewModel child in _children)
		{
			ComputeStatsHelper((Element)child.Element, observableCollection);
		}
		CollectedStats = observableCollection;
	}
}
