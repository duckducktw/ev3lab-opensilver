using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Shapes;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ScanFromStringControl : Grid, ISelectableItem, IElementPresentation, IResizableItem
{
	private GrowableNodeGlyphsViewModel<ScanFromString> _viewModel;

	private ScanFromString _scanFromString;

	private List<Terminal> _terminalsToWatch;

	private readonly DataTemplate _defaultGlyphTemplate;

	private readonly DataTemplate _outputGlyphTemplate;

	private int _cachedChunkCount;






	public bool ShowStandardSelectionAdorner => true;

	public PlacementResizeImportance PlacementResizeImportance => PlacementResizeImportance.HighImportance;

	public PlacementPosition PlacementPosition => PlacementPosition.BottomRight;

	public ResizeDirection ResizeDirections => ResizeDirection.Vertical;

	public ScanFromStringControl()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		InitializeComponent();
		_defaultGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("defaultGlyphTemplate");
		_outputGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("outputGlyphTemplate");
		((FrameworkElement)this).MinWidth = 28.0;
		((FrameworkElement)this).MinHeight = 70.0;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		_terminalsToWatch = null;
		_scanFromString = (ScanFromString)element;
		if (_viewModel == null)
		{
			_viewModel = new GrowableNodeGlyphsViewModel<ScanFromString>(_scanFromString, TerminalsToWatchForTypeChanges);
			((FrameworkElement)this).DataContext = _viewModel;
		}
		_viewModel.PropertyChanged += ViewModel_PropertyChanged;
		return _viewModel;
	}

	public void InitializeElement(Element element)
	{
		UpdateNodeGlyphs();
		UpdateOutputTerminalGlyphs();
	}

	private List<Terminal> TerminalsToWatchForTypeChanges()
	{
		int num = 2;
		if (_scanFromString != null)
		{
			num = _scanFromString.VerticalChunkCount;
		}
		if (_terminalsToWatch == null)
		{
			_terminalsToWatch = new List<Terminal>(num);
		}
		if (_terminalsToWatch.Count != num && _scanFromString != null)
		{
			_terminalsToWatch.Clear();
			for (int i = 0; i < num; i++)
			{
				_terminalsToWatch.Add(_scanFromString.GetOutputTerminal(i));
			}
		}
		return _terminalsToWatch;
	}

	public void Deselect()
	{
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		return null;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		ResizeAdorner item = new ResizeAdorner((UIElement)(object)this, softSelect: true, ResizeDirection.Vertical);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

	private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "TerminalsCount")
		{
			UpdateNodeGlyphs();
			UpdateOutputTerminalGlyphs();
		}
		else if (e.PropertyName == "TerminalDataType")
		{
			UpdateOutputTerminalGlyphs();
		}
	}

	private void UpdateNodeGlyphs()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		int verticalChunkCount = _scanFromString.VerticalChunkCount;
		double num = 56.0 + 14.0 * (double)_cachedChunkCount;
		while (_cachedChunkCount < verticalChunkCount)
		{
			FrameworkElement val = (FrameworkElement)_defaultGlyphTemplate.LoadContent();
			val.Margin = new Thickness(0.0, num, 0.0, 0.0);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
			Shape val2 = (Shape)_outputGlyphTemplate.LoadContent();
			((FrameworkElement)val2).Margin = new Thickness(16.0, num + 3.5, 0.0, 0.0);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val2);
			num += 14.0;
			_cachedChunkCount++;
		}
		while (_cachedChunkCount > verticalChunkCount)
		{
			_cachedChunkCount--;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).RemoveAt(2 * _cachedChunkCount);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).RemoveAt(2 * _cachedChunkCount);
		}
	}

	private void UpdateOutputTerminalGlyphs()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		int verticalChunkCount = _scanFromString.VerticalChunkCount;
		for (int i = 0; i < verticalChunkCount; i++)
		{
			IDataType dataType = _scanFromString.GetOutputTerminal(i).DataType;
			if (dataType != null)
			{
				Shape val = (Shape)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children)[2 * i + 1];
				if (val != null)
				{
					val.Fill = TypeToBrushConverter.ConvertType(dataType);
				}
			}
		}
	}

}
