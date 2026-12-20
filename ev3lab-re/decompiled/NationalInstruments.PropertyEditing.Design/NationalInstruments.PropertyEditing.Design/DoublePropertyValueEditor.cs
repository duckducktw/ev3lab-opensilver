using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(double))]
[Export(typeof(PropertyValueEditor))]
public partial class DoublePropertyValueEditor : PropertyValueEditor
{

	public DoublePropertyValueEditor()
	{
		InitializeComponent();
	}

}
