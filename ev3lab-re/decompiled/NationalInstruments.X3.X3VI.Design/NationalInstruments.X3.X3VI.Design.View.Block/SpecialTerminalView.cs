using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ContextHelp;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class SpecialTerminalView : UserControl, ICreateTerminalPopup<string>, ICreatePopup<string>, IProvideX3TypeAtClick
{
	public FrameworkElement ClickableUIElement => (FrameworkElement)(object)ValueDisplayWrapper;
	public FrameworkElement PositioningUIElement => (FrameworkElement)(object)ValueDisplayWrapper;

	private ConfiguratorHelper<string> _configuratorHelper;



	private BlockTerminalViewModel ViewModel => ((FrameworkElement)ValueDisplayWrapper).DataContext as BlockTerminalViewModel;

	public ITransactionManager TransactionManager => ViewModel.TransactionManager;



	public BlockTerminalViewModel BlockTerminalViewModel => ViewModel;

	public string Filter => "Special";

	public bool CanBeConfigured => true;

	public bool OnDiagramCanvas => true;

	public SpecialTerminalView()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		_configuratorHelper = new StringConfiguratorHelperWithX3Type(this, this);
		((FrameworkElement)ValueDisplayWrapper).DataContextChanged += BlockTerminalDockView_DataContextChanged;
	}

	private void BlockTerminalDockView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (ViewModel != null)
		{
			AttachedProperties.SetHelpId((DependencyObject)(object)this, ViewModel.ContextHelpId);
		}
	}

	public string GetCurrentValue()
	{
		return ViewModel.ConfiguredValue;
	}

	public void SetConfiguredValue(string configuredValue)
	{
		ViewModel.SetConfiguredValue(configuredValue);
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
		return ViewModel.X3Type;
	}

}
