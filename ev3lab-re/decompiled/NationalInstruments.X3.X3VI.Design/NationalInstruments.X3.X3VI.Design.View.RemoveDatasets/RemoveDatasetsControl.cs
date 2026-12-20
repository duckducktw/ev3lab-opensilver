using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.DataLogExperiment.Views.Design;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View.RemoveDatasets;

public partial class RemoveDatasetsControl : UserControl, IToolChildWindowContent
{
	private ToolChildWindow _parentChildWindow;

	private int _defaultFromText = 250;

	private int _defaultToText = 255;

	private string _regexPattern = "[^0-9-,.]";







	public ModalityState ModalityState => ModalityState.Modal;

	public RemoveDatasetsControl()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		InitializeComponent();
		_fromTextBox.Text = ConfiguredValueUtilities.GetUserValueString(_defaultFromText);
		_toTextBox.Text = ConfiguredValueUtilities.GetUserValueString(_defaultToText);
		((FrameworkElement)this).Loaded += RemoveDatasetsControl_Loaded;
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = MessagesWarningsErrors.RemoveValuesFromDatasetTitle;
	}

	private void RemoveDatasetsControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	private void Ok_Click(object sender, RoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		if (dataLogExperimentViewModel.SelectedDataSet != null && ConfiguredValueUtilities.TryParseUserValueString(_fromTextBox.Text, BuiltinDataType.Double, out var value) && ConfiguredValueUtilities.TryParseUserValueString(_toTextBox.Text, BuiltinDataType.Double, out var value2))
		{
			double startValue;
			double endValue;
			if ((double)value2 > (double)value)
			{
				startValue = (double)value;
				endValue = (double)value2;
			}
			else
			{
				startValue = (double)value2;
				endValue = (double)value;
			}
			dataLogExperimentViewModel.RemoveValuesFromSelectedDataSet(startValue, endValue);
		}
		_parentChildWindow.Close();
	}

	private void Cancel_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

	private DataLogExperimentViewModel GetDataLogExperimentViewModel()
	{
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return null;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		if (activeDocument is DataLogExperimentDocument)
		{
			foreach (DocumentEditControl editor in activeDocument.Editors)
			{
				if (editor is DataLogExperimentDocumentEditControl)
				{
					return (DataLogExperimentViewModel)((FrameworkElement)(DataLogExperimentDocumentEditControl)editor).DataContext;
				}
			}
		}
		return null;
	}

	private void _toTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		TextChanged((TextBox)sender);
		UpdateButtonState();
	}

	private void _fromTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		TextChanged((TextBox)sender);
		UpdateButtonState();
	}

	private void UpdateButtonState()
	{
		bool isEnabled = true;
		object value;
		if (string.IsNullOrEmpty(_fromTextBox.Text) || string.IsNullOrEmpty(_toTextBox.Text))
		{
			isEnabled = false;
		}
		else if (!ConfiguredValueUtilities.TryParseUserValueString(_fromTextBox.Text, BuiltinDataType.Double, out value))
		{
			isEnabled = false;
		}
		else if (!ConfiguredValueUtilities.TryParseUserValueString(_toTextBox.Text, BuiltinDataType.Double, out value))
		{
			isEnabled = false;
		}
		((Control)_okButton).IsEnabled = isEnabled;
	}

	private void TextChanged(TextBox textBox)
	{
		string text = textBox.Text;
		string text2 = Regex.Replace(textBox.Text, _regexPattern, string.Empty);
		if (text.Length != text2.Length)
		{
			int selectionStart = textBox.SelectionStart - (text.Length - text2.Length);
			textBox.Text = text2;
			textBox.SelectionStart = selectionStart;
		}
	}

}
