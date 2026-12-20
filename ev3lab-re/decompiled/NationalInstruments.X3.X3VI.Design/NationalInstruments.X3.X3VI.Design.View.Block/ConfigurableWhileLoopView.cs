using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class ConfigurableWhileLoopView : UserControl, ICreatePopup<string>, IProvideX3TypeAtClick
{
	public SequenceInWiringBump SeqInputVisual => _seqInputVisual;
	public SequenceOutWiringBump SeqOutputVisual => _seqOutputVisual;
	public FrameworkElement ClickableUIElement => (FrameworkElement)(object)InterruptControl;
	public FrameworkElement PositioningUIElement => (FrameworkElement)(object)PositioningElement;

	private WhileLoopConfiguratorHelper _configuratorHelper;








	private ConfigurableWhileLoopViewModel ViewModel => ((FrameworkElement)this).DataContext as ConfigurableWhileLoopViewModel;



	public ITransactionManager TransactionManager => ViewModel.TransactionManager;



	public bool CanBeConfigured => true;

	public bool OnDiagramCanvas => true;

	public ConfigurableWhileLoopView()
	{
		InitializeComponent();
		_configuratorHelper = new WhileLoopConfiguratorHelper(this);
	}

	public string GetCurrentValue()
	{
		return ViewModel.InterruptName;
	}

	public void SetConfiguredValue(string configuredValue)
	{
		ViewModel.SetInterruptName(configuredValue);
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
		return X3Type.X3String;
	}

}
