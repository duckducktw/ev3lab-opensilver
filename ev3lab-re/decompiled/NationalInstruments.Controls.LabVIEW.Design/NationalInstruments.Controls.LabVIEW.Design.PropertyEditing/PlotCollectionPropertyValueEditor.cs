using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[SupportedPropertyType(typeof(PlotCollection))]
[Export(typeof(PropertyValueEditor))]
public partial class PlotCollectionPropertyValueEditor : PropertyValueEditor
{

	public PlotCollectionPropertyValueEditor()
	{
		InitializeComponent();
	}

}
