using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.FrontPanelRuntime;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class EventScriptActionPage : UserControl
{



	public EventScriptActionPage()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		EventScriptActionInfo info = (EventScriptActionInfo)((FrameworkElement)this).DataContext;
		string errorMessageReturn;
		switch (FrontPanelRunTimeSupport.CheckScript(info, out errorMessageReturn))
		{
		case ScriptErrors.ScriptError:
			NIMessageBox.Show(errorMessageReturn, "Script Error", (MessageBoxButton)0);
			break;
		case ScriptErrors.NoError:
			NIMessageBox.Show("Script OK");
			break;
		}
	}

}
