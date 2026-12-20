using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(ulong))]
public partial class UInt64PropertyValueEditor : PropertyValueEditor
{

	public UInt64PropertyValueEditor()
	{
		InitializeComponent();
	}

}
