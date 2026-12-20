using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class BuildArrayControl : Grid, IElementPresentation, ISelectableItem, IResizableItem
{
	private GrowableNodeGlyphsViewModel<BuildArray> _viewModel;

	private BuildArray _buildArray;

	private List<Terminal> _terminalsToWatch;

	private int _cachedChunkCount;

	private readonly DataTemplate _firstChunkTemplate;

	private readonly DataTemplate _oddChunkTemplate;

	private readonly DataTemplate _evenChunkTemplate;




	public bool ShowStandardSelectionAdorner => true;

	public PlacementResizeImportance PlacementResizeImportance => PlacementResizeImportance.HighImportance;

	public PlacementPosition PlacementPosition => PlacementPosition.BottomRight;

	public ResizeDirection ResizeDirections => ResizeDirection.Vertical;

	public BuildArrayControl()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		InitializeComponent();
		_firstChunkTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("firstChunkTemplate");
		_oddChunkTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("oddChunkTemplate");
		_evenChunkTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("evenChunkTemplate");
		((FrameworkElement)this).MinWidth = 28.0;
		((FrameworkElement)this).MinHeight = 14.0;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		_terminalsToWatch = null;
		_buildArray = (BuildArray)element;
		if (_viewModel == null)
		{
			_viewModel = new GrowableNodeGlyphsViewModel<BuildArray>(_buildArray, TerminalsToWatchForTypeChanges);
			((FrameworkElement)this).DataContext = _viewModel;
		}
		_viewModel.PropertyChanged += ViewModel_PropertyChanged;
		return _viewModel;
	}

	public void InitializeElement(Element element)
	{
		InitializeNodeGlyphs();
		UpdateInputTerminalGlyphs();
	}

	private List<Terminal> TerminalsToWatchForTypeChanges()
	{
		int num = 2;
		if (_buildArray != null)
		{
			num = _buildArray.VerticalChunkCount;
		}
		if (_terminalsToWatch == null)
		{
			_terminalsToWatch = new List<Terminal>(num);
		}
		if (_terminalsToWatch.Count != num && _buildArray != null)
		{
			_terminalsToWatch.Clear();
			for (int i = 0; i < num; i++)
			{
				_terminalsToWatch.Add(_buildArray.GetElementTerminal(i));
			}
		}
		return _terminalsToWatch;
	}

	public void Deselect()
	{
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		BuildArrayAdorner toolBar = new BuildArrayAdorner(_buildArray, this);
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
		ControlAdorner item = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)floatingToolBar, Placement.BelowCenter);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		ResizeAdorner item = new ResizeAdorner((UIElement)(object)this, softSelect: true, ResizeDirection.Vertical);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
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

	private void InitializeNodeGlyphs()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Clear();
		FrameworkElement val = (FrameworkElement)_firstChunkTemplate.LoadContent();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
		_cachedChunkCount = 1;
		UpdateNodeGlyphs();
	}

	public void UpdateNodeGlyphs()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		int verticalChunkCount = _buildArray.VerticalChunkCount;
		while (_cachedChunkCount > verticalChunkCount)
		{
			_cachedChunkCount--;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).RemoveAt(_cachedChunkCount);
		}
		while (_cachedChunkCount < verticalChunkCount)
		{
			FrameworkElement val;
			if (_cachedChunkCount % 2 == 0)
			{
				val = (FrameworkElement)_evenChunkTemplate.LoadContent();
				val.Margin = new Thickness(0.0, (double)(14 * _cachedChunkCount - 4), 0.0, 0.0);
			}
			else
			{
				val = (FrameworkElement)_oddChunkTemplate.LoadContent();
				val.Margin = new Thickness(0.0, (double)(14 * _cachedChunkCount - 2), 0.0, 0.0);
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
			_cachedChunkCount++;
		}
	}

	private void UpdateInputTerminalGlyphs()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		int verticalChunkCount = _buildArray.VerticalChunkCount;
		int num = _buildArray.InputTerminals.Max((Terminal t) => t.DataType.IsArray ? t.DataType.GetArrayRank() : 0);
		for (int num2 = 0; num2 < verticalChunkCount; num2++)
		{
			Terminal elementTerminal = _buildArray.GetElementTerminal(num2);
			IDataType dataType = elementTerminal.DataType;
			if (dataType == null)
			{
				continue;
			}
			Grid val = (Grid)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children)[num2];
			if (val != null)
			{
				if (num == 0 || (dataType.IsArray && dataType.GetArrayRank() == num))
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)[0].Visibility = (Visibility)0;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)[1].Visibility = (Visibility)1;
				}
				else
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)[0].Visibility = (Visibility)1;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)[1].Visibility = (Visibility)0;
				}
			}
		}
	}

}
