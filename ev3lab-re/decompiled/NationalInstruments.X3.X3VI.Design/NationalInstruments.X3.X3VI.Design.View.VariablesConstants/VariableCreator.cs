using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.NamedGlobalData;

namespace NationalInstruments.X3.X3VI.Design.View.VariablesConstants;

public partial class VariableCreator : UserControl, IToolChildWindowContent
{
	private const string VariableNameAllowedCharacters = "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-";

	private const string VariableNameRegexPattern = "[^0-9a-zA-Z _-]";

	private ToolChildWindow _parentChildWindow;

	private bool _finished;







	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public NamedGlobalDataModelProvider NamedGlobalDataModelProvider { get; set; }

	public X3Type CreatedDatumType { get; private set; }

	public string CreatedDatumName { get; private set; }

	public ModalityState ModalityState => ModalityState.SuperModal;

	public VariableCreator(X3Type datumType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		InitializeComponent();
		CreatedDatumType = datumType;
		UpdateVisual();
		((FrameworkElement)this).Loaded += VariableCreator_Loaded;
	}

	private void VariableCreator_Loaded(object sender, RoutedEventArgs e)
	{
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			((Control)VariableNameTextBox).Focus();
		}
	}

	private void UpdateVisual()
	{
		if (CreatedDatumType == X3Type.X3Unknown)
		{
			((UIElement)VariableTypeGrid).Visibility = (Visibility)0;
			((Selector)VariableTypesComboBox).SelectedIndex = 0;
		}
	}

	private void VariableTypesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (e.AddedItems.Count == 1)
		{
			CreatedDatumType = (X3Type)Enum.Parse(typeof(X3Type), (string)((FrameworkElement)(ComboBoxItem)e.AddedItems[0]).Tag, ignoreCase: true);
		}
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = GeneralDialogs.VariableDialogTitle;
	}

	private void Ok_Click(object sender, RoutedEventArgs e)
	{
		Finish();
	}

	private void VariableNameTextBox_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter && ((Control)_okButton).IsEnabled)
		{
			Finish();
			e.Handled = true;
		}
	}

	private void Finish()
	{
		if (_finished)
		{
			return;
		}
		_finished = true;
		string text = ((TextBox)VariableNameTextBox).Text;
		if (NamedGlobalDataModelProvider.Model.TryFindDatum(text) != null)
		{
			MessageDialog.ShowError(MessagesWarningsErrors.VariableNameInUseError, GeneralEditor.OkButton, null, null, null, null, null, null);
			string nameNotInUse = NamedGlobalDataModelProvider.Model.GetNameNotInUse(text);
			((TextBox)VariableNameTextBox).Text = nameNotInUse;
			_finished = false;
			return;
		}
		ITransactionManager transactionManager = NamedGlobalDataModelProvider.Model.TransactionManager;
		using (IActiveTransaction transaction = ((transactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? transactionManager.BeginTransaction("AddDatum", TransactionPurpose.User) : null))
		{
			NamedGlobalDataModelProvider.Model.AddDatum(new NamedGlobalDatum(text, NamedGlobalDatumKind.Variable, CreatedDatumType, undeletable: false, null));
			CreatedDatumName = text;
			transaction.CheckNullCommit();
		}
		_parentChildWindow.Close();
	}

	private void Cancel_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

	private void VariableNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		((Control)_okButton).IsEnabled = true;
		string text = ((TextBox)VariableNameTextBox).Text;
		if (string.IsNullOrEmpty(text))
		{
			((Control)_okButton).IsEnabled = false;
		}
		if (Regex.IsMatch(text, "[^0-9a-zA-Z _-]"))
		{
			VariableNameTextBox.ShowValidationMessage();
			VariableNameTextBox.ValidationMessage = string.Format(MessagesWarningsErrors.StringValidationVariableName, "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-");
			((Control)_okButton).IsEnabled = false;
		}
		else
		{
			VariableNameTextBox.HideValidationMessage();
		}
	}

}
