using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(int))]
[Export(typeof(PropertyValueEditor))]
public partial class Int32PropertyValueEditor : PropertyValueEditor
{

	public Int32PropertyValueEditor()
	{
		InitializeComponent();
	}

}
