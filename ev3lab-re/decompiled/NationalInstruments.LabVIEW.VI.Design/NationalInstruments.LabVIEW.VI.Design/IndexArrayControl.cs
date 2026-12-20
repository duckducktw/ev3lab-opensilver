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

public partial class IndexArrayControl : Grid, IElementPresentation, ISelectableItem, IResizableItem
{
	private GrowableNodeGlyphsViewModel<ArrayIndex> _viewModel;

	private ArrayIndex _arrayIndex;

	private List<Terminal> _terminalsToWatch;

	private int _cachedChunkCount;

	private readonly DataTemplate _outputGlyphTemplate;

	private readonly DataTemplate _indexGlyphTemplate;




	public bool ShowStandardSelectionAdorner => true;

	public PlacementResizeImportance PlacementResizeImportance => PlacementResizeImportance.HighImportance;

	public PlacementPosition PlacementPosition => PlacementPosition.BottomRight;

	public ResizeDirection ResizeDirections => ResizeDirection.Vertical;

	public IndexArrayControl()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		InitializeComponent();
		_outputGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("outputGlyphTemplate");
		_indexGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("indexGlyphTemplate");
		((FrameworkElement)this).MinWidth = 28.0;
		((FrameworkElement)this).MinHeight = 28.0;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		_terminalsToWatch = null;
		_arrayIndex = (ArrayIndex)element;
		if (_viewModel == null)
		{
			_viewModel = new GrowableNodeGlyphsViewModel<ArrayIndex>(_arrayIndex, TerminalsToWatchForTypeChanges);
			((FrameworkElement)this).DataContext = _viewModel;
		}
		_viewModel.PropertyChanged += ViewModel_PropertyChanged;
		return _viewModel;
	}

	public void InitializeElement(Element element)
	{
		UpdateNodeGlyphs();
		UpdateElementTerminalGlyphs();
	}

	public List<Terminal> TerminalsToWatchForTypeChanges()
	{
		int num = 2;
		if (_arrayIndex != null)
		{
			num = _arrayIndex.VerticalChunkCount;
		}
		if (_terminalsToWatch == null)
		{
			_terminalsToWatch = new List<Terminal>(num);
		}
		if (_terminalsToWatch.Count != num && _arrayIndex != null)
		{
			_terminalsToWatch.Clear();
			for (int i = 0; i < num; i++)
			{
				_terminalsToWatch.Add(_arrayIndex.GetElementTerminal(i));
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
			UpdateElementTerminalGlyphs();
		}
		else if (e.PropertyName == "TerminalDataType")
		{
			UpdateElementTerminalGlyphs();
		}
	}

	private void UpdateNodeGlyphs()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		int verticalChunkCount = _arrayIndex.VerticalChunkCount;
		int rank = _arrayIndex.Rank;
		while (_cachedChunkCount > verticalChunkCount)
		{
			_cachedChunkCount--;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).RemoveAt(_cachedChunkCount);
		}
		while (_cachedChunkCount < verticalChunkCount)
		{
			Grid val = new Grid();
			FrameworkElement val2 = (FrameworkElement)_outputGlyphTemplate.LoadContent();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)val2);
			FrameworkElement val3 = (FrameworkElement)_indexGlyphTemplate.LoadContent();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)val3);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
			_cachedChunkCount++;
		}
		double num = 14.0;
		double num2 = 14.0 * (double)rank;
		foreach (Grid item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children)
		{
			Grid val4 = item;
			((FrameworkElement)val4).Margin = new Thickness(0.0, num, 0.0, 0.0);
			num += num2;
			int i;
			for (i = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Count - 1; i > rank; i--)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).RemoveAt(i);
			}
			double num3 = 14.0 * (double)i;
			for (; i < rank; i++)
			{
				FrameworkElement val5 = (FrameworkElement)_indexGlyphTemplate.LoadContent();
				val5.Margin = new Thickness(0.0, num3, 0.0, 0.0);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val5);
				num3 += 14.0;
			}
		}
	}

	private void UpdateElementTerminalGlyphs()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		int verticalChunkCount = _arrayIndex.VerticalChunkCount;
		for (int i = 0; i < verticalChunkCount; i++)
		{
			Terminal elementTerminal = _arrayIndex.GetElementTerminal(i);
			IDataType dataType = elementTerminal.DataType;
			if (dataType == null)
			{
				continue;
			}
			Grid val = (Grid)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children)[i];
			Grid val2 = (Grid)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)[0];
			if (val2 != null)
			{
				if (dataType.IsArray)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[0].Visibility = (Visibility)1;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[1].Visibility = (Visibility)1;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[2].Visibility = (Visibility)0;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[3].Visibility = (Visibility)0;
				}
				else
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[0].Visibility = (Visibility)0;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[1].Visibility = (Visibility)0;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[2].Visibility = (Visibility)1;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[3].Visibility = (Visibility)1;
				}
			}
		}
	}

}
