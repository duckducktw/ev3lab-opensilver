using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(short))]
public partial class Int16PropertyValueEditor : PropertyValueEditor
{

	public Int16PropertyValueEditor()
	{
		InitializeComponent();
	}

}
