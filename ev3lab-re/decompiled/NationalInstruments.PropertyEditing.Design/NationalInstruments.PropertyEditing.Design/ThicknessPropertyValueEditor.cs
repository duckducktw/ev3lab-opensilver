using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(Thickness))]
[Export(typeof(PropertyValueEditor))]
public partial class ThicknessPropertyValueEditor : PropertyValueEditor
{

	public ThicknessPropertyValueEditor()
	{
		InitializeComponent();
	}

}
