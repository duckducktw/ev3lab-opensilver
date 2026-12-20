using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(CursorCollection))]
public partial class CursorCollectionPropertyValueEditor : PropertyValueEditor
{

	public CursorCollectionPropertyValueEditor()
	{
		InitializeComponent();
	}

}
