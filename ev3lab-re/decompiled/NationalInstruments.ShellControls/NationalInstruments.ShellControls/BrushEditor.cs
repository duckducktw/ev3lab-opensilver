using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public partial class BrushEditor : UserControl
{
	private const int MaxColumns = 10;

	private LinearGradientBrush _gradientStopBrush;

	private Brush _refBrush;

	private Point _startPos;

	private Point _currentPos;

	private double _trashDistance;

	private readonly BrushDataModel _dataContext;

	public static readonly DependencyProperty BrushProperty = DependencyProperty.Register("Brush", typeof(Brush), typeof(BrushEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is BrushEditor brushEditor)
		{
			brushEditor.OnBrushChanged();
		}
	})));

	private NIThumb _draggingThumb;

	private UIElement _dragArea;

	private static Collection<RecentBrushInfo> _recentBrushInfos = new Collection<RecentBrushInfo>();

	private static ObservableCollection<Brush> _recentBrushes = new ObservableCollection<Brush>();

	public static readonly DependencyProperty GradientEditorVisibilityProperty = DependencyProperty.Register("GradientEditorVisibility", typeof(Visibility), typeof(BrushEditor), new PropertyMetadata((PropertyChangedCallback)OnGradientEditorVisibilityChanged));

	public static readonly DependencyProperty NullBrushEditorVisibilityProperty = DependencyProperty.Register("NullBrushEditorVisibility", typeof(Visibility), typeof(BrushEditor), new PropertyMetadata((PropertyChangedCallback)OnNullBrushEditorVisibilityChanged));

















	private ObservableCollection<GradientStopData> GradientStops => _dataContext.GradientStops;

	public Brush Brush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BrushProperty, (object)value);
		}
	}

	public static ObservableCollection<Brush> RecentBrushes => _recentBrushes;

	public Visibility GradientEditorVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(GradientEditorVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(GradientEditorVisibilityProperty, (object)value);
		}
	}

	public Visibility NullBrushEditorVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(NullBrushEditorVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(NullBrushEditorVisibilityProperty, (object)value);
		}
	}

	public BrushEditor()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		InitializeComponent();
		_dataContext = new BrushDataModel();
		InitDataContext();
		((FrameworkElement)LayoutRoot).DataContext = _dataContext;
		_brushTypeSelector.SelectionChanged += OnBrushTypeSelectionChanged;
		_gradientStopBrush = new LinearGradientBrush();
		_gradientStopBrush.StartPoint = new Point(0.0, 0.5);
		_gradientStopBrush.EndPoint = new Point(1.0, 0.5);
		((Control)GradientStopsDisplay).Background = (Brush)(object)_gradientStopBrush;
		((UIElement)LayoutRoot).KeyDown += OnLayoutRootKeyDown;
	}

	private void InitDataContext()
	{
		InitDefaultGradientStopInfo();
		InitDefaultRadialInfo();
		InitDefaultLinearInfo();
	}

	private void InitDefaultGradientStopInfo()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		GradientStopData gradientStopData = new GradientStopData();
		gradientStopData.Offset = 0.0;
		gradientStopData.Color = Colors.White;
		GradientStopData gradientStopData2 = new GradientStopData();
		gradientStopData2.Offset = 1.0;
		gradientStopData2.Color = Colors.Black;
		GradientStops.Add(gradientStopData);
		GradientStops.Add(gradientStopData2);
	}

	private void InitDefaultLinearInfo()
	{
		_dataContext.StartPointX = 0.5;
		_dataContext.StartPointY = 0.0;
		_dataContext.EndPointX = 0.5;
		_dataContext.EndPointY = 1.0;
	}

	private void InitDefaultRadialInfo()
	{
		_dataContext.CenterX = 0.5;
		_dataContext.CenterY = 0.5;
		_dataContext.GradientOriginX = 0.5;
		_dataContext.GradientOriginY = 0.5;
		_dataContext.RadiusX = 0.5;
		_dataContext.RadiusY = 0.5;
	}

	private void OnBrushTypeSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 0 && e.AddedItems[0] is TabItem objA)
		{
			if (object.ReferenceEquals(objA, _solidBrushItem))
			{
				OnSelectedSolidColor();
			}
			else if (object.ReferenceEquals(objA, _gradientBrushItem))
			{
				OnSelectedGradient();
			}
			else
			{
				OnSelectedNull();
			}
		}
	}

	private void OnSelectedNull()
	{
		if (Brush != null)
		{
			Brush = null;
		}
	}

	private void OnSelectedSolidColor()
	{
		if (!(Brush is SolidColorBrush))
		{
			Brush = _dataContext.Instance(BrushType.SolidColorBrush);
		}
	}

	private void OnSelectedGradient()
	{
		if (!(Brush is GradientBrush))
		{
			if (((ToggleButton)_linearGradientRadio).IsChecked.Value)
			{
				CreateLinearGradientBrush();
			}
			else
			{
				CreateRadialGradientBrush();
			}
		}
	}

	private void CreateLinearGradientBrush()
	{
		Brush = _dataContext.Instance(BrushType.LinearGradientBrush);
	}

	private void CreateRadialGradientBrush()
	{
		Brush = _dataContext.Instance(BrushType.RadialGradientBrush);
	}

	private void OnLinearRadioChecked(object sender, RoutedEventArgs e)
	{
		if (Brush is RadialGradientBrush)
		{
			CreateLinearGradientBrush();
		}
	}

	private void OnRadialRadioChecked(object sender, RoutedEventArgs e)
	{
		if (Brush is LinearGradientBrush)
		{
			CreateRadialGradientBrush();
		}
	}

	private void OnDataModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (sender is BrushDataModel brushDataModel)
		{
			BrushType brushType = CurrentBrushType();
			if (brushType != BrushType.None)
			{
				_refBrush = brushDataModel.Instance(brushType);
			}
			else
			{
				_refBrush = null;
			}
			Brush = _refBrush;
		}
	}

	private BrushType CurrentBrushType()
	{
		if (object.ReferenceEquals(_brushTypeSelector.SelectedItem, _solidBrushItem))
		{
			return BrushType.SolidColorBrush;
		}
		if (object.ReferenceEquals(_brushTypeSelector.SelectedItem, _gradientBrushItem))
		{
			if (!((ToggleButton)_radialGradientRadio).IsChecked.Value)
			{
				return BrushType.LinearGradientBrush;
			}
			return BrushType.RadialGradientBrush;
		}
		return BrushType.None;
	}

	private void SetBrushTypeSelection()
	{
		if (Brush is SolidColorBrush)
		{
			_brushTypeSelector.SelectedItem = _solidBrushItem;
			SetColorPickerDataContext(_dataContext);
		}
		else if (Brush is GradientBrush)
		{
			if (Brush is RadialGradientBrush)
			{
				((ToggleButton)_radialGradientRadio).IsChecked = true;
				((UIElement)_linearBrushParams).Visibility = (Visibility)1;
				((UIElement)_radialBrushParams).Visibility = (Visibility)0;
			}
			else
			{
				((ToggleButton)_linearGradientRadio).IsChecked = true;
				((UIElement)_linearBrushParams).Visibility = (Visibility)0;
				((UIElement)_radialBrushParams).Visibility = (Visibility)1;
			}
			_brushTypeSelector.SelectedItem = _gradientBrushItem;
			InitGradientBackgroundBrush();
			UpdateGradientStopsDisplaySelection();
		}
		else
		{
			_brushTypeSelector.SelectedItem = _nullBrushItem;
		}
	}

	private void SetColorPickerDataContext(object dataContext)
	{
		((FrameworkElement)_solidBrushColorPicker).DataContext = dataContext;
		((FrameworkElement)_gradientColorPicker).DataContext = dataContext;
	}

	private void OnBrushChanged()
	{
		if (!object.ReferenceEquals(_refBrush, Brush))
		{
			UnregisterForDataModelChanges();
			_dataContext.Init(Brush);
			SetBrushTypeSelection();
			_refBrush = Brush;
			RegisterForDataModelChanges();
		}
	}

	private void UnregisterForDataModelChanges()
	{
		if (GradientStops != null)
		{
			GradientStops.ForEach((GradientStopData p) =>
			{
				p.PropertyChanged -= OnGradientStopDataPropertyChanged;
			});
			GradientStops.CollectionChanged -= OnGradientStopsCollectionChanged;
		}
		if (_dataContext != null)
		{
			_dataContext.PropertyChanged -= OnDataModelPropertyChanged;
		}
	}

	private void RegisterForDataModelChanges()
	{
		if (_dataContext != null)
		{
			_dataContext.PropertyChanged += OnDataModelPropertyChanged;
		}
		if (GradientStops != null)
		{
			GradientStops.ForEach((GradientStopData p) =>
			{
				p.PropertyChanged += OnGradientStopDataPropertyChanged;
			});
			GradientStops.CollectionChanged += OnGradientStopsCollectionChanged;
		}
	}

	private void OnGradientStopsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (e.NewItems != null)
		{
			int num = 0;
			foreach (GradientStopData newItem in e.NewItems)
			{
				GradientStop val = new GradientStop();
				val.Offset = newItem.Offset;
				val.Color = newItem.Color;
				((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)_gradientStopBrush).GradientStops).Insert(e.NewStartingIndex + num, val);
				num++;
			}
		}
		if (e.OldItems != null)
		{
			for (int i = 0; i < e.OldItems.Count; i++)
			{
				((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)_gradientStopBrush).GradientStops).RemoveAt(e.OldStartingIndex);
			}
		}
	}

	private void InitGradientBackgroundBrush()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)_gradientStopBrush).GradientStops).Clear();
		foreach (GradientStopData gradientStop in GradientStops)
		{
			GradientStop val = new GradientStop();
			val.Offset = gradientStop.Offset;
			val.Color = gradientStop.Color;
			((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)_gradientStopBrush).GradientStops).Add(val);
		}
	}

	private void UpdateGradientStopsDisplaySelection()
	{
		Brush brush = Brush;
		GradientBrush val = (GradientBrush)(object)((brush is GradientBrush) ? brush : null);
		if (val != null && ((Selector)GradientStopsDisplay).SelectedIndex < 0 && ((PresentationFrameworkCollection<GradientStop>)(object)val.GradientStops).Count != 0)
		{
			((FrameworkElement)GradientStopsDisplay).LayoutUpdated += OnGradientStopLayoutUpdated;
		}
	}

	private void OnGradientStopLayoutUpdated(object sender, EventArgs e)
	{
		Brush brush = Brush;
		GradientBrush val = (GradientBrush)(object)((brush is GradientBrush) ? brush : null);
		if (val != null && ((PresentationFrameworkCollection<GradientStop>)(object)val.GradientStops).Count != 0)
		{
			object obj = GradientStops.FirstOrDefault();
			if (obj != null)
			{
				DependencyObject val2 = ((ItemsControl)GradientStopsDisplay).ItemContainerGenerator.ContainerFromItem(obj);
				if (val2 != null)
				{
					((Selector)GradientStopsDisplay).SelectedItem = obj;
					((FrameworkElement)GradientStopsDisplay).LayoutUpdated -= OnGradientStopLayoutUpdated;
				}
			}
		}
		else
		{
			((FrameworkElement)GradientStopsDisplay).LayoutUpdated -= OnGradientStopLayoutUpdated;
		}
	}

	private void OnGradientStopDataPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		InitGradientBackgroundBrush();
		BrushType brushType = CurrentBrushType();
		if (brushType == BrushType.LinearGradientBrush || brushType == BrushType.RadialGradientBrush)
		{
			_refBrush = _dataContext.Instance(brushType);
			Brush = _refBrush;
		}
	}

	private void DeleteGradientStop(GradientStopData gsd)
	{
		GradientStops.Remove(gsd);
		BrushType brushType = CurrentBrushType();
		if (brushType == BrushType.LinearGradientBrush || brushType == BrushType.RadialGradientBrush)
		{
			_refBrush = _dataContext.Instance(brushType);
			Brush = _refBrush;
		}
	}

	private void OnAddGradientStopClick(object sender, MouseButtonEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UIElement val = (UIElement)((sender is UIElement) ? sender : null);
		if (val != null)
		{
			Point position = ((MouseEventArgs)e).GetPosition(val);
			double x = position.X;
			Size renderSize = val.RenderSize;
			AddGradientStop(x / renderSize.Width);
			e.Handled = true;
		}
	}

	internal void AddGradientStop(double offset)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		GradientStopData gradientStopData = new GradientStopData();
		gradientStopData.Offset = offset;
		gradientStopData.Color = _gradientColorPicker.Color;
		GradientStops.Add(gradientStopData);
		gradientStopData.PropertyChanged += OnGradientStopDataPropertyChanged;
		BrushType brushType = CurrentBrushType();
		if (brushType == BrushType.LinearGradientBrush || brushType == BrushType.RadialGradientBrush)
		{
			_refBrush = _dataContext.Instance(brushType);
			Brush = _refBrush;
		}
	}

	private void OnGradientStopsDisplaySelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (Brush is GradientBrush)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				SetColorPickerDataContext(((Selector)GradientStopsDisplay).SelectedItem);
			}));
		}
	}

	private void InitThumbDragAdorner(FrameworkElement fe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Size renderSize = ((UIElement)fe).RenderSize;
		_trashDistance = renderSize.Height;
		ThumbCursor.Content = fe.DataContext;
		((UIElement)GradientStopAdornerLayer).Visibility = (Visibility)0;
		((UIElement)ThumbCursor).Visibility = (Visibility)1;
		((UIElement)TrashCursor).Visibility = (Visibility)1;
		_startPos = ((UIElement)fe).TransformToVisual((UIElement)(object)GradientStopAdornerLayer).Transform(new Point(0.0, 0.0));
		_currentPos = _startPos;
		((DependencyObject)ThumbCursor).SetValue(Canvas.LeftProperty, (object)_startPos.X);
		((DependencyObject)ThumbCursor).SetValue(Canvas.TopProperty, (object)_startPos.Y);
		((DependencyObject)TrashCursor).SetValue(Canvas.LeftProperty, (object)_startPos.X);
		((DependencyObject)TrashCursor).SetValue(Canvas.TopProperty, (object)_startPos.Y);
	}

	private void FinalizeThumbDragAdorner()
	{
		ThumbCursor.Content = null;
		((UIElement)GradientStopAdornerLayer).Visibility = (Visibility)1;
	}

	private void UpdateThumbDragAdorner(double xOffset, double yOffset)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ref Point currentPos = ref _currentPos;
		currentPos.X += xOffset;
		ref Point currentPos2 = ref _currentPos;
		currentPos2.Y += yOffset;
		double num = _currentPos.X;
		if (num < 0.0)
		{
			num = 0.0;
		}
		else
		{
			double num2 = num;
			Size renderSize = _dragArea.RenderSize;
			if (num2 > renderSize.Width)
			{
				Size renderSize2 = _dragArea.RenderSize;
				num = renderSize2.Width;
			}
		}
		((DependencyObject)ThumbCursor).SetValue(Canvas.LeftProperty, (object)num);
		((DependencyObject)TrashCursor).SetValue(Canvas.LeftProperty, (object)_currentPos.X);
		((DependencyObject)TrashCursor).SetValue(Canvas.TopProperty, (object)_currentPos.Y);
		if (Math.Abs(_startPos.Y - _currentPos.Y) > _trashDistance)
		{
			((UIElement)TrashCursor).Visibility = (Visibility)0;
			((UIElement)ThumbCursor).Visibility = (Visibility)1;
		}
		else
		{
			((UIElement)TrashCursor).Visibility = (Visibility)1;
			((UIElement)ThumbCursor).Visibility = (Visibility)0;
		}
	}

	private void OnThumbDragStarted(object sender, DragStartedEventArgs e)
	{
		if (sender is NIThumb nIThumb)
		{
			_draggingThumb = nIThumb;
			InitThumbDragAdorner((FrameworkElement)(object)nIThumb);
			((Selector)GradientStopsDisplay).SelectedItem = ((FrameworkElement)nIThumb).DataContext;
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if (_draggingThumb != null && _draggingThumb.IsDragging && (int)e.Key == 8)
		{
			_draggingThumb.CancelDrag();
			e.Handled = true;
		}
	}

	private void OnThumbContinueDrag(object sender, DragDeltaEventArgs e)
	{
		UpdateThumbDragAdorner(e.HorizontalChange, e.VerticalChange);
	}

	private void OnDragAreaLoaded(object sender, RoutedEventArgs e)
	{
		_dragArea = (UIElement)((sender is UIElement) ? sender : null);
	}

	private void OnThumbEndDrag(object sender, DragCompletedEventArgs e)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		_draggingThumb = null;
		FinalizeThumbDragAdorner();
		if (e.Canceled || !(sender is NIThumb nIThumb) || !(((FrameworkElement)nIThumb).DataContext is GradientStopData gradientStopData))
		{
			return;
		}
		if (Math.Abs(e.VerticalChange) > _trashDistance)
		{
			DeleteGradientStop(gradientStopData);
			return;
		}
		Size renderSize = _dragArea.RenderSize;
		if (renderSize.Width != 0.0)
		{
			double offset = gradientStopData.Offset;
			double horizontalChange = e.HorizontalChange;
			Size renderSize2 = _dragArea.RenderSize;
			double num = offset + horizontalChange / renderSize2.Width;
			if (num < 0.0)
			{
				num = 0.0;
			}
			else if (num > 1.0)
			{
				num = 1.0;
			}
			gradientStopData.Offset = num;
		}
	}

	private void OnLayoutRootKeyDown(object sender, KeyEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (Brush is GradientBrush && ((int)e.Key == 19 || (int)e.Key == 1) && ((Selector)GradientStopsDisplay).SelectedItem is GradientStopData gsd)
		{
			DeleteGradientStop(gsd);
			e.Handled = true;
		}
	}

	private void OnGradientStopsDisplayKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)e.Key == 19 || (int)e.Key == 1)
		{
			ListBox val = (ListBox)((sender is ListBox) ? sender : null);
			if (val != null && ((Selector)val).SelectedItem is GradientStopData gsd)
			{
				DeleteGradientStop(gsd);
			}
		}
	}

	public static void AddToRecentColors(FrameworkElement element, string propertyName, Brush brush)
	{
		RecentBrushInfo recentBrushInfo = new RecentBrushInfo();
		recentBrushInfo.Element = element;
		recentBrushInfo.PropertyName = propertyName;
		recentBrushInfo.Brush = brush;
		if (brush == null || RecentBrushes.Contains(recentBrushInfo.Brush))
		{
			return;
		}
		foreach (Brush recentBrush in RecentBrushes)
		{
			if (SameBrush(recentBrush, brush))
			{
				return;
			}
		}
		if (_recentBrushes.Count > 0)
		{
			RecentBrushInfo recentBrushInfo2 = _recentBrushInfos[_recentBrushInfos.Count - 1];
			if (recentBrushInfo2.Element == element && recentBrushInfo2.PropertyName == propertyName)
			{
				RecentBrushes[RecentBrushes.Count - 1] = recentBrushInfo.Brush;
				return;
			}
		}
		if (RecentBrushes.Count < 10)
		{
			RecentBrushes.Add(recentBrushInfo.Brush);
			_recentBrushInfos.Add(recentBrushInfo);
			return;
		}
		Brush[] array = new Brush[10];
		RecentBrushInfo[] array2 = new RecentBrushInfo[10];
		for (int i = 0; i < 9; i++)
		{
			array[i] = RecentBrushes[i + 1];
			array2[i] = _recentBrushInfos[i + 1];
		}
		array[9] = brush;
		array2[9] = new RecentBrushInfo();
		array2[9].Brush = brush;
		array2[9].Element = element;
		array2[9].PropertyName = propertyName;
		RecentBrushes.Clear();
		for (int j = 0; j < 10; j++)
		{
			RecentBrushes.Add(array[j]);
			_recentBrushInfos.Add(array2[j]);
		}
	}

	internal static bool SameBrush(Brush b1, Brush b2)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		if (object.ReferenceEquals(b1, b2))
		{
			return true;
		}
		SolidColorBrush val = (SolidColorBrush)(object)((b1 is SolidColorBrush) ? b1 : null);
		SolidColorBrush val2 = (SolidColorBrush)(object)((b2 is SolidColorBrush) ? b2 : null);
		if (val != null && val2 != null && val.Color == val2.Color)
		{
			return true;
		}
		LinearGradientBrush val3 = (LinearGradientBrush)(object)((b1 is LinearGradientBrush) ? b1 : null);
		LinearGradientBrush val4 = (LinearGradientBrush)(object)((b2 is LinearGradientBrush) ? b2 : null);
		if (val3 != null && val4 != null && val3.StartPoint == val4.StartPoint && val3.EndPoint == val4.EndPoint && ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val3).GradientStops).Count == ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val4).GradientStops).Count)
		{
			bool flag = true;
			for (int i = 0; i < ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val3).GradientStops).Count; i++)
			{
				GradientStop val5 = ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val3).GradientStops)[i];
				GradientStop val6 = ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val4).GradientStops)[i];
				if (val5.Color != val6.Color || val5.Offset != val6.Offset)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		RadialGradientBrush val7 = (RadialGradientBrush)(object)((b1 is RadialGradientBrush) ? b1 : null);
		RadialGradientBrush val8 = (RadialGradientBrush)(object)((b2 is RadialGradientBrush) ? b2 : null);
		if (val7 != null && val8 != null && val7.Center == val8.Center && val7.GradientOrigin == val8.GradientOrigin && val7.RadiusX == val8.RadiusX && val7.RadiusY == val8.RadiusY && ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val7).GradientStops).Count == ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val8).GradientStops).Count)
		{
			bool flag2 = true;
			for (int j = 0; j < ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val7).GradientStops).Count; j++)
			{
				GradientStop val9 = ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val7).GradientStops)[j];
				GradientStop val10 = ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val8).GradientStops)[j];
				if (val9.Color != val10.Color || val9.Offset != val10.Offset)
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				return true;
			}
		}
		return false;
	}

	private static void OnGradientEditorVisibilityChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (sender is BrushEditor brushEditor)
		{
			brushEditor._dataContext.GradientEditorVisibility = brushEditor.GradientEditorVisibility;
		}
	}

	private static void OnNullBrushEditorVisibilityChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (sender is BrushEditor brushEditor)
		{
			brushEditor._dataContext.NullBrushEditorVisibility = brushEditor.NullBrushEditorVisibility;
		}
	}

	[DebuggerNonUserCode]
	static BrushEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
