using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(ColorDataScale))]
public partial class ColorDataScalePropertyValueEditor : PropertyValueEditor
{

	public ColorDataScalePropertyValueEditor()
	{
		InitializeComponent();
	}

}
