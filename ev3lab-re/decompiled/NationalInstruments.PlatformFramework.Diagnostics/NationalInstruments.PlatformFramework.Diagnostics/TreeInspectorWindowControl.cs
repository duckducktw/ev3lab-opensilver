using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public partial class TreeInspectorWindowControl : UserControl, IProvideToolWindowRibbonContent, IPartImportsSatisfiedNotification, INotifyPropertyChanged
{
	private bool _didLoad;

	private HighlightAdorner _previousHighlighter;

	private AdornerLayer _highlightLayer;

	private DispatcherTimer _spyTimer = new DispatcherTimer();

	private DependencyObject _lastHover;

	private Point _mousePosition;

	private MouseEventHandler _mouseMove;

	private MouseButtonEventHandler _rootClick;

	private List<ObservableCollection<TreeBookmark>> _bookmarkList = new List<ObservableCollection<TreeBookmark>>();

	private TreeBookmark _selectedBookmark;

	private bool _preventBookmarkSelectionChangedHandler;

	public static readonly DependencyProperty SelectedTreeElementProperty = DependencyProperty.Register("SelectedTreeElement", typeof(ITreeElementViewModel), typeof(TreeInspectorWindowControl), (PropertyMetadata)null);















	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public Collection<string> TreeTypes
	{
		get
		{
			Collection<string> collection = new Collection<string>();
			collection.Add("Visual");
			collection.Add("Model");
			return collection;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private FrameworkElement VisualRoot
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			return (FrameworkElement)UIHelpers.RootVisual;
		}
	}

	public ITreeElementViewModel SelectedTreeElement
	{
		get
		{
			ITreeElementViewModel treeElementViewModel = (ITreeElementViewModel)((DependencyObject)this).GetValue(SelectedTreeElementProperty);
			if (treeElementViewModel == null)
			{
				treeElementViewModel = new VisualTreeElementViewModel((DependencyObject)(object)VisualRoot);
			}
			return treeElementViewModel;
		}
		set
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			if (_selectedItem.Text == "Search Results")
			{
				((FrameworkElement)_selectedItem).SetBinding(TextBlock.TextProperty, new Binding("SelectedTreeElement.Name"));
			}
			((DependencyObject)this).SetValue(SelectedTreeElementProperty, (object)value);
			HandleSelectionChanged();
		}
	}

	public ObservableCollection<TreeBookmark> Bookmarks
	{
		get
		{
			int selectedIndex = ((Selector)_treeSelector).SelectedIndex;
			if (selectedIndex == -1)
			{
				return new ObservableCollection<TreeBookmark>();
			}
			if (_bookmarkList.Count == selectedIndex && SelectedTreeElement != null)
			{
				_bookmarkList.Add(SelectedTreeElement.GenerateBookmarks());
			}
			return _bookmarkList[selectedIndex];
		}
	}

	public TreeBookmark SelectedBookmark
	{
		get
		{
			if (_selectedBookmark == null)
			{
				_selectedBookmark = Bookmarks[0];
			}
			return _selectedBookmark;
		}
		set
		{
			_selectedBookmark = value;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public TreeInspectorWindowControl()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += HandleLoaded;
		InitializeComponent();
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public IEnumerable<Control> CreateProjectRibbonContent()
	{
		return new List<Control>();
	}

	public IEnumerable<Control> CreateRibbonContent()
	{
		return new List<Control>();
	}

	public void OnImportsSatisfied()
	{
	}

	private void NotifyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		if (!_didLoad)
		{
			_didLoad = true;
			((FrameworkElement)this).DataContext = this;
			SelectedTreeElement = new VisualTreeElementViewModel((DependencyObject)(object)VisualRoot);
			((UIElement)_treeSelector).UpdateLayout();
			((Selector)_treeSelector).SelectedIndex = 0;
			((UIElement)_bookmarkComboBox).UpdateLayout();
			((Selector)_bookmarkComboBox).SelectedIndex = 0;
		}
		_spyTimer.Tick += _spyTimer_Expired;
		_mouseMove = Root_MouseMove;
		_rootClick = Root_Click;
	}

	private void _refreshButton_Click(object sender, RoutedEventArgs e)
	{
		SelectedTreeElement = SelectedTreeElement.CreateNewViewModel(SelectedTreeElement.Name, SelectedTreeElement.Element);
	}

	private void _treeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		switch (GetTreeSelection())
		{
		case 0:
			SelectedTreeElement = VisualTreeElementViewModel.GetRoot();
			break;
		case 1:
			SelectedTreeElement = ModelTreeElementViewModel.GetRoot();
			break;
		}
	}

	private int GetTreeSelection()
	{
		if (((Selector)_treeSelector).SelectedIndex >= 0)
		{
			return ((Selector)_treeSelector).SelectedIndex;
		}
		return 0;
	}

	private void _childList_MouseLeave(object sender, MouseEventArgs e)
	{
		if (SelectedTreeElement.Visual != null && AdornerLayer.GetAdornerLayer((UIElement)(object)SelectedTreeElement.Visual) != _highlightLayer)
		{
			HighlightSelectedElement(SelectedTreeElement.Visual);
		}
	}

	private void _childListElement_MouseLeave(object sender, MouseEventArgs e)
	{
		if (((FrameworkElement)((sender is TextBlock) ? sender : null)).DataContext is ITreeElementViewModel { Visual: not null } treeElementViewModel && AdornerLayer.GetAdornerLayer((UIElement)(object)treeElementViewModel.Visual) == _highlightLayer)
		{
			RemoveHighlight();
		}
	}

	private void _childListElement_MouseEnter(object sender, MouseEventArgs e)
	{
		ITreeElementViewModel treeElementViewModel = ((FrameworkElement)((sender is TextBlock) ? sender : null)).DataContext as ITreeElementViewModel;
		if (treeElementViewModel.Visual != null)
		{
			HighlightSelectedElement(treeElementViewModel.Visual);
		}
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		RemoveHighlight();
		((UIElement)VisualRoot).MouseLeftButtonDown -= _rootClick;
		((UIElement)VisualRoot).MouseMove -= _mouseMove;
	}

	private void Root_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (_spyButton.IsChecked)
		{
			_mousePosition = e.GetPosition((UIElement)(object)VisualRoot);
		}
	}

	private void Root_Click(object sender, MouseButtonEventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		((UIElement)VisualRoot).MouseLeftButtonDown -= _rootClick;
		((UIElement)VisualRoot).MouseMove -= _mouseMove;
		if (!_spyButton.IsChecked)
		{
			RemoveHighlight();
			return;
		}
		CheckCurrentHit();
		DispatcherTimer val = new DispatcherTimer();
		val.Interval = new TimeSpan(0, 0, 0, 0, 100);
		val.Tick += WaitToPopulateProperties;
		val.Start();
		_spyButton.IsChecked = false;
	}

	private void WaitToPopulateProperties(object sender, EventArgs e)
	{
		((DispatcherTimer)((sender is DispatcherTimer) ? sender : null)).Stop();
		HandleSpySelection();
	}

	private void _spyButton_Click(object sender, EventArgs e)
	{
		if (!_spyTimer.IsEnabled)
		{
			((UIElement)VisualRoot).MouseMove += _mouseMove;
			((UIElement)VisualRoot).AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)(object)_rootClick, true);
			_spyTimer.Interval = new TimeSpan(0, 0, 0, 0, 100);
			_spyTimer.Start();
		}
	}

	private void _spyTimer_Expired(object sender, EventArgs e)
	{
		CheckCurrentHit();
	}

	private void CheckCurrentHit()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		UIElement frameworkElementAtPosition = (UIElement)(object)DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)VisualRoot, _mousePosition, FilterHitTest);
		frameworkElementAtPosition = (UIElement)(object)SelectedTreeElement.TryGetMoreAccurateVisual((FrameworkElement)frameworkElementAtPosition);
		if ((object)_lastHover != frameworkElementAtPosition && frameworkElementAtPosition != null)
		{
			_lastHover = (DependencyObject)(object)frameworkElementAtPosition;
			HighlightSelectedElement((FrameworkElement)_lastHover);
		}
	}

	private void AddBookmark_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedTreeElement.Element != null && IsNewBookmarkValid(SelectedTreeElement.Element))
		{
			Bookmarks.Add(new TreeBookmark(SelectedTreeElement.Name, null, SelectedTreeElement));
			UpdateBookmarkSelection();
		}
	}

	private bool IsNewBookmarkValid(object element)
	{
		foreach (TreeBookmark bookmark in Bookmarks)
		{
			if (bookmark.GetElement(useCached: false).Element == element)
			{
				return false;
			}
		}
		return true;
	}

	private void _up_Click(object sender, EventArgs e)
	{
		ITreeElementViewModel parent = SelectedTreeElement.Parent;
		if (parent != null && parent.Element != null)
		{
			SelectedTreeElement = parent;
		}
	}

	private void _down_Click(object sender, EventArgs e)
	{
		if (SelectedTreeElement.Children != null && SelectedTreeElement.Children.Count != 0)
		{
			ITreeElementViewModel treeElementViewModel = SelectedTreeElement.Children[0];
			if (treeElementViewModel != null)
			{
				SelectedTreeElement = treeElementViewModel;
			}
		}
	}

	private void TextBoxGotFocus(object sender, EventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		UpdateTextBoxText((TextBox)sender);
	}

	private void TextBoxLostFocus(object sender, EventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		UpdateTextBoxText((TextBox)sender);
	}

	private void TextBoxKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and Obj
		if ((int)e.Key == 3 && (object)(TextBox)sender == _searchText)
		{
			SearchForTreeElement();
		}
	}

	private void BookmarkComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_preventBookmarkSelectionChangedHandler)
		{
			return;
		}
		_preventBookmarkSelectionChangedHandler = true;
		try
		{
			ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
			if (val != null && ((Selector)val).SelectedItem is TreeBookmark treeBookmark)
			{
				ITreeElementViewModel element = treeBookmark.GetElement(useCached: false);
				if (element != null)
				{
					SelectedTreeElement = element;
				}
			}
		}
		finally
		{
			_preventBookmarkSelectionChangedHandler = false;
		}
	}

	private void InspectorSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ListBox val = (ListBox)((sender is ListBox) ? sender : null);
		if (((Selector)val).SelectedItem is ITreeElementViewModel selectedTreeElement)
		{
			SelectedTreeElement = selectedTreeElement;
		}
	}

	private void HandleSelectionChanged()
	{
		SelectedTreeElement.ComputeStats();
		_stats.ItemsSource = SelectedTreeElement.CollectedStats;
		((ItemsControl)_bookmarkComboBox).ItemsSource = Bookmarks;
		((ItemsControl)_childList).ItemsSource = SelectedTreeElement.Children;
		HighlightSelectedElement(SelectedTreeElement.Visual);
		PopulateProperties();
		UpdateBookmarkSelection();
	}

	private void HandleSpySelection()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		if (_lastHover != null)
		{
			SelectedTreeElement = SelectedTreeElement.CreateNewViewModel(null, (object)(FrameworkElement)_lastHover);
		}
		_spyTimer.Stop();
	}

	private HitTestFilterBehavior FilterHitTest(DependencyObject visual)
	{
		bool hitTestOverlay = UIHelpers.GetHitTestOverlay(visual);
		if (visual != null && !hitTestOverlay)
		{
			return HitTestFilterBehavior.Continue;
		}
		return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void UpdateTextBoxText(TextBox tbox)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		object focusedElement = FocusManager.GetFocusedElement();
		if (focusedElement == tbox && tbox.Text == (string)((FrameworkElement)tbox).Tag && ((Control)tbox).FontStyle == FontStyles.Italic)
		{
			tbox.Text = string.Empty;
			((Control)tbox).FontStyle = FontStyles.Normal;
			((Control)tbox).Foreground = (Brush)(object)Brushes.Black;
		}
		else if (focusedElement != tbox && string.IsNullOrEmpty(tbox.Text) && ((Control)tbox).FontStyle == FontStyles.Normal)
		{
			tbox.Text = (string)((FrameworkElement)tbox).Tag;
			((Control)tbox).FontStyle = FontStyles.Italic;
			((Control)tbox).Foreground = (Brush)(object)Brushes.DarkGray;
		}
	}

	private void PopulateProperties()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite != null && editSite.ShowToolWindow(StandardToolWindowIDs.PropertiesWindowID, activate: false) is PropertyEditorHolder propertyEditorHolder && SelectedTreeElement.Visual != null)
		{
			propertyEditorHolder.SetSelectedItem((FrameworkElement)(object)new TreeItem(SelectedTreeElement.Element, TreeTypes[GetTreeSelection()]));
		}
	}

	private void RemoveHighlight()
	{
		if (_highlightLayer != null && _previousHighlighter != null)
		{
			_highlightLayer.Remove(_previousHighlighter);
			_highlightLayer = null;
			_previousHighlighter = null;
		}
	}

	private void HighlightSelectedElement(FrameworkElement toHighlight)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		RemoveHighlight();
		if (toHighlight != null)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)toHighlight);
			if (adornerLayer != null)
			{
				_highlightLayer = adornerLayer;
				_previousHighlighter = new HighlightAdorner((UIElement)(object)toHighlight, (Brush)new SolidColorBrush(Colors.Red));
				_highlightLayer.Add(_previousHighlighter);
			}
		}
	}

	private void SearchForTreeElement()
	{
		if (!string.IsNullOrEmpty(_searchText.Text) && _searchText.Text != (string)((FrameworkElement)_searchText).Tag)
		{
			RemoveHighlight();
			_selectedItem.Text = "Search Results for: \"" + _searchText.Text + "\"";
			((ItemsControl)_childList).ItemsSource = SelectedTreeElement.SearchForTreeElement(_searchText.Text);
			_searchText.Text = string.Empty;
			UpdateTextBoxText(_searchText);
		}
	}

	private void UpdateBookmarkSelection()
	{
		bool flag = false;
		foreach (TreeBookmark bookmark in Bookmarks)
		{
			if (!SelectedTreeElement.IsElement(bookmark.GetElement(useCached: false).Element))
			{
				continue;
			}
			if (((Selector)_bookmarkComboBox).SelectedItem != bookmark)
			{
				_preventBookmarkSelectionChangedHandler = true;
				try
				{
					((Selector)_bookmarkComboBox).SelectedItem = bookmark;
				}
				finally
				{
					_preventBookmarkSelectionChangedHandler = false;
				}
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			((Selector)_bookmarkComboBox).SelectedItem = null;
		}
	}

}
