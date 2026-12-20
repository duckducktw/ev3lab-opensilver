using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(sbyte))]
[Export(typeof(PropertyValueEditor))]
public partial class Int8PropertyValueEditor : PropertyValueEditor
{

	public Int8PropertyValueEditor()
	{
		InitializeComponent();
	}

}
