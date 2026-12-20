using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Restricted;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class ButtonConfigRibbonGroup : RibbonGroup
{






	public ButtonConfigRibbonGroup()
	{
		InitializeComponent();
		InitializeComboBox();
	}

	public void InitializeComboBox()
	{
		if (((ItemsControl)_buttonDirectionCombo).ItemsSource == null)
		{
			ArrowDirection[] values = EnumUtility.GetValues<ArrowDirection>();
			((ItemsControl)_buttonDirectionCombo).ItemsSource = values;
		}
	}

}
