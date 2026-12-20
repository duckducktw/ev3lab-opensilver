using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using Divelements.SandRibbon;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;
using NationalInstruments.Core.Platform;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphCursorsStyleRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup, IAsyncTransactionCreator, IWeakEventListener
{
	private PropertyIdentifier _foregroundPropIdent = new PropertyIdentifier("Foreground");

	private PropertyIdentifier _backgroundPropIdent = new PropertyIdentifier("Background");

	private EditCursorDialog _dlg;

	private GraphModelElement _graphModel;

	private Brush _recentLabelForeground;

	private Brush _recentLabelBackground;

	private Brush _recentPointFillBrush;

	private Brush _recentLineColorBrush;

	private bool _initializing = true;

	private bool _newCursor = true;

	public static readonly DependencyProperty GraphCursorsViewModelProperty = DependencyProperty.Register("GraphCursorsViewModel", typeof(GraphCursorsViewModel), typeof(GraphCursorsStyleRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnGraphCursorsViewModelChanged));


















	public GraphCursorsViewModel GraphCursorsViewModel
	{
		get
		{
			return (GraphCursorsViewModel)((DependencyObject)this).GetValue(GraphCursorsViewModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GraphCursorsViewModelProperty, (object)value);
		}
	}

	public GraphModelElement GraphModel
	{
		get
		{
			return _graphModel;
		}
		set
		{
			if (_graphModel == value)
			{
				return;
			}
			if (_graphModel != null)
			{
				_graphModel.PropertyChanged -= GraphModel_PropertyChanged;
			}
			_graphModel = value;
			if (_graphModel != null)
			{
				_graphModel.PropertyChanged += GraphModel_PropertyChanged;
				if (_graphModel.SelectedCursor == null)
				{
					((Control)this).IsEnabled = false;
				}
				else
				{
					((Control)this).IsEnabled = true;
				}
			}
		}
	}

	public ITransactionManager TransactionManager
	{
		get
		{
			if (GraphModel != null)
			{
				return GraphModel.TransactionManager;
			}
			return null;
		}
	}

	public GraphCursorsStyleRibbonGroup(GraphModelElement graphModel, GraphCursorsViewModel graphCursorsVM)
	{
		GraphModel = graphModel;
		InitializeComponent();
		GraphCursorsViewModel = graphCursorsVM;
		ShowDialogLauncher = GraphModel.SelectedCursor != null;
		_labelForegroundColorPicker.Brush = (Brush)(object)Brushes.Black;
		_recentLabelForeground = _labelForegroundColorPicker.Brush;
		_recentLabelBackground = _labelBackgroundColorPicker.Brush;
		((Shape)_labelForegroundRect).Fill = _recentLabelForeground;
		_labelForegroundColorPicker.BrushPicked += LabelForegroundColorPicker_BrushPicked;
		((Shape)_labelBackgroundRect).Fill = _recentLabelBackground;
		_labelBackgroundColorPicker.BrushPicked += LabelBackgroundColorPicker_BrushPicked;
		_lineStrokeColorPicker.BrushPicked += LineStrokeColorPicker_BrushPicked;
		_pointFillColorPicker.BrushPicked += PointFillColorPicker_BrushPicked;
	}

	private void LineStrokeColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentLineColorBrush = _lineStrokeColorPicker.Brush;
		((Shape)_lineColorRect).Fill = _recentLineColorBrush;
	}

	private void PointFillColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentPointFillBrush = _pointFillColorPicker.Brush;
		((Shape)_pointFillRect).Fill = _recentPointFillBrush;
	}

	private void LabelForegroundColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentLabelForeground = _labelForegroundColorPicker.Brush;
		((Shape)_labelForegroundRect).Fill = _recentLabelForeground;
	}

	private void LabelBackgroundColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentLabelBackground = _labelBackgroundColorPicker.Brush;
		((Shape)_labelBackgroundRect).Fill = _recentLabelBackground;
	}

	private void RecentLineColor_Activate(object sender, ActivateEventArgs e)
	{
		if (GraphCursorsViewModel.SelectedItem is CursorViewModel cursorViewModel)
		{
			cursorViewModel.CrosshairBrush = _recentLineColorBrush;
		}
	}

	private void RecentPointFill_Activate(object sender, ActivateEventArgs e)
	{
		if (GraphCursorsViewModel.SelectedItem is CursorViewModel cursorViewModel)
		{
			cursorViewModel.TargetBrush = _recentPointFillBrush;
		}
	}

	private void RecentLabelForeground_Activate(object sender, ActivateEventArgs e)
	{
		if (GraphCursorsViewModel.SelectedItem is CursorViewModel cursorViewModel)
		{
			cursorViewModel.Foreground = _recentLabelForeground;
		}
	}

	private void RecentLabelBackground_Activate(object sender, ActivateEventArgs e)
	{
		if (GraphCursorsViewModel.SelectedItem is CursorViewModel cursorViewModel)
		{
			cursorViewModel.Background = _recentLabelBackground;
		}
	}

	private void InitializePointSizeSelector()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (GraphCursorsViewModel.SelectedItem != null)
		{
			Size targetSize = ((CursorViewModel)GraphCursorsViewModel.SelectedItem).TargetSize;
			if (targetSize.Height == 4.0)
			{
				((Selector)_cursorPointSizeSelector).SelectedIndex = 0;
			}
			else if (targetSize.Height == 6.0)
			{
				((Selector)_cursorPointSizeSelector).SelectedIndex = 1;
			}
			else if (targetSize.Height == 8.0)
			{
				((Selector)_cursorPointSizeSelector).SelectedIndex = 2;
			}
			else
			{
				((Selector)_cursorPointSizeSelector).SelectedIndex = 3;
			}
		}
	}

	private void InitializeLineWidthSelector()
	{
		if (GraphCursorsViewModel.SelectedItem != null)
		{
			double crosshairThickness = ((CursorViewModel)GraphCursorsViewModel.SelectedItem).CrosshairThickness;
			if (crosshairThickness == 1.0)
			{
				((Selector)_cursorLineWidthSelector).SelectedIndex = 0;
			}
			else if (crosshairThickness == 2.0)
			{
				((Selector)_cursorLineWidthSelector).SelectedIndex = 1;
			}
			else if (crosshairThickness == 4.0)
			{
				((Selector)_cursorLineWidthSelector).SelectedIndex = 2;
			}
			else if (crosshairThickness == 6.0)
			{
				((Selector)_cursorLineWidthSelector).SelectedIndex = 3;
			}
		}
	}

	private void PointSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (GraphCursorsViewModel.SelectedItem != null)
		{
			CursorViewModel cursorViewModel = GraphCursorsViewModel.SelectedItem as CursorViewModel;
			if (!_initializing)
			{
				cursorViewModel.TargetSize = (Size)((Selector)_cursorPointSizeSelector).SelectedItem;
			}
		}
	}

	private void LineWidth_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (GraphCursorsViewModel.SelectedItem != null)
		{
			CursorViewModel cursorViewModel = GraphCursorsViewModel.SelectedItem as CursorViewModel;
			if (!_initializing)
			{
				cursorViewModel.CrosshairThickness = (double)((Selector)_cursorLineWidthSelector).SelectedItem;
			}
		}
	}

	private void InitializeLineStyleSelector()
	{
		if (GraphCursorsViewModel.SelectedItem == null)
		{
			return;
		}
		CursorViewModel cursorViewModel = GraphCursorsViewModel.SelectedItem as CursorViewModel;
		DoubleCollection rendererDashes = cursorViewModel.CrosshairDashArray;
		if (object.ReferenceEquals(rendererDashes, null))
		{
			((Selector)_cursorLineStyleSelector).SelectedItem = ((IEnumerable)((ItemsControl)_cursorLineStyleSelector).Items).Cast<Line>().FirstOrDefault((Line l) => object.ReferenceEquals(((Shape)l).StrokeDashArray, null) || ((PresentationFrameworkCollection<double>)(object)((Shape)l).StrokeDashArray).Count == 0);
			return;
		}
		Line val = (from Line l in (IEnumerable)((ItemsControl)_cursorLineStyleSelector).Items
			where !object.ReferenceEquals(((Shape)l).StrokeDashArray, null)
			select l).FirstOrDefault((Line l) => ((IEnumerable<double>)((Shape)l).StrokeDashArray).SequenceEqual((IEnumerable<double>)rendererDashes));
		if (!object.ReferenceEquals(val, null))
		{
			((Selector)_cursorLineStyleSelector).SelectedItem = val;
		}
	}

	private void LineStyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (GraphCursorsViewModel.SelectedItem != null)
		{
			CursorViewModel cursorViewModel = GraphCursorsViewModel.SelectedItem as CursorViewModel;
			object? obj = e.AddedItems[0];
			Line val = (Line)((obj is Line) ? obj : null);
			if (!_initializing)
			{
				cursorViewModel.CrosshairDashArray = ((Shape)val).StrokeDashArray;
			}
		}
	}

	private static void OnGraphCursorsViewModelChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		GraphCursorsStyleRibbonGroup graphCursorsStyleRibbonGroup = sender as GraphCursorsStyleRibbonGroup;
		graphCursorsStyleRibbonGroup._initializing = true;
		((FrameworkElement)graphCursorsStyleRibbonGroup).DataContext = graphCursorsStyleRibbonGroup.GraphCursorsViewModel;
		GraphCursorsViewModel graphCursorsViewModel = args.OldValue as GraphCursorsViewModel;
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(graphCursorsStyleRibbonGroup.GraphCursorsViewModel.Collection, graphCursorsStyleRibbonGroup);
		if (graphCursorsViewModel != null)
		{
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(graphCursorsViewModel.Collection, graphCursorsStyleRibbonGroup);
			foreach (CursorViewModel item in graphCursorsViewModel.Collection)
			{
				PropertyChangedEventManager.RemoveListener(item, graphCursorsStyleRibbonGroup, string.Empty);
			}
		}
		foreach (CursorViewModel item2 in graphCursorsStyleRibbonGroup.GraphCursorsViewModel.Collection)
		{
			PropertyChangedEventManager.AddListener(item2, graphCursorsStyleRibbonGroup, string.Empty);
		}
		graphCursorsStyleRibbonGroup.InitializeLineStyleSelector();
		graphCursorsStyleRibbonGroup.InitializePointSizeSelector();
		graphCursorsStyleRibbonGroup.InitializeLineWidthSelector();
		graphCursorsStyleRibbonGroup._initializing = false;
	}

	private void GraphModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (GraphModel != null && GraphModel.SelectedCursor != null)
		{
			ShowDialogLauncher = true;
			((Control)this).IsEnabled = true;
			CursorViewModel cursorViewModel = GraphCursorsViewModel.SelectedItem as CursorViewModel;
			if (_newCursor && cursorViewModel != null)
			{
				PropertyChangedEventManager.RemoveListener(cursorViewModel, this, string.Empty);
				PropertyChangedEventManager.AddListener(cursorViewModel, this, string.Empty);
				_newCursor = false;
			}
			_initializing = true;
			InitializeLineStyleSelector();
			InitializePointSizeSelector();
			InitializeLineWidthSelector();
			_initializing = false;
		}
		else
		{
			((Control)this).IsEnabled = false;
			ShowDialogLauncher = false;
		}
	}

	private void RibbonGroupLaunchDialog(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (GraphModel != null)
		{
			_ = (FrameworkElement)sender;
			_dlg = new EditCursorDialog(GraphModel.SelectedCursor);
			_dlg.ShowModal((DependencyObject)(object)this, CursorsDialogCloseHandler, null);
		}
	}

	private void CursorsDialogCloseHandler(BaseWindow who, object userState)
	{
		if (!_dlg.DialogOK)
		{
			CompleteTransaction(cancel: true);
		}
		else
		{
			CompleteTransaction(cancel: false);
		}
	}

	public void CompleteTransaction(bool cancel)
	{
		ITransactionManager transactionManager = TransactionManager;
		if (transactionManager.ActiveTransactionOwner == this)
		{
			transactionManager.EndAsyncTransaction(this, cancel);
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			_initializing = true;
			switch (e2.PropertyName)
			{
			case "TargetSize":
				InitializePointSizeSelector();
				break;
			case "LineStyle":
				InitializeLineStyleSelector();
				break;
			case "LineWidth":
				InitializeLineWidthSelector();
				break;
			}
			_initializing = false;
			result = true;
		}
		else if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			NotifyCollectionChangedEventArgs e3 = (NotifyCollectionChangedEventArgs)e;
			if (e3.Action == NotifyCollectionChangedAction.Add)
			{
				_newCursor = true;
			}
		}
		return result;
	}

	[DebuggerNonUserCode]
	static GraphCursorsStyleRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
