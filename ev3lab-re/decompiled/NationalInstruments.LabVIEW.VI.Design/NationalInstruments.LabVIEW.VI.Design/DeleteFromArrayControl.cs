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

public partial class DeleteFromArrayControl : Grid, IElementPresentation
{
	private readonly DataTemplate _indexGlyphTemplate;









	public DeleteFromArray Model => ((FrameworkElement)this).DataContext as DeleteFromArray;

	public DeleteFromArrayControl()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		InitializeComponent();
		_indexGlyphTemplate = (DataTemplate)((FrameworkElement)(object)this).FindResource("indexGlyphTemplate");
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		((FrameworkElement)this).DataContext = element;
		return null;
	}

	public void InitializeElement(Element element)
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
		if (e.PropertyName == "Rank" && Model != null)
		{
			UpdateNodeGlyphs();
		}
	}

	private void UpdateNodeGlyphs()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Clear();
		int rank = Model.Rank;
		double num = 28.0;
		for (int i = 0; i < rank; i++)
		{
			Thickness margin = new Thickness(0.0, num, 0.0, 0.0);
			num += 14.0;
			FrameworkElement val = (FrameworkElement)_indexGlyphTemplate.LoadContent();
			val.Margin = margin;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_overlayGrid).Children).Add((UIElement)(object)val);
		}
	}

}
