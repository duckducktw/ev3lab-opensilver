using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SupportedPropertyType(typeof(ushort))]
[Export(typeof(PropertyValueEditor))]
public partial class UInt16PropertyValueEditor : PropertyValueEditor
{

	public UInt16PropertyValueEditor()
	{
		InitializeComponent();
	}

}
