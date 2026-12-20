using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(FontStretch))]
[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(FontFamily))]
[SupportedPropertyType(typeof(FontWeight))]
[SupportedPropertyType(typeof(FontStyle))]
public partial class FontPropertyValueEditor : PropertyValueEditor
{

	public FontPropertyValueEditor()
	{
		InitializeComponent();
	}

}
