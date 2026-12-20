using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Shapes;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class LineStylesRibbonGroup : RibbonGroup
{
	private LineStylesDataModel _model;

	private IList<FrameworkElement> _selectedElements;


























	public LineStylesRibbonGroup()
	{
		InitializeComponent();
	}

	public void InitializeFromElements(IEnumerable<FrameworkElement> elements)
	{
		_selectedElements = elements.ToList();
		IEnumerable<XamlElement> elements2 = elements.Select((FrameworkElement element) => DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)element)).OfType<XamlElement>();
		_model = new LineStylesDataModel(elements2);
		((FrameworkElement)this).DataContext = _model;
	}

	private void OnFillColorPicked(object sender, BrushEventArgs e)
	{
		BrushEditor.AddToRecentColors(_selectedElements[0], "Fill", e.Brush);
	}

	private void OnLineColorPicked(object sender, BrushEventArgs e)
	{
		BrushEditor.AddToRecentColors(_selectedElements[0], "Stroke", e.Brush);
	}

}
