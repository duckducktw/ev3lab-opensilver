using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(float))]
[Export(typeof(PropertyValueEditor))]
public partial class SinglePropertyValueEditor : PropertyValueEditor
{

	public SinglePropertyValueEditor()
	{
		InitializeComponent();
	}

}
