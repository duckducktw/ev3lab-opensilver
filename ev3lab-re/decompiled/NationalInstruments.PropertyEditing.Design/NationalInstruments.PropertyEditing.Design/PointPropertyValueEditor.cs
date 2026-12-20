using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(Point))]
[Export(typeof(PropertyValueEditor))]
public partial class PointPropertyValueEditor : PropertyValueEditor
{

	public PointPropertyValueEditor()
	{
		InitializeComponent();
	}

}
