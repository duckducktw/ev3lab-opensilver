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

public partial class ReplaceArraySubsetControl : Grid, IElementPresentation, ISelectableItem, IResizableItem
{
	private GrowableNodeGlyphsViewModel<ReplaceArraySubset> _viewModel;

	private ReplaceArraySubset _replaceArraySubset;

	private List<Terminal> _terminalsToWatch;

	private int _cachedChunkCount;

	private readonly DataTemplate _indexGlyphTemplate;

	private readonly DataTemplate _elementGlyphTemplate;





	public bool ShowStandardSelectionAdorner => true;

	public PlacementResizeImportance PlacementResizeImportance => PlacementResizeImportance.HighImportance;

	public PlacementPosition PlacementPosition => PlacementPosition.BottomRight;

	public ResizeDirection ResizeDirections => ResizeDirection.Vertical;

	public ReplaceArraySubsetControl()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		InitializeComponent();
		_indexGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("indexGlyphTemplate");
		_elementGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("elementGlyphTemplate");
		((FrameworkElement)this).MinWidth = 28.0;
		((FrameworkElement)this).MinHeight = 42.0;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		_terminalsToWatch = null;
		_replaceArraySubset = (ReplaceArraySubset)element;
		if (_viewModel == null)
		{
			_viewModel = new GrowableNodeGlyphsViewModel<ReplaceArraySubset>(_replaceArraySubset, TerminalsToWatchForTypeChanges);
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
		if (_replaceArraySubset != null)
		{
			num = _replaceArraySubset.VerticalChunkCount;
		}
		if (_terminalsToWatch == null)
		{
			_terminalsToWatch = new List<Terminal>(num);
		}
		if (_terminalsToWatch.Count != num && _replaceArraySubset != null)
		{
			_terminalsToWatch.Clear();
			for (int i = 0; i < num; i++)
			{
				_terminalsToWatch.Add(_replaceArraySubset.GetElementTerminal(i));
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected Obj, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		int verticalChunkCount = _replaceArraySubset.VerticalChunkCount;
		int rank = _replaceArraySubset.Rank;
		while (_cachedChunkCount > verticalChunkCount)
		{
			_cachedChunkCount--;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).RemoveAt(_cachedChunkCount);
		}
		while (_cachedChunkCount < verticalChunkCount)
		{
			Grid val = new Grid();
			FrameworkElement val2 = (FrameworkElement)_elementGlyphTemplate.LoadContent();
			val2.Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)val2);
			FrameworkElement val3 = (FrameworkElement)_indexGlyphTemplate.LoadContent();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)val3);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
			_cachedChunkCount++;
		}
		double num = 14.0;
		double num2 = 14.0 * (double)(rank + 1);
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
			FrameworkElement val6 = (FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children)[0];
			val6.Margin = new Thickness(0.0, 14.0 * (double)i, 0.0, 0.0);
		}
	}

	private void UpdateElementTerminalGlyphs()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		int verticalChunkCount = _replaceArraySubset.VerticalChunkCount;
		for (int i = 0; i < verticalChunkCount; i++)
		{
			Terminal elementTerminal = _replaceArraySubset.GetElementTerminal(i);
			IDataType dataType = elementTerminal.DataType;
			if (dataType == null)
			{
				continue;
			}
			bool isArray = dataType.IsArray;
			Grid val = (Grid)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children)[i];
			Grid val2 = (Grid)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)[0];
			if (val2 != null)
			{
				if (isArray)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[0].Visibility = (Visibility)0;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[1].Visibility = (Visibility)0;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[2].Visibility = (Visibility)0;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[3].Visibility = (Visibility)1;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[4].Visibility = (Visibility)1;
				}
				else
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[0].Visibility = (Visibility)1;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[1].Visibility = (Visibility)1;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[2].Visibility = (Visibility)1;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[3].Visibility = (Visibility)0;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[4].Visibility = (Visibility)0;
				}
			}
		}
	}

}
