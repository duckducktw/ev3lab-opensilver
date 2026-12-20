using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class CasePatternView : UserControl, ICreateTerminalPopup<string>, ICreatePopup<string>, IProvideX3TypeAtClick
{
	public FrameworkElement ClickableUIElement => (FrameworkElement)(object)TerminalDisplayWrapper;
	public FrameworkElement PositioningUIElement => (FrameworkElement)(object)TerminalDisplayWrapper;

	private StringConfiguratorHelperWithX3Type _configuratorHelper;





	public CasePickerItemViewModel ViewModel => ((FrameworkElement)this).DataContext as CasePickerItemViewModel;

	public ITransactionManager TransactionManager => ViewModel.TransactionManager;



	public BlockTerminalViewModel BlockTerminalViewModel => ViewModel.CasePickerViewModel.GetCaseTerminalViewModel();

	public string Filter => null;

	public bool CanBeConfigured => !ViewModel.CasePickerViewModel.IsBooleanType;

	public bool OnDiagramCanvas => true;

	public CasePatternView()
	{
		InitializeComponent();
		_configuratorHelper = new StringConfiguratorHelperWithX3Type(this, this);
	}

	private void Pressed(object sender, EventArgs e)
	{
		ViewModel.MakeDiagramDefault();
	}

	private void DeleteButton_Activate(object sender, ActivateEventArgs e)
	{
		ViewModel.DeleteDiagram();
	}

	public string GetCurrentValue()
	{
		return ViewModel.Pattern;
	}

	public void SetConfiguredValue(string configuredValue)
	{
		ViewModel.SetPattern(configuredValue);
	}

	public void OnMouseEnter()
	{
	}

	public void OnMouseLeave()
	{
	}

	public void OnMouseLeftButtonDown()
	{
	}

	public X3Type GetX3TypeAtClick()
	{
		return ViewModel.CasePickerViewModel.CaseSelectorType;
	}

}
