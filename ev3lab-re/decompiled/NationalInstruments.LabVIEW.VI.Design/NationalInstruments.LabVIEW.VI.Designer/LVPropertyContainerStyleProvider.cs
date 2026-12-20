using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.PropertyEditing.Design;

namespace NationalInstruments.LabVIEW.VI.Designer;

[Export(typeof(PropertyContainerStyleProvider))]
public partial class LVPropertyContainerStyleProvider : PropertyContainerStyleProvider
{

	public LVPropertyContainerStyleProvider()
	{
		InitializeComponent();
	}

}
