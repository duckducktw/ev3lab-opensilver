using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

public class ModelTreeElementViewModel : DependencyObject, ITreeElementViewModel, INotifyPropertyChanged
{
	private const string OpenDocs = "Open Documents";

	private const string TreeSize = "Tree Size:";

	private const string ImmediateChildren = "Children:";

	private Element _element;

	private FrameworkElement _visual;

	public static readonly DependencyProperty CollectedStatsProperty = DependencyProperty.Register("CollectedStats", typeof(ObservableCollection<TreeElementViewModelStats>), typeof(ModelTreeElementViewModel), (PropertyMetadata)null);

	public object Element => _element;

	public virtual ITreeElementViewModel Parent
	{
		get
		{
			if (_element == null)
			{
				return null;
			}
			return new ModelTreeElementViewModel(_element.Parent);
		}
	}

	public virtual ObservableCollection<ITreeElementViewModel> Children
	{
		get
		{
			ObservableCollection<ITreeElementViewModel> observableCollection = new ObservableCollection<ITreeElementViewModel>();
			if (_element != null)
			{
				foreach (Element child in _element.Children)
				{
					observableCollection.Add(new ModelTreeElementViewModel(child));
				}
			}
			return observableCollection;
		}
	}

	public virtual string Name
	{
		get
		{
			string text = string.Empty;
			if (_element != null)
			{
				string name = _element.GetType().Name;
				text += name;
				if (_element.Model != null)
				{
					text = ((_element.Model.ModelName == null || _element.Model.ModelName.Length <= 0) ? name : (text + " (" + _element.Model.ModelName + ")"));
				}
			}
			return text;
		}
	}

	public FrameworkElement Visual => _visual;

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<TreeElementViewModelStats> CollectedStats
	{
		get
		{
			return (ObservableCollection<TreeElementViewModelStats>)((DependencyObject)this).GetValue(CollectedStatsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CollectedStatsProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public ModelTreeElementViewModel()
	{
		_element = null;
		_visual = null;
	}

	public ModelTreeElementViewModel(FrameworkElement visual)
	{
		if (visual != null)
		{
			_visual = visual;
			_element = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visual);
		}
	}

	public ModelTreeElementViewModel(Element element)
	{
		if (element != null)
		{
			_element = element;
			DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)UIHelpers.RootVisual);
			if (activeDesigner != null)
			{
				_visual = activeDesigner.TryGetVisualForModel(element);
			}
		}
	}

	private void NotifyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	public bool IsElement(object elementQuery)
	{
		return _element == elementQuery;
	}

	protected void ComputeStatsHelper(Element node, ObservableCollection<TreeElementViewModelStats> stats)
	{
		stats[0].Value++;
		foreach (Element child in node.Children)
		{
			if (node == _element)
			{
				stats[1].Value++;
			}
			ComputeStatsHelper(child, stats);
		}
	}

	public virtual void ComputeStats()
	{
		ObservableCollection<TreeElementViewModelStats> observableCollection = new ObservableCollection<TreeElementViewModelStats>();
		observableCollection.Add(new TreeElementViewModelStats("Tree Size:", 0));
		observableCollection.Add(new TreeElementViewModelStats("Children:", 0));
		if (_element != null)
		{
			ComputeStatsHelper(_element, observableCollection);
		}
		CollectedStats = observableCollection;
	}

	public FrameworkElement TryGetMoreAccurateVisual(FrameworkElement visual)
	{
		if (visual != null)
		{
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visual);
			if (modelForVisual == null)
			{
				return null;
			}
			return DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)visual);
		}
		return null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public ITreeElementViewModel CreateNewViewModel(string name, object element)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		if (name == "Open Documents")
		{
			return GetOpenDocuments();
		}
		if (element != null && element is FrameworkElement)
		{
			return new ModelTreeElementViewModel((FrameworkElement)element);
		}
		if (element != null && element is Element)
		{
			return new ModelTreeElementViewModel((Element)element);
		}
		return GetRoot();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public static ITreeElementViewModel GetRoot()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(FrameworkElement)UIHelpers.RootVisual);
		Element element = null;
		if (editSite.UserInterface.ActiveDocument != null)
		{
			element = editSite.UserInterface.ActiveDocument.Envoy.RootScope;
		}
		return new ModelTreeElementViewModel(element);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private ITreeElementViewModel GetOpenDocuments()
	{
		ObservableCollection<ITreeElementViewModel> observableCollection = new ObservableCollection<ITreeElementViewModel>();
		ITreeElementViewModel root = GetRoot();
		ObservableCollection<ITreeElementViewModel> observableCollection2 = root.SearchForTreeElement("FrontPanel");
		int num = 0;
		foreach (ITreeElementViewModel item in root.SearchForTreeElement("BlockDiagram"))
		{
			observableCollection.Add(item);
			if (observableCollection2.Count > num)
			{
				observableCollection.Add(observableCollection2[num]);
			}
			num++;
		}
		return new ModelDummyElementViewModel(null, "Open Documents", observableCollection);
	}

	public ObservableCollection<TreeBookmark> GenerateBookmarks()
	{
		ObservableCollection<TreeBookmark> observableCollection = new ObservableCollection<TreeBookmark>();
		observableCollection.Add(new TreeBookmark("RootScope", () => (DependencyObject)(object)GetRoot().Visual, () => GetRoot()));
		observableCollection.Add(new TreeBookmark("Open Documents", () => (DependencyObject)(object)GetOpenDocuments().Visual, () => GetOpenDocuments()));
		return observableCollection;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool TypeOrNameContains(Element element, string substring)
	{
		string text = element.GetType().Name;
		if (element.Model != null)
		{
			text = text + " (" + element.Model.ModelName + ")";
		}
		return text.ToLower(CultureInfo.CurrentCulture).Contains(substring.ToLower(CultureInfo.CurrentCulture));
	}

	public virtual ObservableCollection<ITreeElementViewModel> SearchForTreeElement(string substring)
	{
		ObservableCollection<ITreeElementViewModel> observableCollection = new ObservableCollection<ITreeElementViewModel>();
		ITreeElementViewModel root = GetRoot();
		if (root.Element != null)
		{
			if (TypeOrNameContains((Element)root.Element, substring))
			{
				observableCollection.Add(root);
			}
			SearchForTreeElementRecursively(observableCollection, root, substring);
		}
		return observableCollection;
	}

	protected void SearchForTreeElementRecursively(ObservableCollection<ITreeElementViewModel> results, ITreeElementViewModel root, string substring)
	{
		foreach (ITreeElementViewModel child in root.Children)
		{
			if (child != null && TypeOrNameContains((Element)child.Element, substring))
			{
				results.Add(child);
			}
			if (child != null)
			{
				SearchForTreeElementRecursively(results, child, substring);
			}
		}
	}
}
