using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(long))]
public partial class Int64PropertyValueEditor : PropertyValueEditor
{

	public Int64PropertyValueEditor()
	{
		InitializeComponent();
	}

}
