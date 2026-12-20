using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(AxisCollection))]
public partial class AxisCollectionPropertyValueEditor : PropertyValueEditor
{

	public AxisCollectionPropertyValueEditor()
	{
		InitializeComponent();
	}

}
