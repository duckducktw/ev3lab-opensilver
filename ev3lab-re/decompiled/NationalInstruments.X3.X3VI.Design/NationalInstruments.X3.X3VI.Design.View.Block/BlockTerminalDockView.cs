using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using NationalInstruments.ContextHelp;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class BlockTerminalDockView : UserControl, ICreateTerminalPopup<string>, ICreatePopup<string>, ICreateTerminalPopup<Dictionary<string, string>>, ICreatePopup<Dictionary<string, string>>, IProvideX3TypeAtClick
{
	public FrameworkElement ClickableUIElement => (FrameworkElement)(object)TValue;

	public FrameworkElement ValueVisualElement => (FrameworkElement)(object)AvailableTerminalRect;

	public static readonly DependencyProperty IsFirstTerminalProperty = DependencyProperty.Register("IsFirstTerminal", typeof(bool), typeof(BlockTerminalDockView), new PropertyMetadata((object)false, (PropertyChangedCallback)OnIsFirstTerminalChanged));

	private bool _dataContextChangedFired;

	private bool _isFirstTerminal;

	private bool _isMousedOver;

	private StringConfiguratorHelperWithX3Type _terminalValueConfigurationHelper;

	private AllTerminalsConfiguratorHelper _allTerminalsValueConfigurationHelper;






	public bool IsFirstTerminal
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsFirstTerminalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsFirstTerminalProperty, (object)value);
		}
	}

	public BlockTerminalViewModel ViewModel => (BlockTerminalViewModel)((FrameworkElement)this).DataContext;


	public ITransactionManager TransactionManager => ViewModel.TransactionManager;


	FrameworkElement ICreatePopup<string>.PositioningUIElement => (FrameworkElement)(object)TValue;

	FrameworkElement ICreatePopup<Dictionary<string, string>>.PositioningUIElement => (FrameworkElement)(object)UIHelpers.VisualAncestorWithType<X3VIBlockNodeView>((DependencyObject)(object)this, false);

	public BlockTerminalViewModel BlockTerminalViewModel => ViewModel;

	public string Filter => null;

	public bool CanBeConfigured => true;

	public bool OnDiagramCanvas => true;

	private static void OnIsFirstTerminalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BlockTerminalDockView blockTerminalDockView = (BlockTerminalDockView)(object)d;
		blockTerminalDockView._isFirstTerminal = (bool)e.NewValue;
		blockTerminalDockView.UpdateImageSources();
	}

	private void BlockTerminalDockView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		X3Log.DebugLog.Assert(!_dataContextChangedFired, "Warning: We don't expect DataContextChanged more than once in BlockTerminalDockView_DataContextChanged");
		_dataContextChangedFired = true;
		if (ViewModel != null)
		{
			AttachedProperties.SetHelpId((DependencyObject)(object)this, ViewModel.ContextHelpId);
			if (ViewModel.ConfigurationType == TerminalConfigurationType.Single)
			{
				_terminalValueConfigurationHelper = new StringConfiguratorHelperWithX3Type(this, this);
			}
			else
			{
				_allTerminalsValueConfigurationHelper = new AllTerminalsConfiguratorHelper(this);
			}
		}
		UpdateImageSources();
	}

	private void UpdateImageSources()
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		if (((FrameworkElement)this).DataContext is BlockTerminalViewModel && ViewModel.Direction != TerminalDirection.Unknown && ViewModel.X3Type != X3Type.X3Unknown && ViewModel.X3Type != X3Type.X3Sequence)
		{
			string text = "/NationalInstruments.X3.X3VI.Design;component/View/Block/Resources/terminals/";
			text += ((ViewModel.Direction == TerminalDirection.Output) ? "output" : "input");
			switch (ViewModel.X3Type)
			{
			case X3Type.X3Numeric:
				text += "-num-circle";
				break;
			case X3Type.X3Boolean:
				text += "-bool-triangle";
				break;
			case X3Type.X3String:
				text += "-text-rect";
				break;
			case X3Type.X3BooleanArray:
				text += "-array-bool-triangle";
				break;
			case X3Type.X3NumericArray:
				text += "-array-num-circle";
				break;
			}
			if (ViewModel.Direction == TerminalDirection.Input)
			{
				text += (_isMousedOver ? "-blue" : string.Empty);
			}
			text += (_isFirstTerminal ? "-shadow" : string.Empty);
			text += ".png";
			TerminalImage.Source = (ImageSource)new BitmapImage(new Uri(text, UriKind.Relative));
		}
	}

	public BlockTerminalDockView()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).DataContextChanged += BlockTerminalDockView_DataContextChanged;
	}

	string ICreatePopup<string>.GetCurrentValue()
	{
		return ViewModel.ConfiguredValue;
	}

	Dictionary<string, string> ICreatePopup<Dictionary<string, string>>.GetCurrentValue()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (BlockTerminalViewModel terminal in ViewModel.Owner.Terminals)
		{
			X3Log.DebugLog.Assert(!dictionary.ContainsKey(terminal.Name), "Warning: Multiconfiguration does not work if any terminals have the same name");
			dictionary[terminal.Name] = terminal.ConfiguredValue;
		}
		return dictionary;
	}

	void ICreatePopup<string>.SetConfiguredValue(string configuredValue)
	{
		ViewModel.SetConfiguredValue(configuredValue);
	}

	void ICreatePopup<Dictionary<string, string>>.SetConfiguredValue(Dictionary<string, string> dictionary)
	{
		foreach (BlockTerminalViewModel terminal in ViewModel.Owner.Terminals)
		{
			terminal.SetConfiguredValue(dictionary[terminal.Name]);
		}
	}

	public void OnMouseEnter()
	{
		WiringTool wiringTool = WiringTool.GetWiringTool((FrameworkElement)(object)this);
		if (wiringTool == null || !wiringTool.InWireOperation)
		{
			_isMousedOver = true;
			if (TValue != null)
			{
				TValue.MouseOver = true;
			}
			UpdateImageSources();
		}
	}

	public void OnMouseLeave()
	{
		_isMousedOver = false;
		if (TValue != null)
		{
			TValue.MouseOver = false;
		}
		UpdateImageSources();
	}

	public void OnMouseLeftButtonDown()
	{
		_isMousedOver = false;
		if (TValue != null)
		{
			TValue.MouseOver = false;
		}
		UpdateImageSources();
	}

	public X3Type GetX3TypeAtClick()
	{
		return ViewModel.X3Type;
	}

	[DebuggerNonUserCode]
	static BlockTerminalDockView()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
