using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(byte))]
[Export(typeof(PropertyValueEditor))]
public partial class UInt8PropertyValueEditor : PropertyValueEditor
{

	public UInt8PropertyValueEditor()
	{
		InitializeComponent();
	}

}
