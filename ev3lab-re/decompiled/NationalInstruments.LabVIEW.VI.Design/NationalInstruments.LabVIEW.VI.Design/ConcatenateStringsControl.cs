using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ConcatenateStringsControl : Grid, ISelectableItem, IElementPresentation, IResizableItem
{
	private readonly DataTemplate _arrowheadPathTemplate;

	private readonly DataTemplate _inputRectTemplate;

	private readonly SolidColorBrush _blackBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));

	private readonly SolidColorBrush _grayBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)128, (byte)128, (byte)128));




	public ConcatenateStrings Model => ((FrameworkElement)this).DataContext as ConcatenateStrings;

	public bool ShowStandardSelectionAdorner => true;

	public PlacementResizeImportance PlacementResizeImportance => PlacementResizeImportance.HighImportance;

	public PlacementPosition PlacementPosition => PlacementPosition.BottomRight;

	public ResizeDirection ResizeDirections => ResizeDirection.Vertical;

	public ConcatenateStringsControl()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		InitializeComponent();
		_arrowheadPathTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("arrowheadPathTemplate");
		_inputRectTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("inputRectTemplate");
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		((FrameworkElement)this).MinWidth = 28.0;
		((FrameworkElement)this).MinHeight = 14.0;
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
		if (e.PropertyName == "VerticalChunkCount" && Model != null)
		{
			UpdateNodeGlyphs();
		}
	}

	private void UpdateNodeGlyphs()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Clear();
		int verticalChunkCount = Model.VerticalChunkCount;
		for (int i = 0; i < verticalChunkCount; i++)
		{
			SolidColorBrush fill;
			if (i <= 0)
			{
				fill = null;
			}
			else
			{
				fill = ((i >= verticalChunkCount - 1) ? _blackBrush : _grayBrush);
			}
			Thickness margin = new Thickness(3.0, (double)(i * 14 + 5), 0.0, 0.0);
			Thickness margin2 = new Thickness(10.0, (double)(i * 14) + 5.5, 0.0, 0.0);
			Shape val = (Shape)_inputRectTemplate.LoadContent();
			((FrameworkElement)val).Margin = margin;
			val.Fill = (Brush)(object)fill;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
			FrameworkElement val2 = (FrameworkElement)_arrowheadPathTemplate.LoadContent();
			val2.Margin = margin2;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val2);
		}
	}

}
