using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public sealed partial class PredictionChildWindow : X3ChildWindow
{
	private DataLoggingPortal _datalogExperimentView;

	private DataLogExperimentViewModel _datalogExperimentViewModel;

	private WritableGraph _graph;

	private bool _isEditPredictionMode;

	private bool _applyButtonFlag;

	private string _applyButtonDatasetName;

	private FormulaPredictionType _applyFormulaType;

	private string _applyFormulaArgs;

	private string _editPredictionNameCache;

	private DatalogVerticalAxisViewModel _editPredictionAxisViewModelCache;

	private FormulaPredictionType _editFormulaTypeCache;

	private string _editFormulaArgsCache;

	private string _predictionName = string.Empty;

































































































































	public override ModalityState ModalityState => ModalityState.Modal;

	public PredictionChildWindow(DataLoggingPortal view, DataLogExperimentViewModel viewModel, WritableGraph graph, bool isEditPredictionMode)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		InitializeComponent();
		Title = (isEditPredictionMode ? MessagesWarningsErrors.GeneralDialogs_EditPrediction : MessagesWarningsErrors.GeneralDialogs_NewPrediction);
		_datalogExperimentView = view;
		_datalogExperimentViewModel = viewModel;
		((FrameworkElement)this).DataContext = viewModel;
		_graph = graph;
		_isEditPredictionMode = isEditPredictionMode;
		((FrameworkElement)this).Loaded += PredictionChildWindow_Loaded;
	}

	public override void OnLostFocusMustBeImplementedInLeafAndMustSealImplementer()
	{
		Delegate obj = Delegate.CreateDelegate(typeof(RoutedEventHandler), this, "ChildWindow_LostFocus");
		((UIElement)this).LostFocus -= (RoutedEventHandler)(object)((obj is RoutedEventHandler) ? obj : null);
	}

	private void PredictionChildWindow_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= PredictionChildWindow_Loaded;
		_applyButtonFlag = false;
		((ItemsControl)SensorComboBox).ItemsSource = _datalogExperimentViewModel.VerticalAxesList;
		if (_datalogExperimentViewModel.VerticalAxesList.Count > 0)
		{
			((Selector)SensorComboBox).SelectedIndex = 0;
		}
		if (_isEditPredictionMode)
		{
			DatalogDataSetViewModel selectedDataSet = _datalogExperimentViewModel.SelectedDataSet;
			if (selectedDataSet == null || selectedDataSet.Source != DataSetSource.FormulaPrediction)
			{
				return;
			}
			foreach (DatalogVerticalAxisViewModel item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)SensorComboBox).Items)
			{
				if (item.ID == selectedDataSet.VerticalAxisID)
				{
					((Selector)SensorComboBox).SelectedItem = item;
					_editPredictionAxisViewModelCache = item;
					break;
				}
			}
			PredictionNameTextBox.Text = selectedDataSet.Name;
			_editPredictionNameCache = selectedDataSet.Name;
			string[] array = selectedDataSet.Formula.Split(new char[1] { ':' });
			if (array.Count() > 0 && Enum.TryParse<FormulaPredictionType>(array[0], out var result))
			{
				ShowPredictionFormula(result, array);
				_editFormulaTypeCache = result;
				_editFormulaArgsCache = GetFormulaArgs(result);
			}
			else
			{
				ShowPredictionFormula(FormulaPredictionType.Linear, new string[0]);
			}
			((ToggleButton)FormulaRadioButton).IsChecked = true;
			EnableFormulaPrediction();
			DisablePencilPrediction();
		}
		else
		{
			((ToggleButton)PencilRadioButton).IsChecked = true;
			ShowPredictionFormula(FormulaPredictionType.Linear, new string[0]);
			EnablePencilPrediction();
			DisableFormulaPrediction();
		}
	}

	private void DisablePencilPrediction()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		((UIElement)PencilSelectionRect).Visibility = (Visibility)0;
		PencilTextBlock.Foreground = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)178, (byte)178, (byte)178));
	}

	private void EnablePencilPrediction()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		((UIElement)PencilSelectionRect).Visibility = (Visibility)1;
		PencilTextBlock.Foreground = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)49, (byte)49, (byte)49));
		((Control)OKButton).IsEnabled = _datalogExperimentViewModel.VerticalAxesList.Count > 0;
	}

	private void DisableFormulaPrediction()
	{
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected Obj, but got Unknown
		((UIElement)FormulaSelectionRect).Visibility = (Visibility)0;
		((Control)ApplyButton).IsEnabled = false;
		((Control)FormulaComboBox).IsEnabled = false;
		((Control)LinearFormulaArg0TextBox).IsEnabled = false;
		((Control)LinearFormulaArg1TextBox).IsEnabled = false;
		((Control)InverseFormulaArg0TextBox).IsEnabled = false;
		((Control)InverseFormulaArg1TextBox).IsEnabled = false;
		((Control)PowerFormulaArg0TextBox).IsEnabled = false;
		((Control)PowerFormulaArg1TextBox).IsEnabled = false;
		((Control)ExponentialFormulaArg0TextBox).IsEnabled = false;
		((Control)ExponentialFormulaArg1TextBox).IsEnabled = false;
		((Control)LogFormulaArg0TextBox).IsEnabled = false;
		((Control)LogFormulaArg1TextBox).IsEnabled = false;
		((Control)LogFormulaArg2TextBox).IsEnabled = false;
		((Control)SineFormulaArg0TextBox).IsEnabled = false;
		((Control)SineFormulaArg1TextBox).IsEnabled = false;
		((Control)SineFormulaArg2TextBox).IsEnabled = false;
		((Control)SineFormulaArg3TextBox).IsEnabled = false;
		((Control)CosineFormulaArg0TextBox).IsEnabled = false;
		((Control)CosineFormulaArg1TextBox).IsEnabled = false;
		((Control)CosineFormulaArg2TextBox).IsEnabled = false;
		((Control)CosineFormulaArg3TextBox).IsEnabled = false;
		((Control)TangentFormulaArg0TextBox).IsEnabled = false;
		((Control)TangentFormulaArg1TextBox).IsEnabled = false;
		((Control)TangentFormulaArg2TextBox).IsEnabled = false;
		((Control)TangentFormulaArg3TextBox).IsEnabled = false;
		((Control)AtanFormulaArg0TextBox).IsEnabled = false;
		((Control)AtanFormulaArg1TextBox).IsEnabled = false;
		((Control)AtanFormulaArg2TextBox).IsEnabled = false;
		((Control)QuadraticFormulaArg0TextBox).IsEnabled = false;
		((Control)QuadraticFormulaArg1TextBox).IsEnabled = false;
		((Control)QuadraticFormulaArg2TextBox).IsEnabled = false;
		((Control)CubicFormulaArg0TextBox).IsEnabled = false;
		((Control)CubicFormulaArg1TextBox).IsEnabled = false;
		((Control)CubicFormulaArg2TextBox).IsEnabled = false;
		((Control)CubicFormulaArg3TextBox).IsEnabled = false;
		((Control)LnFormulaArg0TextBox).IsEnabled = false;
		((Control)LnFormulaArg1TextBox).IsEnabled = false;
		((Control)LnFormulaArg2TextBox).IsEnabled = false;
		SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)178, (byte)178, (byte)178));
		LinearFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		LinearFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		InverseFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		InverseFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		PowerFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		PowerFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		ExponentialFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		ExponentialFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		LogFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		LogFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		LogFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		LogFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		SineFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		SineFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		SineFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		SineFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		CosineFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		CosineFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		CosineFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		CosineFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		TangentFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		TangentFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		TangentFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		TangentFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		AtanFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		AtanFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		AtanFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		QuadraticFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		QuadraticFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		QuadraticFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		QuadraticFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock4.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock5.Foreground = (Brush)(object)foreground;
		LnFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		LnFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		LnFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		LnFormulaTextBlock3.Foreground = (Brush)(object)foreground;
	}

	private void EnableFormulaPrediction()
	{
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected Obj, but got Unknown
		((UIElement)FormulaSelectionRect).Visibility = (Visibility)1;
		EnabledDisableOKAndApplyButtonsForFormulaPredictions();
		((Control)FormulaComboBox).IsEnabled = true;
		((Control)LinearFormulaArg0TextBox).IsEnabled = true;
		((Control)LinearFormulaArg1TextBox).IsEnabled = true;
		((Control)InverseFormulaArg0TextBox).IsEnabled = true;
		((Control)InverseFormulaArg1TextBox).IsEnabled = true;
		((Control)PowerFormulaArg0TextBox).IsEnabled = true;
		((Control)PowerFormulaArg1TextBox).IsEnabled = true;
		((Control)ExponentialFormulaArg0TextBox).IsEnabled = true;
		((Control)ExponentialFormulaArg1TextBox).IsEnabled = true;
		((Control)LogFormulaArg0TextBox).IsEnabled = true;
		((Control)LogFormulaArg1TextBox).IsEnabled = true;
		((Control)LogFormulaArg2TextBox).IsEnabled = true;
		((Control)SineFormulaArg0TextBox).IsEnabled = true;
		((Control)SineFormulaArg1TextBox).IsEnabled = true;
		((Control)SineFormulaArg2TextBox).IsEnabled = true;
		((Control)SineFormulaArg3TextBox).IsEnabled = true;
		((Control)CosineFormulaArg0TextBox).IsEnabled = true;
		((Control)CosineFormulaArg1TextBox).IsEnabled = true;
		((Control)CosineFormulaArg2TextBox).IsEnabled = true;
		((Control)CosineFormulaArg3TextBox).IsEnabled = true;
		((Control)TangentFormulaArg0TextBox).IsEnabled = true;
		((Control)TangentFormulaArg1TextBox).IsEnabled = true;
		((Control)TangentFormulaArg2TextBox).IsEnabled = true;
		((Control)TangentFormulaArg3TextBox).IsEnabled = true;
		((Control)AtanFormulaArg0TextBox).IsEnabled = true;
		((Control)AtanFormulaArg1TextBox).IsEnabled = true;
		((Control)AtanFormulaArg2TextBox).IsEnabled = true;
		((Control)QuadraticFormulaArg0TextBox).IsEnabled = true;
		((Control)QuadraticFormulaArg1TextBox).IsEnabled = true;
		((Control)QuadraticFormulaArg2TextBox).IsEnabled = true;
		((Control)CubicFormulaArg0TextBox).IsEnabled = true;
		((Control)CubicFormulaArg1TextBox).IsEnabled = true;
		((Control)CubicFormulaArg2TextBox).IsEnabled = true;
		((Control)CubicFormulaArg3TextBox).IsEnabled = true;
		((Control)LnFormulaArg0TextBox).IsEnabled = true;
		((Control)LnFormulaArg1TextBox).IsEnabled = true;
		((Control)LnFormulaArg2TextBox).IsEnabled = true;
		SolidColorBrush foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)49, (byte)49, (byte)49));
		LinearFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		LinearFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		InverseFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		InverseFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		PowerFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		PowerFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		ExponentialFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		ExponentialFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		LogFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		LogFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		LogFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		LogFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		SineFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		SineFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		SineFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		SineFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		CosineFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		CosineFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		CosineFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		CosineFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		TangentFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		TangentFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		TangentFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		TangentFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		AtanFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		AtanFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		AtanFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		QuadraticFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		QuadraticFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		QuadraticFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		QuadraticFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock3.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock4.Foreground = (Brush)(object)foreground;
		CubicFormulaTextBlock5.Foreground = (Brush)(object)foreground;
		LnFormulaTextBlock0.Foreground = (Brush)(object)foreground;
		LnFormulaTextBlock1.Foreground = (Brush)(object)foreground;
		LnFormulaTextBlock2.Foreground = (Brush)(object)foreground;
		LnFormulaTextBlock3.Foreground = (Brush)(object)foreground;
	}

	private void PencilRadioButton_Click(object sender, RoutedEventArgs e)
	{
		((ToggleButton)PencilRadioButton).IsChecked = true;
		DisableFormulaPrediction();
		EnablePencilPrediction();
	}

	private void FormulaRadioButton_Click(object sender, RoutedEventArgs e)
	{
		((ToggleButton)FormulaRadioButton).IsChecked = true;
		DisablePencilPrediction();
		EnableFormulaPrediction();
	}

	private void PencilSelectionRect_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		((Control)InvisibleFocusTextBox).Focus();
		PencilRadioButton_Click(null, null);
	}

	private void FormulaSelectionRect_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		((Control)InvisibleFocusTextBox).Focus();
		FormulaRadioButton_Click(null, null);
	}

	private void FormulaComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (FormulaComboBox != null)
		{
			ShowPredictionFormula((FormulaPredictionType)((Selector)FormulaComboBox).SelectedIndex, new string[0]);
			EnabledDisableOKAndApplyButtonsForFormulaPredictions();
		}
	}

	private void ShowPredictionFormula(FormulaPredictionType formula, string[] formulaTokens)
	{
		string formulaString = formula.ToString();
		object selectedItem = ((IEnumerable<object>)((ItemsControl)FormulaComboBox).Items).Where((object x) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((FrameworkElement)(ComboBoxItem)x).Name == formulaString;
		}).SingleOrDefault();
		((Selector)FormulaComboBox).SelectedItem = selectedItem;
		((UIElement)LinearFormulaGrid).Visibility = (Visibility)1;
		((UIElement)InverseFormulaGrid).Visibility = (Visibility)1;
		((UIElement)PowerFormulaGrid).Visibility = (Visibility)1;
		((UIElement)ExponentialFormulaGrid).Visibility = (Visibility)1;
		((UIElement)LogFormulaGrid).Visibility = (Visibility)1;
		((UIElement)SineFormulaGrid).Visibility = (Visibility)1;
		((UIElement)CosineFormulaGrid).Visibility = (Visibility)1;
		((UIElement)TangentFormulaGrid).Visibility = (Visibility)1;
		((UIElement)QuadraticFormulaGrid).Visibility = (Visibility)1;
		((UIElement)CubicFormulaGrid).Visibility = (Visibility)1;
		((UIElement)LnFormulaGrid).Visibility = (Visibility)1;
		((UIElement)AtanFormulaGrid).Visibility = (Visibility)1;
		switch (formula)
		{
		case FormulaPredictionType.Inverse:
			((UIElement)InverseFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 3)
			{
				InverseFormulaArg0TextBox.Text = formulaTokens[1];
				InverseFormulaArg1TextBox.Text = formulaTokens[2];
			}
			break;
		case FormulaPredictionType.Power:
			((UIElement)PowerFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 3)
			{
				PowerFormulaArg0TextBox.Text = formulaTokens[1];
				PowerFormulaArg1TextBox.Text = formulaTokens[2];
			}
			break;
		case FormulaPredictionType.Exponential:
			((UIElement)ExponentialFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 3)
			{
				ExponentialFormulaArg0TextBox.Text = formulaTokens[1];
				ExponentialFormulaArg1TextBox.Text = formulaTokens[2];
			}
			break;
		case FormulaPredictionType.CommonLog:
			((UIElement)LogFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 4)
			{
				LogFormulaArg0TextBox.Text = formulaTokens[1];
				LogFormulaArg1TextBox.Text = formulaTokens[2];
				LogFormulaArg2TextBox.Text = formulaTokens[3];
			}
			break;
		case FormulaPredictionType.Sine:
			((UIElement)SineFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 5)
			{
				SineFormulaArg0TextBox.Text = formulaTokens[1];
				SineFormulaArg1TextBox.Text = formulaTokens[2];
				SineFormulaArg2TextBox.Text = formulaTokens[3];
				SineFormulaArg3TextBox.Text = formulaTokens[4];
			}
			break;
		case FormulaPredictionType.Linear:
			((UIElement)LinearFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 3)
			{
				LinearFormulaArg0TextBox.Text = formulaTokens[1];
				LinearFormulaArg1TextBox.Text = formulaTokens[2];
			}
			break;
		case FormulaPredictionType.Cosine:
			((UIElement)CosineFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 5)
			{
				CosineFormulaArg0TextBox.Text = formulaTokens[1];
				CosineFormulaArg1TextBox.Text = formulaTokens[2];
				CosineFormulaArg2TextBox.Text = formulaTokens[3];
				CosineFormulaArg3TextBox.Text = formulaTokens[4];
			}
			break;
		case FormulaPredictionType.Tangent:
			((UIElement)TangentFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 5)
			{
				TangentFormulaArg0TextBox.Text = formulaTokens[1];
				TangentFormulaArg1TextBox.Text = formulaTokens[2];
				TangentFormulaArg2TextBox.Text = formulaTokens[3];
				TangentFormulaArg3TextBox.Text = formulaTokens[4];
			}
			break;
		case FormulaPredictionType.Quadratic:
			((UIElement)QuadraticFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 4)
			{
				QuadraticFormulaArg0TextBox.Text = formulaTokens[1];
				QuadraticFormulaArg1TextBox.Text = formulaTokens[2];
				QuadraticFormulaArg2TextBox.Text = formulaTokens[3];
			}
			break;
		case FormulaPredictionType.Cubic:
			((UIElement)CubicFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 5)
			{
				CubicFormulaArg0TextBox.Text = formulaTokens[1];
				CubicFormulaArg1TextBox.Text = formulaTokens[2];
				CubicFormulaArg2TextBox.Text = formulaTokens[3];
				CubicFormulaArg3TextBox.Text = formulaTokens[4];
			}
			break;
		case FormulaPredictionType.InverseTangent:
			((UIElement)AtanFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 4)
			{
				AtanFormulaArg0TextBox.Text = formulaTokens[1];
				AtanFormulaArg1TextBox.Text = formulaTokens[2];
				AtanFormulaArg2TextBox.Text = formulaTokens[3];
			}
			break;
		case FormulaPredictionType.NaturalLog:
			((UIElement)LnFormulaGrid).Visibility = (Visibility)0;
			if (formulaTokens.Count() == 4)
			{
				LnFormulaArg0TextBox.Text = formulaTokens[1];
				LnFormulaArg1TextBox.Text = formulaTokens[2];
				LnFormulaArg2TextBox.Text = formulaTokens[3];
			}
			break;
		}
	}

	private void OKButton_Click(object sender, RoutedEventArgs e)
	{
		_graph.DefaultInteraction = GraphInteraction.None;
		_datalogExperimentView.TogglePencilCursor(pencilOn: false);
		if (!string.IsNullOrEmpty(PredictionNameTextBox.Text))
		{
			DatalogVerticalAxisViewModel axisViewModel = (DatalogVerticalAxisViewModel)((Selector)SensorComboBox).SelectedItem;
			if (((ToggleButton)PencilRadioButton).IsChecked.HasValue)
			{
				if (((ToggleButton)PencilRadioButton).IsChecked.Value)
				{
					_datalogExperimentView.CreatePencilPredictionPlot(PredictionNameTextBox.Text, axisViewModel, createPencilPredictionMode: true);
					_datalogExperimentViewModel.EditPencilPredictionMode = true;
				}
				else if (((Selector)SensorComboBox).SelectedIndex != -1 && ((Selector)FormulaComboBox).SelectedIndex != -1)
				{
					FormulaPredictionType selectedIndex = (FormulaPredictionType)((Selector)FormulaComboBox).SelectedIndex;
					string formulaArgs = GetFormulaArgs(selectedIndex);
					if (AreFormulaArgsValid(formulaArgs))
					{
						bool flag = false;
						if ((_applyButtonFlag && (_applyFormulaType != selectedIndex || _applyFormulaArgs != formulaArgs)) || !_applyButtonFlag)
						{
							flag = true;
						}
						if (flag)
						{
							_datalogExperimentViewModel.CreateFormulaPredictionDataSet(PredictionNameTextBox.Text, (DatalogVerticalAxisViewModel)((Selector)SensorComboBox).SelectedValue, selectedIndex, formulaArgs, _isEditPredictionMode || _applyButtonFlag);
						}
					}
				}
				if (_datalogExperimentViewModel.DataService.TransactionManager.ActiveTransactionOwner == _datalogExperimentView)
				{
					_datalogExperimentViewModel.DataService.TransactionManager.EndAsyncTransaction(_datalogExperimentView, cancel: false);
				}
			}
		}
		DialogResult = true;
	}

	private void ApplyButton_Click(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)FormulaRadioButton).IsChecked.HasValue && ((ToggleButton)FormulaRadioButton).IsChecked.Value && ((Selector)SensorComboBox).SelectedIndex != -1 && ((Selector)FormulaComboBox).SelectedIndex != -1 && !string.IsNullOrEmpty(PredictionNameTextBox.Text))
		{
			FormulaPredictionType selectedIndex = (FormulaPredictionType)((Selector)FormulaComboBox).SelectedIndex;
			string formulaArgs = GetFormulaArgs(selectedIndex);
			if (AreFormulaArgsValid(formulaArgs))
			{
				_graph.DefaultInteraction = GraphInteraction.None;
				_datalogExperimentView.TogglePencilCursor(pencilOn: false);
				_applyButtonFlag = true;
				_applyButtonDatasetName = PredictionNameTextBox.Text;
				_applyFormulaType = selectedIndex;
				_applyFormulaArgs = formulaArgs;
				_datalogExperimentViewModel.CreateFormulaPredictionDataSet(PredictionNameTextBox.Text, (DatalogVerticalAxisViewModel)((Selector)SensorComboBox).SelectedValue, selectedIndex, formulaArgs, isEditPredictionMode: true);
			}
		}
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}

	protected override void OnReallyClosed()
	{
		if ((!DialogResult.HasValue || !DialogResult.Value) && _datalogExperimentViewModel.DataService.TransactionManager.ActiveTransactionOwner == _datalogExperimentView)
		{
			_datalogExperimentViewModel.DataService.TransactionManager.EndAsyncTransaction(_datalogExperimentView, cancel: true);
		}
		_datalogExperimentViewModel.IsPredictionDialogueVisible = false;
	}

	private string GetFormulaArgs(FormulaPredictionType formulaType)
	{
		string text = formulaType switch
		{
			FormulaPredictionType.Linear => LinearFormulaArg0TextBox.Text + ":" + LinearFormulaArg1TextBox.Text, 
			FormulaPredictionType.Inverse => InverseFormulaArg0TextBox.Text + ":" + InverseFormulaArg1TextBox.Text, 
			FormulaPredictionType.Power => PowerFormulaArg0TextBox.Text + ":" + PowerFormulaArg1TextBox.Text, 
			FormulaPredictionType.Exponential => ExponentialFormulaArg0TextBox.Text + ":" + ExponentialFormulaArg1TextBox.Text, 
			FormulaPredictionType.CommonLog => LogFormulaArg0TextBox.Text + ":" + LogFormulaArg1TextBox.Text + ":" + LogFormulaArg2TextBox.Text, 
			FormulaPredictionType.Sine => SineFormulaArg0TextBox.Text + ":" + SineFormulaArg1TextBox.Text + ":" + SineFormulaArg2TextBox.Text + ":" + SineFormulaArg3TextBox.Text, 
			FormulaPredictionType.Cosine => CosineFormulaArg0TextBox.Text + ":" + CosineFormulaArg1TextBox.Text + ":" + CosineFormulaArg2TextBox.Text + ":" + CosineFormulaArg3TextBox.Text, 
			FormulaPredictionType.Tangent => TangentFormulaArg0TextBox.Text + ":" + TangentFormulaArg1TextBox.Text + ":" + TangentFormulaArg2TextBox.Text + ":" + TangentFormulaArg3TextBox.Text, 
			FormulaPredictionType.Quadratic => QuadraticFormulaArg0TextBox.Text + ":" + QuadraticFormulaArg1TextBox.Text + ":" + QuadraticFormulaArg2TextBox.Text, 
			FormulaPredictionType.Cubic => CubicFormulaArg0TextBox.Text + ":" + CubicFormulaArg1TextBox.Text + ":" + CubicFormulaArg2TextBox.Text + ":" + CubicFormulaArg3TextBox.Text, 
			FormulaPredictionType.NaturalLog => LnFormulaArg0TextBox.Text + ":" + LnFormulaArg1TextBox.Text + ":" + LnFormulaArg2TextBox.Text, 
			FormulaPredictionType.InverseTangent => AtanFormulaArg0TextBox.Text + ":" + AtanFormulaArg1TextBox.Text + ":" + AtanFormulaArg2TextBox.Text, 
			_ => string.Empty, 
		};
		CultureInfo cultureForNumericTypes = X3Localizer.CultureForNumericTypes;
		string numberDecimalSeparator = cultureForNumericTypes.NumberFormat.NumberDecimalSeparator;
		string oldValue = ((!(numberDecimalSeparator == ".")) ? "." : ",");
		return text.Replace(oldValue, numberDecimalSeparator);
	}

	private bool AreFormulaArgsValid(string formulaArgs)
	{
		if (formulaArgs != ":" && !formulaArgs.StartsWith(":") && !formulaArgs.Contains("::"))
		{
			return !formulaArgs.EndsWith(":");
		}
		return false;
	}

	private void SensorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count <= 0)
		{
			return;
		}
		DatalogVerticalAxisViewModel datalogVerticalAxisViewModel = (DatalogVerticalAxisViewModel)e.AddedItems[0];
		_predictionName = string.Empty;
		string[] array = datalogVerticalAxisViewModel.Label.Split(new char[1] { ':' });
		if (array.Length == 3)
		{
			if (datalogVerticalAxisViewModel.UsingBlockShortDisplayName)
			{
				_predictionName = _datalogExperimentViewModel.DataService.CreateUniqueDatasetName("P_" + array[0] + "_" + array[1], addInitialIndex: true);
			}
			else
			{
				_predictionName = _datalogExperimentViewModel.DataService.CreateUniqueDatasetName("P_" + array[0], addInitialIndex: true);
			}
		}
		PredictionNameTextBox.Text = _predictionName;
	}

	private void TextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			_ = (TextBox)sender;
			((Control)InvisibleFocusTextBox).Focus();
		}
	}

	private void PredictionNameTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (!_datalogExperimentViewModel.DataService.IsDatasetNameValid(PredictionNameTextBox.Text))
		{
			PredictionNameTextBox.Text = _predictionName;
		}
	}

	private void FormulaTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			TextBox val = (TextBox)sender;
			if (!ConfiguredValueUtilities.TryParseUserValueString(val.Text, BuiltinDataType.Double, out var _))
			{
				val.Text = string.Empty;
			}
			((Control)InvisibleFocusTextBox).Focus();
		}
		else
		{
			EnabledDisableOKAndApplyButtonsForFormulaPredictions();
		}
	}

	private void FormulaTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TextBox val = (TextBox)sender;
		if (!ConfiguredValueUtilities.TryParseUserValueString(val.Text, BuiltinDataType.Double, out var _))
		{
			val.Text = string.Empty;
		}
	}

	private void EnabledDisableOKAndApplyButtonsForFormulaPredictions()
	{
		FormulaPredictionType selectedIndex = (FormulaPredictionType)((Selector)FormulaComboBox).SelectedIndex;
		string formulaArgs = GetFormulaArgs(selectedIndex);
		bool flag = true;
		if (AreFormulaArgsValid(formulaArgs))
		{
			string[] array = formulaArgs.Split(new char[1] { ':' });
			string[] array2 = array;
			foreach (string userValueString in array2)
			{
				if (!ConfiguredValueUtilities.TryParseUserValueString(userValueString, BuiltinDataType.Double, out var _))
				{
					flag = false;
					break;
				}
			}
		}
		else
		{
			flag = false;
		}
		flag = flag && _datalogExperimentViewModel.VerticalAxesList.Count > 0;
		((Control)OKButton).IsEnabled = flag;
		((Control)ApplyButton).IsEnabled = flag;
	}

}
