using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ArraySubsetControl : Grid, IElementPresentation
{
	private readonly DataTemplate _indexGlyphTemplate;

	private readonly DataTemplate _lengthGlyphTemplate;





	public ArraySubset Model => ((FrameworkElement)this).DataContext as ArraySubset;

	public ArraySubsetControl()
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
		_lengthGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("lengthGlyphTemplate");
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		((FrameworkElement)this).DataContext = element;
		if (Model != null)
		{
			UpdateNodeGlyphs();
		}
		return null;
	}

	public void InitializeElement(Element element)
	{
	}

	private void Model_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Rank" && Model != null)
		{
			UpdateNodeGlyphs();
		}
	}

	private void UpdateNodeGlyphs()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Clear();
		int rank = Model.Rank;
		double num = 14.0;
		for (int i = 0; i < rank; i++)
		{
			Thickness margin = new Thickness(0.0, num, 0.0, 0.0);
			num += 14.0;
			FrameworkElement val = (FrameworkElement)_indexGlyphTemplate.LoadContent();
			val.Margin = margin;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
			Thickness margin2 = new Thickness(2.0, num + 3.5, 0.0, 0.0);
			num += 14.0;
			FrameworkElement val2 = (FrameworkElement)_lengthGlyphTemplate.LoadContent();
			val2.Margin = margin2;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val2);
		}
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Model.PropertyChanged -= Model_PropertyChanged;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Model.PropertyChanged += Model_PropertyChanged;
	}

}
