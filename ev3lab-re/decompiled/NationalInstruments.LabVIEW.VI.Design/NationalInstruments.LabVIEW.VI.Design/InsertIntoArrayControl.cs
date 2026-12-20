using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Shapes;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class InsertIntoArrayControl : Grid, ISelectableItem, IElementPresentation, IResizableItem
{
	private readonly DataTemplate _indexGlyphTemplate;

	private readonly DataTemplate _elementGlyphTemplate;





	public InsertIntoArray Model => ((FrameworkElement)this).DataContext as InsertIntoArray;

	public bool ShowStandardSelectionAdorner => true;

	public PlacementResizeImportance PlacementResizeImportance => PlacementResizeImportance.HighImportance;

	public PlacementPosition PlacementPosition => PlacementPosition.BottomRight;

	public ResizeDirection ResizeDirections => ResizeDirection.Vertical;

	public InsertIntoArrayControl()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		InitializeComponent();
		_indexGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("indexGlyphTemplate");
		_elementGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("elementGlyphTemplate");
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		((FrameworkElement)this).MinWidth = 28.0;
		((FrameworkElement)this).MinHeight = 42.0;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		((FrameworkElement)this).DataContext = element;
		return null;
	}

	public void InitializeElement(Element element)
	{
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

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Model.PropertyChanged -= Model_PropertyChanged;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Model.PropertyChanged += Model_PropertyChanged;
		UpdateNodeGlyphs();
	}

	private void Model_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if ((e.PropertyName == "VerticalChunkCount" || e.PropertyName == "Rank") && Model != null)
		{
			UpdateNodeGlyphs();
		}
	}

	private void UpdateNodeGlyphs()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Clear();
		int rank = Model.Rank;
		double num = 14.0;
		double num2 = num + 14.0 * (double)rank;
		for (int i = 0; i < rank; i++)
		{
			Thickness margin = new Thickness(0.0, (double)(i * 14) + num, 0.0, 0.0);
			FrameworkElement val = (FrameworkElement)_indexGlyphTemplate.LoadContent();
			val.Margin = margin;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
		}
		int verticalChunkCount = Model.VerticalChunkCount;
		for (int j = 0; j < verticalChunkCount; j++)
		{
			Thickness margin2 = new Thickness(0.0, (double)(j * 14) + num2, 0.0, 0.0);
			FrameworkElement val2 = (FrameworkElement)_elementGlyphTemplate.LoadContent();
			val2.Margin = margin2;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val2);
		}
	}

}
