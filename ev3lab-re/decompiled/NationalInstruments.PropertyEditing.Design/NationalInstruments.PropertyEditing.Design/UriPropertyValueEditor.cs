using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(Uri))]
public partial class UriPropertyValueEditor : PropertyValueEditor
{

	public UriPropertyValueEditor()
	{
		InitializeComponent();
	}

}
