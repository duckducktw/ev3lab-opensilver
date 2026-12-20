using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class CurveFitControl : UserControl, ICreatePopup<string>
{
	public FrameworkElement PositioningUIElement => (FrameworkElement)(object)CurveFitButton;

	private CurveFitControlConfiguratorHelper _curveFitControlConfiguratorHelper;

	private string _curveFit;

	public static readonly DependencyProperty DatalogCurveFitProperty = DependencyProperty.Register("DatalogCurveFit", typeof(DatalogCurveFit), typeof(CurveFitControl), new PropertyMetadata((PropertyChangedCallback)OnDatalogCurveFitChanged));




	public string CurveFit
	{
		get
		{
			return _curveFit;
		}
		set
		{
			_curveFit = value;
			((ContentControl)CurveFitButton).Content = value;
		}
	}

	public DatalogCurveFit DatalogCurveFit
	{
		get
		{
			return (DatalogCurveFit)((DependencyObject)this).GetValue(DatalogCurveFitProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DatalogCurveFitProperty, (object)value);
		}
	}

	public RangeCursorData ViewModel => (RangeCursorData)((FrameworkElement)this).DataContext;

	public bool CanBeConfigured => true;

	public FrameworkElement ClickableUIElement => null;

	public bool OnDiagramCanvas => false;


	public ITransactionManager TransactionManager => null;

	private static void OnDatalogCurveFitChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		CurveFitControl curveFitControl = (CurveFitControl)(object)sender;
		DatalogCurveFit datalogCurveFit = (DatalogCurveFit)args.NewValue;
		_ = string.Empty;
		switch (datalogCurveFit)
		{
		case DatalogCurveFit.FirstOrder:
			curveFitControl.CurveFit = Datalogging.CurveFit1stOrderText;
			break;
		case DatalogCurveFit.SecondOrder:
			curveFitControl.CurveFit = Datalogging.CurveFit2ndOrderText;
			break;
		case DatalogCurveFit.ThirdOrder:
			curveFitControl.CurveFit = Datalogging.CurveFit3rdOrderText;
			break;
		default:
			curveFitControl.CurveFit = Datalogging.CurveFitNoneText;
			break;
		}
	}

	public CurveFitControl()
	{
		InitializeComponent();
		_curveFitControlConfiguratorHelper = new CurveFitControlConfiguratorHelper(this);
	}

	public string GetCurrentValue()
	{
		return CurveFit;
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

	public void SetConfiguredValue(string configuredValue)
	{
		CurveFit = configuredValue;
		ViewModel.CreateCurveFit(configuredValue);
	}

	private void CurveFitButton_Click(object sender, RoutedEventArgs e)
	{
		_curveFitControlConfiguratorHelper.ManuallyShowPopup();
	}

	[DebuggerNonUserCode]
	static CurveFitControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
