using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class SelectionAdorner : Adorner, ISoftSelectionAdorder, IShowsSelectionAdorner, IWeakEventListener
{
	private abstract class SelectionInfo : IDisposable
	{
		private Rect _lastArrangeRect;

		private bool _softSelected = true;

		private bool _mouseOver;

		private bool _elementLoaded;

		public Rect LastArrangeRect
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _lastArrangeRect;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_lastArrangeRect = value;
			}
		}

		public bool SoftSelection
		{
			get
			{
				return _softSelected;
			}
			set
			{
				if (_softSelected != value)
				{
					_softSelected = value;
					OnSoftSelectedChanged();
				}
			}
		}

		public bool MouseOver
		{
			get
			{
				return _mouseOver;
			}
			set
			{
				if (_mouseOver != value)
				{
					_mouseOver = value;
					OnMouseOverChanged();
				}
			}
		}

		public FrameworkElement Element { get; set; }

		protected SelectionAdorner Owner { get; private set; }

		public abstract IEnumerable<FrameworkElement> Visuals { get; }

		public SelectionInfo(FrameworkElement element, SelectionAdorner owner)
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			Owner = owner;
			Element = element;
			Element.Loaded += OnElementLoaded;
			Element.Unloaded += OnElementUnloaded;
			_elementLoaded = true;
		}

		public virtual void Arrange(Size finalSize)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(Element, Owner.ElementForSelectedTransform);
			LastArrangeRect = visualBoundingRect;
		}

		public virtual void Invalidate()
		{
		}

		protected virtual void OnMouseOverChanged()
		{
		}

		protected virtual void OnSoftSelectedChanged()
		{
		}

		internal bool CheckForLayoutChanged()
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			DesignerEditControl designer = Owner.Tool.Designer;
			if (_elementLoaded && !Owner.Frozen && designer != null && designer.IsActivated)
			{
				try
				{
					Rect visualBoundingRectUnsafe = UIHelpers.GetVisualBoundingRectUnsafe(Element, Owner.ElementForSelectedTransform);
					if (visualBoundingRectUnsafe != LastArrangeRect && !(visualBoundingRectUnsafe == default(Rect)))
					{
						((UIElement)Owner).InvalidateArrange();
						return true;
					}
				}
				catch (ArgumentException)
				{
					OnElementUnloaded(null, null);
				}
				catch (InvalidOperationException)
				{
					OnElementUnloaded(null, null);
				}
			}
			return false;
		}

		private void OnElementLoaded(object sender, RoutedEventArgs e)
		{
			if (!_elementLoaded)
			{
				_elementLoaded = true;
			}
		}

		private void OnElementUnloaded(object sender, RoutedEventArgs e)
		{
			if (_elementLoaded)
			{
				_elementLoaded = false;
			}
		}

		public void Dispose()
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			Element.Loaded -= OnElementLoaded;
			Element.Unloaded -= OnElementUnloaded;
			GC.SuppressFinalize(this);
		}
	}

	private class StandardSelectionInfo : SelectionInfo
	{
		public Rectangle SelectionRect { get; set; }

		public Rectangle PaddingRect { get; set; }

		public override IEnumerable<FrameworkElement> Visuals => new FrameworkElement[2]
		{
			(FrameworkElement)PaddingRect,
			(FrameworkElement)SelectionRect
		};

		public StandardSelectionInfo(FrameworkElement element, SelectionAdorner owner)
			: base(element, owner)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			SelectionRect = new Rectangle();
			((Shape)SelectionRect).Fill = null;
			((UIElement)SelectionRect).IsHitTestVisible = true;
			PaddingRect = new Rectangle();
			((UIElement)PaddingRect).IsHitTestVisible = true;
			((Shape)PaddingRect).Fill = null;
			((Shape)PaddingRect).Stroke = (Brush)(object)Brushes.Transparent;
			SetStrokeStyle();
		}

		protected override void OnMouseOverChanged()
		{
			base.OnMouseOverChanged();
			SetStrokeStyle();
		}

		protected override void OnSoftSelectedChanged()
		{
			base.OnSoftSelectedChanged();
			SetStrokeStyle();
		}

		public override void Arrange(Size finalSize)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			base.Arrange(finalSize);
			Rect val = LastArrangeRect;
			if (!DesignerNodeHelpers.IsInvalidBoundingRect(val))
			{
				val = ConstrainToReasonableRect(val);
				((Shape)PaddingRect).StrokeThickness = GetSelectionPaddingThickness((DependencyObject)(object)Element);
				Thickness selectionMargin = GetSelectionMargin((DependencyObject)(object)Element);
				Thickness selectionPaddingMargin = GetSelectionPaddingMargin((DependencyObject)(object)Element);
				((FrameworkElement)PaddingRect).Width = val.Width + selectionPaddingMargin.Left + selectionPaddingMargin.Right;
				((FrameworkElement)PaddingRect).Height = val.Height + selectionPaddingMargin.Top + selectionPaddingMargin.Bottom;
				((FrameworkElement)SelectionRect).Width = val.Width + selectionMargin.Left + selectionMargin.Right;
				((FrameworkElement)SelectionRect).Height = val.Height + selectionMargin.Top + selectionMargin.Bottom;
				((UIElement)PaddingRect).Arrange(new Rect(val.Left - selectionPaddingMargin.Left, val.Top - selectionPaddingMargin.Top, ((FrameworkElement)PaddingRect).Width, ((FrameworkElement)PaddingRect).Height));
				((UIElement)SelectionRect).Arrange(new Rect(val.Left - selectionMargin.Left, val.Top - selectionMargin.Top, ((FrameworkElement)SelectionRect).Width, ((FrameworkElement)SelectionRect).Height));
			}
		}

		private void SetStrokeStyle()
		{
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Expected Obj, but got Unknown
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Expected Obj, but got Unknown
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected Obj, but got Unknown
			if (SoftSelection)
			{
				if (MouseOver)
				{
					((Shape)SelectionRect).Stroke = _softSelectionMouseEnteredBrush;
					((Shape)SelectionRect).StrokeThickness = 2.0;
					Rectangle selectionRect = SelectionRect;
					DoubleCollection val = new DoubleCollection();
					((PresentationFrameworkCollection<double>)(object)val).Add(2.5);
					((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
					((Shape)selectionRect).StrokeDashArray = val;
				}
				else
				{
					((Shape)SelectionRect).Stroke = _softSelectionBrush;
					((Shape)SelectionRect).StrokeThickness = 1.0;
					Rectangle selectionRect2 = SelectionRect;
					DoubleCollection val2 = new DoubleCollection();
					((PresentationFrameworkCollection<double>)(object)val2).Add(5.0);
					((PresentationFrameworkCollection<double>)(object)val2).Add(2.0);
					((Shape)selectionRect2).StrokeDashArray = val2;
				}
			}
			else if (MouseOver)
			{
				((Shape)SelectionRect).Stroke = _selectionMouseEnteredBrush;
				((Shape)SelectionRect).StrokeThickness = 2.0;
				Rectangle selectionRect3 = SelectionRect;
				DoubleCollection val3 = new DoubleCollection();
				((PresentationFrameworkCollection<double>)(object)val3).Add(2.5);
				((PresentationFrameworkCollection<double>)(object)val3).Add(1.0);
				((Shape)selectionRect3).StrokeDashArray = val3;
			}
			else
			{
				((Shape)SelectionRect).Stroke = _selectionBrush;
				((Shape)SelectionRect).StrokeThickness = 1.0;
				Rectangle selectionRect4 = SelectionRect;
				DoubleCollection val4 = new DoubleCollection();
				((PresentationFrameworkCollection<double>)(object)val4).Add(5.0);
				((PresentationFrameworkCollection<double>)(object)val4).Add(2.0);
				((Shape)selectionRect4).StrokeDashArray = val4;
			}
		}
	}

	private class CustomSelectionInfo : SelectionInfo
	{
		private FrameworkElement _visual;

		public FrameworkElement Visual
		{
			get
			{
				return _visual;
			}
			set
			{
				if (_visual != value)
				{
					_visual = value;
				}
			}
		}

		public override IEnumerable<FrameworkElement> Visuals
		{
			get
			{
				List<FrameworkElement> list = new List<FrameworkElement>();
				if (Visual != null)
				{
					list.Add(Visual);
				}
				return list;
			}
		}

		public CustomSelectionInfo(FrameworkElement element, SelectionAdorner owner)
			: base(element, owner)
		{
		}

		public override void Invalidate()
		{
			base.Invalidate();
			if (Visual != null)
			{
				((UIElement)Visual).InvalidateArrange();
			}
		}

		protected override void OnSoftSelectedChanged()
		{
			base.OnSoftSelectedChanged();
			if (!SoftSelection && Visual is ISoftSelectionAdorder softSelectionAdorder)
			{
				softSelectionAdorder.UpdateToHardSelection();
			}
		}

		public override void Arrange(Size finalSize)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			Rect lastArrangeRect = LastArrangeRect;
			base.Arrange(finalSize);
			if (Visual != null)
			{
				if (lastArrangeRect != LastArrangeRect)
				{
					((UIElement)Visual).InvalidateArrange();
				}
				((UIElement)Visual).Arrange(new Rect(default(Point), finalSize));
			}
		}
	}

	private static readonly Brush _softSelectionMouseEnteredBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)183, (byte)183, (byte)183));

	private static readonly Brush _softSelectionBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)224, (byte)224, (byte)224));

	private static readonly Brush _selectionMouseEnteredBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)77, (byte)115, (byte)153));

	private static readonly Brush _selectionBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)77, (byte)115, (byte)153));

	public static readonly DependencyProperty SelectionMargin = DependencyProperty.RegisterAttached("SelectionMargin", typeof(Thickness), typeof(SelectionAdorner), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)new Thickness(2.0, 2.0, 2.0, 2.0), FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty SelectionPaddingMargin = DependencyProperty.RegisterAttached("SelectionPaddingMargin", typeof(Thickness), typeof(SelectionAdorner), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)new Thickness(5.0, 5.0, 5.0, 5.0), FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty SelectionPaddingThickness = DependencyProperty.RegisterAttached("SelectionPaddingThickness", typeof(double), typeof(SelectionAdorner), (PropertyMetadata)(object)new FrameworkPropertyMetadata(5.0, FrameworkPropertyMetadataOptions.None));

	private VisualCollection _visualChildren;

	private Dictionary<FrameworkElement, SelectionInfo> _selectedItems;

	private SelectionTool _owningTool;

	private FrameworkElement _elementForSelectedTransform;

	private TranslateTransform _renderTransform;

	private SelectionInfo _mouseOverInfo;

	private FrameworkElement _hasCapture;

	private ITransactionManager _watchedTransactionManager;

	private Point _startFreezePosition;

	private bool _leftMouseDown;

	public SelectionTool Tool => _owningTool;

	public FrameworkElement ElementForSelectedTransform
	{
		get
		{
			if (_elementForSelectedTransform == null)
			{
				_elementForSelectedTransform = (FrameworkElement)(object)this.GetDecorator();
			}
			return _elementForSelectedTransform;
		}
	}

	internal bool Frozen { get; private set; }

	protected override int VisualChildrenCount => _visualChildren.Count;

	internal bool LeftMouseDown => _leftMouseDown;

	public static Thickness GetSelectionMargin(DependencyObject element)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (Thickness)element.GetValue(SelectionMargin);
	}

	public static void SetSelectionMargin(DependencyObject element, Thickness value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		element.SetValue(SelectionMargin, (object)value);
	}

	public static Thickness GetSelectionPaddingMargin(DependencyObject element)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (Thickness)element.GetValue(SelectionPaddingMargin);
	}

	public static void SetSelectionPaddingMargin(DependencyObject element, Thickness value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		element.SetValue(SelectionPaddingMargin, (object)value);
	}

	public static double GetSelectionPaddingThickness(DependencyObject element)
	{
		return (double)element.GetValue(SelectionPaddingThickness);
	}

	public static void SetSelectionPaddingThickness(DependencyObject element, double value)
	{
		element.SetValue(SelectionPaddingThickness, (object)value);
	}

	public SelectionAdorner(SelectionTool tool)
		: base((UIElement)(object)tool)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		_owningTool = tool;
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_selectedItems = new Dictionary<FrameworkElement, SelectionInfo>();
		_renderTransform = new TranslateTransform();
		((UIElement)this).RenderTransform = (Transform)(object)_renderTransform;
		((UIElement)this).MouseEnter += OnMouseEnter;
		((UIElement)this).MouseLeave += OnMouseLeave;
		((UIElement)this).MouseLeftButtonDown += OnMouseLeftButtonDown;
		((UIElement)this).MouseLeftButtonUp += OnMouseLeftButtonUp;
		((UIElement)this).MouseMove += OnMouseMove;
		((FrameworkElement)this).LayoutUpdated += OnLayoutUpdated;
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Windows.Shapes.Rectangle", Justification = "TODO")]
	[SuppressMessage("Microsoft.Reliability", "CA2000:Disposeobjectsbeforelosingscope", Justification = "I'mputtinginmemberanddisposelater.")]
	public void AddToSelection(FrameworkElement selectedElement, bool soft)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		SelectionInfo value = null;
		_selectedItems.TryGetValue(selectedElement, out value);
		if (value != null)
		{
			value.SoftSelection = soft;
			return;
		}
		new Rectangle();
		Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)selectedElement, (FrameworkElement)(object)DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)selectedElement));
		if (double.IsInfinity(visualRect.Width) || double.IsInfinity(visualRect.Height))
		{
			return;
		}
		RegisterAtomicActionComplete();
		SelectionInfo selectionInfo = null;
		ISelectableItem nonInheritedInterface = DesignerNodeHelpers.GetNonInheritedInterface<ISelectableItem>((DependencyObject)(object)selectedElement);
		if (nonInheritedInterface != null && !nonInheritedInterface.ShowStandardSelectionAdorner)
		{
			FrameworkElement selectionVisual = nonInheritedInterface.GetSelectionVisual();
			CustomSelectionInfo customSelectionInfo = new CustomSelectionInfo(selectedElement, this);
			customSelectionInfo.Visual = selectionVisual;
			selectionInfo = customSelectionInfo;
		}
		else
		{
			selectionInfo = new StandardSelectionInfo(selectedElement, this);
		}
		if (selectionInfo == null)
		{
			return;
		}
		_selectedItems.Add(selectedElement, selectionInfo);
		selectionInfo.SoftSelection = soft;
		foreach (FrameworkElement visual in selectionInfo.Visuals)
		{
			visual.Tag = selectionInfo;
			_visualChildren.Add((UIElement)(object)visual);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)visual);
		}
		((UIElement)this).InvalidateMeasure();
		((UIElement)this).InvalidateArrange();
	}

	private void RegisterAtomicActionComplete()
	{
		if (_watchedTransactionManager == null && Tool.Designer != null && Tool.Designer.SourceFile.TransactionManager != null)
		{
			_watchedTransactionManager = Tool.Designer.SourceFile.TransactionManager;
			WeakEventManagerBase<ITransactionManager, AtomicActionCompleteEventManager>.AddListener(_watchedTransactionManager, this);
		}
	}

	public void RemoveFromSelection(FrameworkElement selectedElement)
	{
		SelectionInfo value = null;
		_selectedItems.TryGetValue(selectedElement, out value);
		if (value == null)
		{
			return;
		}
		foreach (FrameworkElement visual in value.Visuals)
		{
			_visualChildren.Remove((UIElement)(object)visual);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)visual);
		}
		value.Dispose();
		_selectedItems.Remove(selectedElement);
		if (_mouseOverInfo != null && _mouseOverInfo.Element == selectedElement)
		{
			_mouseOverInfo.MouseOver = false;
			_mouseOverInfo = null;
		}
	}

	public void ClearSelection()
	{
		List<FrameworkElement> list = new List<FrameworkElement>(_selectedItems.Keys);
		foreach (FrameworkElement item in list)
		{
			RemoveFromSelection(item);
		}
	}

	public bool ElementIsSelected(FrameworkElement element)
	{
		return _selectedItems.ContainsKey(element);
	}

	internal void Freeze(UIPosition startPosition)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		if (DesignerSurfaceProperties.GetFreezeDuringMovement((DependencyObject)(object)_owningTool.Designer.EditPanel))
		{
			DependencyObject parent = ((FrameworkElement)this).Parent;
			_startFreezePosition = startPosition.GetPosition((UIElement)(object)((parent is UIElement) ? parent : null));
			Frozen = true;
			((UIElement)this).CacheMode = (CacheMode)new BitmapCache();
		}
	}

	internal void Unfreeze()
	{
		if (DesignerSurfaceProperties.GetFreezeDuringMovement((DependencyObject)(object)_owningTool.Designer.EditPanel))
		{
			Frozen = false;
			_renderTransform.X = 0.0;
			_renderTransform.Y = 0.0;
			((UIElement)this).CacheMode = null;
			Invalidate();
		}
	}

	internal void FreezeDelta(UIPosition newPosition)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Frozen)
		{
			DependencyObject parent = ((FrameworkElement)this).Parent;
			Point position = newPosition.GetPosition((UIElement)(object)((parent is UIElement) ? parent : null));
			_renderTransform.X = position.X - _startFreezePosition.X;
			_renderTransform.Y = position.Y - _startFreezePosition.Y;
		}
	}

	protected override void Invalidate()
	{
		foreach (SelectionInfo value in _selectedItems.Values)
		{
			value.Invalidate();
		}
		((UIElement)this).InvalidateArrange();
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		return (GeneralTransform)(object)_renderTransform;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!Frozen)
		{
			foreach (KeyValuePair<FrameworkElement, SelectionInfo> selectedItem in _selectedItems)
			{
				selectedItem.Value.Arrange(finalSize);
			}
		}
		return finalSize;
	}

	private static Rect ConstrainToReasonableRect(Rect boundingRect)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		boundingRect.Width = Math.Min(boundingRect.Width, 32000.0);
		boundingRect.Height = Math.Min(boundingRect.Height, 32000.0);
		return boundingRect;
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}

	public void UpdateToHardSelection()
	{
		foreach (KeyValuePair<FrameworkElement, SelectionInfo> selectedItem in _selectedItems)
		{
			if (selectedItem.Value.SoftSelection)
			{
				selectedItem.Value.SoftSelection = false;
			}
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if ((object)managerType == typeof(AtomicActionCompleteEventManager))
		{
			if (e is AtomicActionCompleteEventArgs e2)
			{
				if (e2.Pass < 1)
				{
					e2.NeedsAnotherPass = true;
				}
				else if (e2.Pass == 1 && (int)((UIElement)this).Visibility == 0)
				{
					((UIElement)this).InvalidateArrange();
				}
			}
			return true;
		}
		return false;
	}

	private void CheckForAnyLayoutChanged()
	{
		foreach (SelectionInfo value in _selectedItems.Values)
		{
			if (value.CheckForLayoutChanged())
			{
				break;
			}
		}
	}

	private SelectionInfo GetInfoFromSource(FrameworkElement source)
	{
		FrameworkElement val = source;
		while (val != null && (object)val != this)
		{
			if (val.Tag is SelectionInfo)
			{
				return val.Tag as SelectionInfo;
			}
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)val);
			val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		}
		return null;
	}

	private void OnMouseLeave(object sender, MouseEventArgs e)
	{
		((FrameworkElement)(object)this).PlatformRecordMouseEvent(e);
		if (_mouseOverInfo != null)
		{
			_mouseOverInfo.MouseOver = false;
		}
	}

	private void OnMouseEnter(object sender, MouseEventArgs e)
	{
		((FrameworkElement)(object)this).PlatformRecordMouseEvent(e);
		ProcessMouseEnter(new UIPosition((FrameworkElement)(object)this, e));
	}

	internal void ProcessMouseEnter(UIPosition position)
	{
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null);
		SelectionInfo infoFromSource = GetInfoFromSource(frameworkElementAtPosition);
		if (infoFromSource != null)
		{
			infoFromSource.MouseOver = true;
			_mouseOverInfo = infoFromSource;
		}
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		((FrameworkElement)(object)this).PlatformRecordMouseEvent((MouseEventArgs)(object)e);
		UIPosition position = new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e);
		object originalSource = ((RoutedEventArgs)(object)e).GetOriginalSource();
		ProcessMouseLeftButtonDown(position, (FrameworkElement)((originalSource is FrameworkElement) ? originalSource : null));
	}

	internal void ProcessMouseLeftButtonDown(UIPosition position, FrameworkElement captureElement)
	{
		_leftMouseDown = true;
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null);
		SelectionInfo infoFromSource = GetInfoFromSource(frameworkElementAtPosition);
		if (infoFromSource != null)
		{
			bool deselectOthers = infoFromSource.SoftSelection && !KeyboardHelpers.IsJustExtendKeyDown() && !KeyboardHelpers.IsJustShiftKeyDown();
			Tool.SetClickPosition(position);
			Tool.SelectItem(infoFromSource.Element, deselectOthers);
			_hasCapture = captureElement;
			((UIElement)_hasCapture).CaptureMouse();
		}
	}

	private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Tool.ProcessMouseLeftButtonUp(e);
		ProcessMouseLeftButtonUp();
	}

	internal void ProcessMouseLeftButtonUp()
	{
		_leftMouseDown = false;
		ReleaseCapture();
	}

	private void ReleaseCapture()
	{
		if (_hasCapture != null)
		{
			((UIElement)_hasCapture).ReleaseMouseCapture();
			_hasCapture = null;
		}
	}

	private void OnMouseMove(object sender, MouseEventArgs e)
	{
		ProcessMouseMove(new UIPosition((FrameworkElement)(object)this, e));
	}

	internal void ProcessMouseMove(UIPosition position)
	{
		if (PlatformSupport.UserStartedDrag(position) && _leftMouseDown)
		{
			ReleaseCapture();
			Tool.InitiateDrag();
		}
	}

	private void OnLayoutUpdated(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)((UIElement)this).Visibility != 1)
		{
			CheckForAnyLayoutChanged();
		}
	}

	static SelectionAdorner()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
	}
}
