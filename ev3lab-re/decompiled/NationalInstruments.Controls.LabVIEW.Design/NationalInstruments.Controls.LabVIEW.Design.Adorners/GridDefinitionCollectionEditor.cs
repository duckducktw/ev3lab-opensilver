using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public partial class GridDefinitionCollectionEditor : UserControl, IWeakEventListener
{
	private readonly IGridDefinitionEditorImpl _impl;

	private UIElement _tempSplitter;

	private readonly Grid _adornedGrid;

	private readonly GridModelElement _gridModelElement;

	private readonly ListModelElement _definitionCollectionProxy;

	private double _startOffset;

	private double _unrestrictedOffset;

	private double _minDragOffset;

	private double _maxDragOffset;

	private int _thumbIndex;

	private bool _pendingChange;

	private readonly List<double> _definitionExtentCache = new List<double>();

	private readonly List<double> _definitionOffsetCache = new List<double>();

	private readonly List<DefinitionSpec> _specs = new List<DefinitionSpec>();

	private readonly PropertyIdentifier _extentIdentifier;

	private readonly PropertyIdentifier _maxExtentIdentifier;

	private readonly PropertyIdentifier _minExtentIdentifier;






	internal Grid AdornedGrid => _adornedGrid;

	public GridDefinitionCollectionEditor(Grid adornedGrid, DefinitionType definitionType)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		InitializeComponent();
		_adornedGrid = adornedGrid;
		_gridModelElement = (GridModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_adornedGrid);
		if (definitionType == DefinitionType.ColumnDefinitions)
		{
			_impl = new ColumnDefinitionEditorImpl(this);
		}
		else
		{
			_impl = new RowDefinitionEditorImpl(this);
		}
		_extentIdentifier = _impl.GetExtentIdentifier();
		_maxExtentIdentifier = _impl.GetMaxExtentIdentifier();
		_minExtentIdentifier = _impl.GetMinExtentIdentifier();
		_definitionCollectionProxy = (ListModelElement)_gridModelElement.GetReferenceProperty(_impl.GetDefinitionIdentifier());
		RegisterForChangeEvents();
		((FrameworkElement)_permanentSplitterArea).SizeChanged += OnSplitterAreaSizeChanged;
		InitOffsets();
	}

	private void OnSplitterAreaSizeChanged(object sender, SizeChangedEventArgs e)
	{
		InitOffsets();
	}

	private void OnDefinitionsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		InitOffsets();
	}

	private void InitOffsets()
	{
		if (!_pendingChange)
		{
			_pendingChange = true;
			((UIElement)_adornedGrid).InvalidateMeasure();
			((UIElement)_adornedGrid).InvalidateArrange();
			((FrameworkElement)_adornedGrid).LayoutUpdated += OnGridLayoutUpdated;
			((DependencyObject)_adornedGrid).Dispatcher.BeginInvoke((Action)(() =>
			{
				ForceLayoutUpdate();
			}));
		}
	}

	private void ForceLayoutUpdate()
	{
		((UIElement)_adornedGrid).UpdateLayout();
	}

	private void OnGridLayoutUpdated(object sender, EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		InitSpecsFromSource();
		InitExtentCache();
		InitOffsetCache();
		foreach (Thumb item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_permanentSplitterArea).Children)
		{
			Thumb t = item;
			UnregisterForPermanentSplitterEvents(t);
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_permanentSplitterArea).Children).Clear();
		IEnumerable<double> splitterOffsets = GetSplitterOffsets();
		int num = splitterOffsets.Count();
		foreach (double item2 in splitterOffsets)
		{
			double offset = item2;
			Thumb val = CreatePermenentSplitter();
			double position = MapGridOffsetToTempAreaOffset(offset);
			SetSplitterPosition((UIElement)(object)val, position);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_permanentSplitterArea).Children).Add((UIElement)(object)val);
			Canvas.SetZIndex((UIElement)(object)val, num);
			num--;
		}
		((FrameworkElement)_adornedGrid).LayoutUpdated -= OnGridLayoutUpdated;
		_pendingChange = false;
	}

	private void OnAddSplitterMouseEnter(object sender, MouseEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		RemoveTempSplitter();
		Point position = e.GetPosition((UIElement)(object)_tempSplitterArea);
		_tempSplitter = CreateTempSplitter();
		UpdateSplitterPositionFromPoint(_tempSplitter, position);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tempSplitterArea).Children).Add(_tempSplitter);
	}

	private void OnAddSplitterMouseMove(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (_tempSplitter != null)
		{
			Point position = e.GetPosition((UIElement)(object)_tempSplitterArea);
			UpdateSplitterPositionFromPoint(_tempSplitter, position);
		}
	}

	private void OnAddSplitterMouseLeave(object sender, MouseEventArgs e)
	{
		RemoveTempSplitter();
	}

	private void RemoveTempSplitter()
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tempSplitterArea).Children).Remove(_tempSplitter);
		_tempSplitter = null;
	}

	private void OnAddSplitterMouseDown(object sender, MouseButtonEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		RemoveTempSplitter();
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)_addSplitterArea);
		double desiredOffset = MapAddSplitterAreaPointToGridOffset(position);
		SplitDefinition(desiredOffset);
	}

	private Style GetThumbStyle()
	{
		return _impl.GetThumbStyle();
	}

	private Style GetTempThumbStyle()
	{
		return _impl.GetTempThumbStyle();
	}

	private void UnregisterForPermanentSplitterEvents(Thumb t)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		t.DragStarted -= HandleThumbDragStarted;
		t.DragDelta -= HandleThumbDragDelta;
		t.DragCompleted -= HandleThumbDragCompleted;
		((UIElement)t).KeyDown -= OnThumbKeyDown;
	}

	private void RegisterForPermanentSplitterEvents(Thumb t)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		t.DragStarted += HandleThumbDragStarted;
		t.DragDelta += HandleThumbDragDelta;
		t.DragCompleted += HandleThumbDragCompleted;
		((UIElement)t).KeyDown += OnThumbKeyDown;
	}

	private Thumb CreatePermenentSplitter()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Thumb val = new Thumb();
		((FrameworkElement)val).Style = GetThumbStyle();
		RegisterForPermanentSplitterEvents(val);
		return val;
	}

	private UIElement CreateTempSplitter()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Thumb val = new Thumb();
		((FrameworkElement)val).Style = GetTempThumbStyle();
		return (UIElement)(object)val;
	}

	private void RegisterForChangeEvents()
	{
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(_definitionCollectionProxy, this);
	}

	private void MoveSplitter(int index, DragCompletedEventArgs e)
	{
		using IActiveTransaction activeTransaction = _gridModelElement.TransactionManager.BeginTransaction("moving splitter", TransactionPurpose.User);
		double dragCompletedOffset = _impl.GetDragCompletedOffset(e);
		MoveSplitterCore(index, dragCompletedOffset);
		activeTransaction.Commit();
	}

	private void SplitDefinition(double desiredOffset)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		Rect[] array = _gridModelElement.Children.Select((Element child) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return (child as UIElementModel).Bounds;
		}).ToArray();
		using IActiveTransaction activeTransaction = _gridModelElement.TransactionManager.BeginTransaction("splitting definition", TransactionPurpose.User);
		using (IActiveTransaction activeTransaction2 = _gridModelElement.TransactionManager.BeginTransaction("splitting definition inner", TransactionPurpose.User))
		{
			SplitDefinitionCore(desiredOffset);
			activeTransaction2.Commit();
		}
		((UIElement)(Grid)_gridModelElement.ProxiedObject).UpdateLayout();
		using (IActiveTransaction activeTransaction3 = _gridModelElement.TransactionManager.BeginTransaction("child bounds update", TransactionPurpose.User))
		{
			for (int num = 0; num < _gridModelElement.Children.Count; num++)
			{
				UIElementModel uIElementModel = (UIElementModel)_gridModelElement.Children[num];
				uIElementModel.Bounds = array[num];
			}
			activeTransaction3.Commit();
		}
		activeTransaction.Commit();
	}

	private void HandleThumbDragStarted(object sender, DragStartedEventArgs e)
	{
		Thumb val = (Thumb)((sender is Thumb) ? sender : null);
		((Control)val).IsTabStop = true;
		((Control)val).Focus();
		_thumbIndex = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_permanentSplitterArea).Children).IndexOf((UIElement)(object)val);
		_startOffset = (_unrestrictedOffset = GetSplitterPosition((UIElement)(object)val));
		_minDragOffset = ComputeMinDragPosition(_thumbIndex);
		_maxDragOffset = ComputeMaxDragPosition(_thumbIndex);
		if (_minDragOffset == _maxDragOffset)
		{
			val.CancelDrag();
			return;
		}
		_tempSplitter = CreateTempSplitter();
		SetSplitterPosition(_tempSplitter, _unrestrictedOffset);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tempSplitterArea).Children).Add(_tempSplitter);
	}

	private void OnThumbKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		Thumb val = (Thumb)((sender is Thumb) ? sender : null);
		Key key = e.Key;
		if ((int)key == 8)
		{
			val.CancelDrag();
		}
		e.Handled = true;
	}

	private void HandleThumbDragDelta(object sender, DragDeltaEventArgs e)
	{
		_unrestrictedOffset += _impl.GetDragDeltaOffset(e);
		double position = MathUtilities.Pin(_unrestrictedOffset, _minDragOffset, _maxDragOffset);
		SetSplitterPosition(_tempSplitter, position);
	}

	private void HandleThumbDragCompleted(object sender, DragCompletedEventArgs e)
	{
		Thumb val = (Thumb)((sender is Thumb) ? sender : null);
		((Control)val).IsTabStop = false;
		if (!e.Canceled)
		{
			MoveSplitter(_thumbIndex, e);
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tempSplitterArea).Children).Remove(_tempSplitter);
		_tempSplitter = null;
	}

	private IEnumerable<double> GetSplitterOffsets()
	{
		double currentOffset = 0.0;
		for (int i = 0; i < _definitionExtentCache.Count - 1; i++)
		{
			currentOffset += _definitionExtentCache[i];
			yield return currentOffset;
		}
	}

	private double MapGridOffsetToTempAreaOffset(double offset)
	{
		double uIElementExtent = _impl.GetUIElementExtent((FrameworkElement)(object)_tempSplitterArea);
		double uIElementExtent2 = _impl.GetUIElementExtent((FrameworkElement)(object)_adornedGrid);
		return offset * uIElementExtent / uIElementExtent2;
	}

	private void SetSplitterPosition(UIElement splitter, double position)
	{
		_impl.SetSplitterPosition(splitter, position);
	}

	private double GetSplitterPosition(UIElement splitter)
	{
		return _impl.GetSplitterPosition(splitter);
	}

	private void UpdateSplitterPositionFromPoint(UIElement splitter, Point pt)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		double position = _impl.PointToOffset(pt);
		SetSplitterPosition(splitter, position);
	}

	private double MapAddSplitterAreaPointToGridOffset(Point pt)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		double offset = _impl.PointToOffset(pt);
		return MapSplitterOffsetToGridOffset(offset);
	}

	private double MapSplitterOffsetToGridOffset(double offset)
	{
		double uIElementExtent = _impl.GetUIElementExtent((FrameworkElement)(object)_tempSplitterArea);
		double uIElementExtent2 = _impl.GetUIElementExtent((FrameworkElement)(object)_adornedGrid);
		return offset * uIElementExtent2 / uIElementExtent;
	}

	private void MoveSplitterCore(int index, double delta)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (delta != 0.0)
		{
			double proposed = _startOffset + delta;
			proposed = MathUtilities.Pin(proposed, _minDragOffset, _maxDragOffset);
			double num = MapSplitterOffsetToGridOffset(proposed);
			double definitionOffset = GetDefinitionOffset(index);
			double num2 = num - definitionOffset;
			double pixelExtent = GetSplitterExtent(index) - num2;
			DefinitionSpec definitionSpec = new DefinitionSpec(_specs[index].Unit, num2);
			DefinitionSpec definitionSpec2 = new DefinitionSpec(_specs[index].Unit, pixelExtent);
			if ((int)_specs[index].Unit == 0)
			{
				AdaptAutoSpec(definitionSpec, _specs[index].Extent);
			}
			if ((int)_specs[index + 1].Unit == 0)
			{
				AdaptAutoSpec(definitionSpec2, _specs[index + 1].Extent);
			}
			_specs[index] = definitionSpec;
			_specs[index + 1] = definitionSpec2;
			UpdateSourceFromSpecs();
		}
	}

	private void AdaptAutoSpec(DefinitionSpec spec, double origExtent)
	{
		if (origExtent < spec.Extent)
		{
			spec.MinExtent = spec.Extent;
		}
		else if (origExtent > spec.Extent)
		{
			spec.MaxExtent = spec.Extent;
		}
	}

	private double ComputeExtentForStars()
	{
		double num = (from spec in _specs.Where((DefinitionSpec spec) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				return (int)spec.Unit != 2;
			})
			select spec.Extent).Sum();
		return Math.Max(0.0, _impl.GetUIElementExtent((FrameworkElement)(object)AdornedGrid) - num);
	}

	private void UpdateSourceFromSpecs()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		double num = ComputeExtentForStars();
		for (int i = 0; i < _specs.Count; i++)
		{
			DefinitionSpec definitionSpec = _specs[i];
			XamlElement xamlElement = CreateNewDefinitionProxy();
			double num2 = definitionSpec.Extent;
			if ((int)definitionSpec.Unit == 2)
			{
				num2 = ((num != 0.0) ? Math.Round(definitionSpec.Extent / num, 2) : 0.0);
			}
			else if ((int)definitionSpec.Unit == 0)
			{
				num2 = 1.0;
			}
			xamlElement.SetValueProperty(value: (object)new GridLength(num2, definitionSpec.Unit), identifier: _extentIdentifier);
			xamlElement.SetValueProperty(_minExtentIdentifier, definitionSpec.MinExtent);
			xamlElement.SetValueProperty(_maxExtentIdentifier, definitionSpec.MaxExtent);
			using IActiveTransaction activeTransaction = _gridModelElement.TransactionManager.BeginTransaction("update", TransactionPurpose.User);
			if (i < _definitionCollectionProxy.Count)
			{
				_definitionCollectionProxy[i] = xamlElement;
			}
			else
			{
				_definitionCollectionProxy.Add(xamlElement);
			}
			activeTransaction.Commit();
		}
	}

	private double GetSplitterExtent(int splitterIndex)
	{
		return GetLogicalDefinitionExtent(splitterIndex) + GetLogicalDefinitionExtent(splitterIndex + 1);
	}

	private void SplitDefinitionCore(double desiredOffset)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int definitionFromOffset = GetDefinitionFromOffset(desiredOffset);
		double num = desiredOffset - GetDefinitionOffset(definitionFromOffset);
		double pixelExtent = GetLogicalDefinitionExtent(definitionFromOffset) - num;
		GridUnitType val = GetDefinitionUnit(definitionFromOffset);
		if ((int)val == 0)
		{
			val = (GridUnitType)1;
		}
		DefinitionSpec item = new DefinitionSpec(val, num);
		DefinitionSpec item2 = new DefinitionSpec(val, pixelExtent);
		if (_specs.Count != 0)
		{
			_specs.RemoveAt(definitionFromOffset);
		}
		_specs.Insert(definitionFromOffset, item);
		_specs.Insert(definitionFromOffset + 1, item2);
		UpdateSourceFromSpecs();
	}

	private double ComputeMinDragPosition(int thumbIndex)
	{
		if (thumbIndex == 0)
		{
			return 0.0;
		}
		return GetSplitterPosition(((PresentationFrameworkCollection<UIElement>)(object)((Panel)_permanentSplitterArea).Children)[thumbIndex - 1]);
	}

	private double ComputeMaxDragPosition(int thumbIndex)
	{
		if (thumbIndex >= ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_permanentSplitterArea).Children).Count - 1)
		{
			return _impl.GetUIElementExtent((FrameworkElement)(object)_tempSplitterArea);
		}
		return GetSplitterPosition(((PresentationFrameworkCollection<UIElement>)(object)((Panel)_permanentSplitterArea).Children)[thumbIndex + 1]);
	}

	public double GetDefinitionOffset(int definitionIndex)
	{
		if (_definitionOffsetCache.Count == 0)
		{
			return 0.0;
		}
		return _definitionOffsetCache[definitionIndex];
	}

	private double GetLogicalDefinitionExtent(int definitionIndex)
	{
		if (_definitionExtentCache.Count == 0)
		{
			return ((FrameworkElement)_adornedGrid).ActualWidth;
		}
		return _definitionExtentCache[definitionIndex];
	}

	private GridUnitType GetDefinitionUnit(int definitionIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (_definitionOffsetCache.Count == 0)
		{
			return (GridUnitType)2;
		}
		return _specs[definitionIndex].Unit;
	}

	public int GetDefinitionFromOffset(double desiredOffset)
	{
		if (_definitionOffsetCache.Count == 0)
		{
			return 0;
		}
		int num = ListHelper.FindIndex(_definitionOffsetCache, (double offset) => desiredOffset < offset) - 1;
		if (num < 0)
		{
			return _definitionOffsetCache.Count - 1;
		}
		return num;
	}

	private void InitSpecsFromSource()
	{
		_specs.Clear();
		_impl.InitSpecsFromSource(_specs);
	}

	private void InitExtentCache()
	{
		_definitionExtentCache.Clear();
		_impl.InitExtentCache(_definitionExtentCache);
	}

	private void InitOffsetCache()
	{
		_definitionOffsetCache.Clear();
		_impl.InitOffsetCache(_definitionOffsetCache);
	}

	private XamlElement CreateNewDefinitionProxy()
	{
		XamlElementFactory exportedValue = _gridModelElement.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		return exportedValue.FromType(_impl.GetDefinitionType(), null);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			OnDefinitionsChanged(sender, (NotifyCollectionChangedEventArgs)e);
			return true;
		}
		return false;
	}

}
