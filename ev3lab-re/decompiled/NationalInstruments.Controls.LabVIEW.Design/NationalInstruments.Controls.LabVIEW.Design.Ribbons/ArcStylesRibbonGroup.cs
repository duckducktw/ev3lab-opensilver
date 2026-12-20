using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Shapes;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class ArcStylesRibbonGroup : RibbonGroup
{
	private LineStylesDataModel _model;

	private IList<FrameworkElement> _selectedElements;
























	public ArcStylesRibbonGroup()
	{
		InitializeComponent();
	}

	public void InitializeFromElements(IEnumerable<IDesignerItem> elements)
	{
		_selectedElements = elements.Select((IDesignerItem item) => item.View).ToList();
		_model = new LineStylesDataModel(elements.Select((IDesignerItem item) => item.Model).OfType<XamlElement>());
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
