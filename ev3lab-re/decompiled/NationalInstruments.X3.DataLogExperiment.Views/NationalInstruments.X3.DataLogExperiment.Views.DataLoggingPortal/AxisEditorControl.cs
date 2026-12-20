using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.DataLogExperiment.ViewModels;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class AxisEditorControl : UserControl, ICreatePopup<MiniAxisControlInfo>
{
	public FrameworkElement PositioningUIElement => (FrameworkElement)(object)EditAxisButton;

	private AxisEditorControlConfiguratorHelper _axisEditorControlConfiguratorHelper;




	public DatalogDataSetViewModel ViewModel => (DatalogDataSetViewModel)((FrameworkElement)this).DataContext;

	public MiniAxisControlInfo MiniAxisControlInfo { get; set; }

	public List<MiniAxisControlInfo> MiniAxes { get; set; }

	public bool CanBeConfigured => true;

	public FrameworkElement ClickableUIElement => null;

	public bool OnDiagramCanvas => false;


	public ITransactionManager TransactionManager => null;

	public AxisEditorControl()
	{
		InitializeComponent();
		_axisEditorControlConfiguratorHelper = new AxisEditorControlConfiguratorHelper(this);
	}

	public MiniAxisControlInfo GetCurrentValue()
	{
		return MiniAxisControlInfo;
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

	public void SetConfiguredValue(MiniAxisControlInfo configuredValue)
	{
		MiniAxisControlInfo = configuredValue;
		ViewModel.DatalogExperimentViewModel.MoveDataSetToDifferentAxis(ViewModel.ID, configuredValue.ID, configuredValue.IsNewAxis);
	}

	private void EditAxisButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected Obj, but got Unknown
		_ = ViewModel.Sensor;
		MiniAxes = new List<MiniAxisControlInfo>();
		ObservableCollection<DatalogVerticalAxisViewModel> axisSets = ViewModel.DatalogExperimentViewModel.AxisSets;
		MiniAxisControlInfo miniAxisControlInfo = null;
		bool flag = false;
		for (int num = axisSets.Count - 1; num >= 0; num--)
		{
			if (axisSets[num].Name == ViewModel.Sensor || axisSets[num].ID == "GenericAxis")
			{
				bool flag2 = axisSets[num].ID == ViewModel.VerticalAxisID;
				MiniAxes.Add(new MiniAxisControlInfo
				{
					Color = axisSets[num].TriggerColor,
					ID = axisSets[num].ID,
					IsNewAxis = false,
					IsSelected = flag2
				});
				if (flag2 && axisSets[num].ID != "GenericAxis")
				{
					miniAxisControlInfo = new MiniAxisControlInfo();
					miniAxisControlInfo.Color = axisSets[num].TriggerColor;
					miniAxisControlInfo.ID = axisSets[num].ID;
					miniAxisControlInfo.IsNewAxis = true;
					miniAxisControlInfo.IsSelected = false;
				}
				if (axisSets[num].ID == "GenericAxis")
				{
					flag = true;
				}
			}
		}
		if (miniAxisControlInfo != null && miniAxisControlInfo.ID != "GenericAxis")
		{
			MiniAxes.Add(miniAxisControlInfo);
		}
		if (!flag)
		{
			bool isNewAxis = MiniAxes.Count != 0;
			MiniAxes.Add(new MiniAxisControlInfo
			{
				Color = new SolidColorBrush(Colors.Black),
				ID = "GenericAxis",
				IsNewAxis = isNewAxis,
				IsSelected = false
			});
		}
		_axisEditorControlConfiguratorHelper.ManuallyShowPopup();
	}

}
