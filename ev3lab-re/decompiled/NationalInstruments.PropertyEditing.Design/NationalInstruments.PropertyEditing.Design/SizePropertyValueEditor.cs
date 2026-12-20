using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(Size))]
public partial class SizePropertyValueEditor : PropertyValueEditor
{

	public SizePropertyValueEditor()
	{
		InitializeComponent();
	}

}
