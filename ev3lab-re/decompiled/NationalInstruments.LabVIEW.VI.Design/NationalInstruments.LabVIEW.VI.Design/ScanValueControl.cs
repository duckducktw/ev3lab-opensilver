using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ScanValueControl : Grid, IElementPresentation
{



	public ScanValue Model => ((FrameworkElement)this).DataContext as ScanValue;

	public ScanValueControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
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
		Model.GetOutputValueTerminal().PropertyChanged -= OutputValueTerminalDataTypeChanged;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Model.GetOutputValueTerminal().PropertyChanged += OutputValueTerminalDataTypeChanged;
		((Shape)_outputTerminalGlyph).Fill = TypeToBrushConverter.ConvertType(Model.GetOutputValueTerminal().DataType);
	}

	private void OutputValueTerminalDataTypeChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "DataType")
		{
			((Shape)_outputTerminalGlyph).Fill = TypeToBrushConverter.ConvertType(Model.GetOutputValueTerminal().DataType);
		}
	}

}
