using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.DataLogExperiment.DataServices;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class AnnotationControl : UserControl, IWeakEventListener, IDatalogGraphChild
{
	private const double OriginalControlWidth = 236.0;

	private const double OriginalControlHeight = 153.0;

	private double _controlHeight;

	private double _cachedControlHeight;

	private Point _cachedControlPositionRelative;

	private double _cachedControlWidth;

	private Point _cachedMousePositionScreen;

	private bool _moveFlag;

	private Graph _parent;

	private bool _resizeFlag;

	private DatalogAnnotation _annotationViewModel;

	private DataLoggingPortal _dataloggingPortal;

	private Point _boundedControlPositionRelative;

















	public bool IsMouseOnMe { get; set; }

	public AnnotationControl(DataLoggingPortal dataloggingPortal, DatalogAnnotation annotationViewModel)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		((Control)this).FontFamily = (FontFamily)Application.Current.Resources[(object)"GraphCursorsFontFamily"];
		InitializeComponent();
		_dataloggingPortal = dataloggingPortal;
		_annotationViewModel = annotationViewModel;
		_parent = dataloggingPortal.MyGraph;
		_moveFlag = false;
		_resizeFlag = false;
		TitleTextBox.Text = annotationViewModel.Title;
		AnnotationTextBox.Text = annotationViewModel.Text;
		LayeredGraph.SetPosition((DependencyObject)(object)this, GraphLayerPosition.AbovePlots);
		RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)this, RelativeAlignment.Far);
		RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, 0.4);
		RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, 0.6);
		if (!annotationViewModel.IsNewWindowPosition)
		{
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, annotationViewModel.WindowLeftRelative);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, annotationViewModel.WindowTopRelative);
		}
		if (_annotationViewModel.WindowHeight >= 153.0 || _annotationViewModel.WindowWidth >= 236.0)
		{
			((FrameworkElement)this).Width = _annotationViewModel.WindowWidth;
			((FrameworkElement)this).Height = _annotationViewModel.WindowHeight;
		}
		((FrameworkElement)this).Loaded += AnnotationControl_Loaded;
		PropertyChangedEventManager.AddListener(_annotationViewModel, this, string.Empty);
	}

	private void AnnotationControl_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= AnnotationControl_Loaded;
		ref Point boundedControlPositionRelative = ref _boundedControlPositionRelative;
		double x = (_cachedControlPositionRelative.X = RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this));
		boundedControlPositionRelative.X = x;
		ref Point boundedControlPositionRelative2 = ref _boundedControlPositionRelative;
		double y = (_cachedControlPositionRelative.Y = RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this));
		boundedControlPositionRelative2.Y = y;
		if (_annotationViewModel.TransactionManager != null)
		{
			using IActiveTransaction activeTransaction = _annotationViewModel.TransactionManager.BeginTransaction("Change annotation position", TransactionPurpose.User);
			_annotationViewModel.InitializeModel(RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this), RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this), ((FrameworkElement)this).Width, ((FrameworkElement)this).Height);
			activeTransaction.Commit();
		}
		if (_annotationViewModel.IsWindowCollapsed)
		{
			((ToggleButton)ResizeWindowCheckBox).IsChecked = true;
			ResizeWindow();
		}
	}

	private Point KeepControlInsideBoundingBox(Point controlTopLeftScreen)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		Point val = _parent.ScreenToRelative(controlTopLeftScreen);
		Graph parent = _parent;
		Point screenPosition = default;
		screenPosition.X = controlTopLeftScreen.X + ((FrameworkElement)this).Width;
		screenPosition.Y = controlTopLeftScreen.Y + ((FrameworkElement)this).Height;
		Point val2 = parent.ScreenToRelative(screenPosition);
		Point result = default;
		result.X = val.X;
		result.Y = val.Y;
		if (val.X < 0.0)
		{
			result.X = 0.0;
		}
		if (val.Y > 1.0)
		{
			result.Y = 1.0;
		}
		if (val2.X > 1.0)
		{
			result.X -= val2.X - 1.0;
		}
		if (val2.Y < 0.0)
		{
			result.Y += -1.0 * val2.Y;
		}
		return result;
	}

	private void ResizeWindowCheckBox_Click(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)ResizeWindowCheckBox).IsChecked.HasValue && ((ToggleButton)ResizeWindowCheckBox).IsChecked != _annotationViewModel.IsWindowCollapsed)
		{
			using (IActiveTransaction activeTransaction = _annotationViewModel.TransactionManager.BeginTransaction("Set IsWindowCollapsed", TransactionPurpose.User))
			{
				_annotationViewModel.IsWindowCollapsed = ((ToggleButton)ResizeWindowCheckBox).IsChecked.Value;
				activeTransaction.Commit();
			}
		}
	}

	private void ResizeWindow()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (((ToggleButton)ResizeWindowCheckBox).IsChecked.HasValue)
		{
			if (((ToggleButton)ResizeWindowCheckBox).IsChecked.Value)
			{
				_controlHeight = ((FrameworkElement)this).ActualHeight;
				((UIElement)DragCornerGrid).Visibility = (Visibility)1;
				((FrameworkElement)this).Height = 22.0;
				border.CornerRadius = new CornerRadius(2.0, 2.0, 0.0, 0.0);
			}
			else
			{
				((UIElement)DragCornerGrid).Visibility = (Visibility)0;
				((FrameworkElement)this).Height = _controlHeight;
				border.CornerRadius = new CornerRadius(2.0, 2.0, 2.0, 2.0);
			}
		}
	}

	private void CloseWindowButton_Click(object sender, RoutedEventArgs e)
	{
		_dataloggingPortal.ViewModel.RemoveDatalogGraphChild(_annotationViewModel.ID);
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		e.Handled = true;
		base.OnMouseLeftButtonUp(e);
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		e.Handled = true;
		base.OnMouseLeftButtonDown(e);
	}

	private void Grid_MouseEnter(object sender, MouseEventArgs e)
	{
		IsMouseOnMe = true;
	}

	private void Grid_MouseLeave(object sender, MouseEventArgs e)
	{
		IsMouseOnMe = false;
	}

	private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		_moveFlag = true;
		_cachedMousePositionScreen = _parent.GetPlotAreaPosition((MouseEventArgs)(object)e);
		_cachedControlPositionRelative.X = RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this);
		_cachedControlPositionRelative.Y = RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this);
		((UIElement)sender).CaptureMouse();
	}

	private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_moveFlag)
		{
			using IActiveTransaction activeTransaction = _annotationViewModel.TransactionManager.BeginTransaction("Change annotation position", TransactionPurpose.User);
			_annotationViewModel.SetWindowLeftTop(_boundedControlPositionRelative.X, _boundedControlPositionRelative.Y);
			activeTransaction.Commit();
		}
		_moveFlag = false;
		_resizeFlag = false;
		_cachedControlPositionRelative.X = RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this);
		_cachedControlPositionRelative.Y = RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this);
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void Grid_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (!_moveFlag && !_resizeFlag)
		{
			return;
		}
		Point plotAreaPosition = _parent.GetPlotAreaPosition(e);
		Point val = default;
		val.X = plotAreaPosition.X - _cachedMousePositionScreen.X;
		val.Y = plotAreaPosition.Y - _cachedMousePositionScreen.Y;
		if (_moveFlag)
		{
			Point val2 = _parent.RelativeToScreen(_cachedControlPositionRelative);
			Point controlTopLeftScreen = default;
			controlTopLeftScreen.X = val2.X + val.X;
			controlTopLeftScreen.Y = val2.Y + val.Y;
			_boundedControlPositionRelative = KeepControlInsideBoundingBox(controlTopLeftScreen);
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, _boundedControlPositionRelative.X);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, _boundedControlPositionRelative.Y);
		}
		if (_resizeFlag)
		{
			double num = _cachedControlWidth + val.X;
			double num2 = _cachedControlHeight + val.Y;
			if (num < 236.0)
			{
				num = 236.0;
			}
			if (num2 < 153.0)
			{
				num2 = 153.0;
			}
			((FrameworkElement)this).Width = num;
			((FrameworkElement)this).Height = num2;
		}
	}

	private void DragCornerButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		e.Handled = true;
		_resizeFlag = true;
		_cachedMousePositionScreen = _parent.GetPlotAreaPosition((MouseEventArgs)(object)e);
		_cachedControlPositionRelative.X = RegionPanel.GetRelativeHorizontalPosition((UIElement)(object)this);
		_cachedControlPositionRelative.Y = RegionPanel.GetRelativeVerticalPosition((UIElement)(object)this);
		_cachedControlWidth = ((FrameworkElement)this).Width;
		_cachedControlHeight = ((FrameworkElement)this).Height;
		((UIElement)sender).CaptureMouse();
	}

	private void DragCornerButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_resizeFlag)
		{
			using IActiveTransaction activeTransaction = _annotationViewModel.TransactionManager.BeginTransaction("resize annotation", TransactionPurpose.User);
			_annotationViewModel.WindowHeight = ((FrameworkElement)this).Height;
			_annotationViewModel.WindowWidth = ((FrameworkElement)this).Width;
			activeTransaction.Commit();
		}
		_resizeFlag = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void TitleTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrEmpty(TitleTextBox.Text) && _annotationViewModel.TransactionManager != null)
		{
			using (IActiveTransaction activeTransaction = _annotationViewModel.TransactionManager.BeginTransaction("Change title text", TransactionPurpose.User))
			{
				_annotationViewModel.Title = TitleTextBox.Text;
				activeTransaction.Commit();
			}
		}
	}

	private void AnnotationTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (_annotationViewModel.TransactionManager != null)
		{
			using (IActiveTransaction activeTransaction = _annotationViewModel.TransactionManager.BeginTransaction("Change annotation text", TransactionPurpose.User))
			{
				_annotationViewModel.Text = AnnotationTextBox.Text;
				activeTransaction.Commit();
			}
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is DatalogGraphChild)
		{
			ModelPropertyChangedHandler(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ModelPropertyChangedHandler(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "Title":
			TitleTextBox.Text = _annotationViewModel.Title;
			break;
		case "Text":
			AnnotationTextBox.Text = _annotationViewModel.Text;
			break;
		case "WindowTopRelative":
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)this, _annotationViewModel.WindowTopRelative);
			break;
		case "WindowLeftRelative":
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)this, _annotationViewModel.WindowLeftRelative);
			break;
		case "WindowHeight":
			((FrameworkElement)this).Height = _annotationViewModel.WindowHeight;
			break;
		case "WindowWidth":
			((FrameworkElement)this).Width = _annotationViewModel.WindowWidth;
			break;
		case "IsWindowCollapsed":
			((ToggleButton)ResizeWindowCheckBox).IsChecked = _annotationViewModel.IsWindowCollapsed;
			ResizeWindow();
			break;
		}
	}

	private void TitleTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			TextBox val = (TextBox)sender;
			if (!string.IsNullOrEmpty(val.Text))
			{
				((Control)InvisibleFocusTextBox).Focus();
			}
		}
	}

}
