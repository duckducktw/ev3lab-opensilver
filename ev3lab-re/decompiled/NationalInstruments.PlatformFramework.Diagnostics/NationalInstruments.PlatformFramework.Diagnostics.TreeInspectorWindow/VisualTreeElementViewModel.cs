using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

public class VisualTreeElementViewModel : DependencyObject, ITreeElementViewModel, INotifyPropertyChanged
{
	private const string TreeSize = "Tree Size:";

	private const string NoncollapsedTreeSize = "Non-collapsed Tree Size:";

	private const string NumberOfPanels = "# Panels:";

	private const string NumberOfControls = "# Controls:";

	private const string NumberOfShapes = "# Shapes:";

	private DependencyObject _element;

	public static readonly DependencyProperty CollectedStatsProperty = DependencyProperty.Register("CollectedStats", typeof(ObservableCollection<TreeElementViewModelStats>), typeof(ITreeElementViewModel), (PropertyMetadata)null);

	public object Element => _element;

	public ITreeElementViewModel Parent
	{
		get
		{
			if (_element == null)
			{
				return null;
			}
			return new VisualTreeElementViewModel(VisualTreeHelper.GetParent(_element));
		}
	}

	public ObservableCollection<ITreeElementViewModel> Children
	{
		get
		{
			ObservableCollection<ITreeElementViewModel> observableCollection = new ObservableCollection<ITreeElementViewModel>();
			if (_element != null)
			{
				for (int i = 0; i < VisualTreeHelper.GetChildrenCount(_element); i++)
				{
					observableCollection.Add(new VisualTreeElementViewModel(VisualTreeHelper.GetChild(_element, i)));
				}
			}
			return observableCollection;
		}
	}

