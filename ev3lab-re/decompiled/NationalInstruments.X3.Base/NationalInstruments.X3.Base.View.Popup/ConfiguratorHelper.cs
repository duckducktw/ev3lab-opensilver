using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base.View.Popup;

public abstract class ConfiguratorHelper<T>
{
	private X3PopupOverlay _popup;

	private IPopupControl<T> _popupControl;

	private IShowX3PopupOverlay _showX3PopupOverlay;

	private AsyncTransactionCreator<T> _asyncTransactionCreator;

	protected ICreatePopup<T> _canBeConfigured { get; private set; }

	public event EventHandler ConfigurationStarted;

	public event EventHandler ConfigurationDone;

	public ConfiguratorHelper(ICreatePopup<T> canBeConfigured)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		_canBeConfigured = canBeConfigured;
		if (_canBeConfigured.ClickableUIElement != null)
		{
			if (_canBeConfigured.OnDiagramCanvas)
			{
				DesigntimeCanvas.AddMouseLeftButtonDown((DependencyObject)(object)_canBeConfigured.ClickableUIElement, OnMouseLeftButtonDown);
				DesignerEditControl.AddSelectedMouseButtonDownHandler((DependencyObject)(object)_canBeConfigured.ClickableUIElement, OnSelectedMouseButtonDown);
				DesigntimeCanvas.AddMouseEnter((DependencyObject)(object)_canBeConfigured.ClickableUIElement, OnMouseEnter);
				DesigntimeCanvas.AddMouseLeave((DependencyObject)(object)_canBeConfigured.ClickableUIElement, OnMouseLeave);
			}
			else
			{
				((UIElement)_canBeConfigured.ClickableUIElement).MouseLeftButtonDown += OnMouseLeftButtonDown;
				((UIElement)_canBeConfigured.ClickableUIElement).MouseEnter += OnMouseEnter;
				((UIElement)_canBeConfigured.ClickableUIElement).MouseLeave += OnMouseLeave;
			}
		}
	}

	private void OnMouseEnter(object sender, MouseEventArgs e)
	{
		_canBeConfigured.OnMouseEnter();
	}

	private void OnMouseLeave(object sender, MouseEventArgs e)
	{
		_canBeConfigured.OnMouseLeave();
	}

	private void OnSelectedMouseButtonDown(object sender, RoutedEventArgs e)
	{
		SelectedMouseButtonDownEventArgs e2 = (SelectedMouseButtonDownEventArgs)(object)e;
		X3Log.DebugLog.Assert(e2.MouseButtonEventArgs.Handled, "args.MouseButtonEventArgs.Handled expected to always be true here");
		e2.MouseButtonEventArgs.Handled = false;
		OnMouseLeftButtonDown(sender, e2.MouseButtonEventArgs);
		e2.MouseButtonEventArgs.Handled = true;
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		_canBeConfigured.OnMouseLeftButtonDown();
		ShowPopup(e);
	}

	public void ManuallyShowPopup()
	{
		ShowPopup(null);
	}

	public void ClosePopup(bool cancel)
	{
		_showX3PopupOverlay.CloseX3Popup(cancel);
	}

	private void ShowPopup(MouseButtonEventArgs e)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		if (!_canBeConfigured.CanBeConfigured)
		{
			return;
		}
		if (_popup != null)
		{
			_popup.ClosePopup();
		}
		Point point = ((e == null) ? default(Point) : ((MouseEventArgs)e).GetPosition((UIElement)(object)_canBeConfigured.ClickableUIElement));
		PopupControlAndPlacementInfo<T> popupControlAndPlacementInfo = CreatePopupControlAndPlacementInfo(point);
		if (popupControlAndPlacementInfo != null)
		{
			if (_canBeConfigured.TransactionManager != null)
			{
				_asyncTransactionCreator = new AsyncTransactionCreator<T>(_canBeConfigured.TransactionManager, this);
				_canBeConfigured.TransactionManager.BeginAsyncTransaction("ConfigureValue", _asyncTransactionCreator);
				_canBeConfigured.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.NestedTransactions);
			}
			ConfigurationStarted?.Invoke(this, new EventArgs());
			_popupControl = popupControlAndPlacementInfo.ThePopupControl;
			_popupControl.ControlValue = _canBeConfigured.GetCurrentValue();
			_showX3PopupOverlay = (IShowX3PopupOverlay)DocumentEditSite.GetEditSite((DependencyObject)(object)_canBeConfigured.PositioningUIElement).UserInterface.ActiveRootVisual;
			_popup = _showX3PopupOverlay.ShowX3Popup((FrameworkElement)popupControlAndPlacementInfo.ThePopupControl, (UIElement)(object)_canBeConfigured.PositioningUIElement, popupControlAndPlacementInfo.Placement, e);
			_popup.CustomTop = popupControlAndPlacementInfo.CustomTop;
			_popup.CustomLeft = popupControlAndPlacementInfo.CustomLeft;
			_popup.PopupPositionAroundOrigin = popupControlAndPlacementInfo.PopupPositionAroundOrigin;
			if (_popupControl is Control)
			{
				((Control)_popupControl).Focus();
			}
			_popup.PopupClosed += PopupControlClosed;
			if (e != null)
			{
				e.Handled = true;
			}
			_popupControl.PropertyChanged += _popupControl_PropertyChanged;
		}
	}

	protected abstract PopupControlAndPlacementInfo<T> CreatePopupControlAndPlacementInfo(Point point);

	private void _popupControl_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		string propertyName;
		if ((propertyName = e.PropertyName) != null && propertyName == "ControlValue")
		{
			_canBeConfigured.SetConfiguredValue(_popupControl.ControlValue);
		}
	}

	private void PopupControlClosed(object sender, PopupClosedEventArgs e)
	{
		if (_asyncTransactionCreator != null && _canBeConfigured.TransactionManager.ActiveTransactionOwner == _asyncTransactionCreator)
		{
			_canBeConfigured.TransactionManager.EndAsyncTransaction(_asyncTransactionCreator, e.Cancel);
		}
		_asyncTransactionCreator = null;
		_popupControl = null;
		_popup.PopupClosed -= PopupControlClosed;
		_popup = null;
		ConfigurationDone?.Invoke(this, new EventArgs());
	}
}
