using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(uint))]
public partial class UInt32PropertyValueEditor : PropertyValueEditor
{

	public UInt32PropertyValueEditor()
	{
		InitializeComponent();
	}

}
