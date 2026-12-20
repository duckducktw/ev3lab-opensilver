using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(DoubleCollection))]
[Export(typeof(PropertyValueEditor))]
public partial class DoubleCollectionPropertyValueEditor : PropertyValueEditor
{

	public DoubleCollectionPropertyValueEditor()
	{
		InitializeComponent();
	}

}
