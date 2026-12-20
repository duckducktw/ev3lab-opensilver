using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[SupportedPropertyType(typeof(NumericPointerCoercionMode))]
[Export(typeof(PropertyValueEditor))]
[SupportedPropertyType(typeof(NumericCoercionMode))]
[SupportedPropertyType(typeof(SpeedometerScaleType))]
public partial class SmartEnumPropertyValueEditor : ExtendedPropertyValueEditor
{

	public SmartEnumPropertyValueEditor()
	{
		InitializeComponent();
	}

}
