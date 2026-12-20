using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[SupportedPropertyType(typeof(ICartesianAxis))]
[Export(typeof(PropertyValueEditor))]
public partial class AxisPropertyValueEditor : PropertyValueEditor
{

	public AxisPropertyValueEditor()
	{
		InitializeComponent();
	}

}
