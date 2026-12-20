using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.Core.Restricted;
using NationalInstruments.Shell;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.DataLogExperiment.Views.Design;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class PaletteEquivalent : UserControl
{
	public Grid ContainerGrid => DataloggingFullGrid;
	public TabControl GraphProgrammingTabControl => _graphProgrammingTabControl;
















































	private DataLogExperimentViewModel ViewModel => ((FrameworkElement)this).DataContext as DataLogExperimentViewModel;



	[Import]
	public IUserInterface IUserInterface { get; set; }

	public PaletteEquivalent()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += PaletteEquivalent_Loaded;
	}

	private void PaletteEquivalent_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			IUserInterface.ActiveDocumentChanged += IUserInterface_ActiveDocumentChanged;
			((FrameworkElement)this).Loaded -= PaletteEquivalent_Loaded;
		}
	}

	private void IUserInterface_ActiveDocumentChanged(object sender, ActiveDocumentChangedArgs e)
	{
		Document activeDocument = e.ActiveDocument;
		if (activeDocument is DataLogExperimentDocument)
		{
			DataLogExperimentDocumentEditControl dataLogExperimentDocumentEditControl = (DataLogExperimentDocumentEditControl)activeDocument.Editors[0];
			DataLogExperimentViewModel dataContext = (DataLogExperimentViewModel)((FrameworkElement)dataLogExperimentDocumentEditControl.DataLoggingPortal).DataContext;
			((FrameworkElement)this).DataContext = dataContext;
		}
		else
		{
			((FrameworkElement)this).DataContext = null;
		}
	}

	private void TextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			TextBox val = (TextBox)sender;
			string text = val.Text;
			if (!string.IsNullOrEmpty(text))
			{
				((Control)InvisibleFocusTextBox).Focus();
			}
			switch (((FrameworkElement)val).Name)
			{
			case "DurationTextBox":
				ViewModel.Duration = text;
				break;
			case "FrequencyTextBox":
				ViewModel.Rate = text;
				break;
			}
		}
	}

	private void ConfigInfoDeleteButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((DatalogExpPortConfigInfoViewModel)((FrameworkElement)(Button)sender).DataContext).RemoveConfigInfo();
	}

	private void GraphProgrammingAvailableAxesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count > 0)
		{
			SetGraphProgrammingDocument((DatalogVerticalAxisViewModel)e.AddedItems[0], ((FrameworkElement)(TabItem)GraphProgrammingTabControl.SelectedItem).Name);
		}
	}

	private void DataSetsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count > 0)
		{
			DatalogDataSetViewModel datalogDataSetViewModel = (DatalogDataSetViewModel)e.AddedItems[0];
			int cursorPosition = CalculatorDisplayTextBox.SelectionStart;
			string text = " " + datalogDataSetViewModel.Name;
			if (IsCursorInsideFunction(cursorPosition))
			{
				text += "; ";
			}
			string text2 = CalculatorDisplayTextBox.Text.Insert(cursorPosition, text);
			CalculatorDisplayTextBox.Text = text2;
			((Selector)DataSetsListBox).SelectedIndex = -1;
			cursorPosition = cursorPosition + datalogDataSetViewModel.Name.Length + 2;
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				((Control)CalculatorDisplayTextBox).Focus();
				CalculatorDisplayTextBox.SelectionStart = cursorPosition;
			}));
			ViewModel.DataService.UpdateIsDatasetCalculationFormulaValid(((TextBox)DatasetNameTextBox).Text, CalculatorDisplayTextBox.Text);
		}
	}

	private void FunctionListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count > 0)
		{
			DataSetCalculationFunctionViewModel dataSetCalculationFunctionViewModel = (DataSetCalculationFunctionViewModel)e.AddedItems[0];
			int cursorPosition = CalculatorDisplayTextBox.SelectionStart;
			string text = CalculatorDisplayTextBox.Text.Insert(cursorPosition, dataSetCalculationFunctionViewModel.FormulaString);
			CalculatorDisplayTextBox.Text = text;
			((Selector)FunctionListBox).SelectedIndex = -1;
			cursorPosition += dataSetCalculationFunctionViewModel.FormulaString.Length;
			if (!dataSetCalculationFunctionViewModel.IsCharacterOperator)
			{
				cursorPosition--;
			}
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				((Control)CalculatorDisplayTextBox).Focus();
				CalculatorDisplayTextBox.SelectionStart = cursorPosition;
			}));
			ViewModel.DataService.UpdateIsDatasetCalculationFormulaValid(((TextBox)DatasetNameTextBox).Text, CalculatorDisplayTextBox.Text);
		}
	}

	private bool IsCursorInsideFunction(int cursorPosition)
	{
		bool flag = false;
		bool result = false;
		string text = CalculatorDisplayTextBox.Text;
		if (cursorPosition < text.Length && cursorPosition >= 0)
		{
			for (int num = cursorPosition; num >= 0; num--)
			{
				if (text[num] == '(')
				{
					flag = true;
					break;
				}
			}
			for (int i = cursorPosition; i < text.Length; i++)
			{
				if (text[i] == ')')
				{
					result = true;
					break;
				}
			}
		}
		if (flag)
		{
			return result;
		}
		return false;
	}

	private void CalculateButton_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.StopOscilloscopeMode();
		ViewModel.CalculateDataSet(CalculatorDisplayTextBox.Text, ((TextBox)UnitsTextBox).Text);
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			((Control)CalculatorDisplayTextBox).Focus();
		}));
	}

	private void CalculatorDisplayTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			ViewModel.StopOscilloscopeMode();
			ViewModel.CalculateDataSet(CalculatorDisplayTextBox.Text, ((TextBox)UnitsTextBox).Text);
		}
		else
		{
			ViewModel.DataService.UpdateIsDatasetCalculationFormulaValid(((TextBox)DatasetNameTextBox).Text, CalculatorDisplayTextBox.Text);
		}
	}

	private void DataloggingTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		IGraphProgrammingWindow graphProgrammingWindow = (IGraphProgrammingWindow)VisualTreeWalker.FindAncestorOfType<StudioWindow>((DependencyObject)(object)this);
		if (DataloggingTabControl != null && e.AddedItems.Count == 1 && ((PresentationFrameworkCollection<object>)(object)((ItemsControl)DataloggingTabControl).Items).Count > 3 && e.AddedItems[0] == ((PresentationFrameworkCollection<object>)(object)((ItemsControl)DataloggingTabControl).Items)[3])
		{
			graphProgrammingWindow.ShowGraphProgramming();
		}
		else
		{
			graphProgrammingWindow?.HideGraphProgramming();
		}
	}

	private void GraphProgrammingTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ViewModel != null && ViewModel.SelectedGraphProgrammingAxisViewModel != null)
		{
			SetGraphProgrammingDocument(ViewModel.SelectedGraphProgrammingAxisViewModel, ((FrameworkElement)(TabItem)((TabControl)sender).SelectedItem).Name);
		}
	}

	private void SetGraphProgrammingDocument(DatalogVerticalAxisViewModel verticalAxisViewModel, string selectedZone)
	{
		IGraphProgrammingWindow graphProgrammingWindow = (IGraphProgrammingWindow)VisualTreeWalker.FindAncestorOfType<StudioWindow>((DependencyObject)(object)this);
		_ = string.Empty;
		switch (selectedZone)
		{
		case "Zone0TabItem":
			graphProgrammingWindow.SetGraphProgrammingDocument(verticalAxisViewModel.Zone0VIName);
			break;
		case "Zone1TabItem":
			graphProgrammingWindow.SetGraphProgrammingDocument(verticalAxisViewModel.Zone1VIName);
			break;
		case "Zone2TabItem":
			graphProgrammingWindow.SetGraphProgrammingDocument(verticalAxisViewModel.Zone2VIName);
			break;
		}
	}

	private void TextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		if (ViewModel == null)
		{
			return;
		}
		TextBox val = (TextBox)sender;
		if (val != null && ViewModel != null)
		{
			string text = val.Text;
			switch (((FrameworkElement)val).Name)
			{
			case "DurationTextBox":
				ViewModel.Duration = text;
				break;
			case "FrequencyTextBox":
				ViewModel.Rate = text;
				break;
			}
		}
	}

	private void DatasetNameTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		ViewModel.DataService.UpdateIsDatasetCalculationFormulaValid(((TextBox)DatasetNameTextBox).Text, CalculatorDisplayTextBox.Text);
	}

}
