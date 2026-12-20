using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class BlockPortIndicator : UserControl, IValueDisplay
{
	public const string Identifier = "Port";

	public const double DaisyChainDefaultWidth = 19.0;

	public const double PortIndicatorDefaultWidth = 36.0;

	private bool _isDatalog;

	private bool _isSwitch;

	public static readonly DependencyProperty DaisyChainModeProperty = DependencyProperty.Register("DaisyChainMode", typeof(bool?), typeof(BlockPortIndicator), new PropertyMetadata((object)null, (PropertyChangedCallback)UpdateVisualCallback));

	public static readonly DependencyProperty PortValueProperty = DependencyProperty.Register("PortValue", typeof(string), typeof(BlockPortIndicator), new PropertyMetadata((object)null, (PropertyChangedCallback)UpdateVisualCallback));








	[Import(typeof(DaisyChainModel))]
	public DaisyChainModel DaisyChainModel { get; set; }

	public bool? DaisyChainMode
	{
		get
		{
			return (bool?)((DependencyObject)this).GetValue(DaisyChainModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DaisyChainModeProperty, (object)value);
		}
	}

	public string PortValue
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(PortValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PortValueProperty, (object)value);
		}
	}

	public double DaisyChainWidth => ((FrameworkElement)_daisyChainGrid).Width;

	public double DaisyChainRightMargin
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Thickness margin = ((FrameworkElement)_daisyChainGrid).Margin;
			return margin.Right;
		}
	}

	public bool IsDaisyChainVisible
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((UIElement)_daisyChainGrid).Visibility == 0;
		}
	}

	public double PortIndicatorWidth => ((FrameworkElement)_portIndicatorGrid).Width;

	public BlockPortIndicator()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		InitializeComponent();
		DesigntimeCanvas.AddPreviewMouseEnter((DependencyObject)(object)_daisyChainGrid, DaisyChain_OnCanvasMouseEnter);
		DesigntimeCanvas.AddPreviewMouseLeave((DependencyObject)(object)_daisyChainGrid, DaisyChain_OnCanvasMouseLeave);
		DesigntimeCanvas.AddPreviewMouseEnter((DependencyObject)(object)_portIndicatorGrid, Port_OnCanvasMouseEnter);
		DesigntimeCanvas.AddPreviewMouseLeave((DependencyObject)(object)_portIndicatorGrid, Port_OnCanvasMouseLeave);
		((FrameworkElement)this).Loaded += BlockPortIndicator_Loaded;
		ToolTipService.SetToolTip((DependencyObject)(object)_daisyChainGrid, (object)Blocks.TooltipDaisyChainBrick);
	}

	private void BlockPortIndicator_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= BlockPortIndicator_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			Binding val = new Binding("DaisyChainMode");
			val.Source = DaisyChainModel;
			Binding val2 = val;
			((FrameworkElement)this).SetBinding(DaisyChainModeProperty, val2);
			if (((FrameworkElement)this).DataContext is BlockTerminalViewModel && ((BlockTerminalViewModel)((FrameworkElement)this).DataContext).Owner is DatalogSensorViewModel)
			{
				_isDatalog = true;
			}
			if (((FrameworkElement)this).DataContext is BlockTerminalViewModel && ((BlockTerminalViewModel)((FrameworkElement)this).DataContext).Owner != null)
			{
				BlockNodeViewModel owner = ((BlockTerminalViewModel)((FrameworkElement)this).DataContext).Owner;
				_isSwitch = owner.IsCaseStructureSelector;
			}
			if (_isSwitch || _isDatalog)
			{
				UpdateVisual();
			}
		}
	}

	private static void UpdateVisualCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BlockPortIndicator blockPortIndicator = (BlockPortIndicator)(object)d;
		blockPortIndicator.UpdateVisual();
	}

	private void UpdateVisual()
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (_isDatalog)
		{
			((UIElement)_daisyChainGrid).Visibility = (Visibility)1;
		}
		else if (DaisyChainMode.HasValue && PortValue != null)
		{
			if (DaisyChainMode.Value)
			{
				((UIElement)_daisyChainGrid).Visibility = (Visibility)0;
				string daisyChain = PortClaimerModel.GetDaisyChain(PortValue);
				ToolTipService.SetToolTip((DependencyObject)(object)_daisyChainGrid, (object)(Blocks.TooltipDaisyChainBrick + ": " + daisyChain));
			}
			else if (PortClaimerModel.GetDaisyChain(PortValue) == "1")
			{
				((UIElement)_daisyChainGrid).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)_daisyChainGrid).Visibility = (Visibility)0;
				string daisyChain2 = PortClaimerModel.GetDaisyChain(PortValue);
				ToolTipService.SetToolTip((DependencyObject)(object)_daisyChainGrid, (object)(Blocks.TooltipDaisyChainBrick + ": " + daisyChain2));
			}
		}
		else
		{
			((UIElement)_daisyChainGrid).Visibility = (Visibility)1;
		}
		if ((int)((UIElement)_daisyChainGrid).Visibility == 0 && _isSwitch)
		{
			BlockNodeViewModel owner = ((BlockTerminalViewModel)((FrameworkElement)this).DataContext).Owner;
			if (owner.NumberOfVisibleTerminals == 0 || owner.NumberOfVisibleTerminals == 1)
			{
				((FrameworkElement)_daisyChainGrid).Width = 16.0;
				((FrameworkElement)_portIndicatorGrid).Width = 16.0;
			}
			else
			{
				((FrameworkElement)_daisyChainGrid).Width = 19.0;
				((FrameworkElement)_portIndicatorGrid).Width = 36.0;
			}
		}
		else
		{
			((FrameworkElement)_daisyChainGrid).Width = 19.0;
			((FrameworkElement)_portIndicatorGrid).Width = 36.0;
		}
	}

	public void SetValueBinding(Binding b)
	{
		if (b != null)
		{
			((FrameworkElement)this).SetBinding(PortValueProperty, b);
		}
		else
		{
			((DependencyObject)this).ClearValue(PortValueProperty);
		}
	}

	private void DaisyChain_OnCanvasMouseEnter(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_daisyChainBackground.BorderThickness = new Thickness(1.0);
	}

	private void DaisyChain_OnCanvasMouseLeave(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_daisyChainBackground.BorderThickness = new Thickness(0.0);
	}

	private void Port_OnCanvasMouseEnter(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_portBackground.BorderThickness = new Thickness(1.0);
	}

	private void Port_OnCanvasMouseLeave(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_portBackground.BorderThickness = new Thickness(0.0);
	}

	[DebuggerNonUserCode]
	static BlockPortIndicator()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
	}
}