	public string Name
	{
		get
		{
			string result = string.Empty;
			if (_element != null)
			{
				string name = ((object)_element).GetType().Name;
				DependencyObject element = _element;
				FrameworkElement val = (FrameworkElement)(object)((element is FrameworkElement) ? element : null);
				result = ((val == null || string.IsNullOrEmpty(val.Name)) ? name : string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { name, val.Name }));
			}
			return result;
		}
	}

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

	public FrameworkElement Visual
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			return (FrameworkElement)_element;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public VisualTreeElementViewModel(DependencyObject element)
	{
		_element = element;
	}

	public bool IsElement(object elementQuery)
	{
		return _element == elementQuery;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void NotifyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	private void ComputeStatsHelper(DependencyObject parent, ObservableCollection<TreeElementViewModelStats> stats, bool collapsedTree = false)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		FrameworkElement val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		if (val != null && (int)((UIElement)val).Visibility != 0)
		{
			flag = true;
		}
		collapsedTree |= flag;
		stats[0].Value++;
		if (!collapsedTree)
		{
			stats[1].Value++;
		}
		if (parent is Panel)
		{
			stats[2].Value++;
		}
		if (parent is Control)
		{
			stats[3].Value++;
		}
		if (parent is Shape)
		{
			stats[4].Value++;
		}
		IEnumerable<DependencyObject> children = UIHelpers.GetChildren(parent);
		foreach (DependencyObject item in children)
		{
			ComputeStatsHelper(item, stats, collapsedTree);
		}
	}

	public void ComputeStats()
	{
		ObservableCollection<TreeElementViewModelStats> observableCollection = new ObservableCollection<TreeElementViewModelStats>();
		observableCollection.Add(new TreeElementViewModelStats("Tree Size:", 0));
		observableCollection.Add(new TreeElementViewModelStats("Non-collapsed Tree Size:", 0));
		observableCollection.Add(new TreeElementViewModelStats("# Panels:", 0));
		observableCollection.Add(new TreeElementViewModelStats("# Controls:", 0));
		observableCollection.Add(new TreeElementViewModelStats("# Shapes:", 0));
		if (_element != null)
		{
			ComputeStatsHelper(_element, observableCollection);
		}
		CollectedStats = observableCollection;
	}

	public FrameworkElement TryGetMoreAccurateVisual(FrameworkElement visual)
	{
		return visual;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public ITreeElementViewModel CreateNewViewModel(string name, object visual)
	{
		if (name == "Active Editor")
		{
			return new VisualTreeElementViewModel((DependencyObject)(object)GetActiveEditor());
		}
		if (visual != null && visual is FrameworkElement)
		{
			return new VisualTreeElementViewModel((DependencyObject)((visual is FrameworkElement) ? visual : null));
		}
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public static ITreeElementViewModel GetRoot()
	{
		return new VisualTreeElementViewModel((DependencyObject)(object)UIHelpers.RootVisual);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static StudioWindow GetStudioWindow()
	{
		StudioWindow studioWindow = null;
		UIElement rootVisual = UIHelpers.RootVisual;
		FrameworkElement val = (FrameworkElement)(object)((rootVisual is FrameworkElement) ? rootVisual : null);
		if (val is StudioWindow)
		{
			studioWindow = val as StudioWindow;
		}
		if (studioWindow == null)
		{
			studioWindow = DocumentEditSite.GetEditSite((DependencyObject)(object)val).UserInterface.ActiveRootVisual as StudioWindow;
		}
		if (studioWindow == null)
		{
			studioWindow = val.FindName("_studioWindow") as StudioWindow;
		}
		return studioWindow;
	}

	public ObservableCollection<TreeBookmark> GenerateBookmarks()
	{
		ObservableCollection<TreeBookmark> observableCollection = new ObservableCollection<TreeBookmark>();
		observableCollection.Add(new TreeBookmark("Root", () => (DependencyObject)(object)UIHelpers.RootVisual, () => new VisualTreeElementViewModel((DependencyObject)(object)UIHelpers.RootVisual)));
		ObservableCollection<TreeBookmark> observableCollection2 = observableCollection;
		if ((object)UIHelpers.RootVisual != GetStudioWindow())
		{
			observableCollection2.Add(new TreeBookmark("StudioWindow", () => (DependencyObject)(object)GetStudioWindow(), () => new VisualTreeElementViewModel((DependencyObject)(object)GetStudioWindow())));
		}
		observableCollection2.Add(new TreeBookmark("Ribbon", () => (DependencyObject)(object)GetStudioWindow().Ribbon, () => new VisualTreeElementViewModel((DependencyObject)(object)GetStudioWindow().Ribbon)));
		observableCollection2.Add(new TreeBookmark("Active Editor", () => (DependencyObject)(object)GetActiveEditor(), () => new VisualTreeElementViewModel((DependencyObject)(object)GetActiveEditor())));
		return observableCollection2;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private FrameworkElement GetActiveEditor()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)UIHelpers.RootVisual);
		return (FrameworkElement)(object)editSite.UserInterface.ActiveDocumentEditor;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool TypeOrNameContains(FrameworkElement model, string substring)
	{
		string text = (string.IsNullOrEmpty(model.Name) ? ((object)model).GetType().Name : string.Format(CultureInfo.CurrentCulture, "{0} ({1})", new object[2]
		{
			((object)model).GetType().Name,
			model.Name
		}));
		return text.ToLower(CultureInfo.CurrentCulture).Contains(substring.ToLower(CultureInfo.CurrentCulture));
	}

	public ObservableCollection<ITreeElementViewModel> SearchForTreeElement(string substring)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		ObservableCollection<ITreeElementViewModel> observableCollection = new ObservableCollection<ITreeElementViewModel>();
		FrameworkElement val = (FrameworkElement)UIHelpers.RootVisual;
		if (val != null)
		{
			if (TypeOrNameContains(val, substring))
			{
				observableCollection.Add(new VisualTreeElementViewModel((DependencyObject)(object)val));
			}
			SearchForTreeElementRecursively(observableCollection, val, substring);
		}
		return observableCollection;
	}

	private void SearchForTreeElementRecursively(ObservableCollection<ITreeElementViewModel> results, FrameworkElement root, string substring)
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount((DependencyObject)(object)root); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)root, i);
			FrameworkElement val = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
			if (val != null && TypeOrNameContains(val, substring))
			{
				results.Add(new VisualTreeElementViewModel((DependencyObject)(object)val));
			}
			if (val != null)
			{
				SearchForTreeElementRecursively(results, val, substring);
			}
		}
	}
}
