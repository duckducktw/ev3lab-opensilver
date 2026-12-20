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

public partial class FormatIntoStringControl : Grid, ISelectableItem, IElementPresentation, IResizableItem
{
	private GrowableNodeGlyphsViewModel<FormatIntoString> _viewModel;

	private FormatIntoString _formatIntoString;

	private List<Terminal> _terminalsToWatch;

	private readonly DataTemplate _inputGlyphTemplate;

	private int _cachedChunkCount;




	public bool ShowStandardSelectionAdorner => true;

	public PlacementResizeImportance PlacementResizeImportance => PlacementResizeImportance.HighImportance;

	public PlacementPosition PlacementPosition => PlacementPosition.BottomRight;

	public ResizeDirection ResizeDirections => ResizeDirection.Vertical;

	public FormatIntoStringControl()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		InitializeComponent();
		_inputGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("inputGlyphTemplate");
		((FrameworkElement)this).MinWidth = 28.0;
		((FrameworkElement)this).MinHeight = 56.0;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		_terminalsToWatch = null;
		_formatIntoString = (FormatIntoString)element;
		if (_viewModel == null)
		{
			_viewModel = new GrowableNodeGlyphsViewModel<FormatIntoString>(_formatIntoString, TerminalsToWatchForTypeChanges);
			((FrameworkElement)this).DataContext = _viewModel;
		}
		_viewModel.PropertyChanged += ViewModel_PropertyChanged;
		return _viewModel;
	}

	public void InitializeElement(Element element)
	{
		UpdateNodeGlyphs();
		UpdateInputTerminalGlyphs();
	}

	private List<Terminal> TerminalsToWatchForTypeChanges()
	{
		int num = 2;
		if (_formatIntoString != null)
		{
			num = _formatIntoString.VerticalChunkCount;
		}
		if (_terminalsToWatch == null)
		{
			_terminalsToWatch = new List<Terminal>(num);
		}
		if (_terminalsToWatch.Count != num && _formatIntoString != null)
		{
			_terminalsToWatch.Clear();
			for (int i = 0; i < num; i++)
			{
				_terminalsToWatch.Add(_formatIntoString.GetInputTerminal(i));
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
			UpdateInputTerminalGlyphs();
		}
		else if (e.PropertyName == "TerminalDataType")
		{
			UpdateInputTerminalGlyphs();
		}
	}

	private void UpdateNodeGlyphs()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		int verticalChunkCount = _formatIntoString.VerticalChunkCount;
		while (_cachedChunkCount > verticalChunkCount)
		{
			_cachedChunkCount--;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).RemoveAt(_cachedChunkCount);
		}
		double num = 45.5 + 14.0 * (double)_cachedChunkCount;
		while (_cachedChunkCount < verticalChunkCount)
		{
			Shape val = (Shape)_inputGlyphTemplate.LoadContent();
			((FrameworkElement)val).Margin = new Thickness(0.0, num, 0.0, 0.0);
			num += 14.0;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
			_cachedChunkCount++;
		}
	}

	private void UpdateInputTerminalGlyphs()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		int verticalChunkCount = _formatIntoString.VerticalChunkCount;
		for (int i = 0; i < verticalChunkCount; i++)
		{
			IDataType dataType = _formatIntoString.GetInputTerminal(i).DataType;
			if (dataType != null)
			{
				Shape val = (Shape)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children)[i];
				if (val != null)
				{
					val.Fill = TypeToBrushConverter.ConvertType(dataType);
				}
			}
		}
	}

}
