using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class UnplacedElementDrawer : UserControl, INotifyPropertyChanged
{
	public static readonly DependencyProperty TrayVisibilityProperty = DependencyProperty.Register("TrayVisibility", typeof(Visibility), typeof(UnplacedElementDrawer), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)HandleTrayVisibilityChanged));

	public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(UnplacedElementDrawer), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleItemTemplateChanged));

	public static readonly DependencyProperty PinStateProperty = DependencyProperty.Register("PinState", typeof(PinnedState), typeof(UnplacedElementDrawer), new PropertyMetadata((object)PinnedState.Pinned, (PropertyChangedCallback)HandlePinStateChanged));

	private FrameworkElement _selectedItem;

	private Brush _selectedHighlight = (Brush)(object)Brushes.Transparent;

	private Brush _selectedBackground = (Brush)(object)Brushes.Transparent;

	private readonly DispatcherTimer _timer;

	private bool _mouseOver;

	private bool _registeredHandlers;

	internal static readonly Brush MouseOverBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)160, (byte)208, (byte)220));

	internal static readonly Brush SelectedBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)110, (byte)116, (byte)251));

	internal static readonly Brush SelectedBackground = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)237, (byte)247, (byte)250));














	private ImageSource UpArrow => (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Designer/Resources/arrowUp.png");

	private ImageSource DownArrow => (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Designer/Resources/arrowDown.png");

	private ImageSource PinnedImage => (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Designer/Resources/pinned_12x12.png");

	private ImageSource UnpinnedImage => (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Designer/Resources/unpinned_12x12.png");

	public FrameworkElement SelectedItem
	{
		get
		{
			return _selectedItem;
		}
		set
		{
			if (_selectedItem != value)
			{
				_selectedItem = value;
				NotifyPropertyChanged("SelectedItem");
			}
		}
	}

	public Visibility TrayVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(TrayVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TrayVisibilityProperty, (object)value);
		}
	}

	public DataTemplate ItemTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ItemTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemTemplateProperty, (object)value);
		}
	}

	public PinnedState PinState
	{
		get
		{
			return (PinnedState)((DependencyObject)this).GetValue(PinStateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PinStateProperty, (object)value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public UnplacedElementDrawer()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		InitializeComponent();
		((BindingHelper)((FrameworkElement)(object)this).FindResource("_root")).Value = this;
		_timer = new DispatcherTimer();
		_timer.Interval = TimeSpan.FromMilliseconds(300.0);
		_timer.Tick += HandleTimerTick;
		_expandImage.Source = UpArrow;
		((FrameworkElement)_items).SizeChanged += HandleItemsSizeChanged;
		((UIElement)this).MouseEnter += HandleMouseEnter;
		((UIElement)this).MouseLeave += HandleMouseLeave;
		((FrameworkElement)this).Loaded += UnplacedElementDrawer_Loaded;
		((FrameworkElement)this).Unloaded += UnplacedElementDrawer_Unloaded;
		PinStateChanged();
	}

	private void UnplacedElementDrawer_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (!_registeredHandlers)
		{
			_registeredHandlers = true;
			DocumentEditControl.AddNewObjectAddedHandler((DependencyObject)(object)UIHelpers.RootVisual, HandlePlacementToolRelease);
			UIHelpers.RootVisual.AddHandler(UIElement.KeyDownEvent, (Delegate)new KeyEventHandler(HandleKeyDown), true);
		}
	}

	private void UnplacedElementDrawer_Unloaded(object sender, RoutedEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		if (_registeredHandlers)
		{
			_registeredHandlers = false;
			DocumentEditControl.RemoveNewObjectAddedHandler((DependencyObject)(object)UIHelpers.RootVisual, HandlePlacementToolRelease);
			if (UIHelpers.RootVisual != null)
			{
				UIHelpers.RootVisual.RemoveHandler(UIElement.KeyDownEvent, (Delegate)new KeyEventHandler(HandleKeyDown));
			}
		}
	}

	private void HandleKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		Key key = e.Key;
		if ((int)key == 8)
		{
			SelectedItem = null;
		}
	}

	private void HandlePlacementToolRelease(object sender, RoutedEventArgs e)
	{
		SelectedItem = null;
	}

	private void HandleTimerTick(object sender, EventArgs e)
	{
		if (PinState == PinnedState.Collapsed && _mouseOver)
		{
			PinState = PinnedState.Expanded;
		}
		else if (PinState == PinnedState.Expanded && !_mouseOver)
		{
			PinState = PinnedState.Collapsed;
		}
		UpdatePinColumnVisibility();
		_timer.Stop();
	}

	private void HandleMouseEnter(object sender, MouseEventArgs e)
	{
		_timer.Stop();
		_timer.Start();
		_mouseOver = true;
	}

	private void HandleMouseLeave(object sender, MouseEventArgs e)
	{
		_timer.Stop();
		_timer.Start();
		_mouseOver = false;
	}

	public static void HandleItemTemplateChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		UnplacedElementDrawer unplacedElementDrawer = (UnplacedElementDrawer)sender;
		unplacedElementDrawer.ItemTemplateChanged();
	}

	public static void HandleTrayVisibilityChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		UnplacedElementDrawer unplacedElementDrawer = (UnplacedElementDrawer)sender;
		unplacedElementDrawer.TrayVisibilityChanged();
	}

	public static void HandlePinStateChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		if (sender is UnplacedElementDrawer unplacedElementDrawer)
		{
			unplacedElementDrawer.PinStateChanged();
		}
	}

	public void ShowUnplacedItem(DataItem item)
	{
		TrayVisibility = (Visibility)0;
		((UIElement)this).UpdateLayout();
		DependencyObject val = _items.ItemContainerGenerator.ContainerFromItem((object)item);
		FrameworkElement element = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
		if (element == null)
		{
			return;
		}
		ScrollViewer scrollHost = _items.GetScrollHost();
		if (scrollHost != null)
		{
			scrollHost.ScrollIntoView(element);
			((UIElement)this).UpdateLayout();
		}
		FrameworkElement selectedItem = null;
		if (VisualTreeHelper.GetChildrenCount((DependencyObject)(object)element) > 0)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)element, 0);
			selectedItem = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			DesignerNodeHelpers.FlashFrameworkElement(element, () =>
			{
				SelectedItem = selectedItem;
			});
		}));
	}

	private void ItemTemplateChanged()
	{
		_items.ItemTemplate = ItemTemplate;
	}

	private void TrayVisibilityChanged()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		NotifyPropertyChanged("TrayVisibility");
		if ((int)TrayVisibility == 0)
		{
			_expandImage.Source = UpArrow;
		}
		else
		{
			_expandImage.Source = DownArrow;
		}
	}

	private void PinStateChanged()
	{
		NotifyPropertyChanged("PinState");
		UpdatePinButtonContent();
		UpdatePinColumnVisibility();
	}

	private void UpdatePinButtonContent()
	{
		if (PinState == PinnedState.Expanded)
		{
			_pinImage.Source = UnpinnedImage;
		}
		else
		{
			_pinImage.Source = PinnedImage;
		}
	}

	private void UpdatePinColumnVisibility()
	{
		bool flag = ((FrameworkElement)_items).ActualHeight > 0.0 && PinState != PinnedState.Collapsed && _mouseOver;
		((UIElement)_pinColumn).Visibility = (!flag ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)_itemsAreaBackground).Visibility = (!flag ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)_overshoot).Visibility = (!flag ? Visibility.Collapsed : Visibility.Visible);
		_itemsScrollView.VerticalScrollBarVisibility = (ScrollBarVisibility)(flag ? 1 : 2);
		UpdateOverflowText();
	}

	private void HandleItemsSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateOverflowText();
	}

	private void UpdateOverflowText()
	{
		if (((FrameworkElement)_itemsScrollView).ActualHeight == 200.0 && !_mouseOver)
		{
			((UIElement)_overflowText).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_overflowText).Visibility = (Visibility)1;
		}
	}

	private void OnToggleTrayVisibility(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)TrayVisibility == 1)
		{
			TrayVisibility = (Visibility)0;
		}
		else
		{
			TrayVisibility = (Visibility)1;
		}
	}

	private void HandlePinClick(object sender, RoutedEventArgs e)
	{
		if (PinState == PinnedState.Pinned)
		{
			PinState = PinnedState.Collapsed;
		}
		else
		{
			PinState = PinnedState.Pinned;
		}
	}

	private void NotifyPropertyChanged(string property)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}

	[DebuggerNonUserCode]
	static UnplacedElementDrawer()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
	}
}
