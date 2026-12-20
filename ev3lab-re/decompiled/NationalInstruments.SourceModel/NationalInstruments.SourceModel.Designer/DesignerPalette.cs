using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public abstract class DesignerPalette : UserControl
{
	private DesignerPaletteBase _paletteBase;

	private string _paletteName;

	private ObservableCollection<PaletteElementLeaf> _selectedElements = new ObservableCollection<PaletteElementLeaf>();

	private DesignerPaletteOptions _options;

	private Delegate _anyButtonDownHandler;

	private static Delegate _staticAnyButtonDownHandler = (Delegate)new MouseButtonEventHandler(StaticHandleAnyMouseLeftButtonDown);

	private bool _loaded;

	public static readonly DependencyProperty SelectedPaletteItemsProperty = DependencyProperty.RegisterAttached("SelectedPaletteItems", typeof(IList<string>), typeof(DependencyObject), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.None));

	private IUserInterface UI => ((DependencyObject)(object)this).GetUserInterface();

	[Import]
	public ICompositionHost Host { get; set; }

	public static bool ShowLargePaletteIcons
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(DesignerPalette), "ShowLargePaletteIcons", defaultValue: false);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(DesignerPalette), "ShowLargePaletteIcons", value);
		}
	}

	public DesignerPaletteOptions Options
	{
		get
		{
			return _options;
		}
		set
		{
			if (_options != null)
			{
				_options.PropertyChanged -= Options_PropertyChanged;
			}
			_options = value;
			_options.PropertyChanged += Options_PropertyChanged;
			OnOptionsChanged();
		}
	}

	public DesignerPaletteBase PaletteBase
	{
		get
		{
			return _paletteBase;
		}
		internal set
		{
			_paletteBase = value;
			if (PaletteBase != null && !string.IsNullOrEmpty(PaletteBase.PaletteBaseName))
			{
				SetupViewComponents();
			}
		}
	}

	public string PaletteName
	{
		get
		{
			return _paletteName;
		}
		set
		{
			_paletteName = value;
		}
	}

	public string PaletteBaseName
	{
		get
		{
			return PaletteBase.PaletteBaseName;
		}
		internal set
		{
			PaletteBase.PaletteBaseName = value;
		}
	}

	public IEnumerable<PaletteElementLeaf> SelectedElements => _selectedElements;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	protected Dictionary<string, PaletteElement> UniqueIDMap => PaletteBase.UniqueIDMap;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<CancelPaletteElementEventArgs> PaletteElementSelecting;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<PaletteElementEventArgs> PaletteElementSelected;

	protected DesignerPalette()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		_selectedElements.CollectionChanged += SelectedElements_CollectionChanged;
		_options = new DesignerPaletteOptions();
		_options.PropertyChanged += Options_PropertyChanged;
		_anyButtonDownHandler = (Delegate)new MouseButtonEventHandler(OnAnyMouseLeftButtonDown);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public static IList<string> GetSelectedPaletteElements()
	{
		if (UIHelpers.RootVisual == null)
		{
			return new List<string>();
		}
		IList<string> list = ((DependencyObject)UIHelpers.RootVisual).GetValue(SelectedPaletteItemsProperty) as IList<string>;
		if (list == null)
		{
			list = new List<string>();
		}
		return list;
	}

	private static MouseEventArgs _ignoreStaticMouseDownEvent;

	public static void SetSelectedPaletteElements(IEnumerable<string> selectedPaletteItems)
	{
		UnregisterOnAnyMouseLeftButtonDown(_staticAnyButtonDownHandler);
		List<string> list = new List<string>();
		list.AddRange(selectedPaletteItems);
		if (UIHelpers.RootVisual != null)
		{
			((DependencyObject)UIHelpers.RootVisual).SetValue(SelectedPaletteItemsProperty, (object)list);
		}
		if (selectedPaletteItems != null && selectedPaletteItems.Any())
		{
			_ignoreStaticMouseDownEvent = MouseHelper.ActiveMouseEvent;
			RegisterOnAnyMouseLeftButtonDown(_staticAnyButtonDownHandler);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "TODO")]
	public void SelectPaletteElement(string uniqueId, bool multiSelect)
	{
		if (UniqueIDMap.ContainsKey(uniqueId))
		{
			if (!multiSelect)
			{
				ClearSelection();
			}
			if (UniqueIDMap[uniqueId] is PaletteElementLeaf leaf)
			{
				AddSelectedItem(leaf);
			}
			else if (UniqueIDMap[uniqueId] is PaletteElementCategory category)
			{
				SelectAllChildrenFromCategory(category);
			}
		}
	}

	public PaletteElement GetPaletteElement(string uniqueId)
	{
		return PaletteBase.GetPaletteElement(uniqueId);
	}

	public bool AddPaletteElement(string uniqueIdOfParent, PaletteElement element, bool saveChange, bool immediateDisplay)
	{
		return PaletteBase.AddPaletteElement(uniqueIdOfParent, element, saveChange, immediateDisplay);
	}

	public void RemovePaletteElement(string uniqueId)
	{
		PaletteBase.RemovePaletteElement(uniqueId);
	}

	public bool AddPaletteXml(Stream xmlStream)
	{
		return PaletteBase.AddPaletteXml(xmlStream);
	}

	public void ClearSelection()
	{
		ReleaseSelectedItems(SelectedElements.ToArray());
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (!_loaded && UI != null)
		{
			_loaded = true;
			DocumentEditControl.AddNewObjectAddedHandler(UI.ActiveRootVisual, HandlePlacementToolRelease);
		}
		SetIconSize();
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		UnregisterOnAnyMouseLeftButtonDown(_anyButtonDownHandler);
	}

	private void HandlePlacementToolRelease(object sender, RoutedEventArgs e)
	{
		PlacementReleaseEventArgs e2 = (PlacementReleaseEventArgs)(object)e;
		if (e2.Status != PlacementStatus.PlacedContinue)
		{
			ClearSelection();
		}
	}

	private void SelectedElements_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnSelectedElementsChanged(e);
	}

	private static void StaticHandleAnyMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ProcessStaticHandleAnyMouseLeftButtonDown(sender, e);
	}

	internal static void ProcessStaticHandleAnyMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		// OpenSilver port: ignore the same MouseLeftButtonDown event that registered this handler
		if (object.ReferenceEquals(e, _ignoreStaticMouseDownEvent))
		{
			_ignoreStaticMouseDownEvent = null;
			return;
		}
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		ICompositionHost host = ((DependencyObject)((originalSource is DependencyObject) ? originalSource : null)).GetHost();
		bool flag = false;
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(host);
		if (activeDesigner != null && PlacementTool.GetPlacementTool((FrameworkElement)(object)activeDesigner) != null)
		{
			flag = PlacementTool.GetPlacementTool((FrameworkElement)(object)activeDesigner).MaintainPlacing;
		}
		if (!flag)
		{
			SetSelectedPaletteElements(new List<string>());
		}
	}

	private void OnAnyMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ProcessAnyMouseLeftButtonDown(sender, e);
	}

	internal void ProcessAnyMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		bool flag = false;
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(Host);
		if (activeDesigner != null && PlacementTool.GetPlacementTool((FrameworkElement)(object)activeDesigner) != null)
		{
			flag = PlacementTool.GetPlacementTool((FrameworkElement)(object)activeDesigner).MaintainPlacing;
		}
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		UIElement visualAboveTarget = PlatformSupport.GetVisualAboveTarget((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		if (visualAboveTarget != null && !((DependencyObject)(object)this).IsAncestorOf((DependencyObject)(object)visualAboveTarget) && !flag)
		{
			ClearSelection();
			UnregisterOnAnyMouseLeftButtonDown(_anyButtonDownHandler);
		}
	}

	private static void RegisterOnAnyMouseLeftButtonDown(Delegate handler)
	{
		if (UIHelpers.RootVisual != null)
		{
			UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, handler, true);
		}
	}

	private static void UnregisterOnAnyMouseLeftButtonDown(Delegate handler)
	{
		if (UIHelpers.RootVisual != null)
		{
			UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, handler);
		}
	}

	private void Options_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Layout")
		{
			OnPaletteLayoutChanged();
		}
	}

	protected virtual void OnOptionsChanged()
	{
	}

	protected virtual void OnPaletteLayoutChanged()
	{
	}

	protected abstract void SetupViewComponents();

	protected virtual void OnSelectedElementsChanged(NotifyCollectionChangedEventArgs e)
	{
		UnregisterOnAnyMouseLeftButtonDown(_anyButtonDownHandler);
		List<string> list = (from element in SelectedElements
			where !string.IsNullOrEmpty(element.Target)
			select element.Target).ToList();
		if (UIHelpers.RootVisual != null)
		{
			((DependencyObject)UIHelpers.RootVisual).SetValue(SelectedPaletteItemsProperty, (object)list);
		}
		if (SelectedElements.Count() > 0)
		{
			RegisterOnAnyMouseLeftButtonDown(_anyButtonDownHandler);
		}
	}

	protected void ReleaseSelectedItems(params PaletteElementLeaf[] paletteElements)
	{
		foreach (PaletteElementLeaf leaf in paletteElements)
		{
			RemoveSelectedItem(leaf);
		}
	}

	protected void SelectAllChildrenFromCategory(PaletteElementCategory category)
	{
		foreach (PaletteElement element in category.Elements)
		{
			if (element is PaletteElementLeaf leaf)
			{
				AddSelectedItem(leaf);
			}
			else
			{
				SelectAllChildrenFromCategory(element as PaletteElementCategory);
			}
		}
	}

	protected void AddSelectedItem(PaletteElementLeaf leaf)
	{
		if (PaletteElementSelecting != null)
		{
			CancelPaletteElementEventArgs e = new CancelPaletteElementEventArgs(PaletteBase, leaf);
			PaletteElementSelecting(this, e);
			if (e.Cancel)
			{
				return;
			}
		}
		_selectedElements.Add(leaf);
		if (PaletteElementSelected != null)
		{
			PaletteElementSelected(this, new PaletteElementEventArgs(PaletteBase, leaf));
		}
	}

	protected void RemoveSelectedItem(PaletteElementLeaf leaf)
	{
		_selectedElements.Remove(leaf);
	}

	private void SetIconSize()
	{
		if (ShowLargePaletteIcons)
		{
			_options.Layout = PaletteLayout.Horizontal;
		}
		else
		{
			_options.Layout = PaletteLayout.Vertical;
		}
	}

	static DesignerPalette()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
	}
}
