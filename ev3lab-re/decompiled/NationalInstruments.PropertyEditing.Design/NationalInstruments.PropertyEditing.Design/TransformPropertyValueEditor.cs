using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(Transform))]
public partial class TransformPropertyValueEditor : ExtendedPropertyValueEditor
{

	public TransformPropertyValueEditor()
	{
		InitializeComponent();
	}

}
