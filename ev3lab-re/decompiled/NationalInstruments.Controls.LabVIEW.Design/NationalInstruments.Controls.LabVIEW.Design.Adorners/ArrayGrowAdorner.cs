using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class ArrayGrowAdorner : Adorner, IDesignerToolAdorner, ISoftSelectionAdorder, IWeakEventListener
{
	private const double GrabHandleSize = 10.0;

	private static readonly PropertyIdentifier _visibleColumnsIdentifer = new PropertyIdentifier("VisibleColumns");

	private static readonly PropertyIdentifier _visibleRowsIdentifer = new PropertyIdentifier("VisibleRows");

	private static readonly PropertyIdentifier _orientationIdentifier = new PropertyIdentifier("Orientation");

	private readonly VisualCollection _visualCollection;

	private ArrayPanel _arrayPanel;

	private ArrayViewerProxy _arrayModel;

	private Point _startDragPoint;

	private Point _lastDragPoint;

	private double _lastDragWidth;

	private double _lastDragHeight;

	private double _lastPanelWidth;

	private double _lastPanelHeight;

	private Size _arrayPanelCellSize;

	private IActiveTransaction _activeTransaction;

	public static readonly DependencyProperty ThumbPlacementProperty = DependencyProperty.RegisterAttached("ThumbPlacement", typeof(ThumbPlacement), typeof(ArrayGrowAdorner), (PropertyMetadata)null);

	protected override int VisualChildrenCount => _visualCollection.Count;

	private ArrayViewer AdornedArray => AdornedElement as ArrayViewer;

	public ArrayGrowAdorner(ArrayViewer adornedElement)
		: base((UIElement)(object)adornedElement)
	{
		_visualCollection = new VisualCollection((UIElement)(object)this);
		_arrayPanel = VisualTreeWalker.FindVisualChild<ArrayPanel>((DependencyObject)(object)AdornedArray);
		ComputeCellSize();
		_arrayModel = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)AdornedArray) as ArrayViewerProxy;
		WeakEventManagerBase<FrameworkElement, SizeChangedEventManager>.AddListener((FrameworkElement)(object)AdornedArray, this);
		PropertyChangedEventManager.AddListener(_arrayModel, this, string.Empty);
		if ((bool)((DependencyObject)adornedElement).GetValue(DesignerNodeProperties.UseAdornerThumbsProperty))
		{
			InitGrabHandles();
			ShowHideGrabHandles();
		}
	}

	public static ThumbPlacement GetThumbPlacement(DependencyObject obj)
	{
		return (ThumbPlacement)obj.GetValue(ThumbPlacementProperty);
	}

	public static void SetThumbPlacement(DependencyObject obj, ThumbPlacement value)
	{
		obj.SetValue(ThumbPlacementProperty, (object)value);
	}

	internal void EndDrag(bool commit, ThumbPlacement placement, Point currentPosition)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (commit)
		{
			UpdateFromDrag(placement, currentPosition);
			((UIElement)AdornedArray).UpdateLayout();
			int actualColumns = AdornedArray.ActualColumns;
			int actualRows = AdornedArray.ActualRows;
			Orientation orientation = AdornedArray.Orientation;
			using (IActiveTransaction activeTransaction = _arrayModel.TransactionManager.BeginTransaction("final array drag grow", TransactionPurpose.User))
			{
				_arrayModel.SetValueProperty(_visibleColumnsIdentifer, actualColumns);
				_arrayModel.SetValueProperty(_visibleRowsIdentifer, actualRows);
				_arrayModel.SetValueProperty(PropertyIdentifier.Width, double.NaN);
				_arrayModel.SetValueProperty(PropertyIdentifier.Height, double.NaN);
				_arrayModel.SetValueProperty(_orientationIdentifier, orientation);
				activeTransaction.Commit();
			}
			_activeTransaction.Commit();
		}
		else
		{
			_activeTransaction.Cancel();
		}
		_activeTransaction = null;
	}

	internal void UpdateFromDrag(ThumbPlacement placement, Point currentPosition)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		using IActiveTransaction activeTransaction = _arrayModel.TransactionManager.BeginTransaction("one size, move of array", TransactionPurpose.User);
		Point val = SizeDeltaFromDragChanges(placement, currentPosition.X - _lastDragPoint.X, currentPosition.Y - _lastDragPoint.Y);
		Point positionDelta = PositionDeltaFromDragChanges(placement, currentPosition.X - _lastDragPoint.X, currentPosition.Y - _lastDragPoint.Y);
		_lastDragWidth += val.X;
		_lastDragHeight += val.Y;
		_lastPanelWidth += val.X;
		_lastPanelHeight += val.Y;
		double num = Math.Min(0.0, _lastPanelWidth - _arrayPanelCellSize.Width);
		double num2 = Math.Min(0.0, _lastPanelHeight - _arrayPanelCellSize.Height);
		double proposed = _lastDragWidth - num;
		double proposed2 = _lastDragHeight - num2;
		proposed = MathUtilities.Pin(proposed, ((FrameworkElement)AdornedArray).MinWidth, ((FrameworkElement)AdornedArray).MaxWidth);
		proposed2 = MathUtilities.Pin(proposed2, ((FrameworkElement)AdornedArray).MinHeight, ((FrameworkElement)AdornedArray).MaxHeight);
		_arrayModel.SetValueProperty(PropertyIdentifier.Width, proposed);
		_arrayModel.SetValueProperty(PropertyIdentifier.Height, proposed2);
		PossiblyChangeOrientation(placement);
		MoveArray(positionDelta);
		_lastDragPoint = currentPosition;
		activeTransaction.Commit();
	}

	internal void InitializeDrag(Point initialPosition)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (_activeTransaction != null)
		{
			_activeTransaction.Cancel();
		}
		_activeTransaction = _arrayModel.TransactionManager.BeginTransaction("array drag growing", TransactionPurpose.User);
		_lastDragPoint = (_startDragPoint = initialPosition);
		_lastDragWidth = ((FrameworkElement)AdornedArray).ActualWidth;
		_lastDragHeight = ((FrameworkElement)AdornedArray).ActualHeight;
		_lastPanelWidth = ((FrameworkElement)_arrayPanel).ActualWidth;
		_lastPanelHeight = ((FrameworkElement)_arrayPanel).ActualHeight;
		using IActiveTransaction activeTransaction = _arrayModel.TransactionManager.BeginTransaction("drag grow setup", TransactionPurpose.User);
		_arrayModel.SetValueProperty(PropertyIdentifier.Width, _lastDragWidth);
		_arrayModel.SetValueProperty(PropertyIdentifier.Height, _lastDragHeight);
		_arrayModel.SetValueProperty(_visibleColumnsIdentifer, 0);
		_arrayModel.SetValueProperty(_visibleRowsIdentifer, 0);
		activeTransaction.Commit();
	}

	private void OnArraySizeChanged(object sender, SizeChangedEventArgs e)
	{
		ShowHideGrabHandles();
	}

	private void ComputeCellSize()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		_arrayPanelCellSize = default;
		if (AdornedArray.ElementTemplate != null)
		{
			DependencyObject val = AdornedArray.ElementTemplate.LoadContent();
			UIElement val2 = (UIElement)(object)((val is UIElement) ? val : null);
			if (val2 != null)
			{
				Size val3 = new Size(AdornedArray.CellWidth, AdornedArray.CellHeight);
				val2.Measure(val3);
				_arrayPanelCellSize = val2.DesiredSize;
			}
		}
	}

	private void CreateGrabHandle(ThumbPlacement placement, System.Windows.Input.Cursor cursor)
	{
		UIElement val = CreateThumb(cursor);
		_visualCollection.Add(val);
		SetThumbPlacement((DependencyObject)(object)val, placement);
	}

	private void InitGrabHandles()
	{
		CreateGrabHandle(ThumbPlacement.NorthEast, Cursors.SizeNESW);
		CreateGrabHandle(ThumbPlacement.SouthEast, Cursors.SizeNWSE);
		CreateGrabHandle(ThumbPlacement.SouthWest, Cursors.SizeNESW);
		CreateGrabHandle(ThumbPlacement.NorthWest, Cursors.SizeNWSE);
		CreateGrabHandle(ThumbPlacement.West, Cursors.SizeWE);
		CreateGrabHandle(ThumbPlacement.East, Cursors.SizeWE);
		CreateGrabHandle(ThumbPlacement.North, Cursors.SizeNS);
		CreateGrabHandle(ThumbPlacement.South, Cursors.SizeNS);
	}

	private void ShowHideGrabHandles()
	{
		_visualCollection.Cast<UIElement>().ForEach((UIElement element) =>
		{
			element.Visibility = (Visibility)1;
		});
		foreach (UIElement item in _visualCollection)
		{
			ThumbPlacement thumbPlacement = GetThumbPlacement((DependencyObject)(object)item);
			if (AdornedArray.ArrayRank > 1)
			{
				switch (thumbPlacement)
				{
				case ThumbPlacement.NorthEast:
				case ThumbPlacement.SouthEast:
				case ThumbPlacement.SouthWest:
				case ThumbPlacement.NorthWest:
					item.Visibility = (Visibility)0;
					break;
				}
			}
			else if (AdornedArray.ActualRows > 1)
			{
				ThumbPlacement thumbPlacement2 = thumbPlacement;
				if (thumbPlacement2 == ThumbPlacement.North || thumbPlacement2 == ThumbPlacement.South)
				{
					item.Visibility = (Visibility)0;
				}
			}
			else if (AdornedArray.ActualColumns > 1)
			{
				ThumbPlacement thumbPlacement3 = thumbPlacement;
				if (thumbPlacement3 == ThumbPlacement.East || thumbPlacement3 == ThumbPlacement.West)
				{
					item.Visibility = (Visibility)0;
				}
			}
			else
			{
				switch (thumbPlacement)
				{
				case ThumbPlacement.North:
				case ThumbPlacement.East:
				case ThumbPlacement.South:
				case ThumbPlacement.West:
					item.Visibility = (Visibility)0;
					break;
				}
			}
		}
	}

	public void UpdateToHardSelection()
	{
		_visualCollection.Cast<MoveThumb>().ForEach((MoveThumb thumb) =>
		{
			thumb.HardSelected = true;
		});
	}

	private UIElement CreateThumb(System.Windows.Input.Cursor cursor)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		MoveThumb moveThumb = new MoveThumb();
		moveThumb.DragStarted += OnThumbDragStarted;
		moveThumb.DragDelta += OnThumbDragDelta;
		moveThumb.DragCompleted += OnThumbDragCompleted;
		((FrameworkElement)moveThumb).Cursor = cursor;
		return (UIElement)(object)moveThumb;
	}

	private void OnThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		MoveThumb obj = sender as MoveThumb;
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		UIPosition position = new UIPosition((FrameworkElement)(object)parentPanel);
		Point asModelPosition = position.GetAsModelPosition((FrameworkElement)(object)parentPanel);
		EndDrag(!e.Canceled, GetThumbPlacement((DependencyObject)(object)obj), asModelPosition);
	}

	private void PossiblyChangeOrientation(ThumbPlacement placement)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Orientation val = (Orientation)_arrayModel.GetValueProperty(_orientationIdentifier);
		if (AdornedArray.ArrayRank == 1)
		{
			if ((placement == ThumbPlacement.North || placement == ThumbPlacement.South) && (int)val == 1)
			{
				_arrayModel.SetValueProperty(_orientationIdentifier, (object)(Orientation)0);
			}
			else if ((placement == ThumbPlacement.East || placement == ThumbPlacement.West) && (int)val == 0)
			{
				_arrayModel.SetValueProperty(_orientationIdentifier, (object)(Orientation)1);
			}
		}
	}

	private void HandleDragMove(MoveThumb thumb)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		UIPosition position = new UIPosition((FrameworkElement)(object)parentPanel);
		Point asModelPosition = position.GetAsModelPosition((FrameworkElement)(object)parentPanel);
		UpdateFromDrag(GetThumbPlacement((DependencyObject)(object)thumb), asModelPosition);
	}

	private void OnThumbDragDelta(object sender, DragDeltaEventArgs e)
	{
		MoveThumb thumb = sender as MoveThumb;
		HandleDragMove(thumb);
	}

	private void MoveArray(Point positionDelta)
	{
		_arrayModel.Left += positionDelta.X;
		_arrayModel.Top += positionDelta.Y;
	}

	private Point PositionDeltaFromDragChanges(ThumbPlacement placement, double horizontal, double vertical)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		switch (placement)
		{
		case ThumbPlacement.NorthWest:
			return new Point(horizontal, vertical);
		case ThumbPlacement.North:
		case ThumbPlacement.NorthEast:
			return new Point(0.0, vertical);
		case ThumbPlacement.SouthWest:
		case ThumbPlacement.West:
			return new Point(horizontal, 0.0);
		default:
			return new Point(0.0, 0.0);
		}
	}

	private Point SizeDeltaFromDragChanges(ThumbPlacement placement, double horizontal, double vertical)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		return placement switch
		{
			ThumbPlacement.North => new Point(0.0, 0.0 - vertical), 
			ThumbPlacement.South => new Point(0.0, vertical), 
			ThumbPlacement.West => new Point(0.0 - horizontal, 0.0), 
			ThumbPlacement.East => new Point(horizontal, 0.0), 
			ThumbPlacement.NorthWest => new Point(0.0 - horizontal, 0.0 - vertical), 
			ThumbPlacement.SouthWest => new Point(0.0 - horizontal, vertical), 
			ThumbPlacement.NorthEast => new Point(horizontal, 0.0 - vertical), 
			ThumbPlacement.SouthEast => new Point(horizontal, vertical), 
			_ => new Point(0.0, 0.0), 
		};
	}

	private void OnThumbDragStarted(object sender, DragStartedEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		UIPosition position = new UIPosition((FrameworkElement)(object)parentPanel);
		Point asModelPosition = position.GetAsModelPosition((FrameworkElement)(object)parentPanel);
		InitializeDrag(asModelPosition);
	}

	public void Initialize(IDesignerTool tool)
	{
		tool.VerifyArgumentIsNotNull("tool");
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualCollection[index];
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (DesignerEditControl.GetDesigner((DependencyObject)(object)AdornedElement) != null)
		{
			UIHelpers.GetVisualRect(AdornedElement, (FrameworkElement)(object)this);
			GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
			foreach (UIElement item in _visualCollection)
			{
				Point val = PointFromThumbPlacement(GetThumbPlacement((DependencyObject)(object)item));
				Point val2 = adornerTransform.Transform(val);
				Rect val3 = new Rect(val2.X - 5.0, val2.Y - 5.0, 10.0, 10.0);
				item.Arrange(val3);
			}
		}
		return finalSize;
	}

	private Point PointFromThumbPlacement(ThumbPlacement placement)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		if (_arrayPanel != null && !((DependencyObject)(object)AdornedArray).IsAncestorOf((DependencyObject)(object)_arrayPanel))
		{
			_arrayPanel = VisualTreeWalker.FindVisualChild<ArrayPanel>((DependencyObject)(object)AdornedArray);
		}
		if (_arrayPanel == null)
		{
			return default;
		}
		GeneralTransform val = ((UIElement)(object)_arrayPanel).TransformToAncestor((UIElement)(object)AdornedArray);
		Point val2 = default;
		Point val3 = default;
		switch (placement)
		{
		case ThumbPlacement.North:
			val2 = new Point(((FrameworkElement)_arrayPanel).ActualWidth / 2.0, 0.0);
			val3 = new Point(0.0, 1.0);
			break;
		case ThumbPlacement.South:
			val2 = new Point(((FrameworkElement)_arrayPanel).ActualWidth / 2.0, ((FrameworkElement)_arrayPanel).ActualHeight);
			val3 = new Point(0.0, -1.0);
			break;
		case ThumbPlacement.SouthEast:
			val2 = new Point(((FrameworkElement)_arrayPanel).ActualWidth, ((FrameworkElement)_arrayPanel).ActualHeight);
			val3 = new Point(-1.0, -1.0);
			break;
		case ThumbPlacement.SouthWest:
			val2 = new Point(0.0, ((FrameworkElement)_arrayPanel).ActualHeight);
			val3 = new Point(1.0, -1.0);
			break;
		case ThumbPlacement.West:
			val2 = new Point(0.0, ((FrameworkElement)_arrayPanel).ActualHeight / 2.0);
			val3 = new Point(1.0, 0.0);
			break;
		case ThumbPlacement.East:
			val2 = new Point(((FrameworkElement)_arrayPanel).ActualWidth, ((FrameworkElement)_arrayPanel).ActualHeight / 2.0);
			val3 = new Point(-1.0, 0.0);
			break;
		case ThumbPlacement.NorthEast:
			val2 = new Point(((FrameworkElement)_arrayPanel).ActualWidth, 0.0);
			val3 = new Point(-1.0, 1.0);
			break;
		case ThumbPlacement.NorthWest:
			val2 = new Point(0.0, 0.0);
			val3 = new Point(1.0, 1.0);
			break;
		}
		Point val4 = new Point(val2.X - val3.X * 10.0 / 2.0, val2.Y - val3.Y * 10.0 / 2.0);
		return val.Transform(val4);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			OnArrayPropertyChanged(sender, (PropertyChangedEventArgs)e);
			return true;
		}
		if ((object)managerType == typeof(SizeChangedEventManager))
		{
			OnArraySizeChanged(sender, (SizeChangedEventArgs)e);
			return true;
		}
		return false;
	}

	private void OnArrayPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ArrayRank" || e.PropertyName == "VisibleColumns" || e.PropertyName == "VisibleRows")
		{
			Action action = ShowHideGrabHandles;
			((DependencyObject)this).Dispatcher.BeginInvoke(action);
		}
		else if (e.PropertyName == "ElementTemplate" || e.PropertyName == "CellWidth" || e.PropertyName == "CellHeight")
		{
			ComputeCellSize();
		}
	}
}
