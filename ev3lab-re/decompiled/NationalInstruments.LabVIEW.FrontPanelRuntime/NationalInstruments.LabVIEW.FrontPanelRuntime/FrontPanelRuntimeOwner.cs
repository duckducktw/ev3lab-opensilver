using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class FrontPanelRuntimeOwner : UserControl, IFrontPanelRunTimePanel
{
	private static bool _inMeasure;

	private static bool _messageOnce;

	private IExecutionVI _runningVI;

	private FrontPanelRunTimeSupport _runtime;

	public FrontPanelRuntimeOwner()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		_inMeasure = false;
		_messageOnce = false;
		((UIElement)(object)this).SetFocusable(focusable: true);
		((FrameworkElement)this).Loaded += FrontPanelRuntimeOwnerLoaded;
		((FrameworkElement)this).Unloaded += FrontPanelRuntimeOwnerUnloaded;
	}

	private void FrontPanelRuntimeOwnerLoaded(object sender, RoutedEventArgs e)
	{
		Application.Current.UnhandledException += MeasureUnhandledException;
	}

	private void FrontPanelRuntimeOwnerUnloaded(object sender, RoutedEventArgs e)
	{
		Application.Current.UnhandledException -= MeasureUnhandledException;
		_messageOnce = false;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		_inMeasure = true;
		IAppErrorHandlerState appErrorHandlerState = Application.Current as IAppErrorHandlerState;
		if (appErrorHandlerState != null)
		{
			appErrorHandlerState.UsingOtherHandler = true;
		}
		Size result = base.MeasureOverride(availableSize);
		if (appErrorHandlerState != null)
		{
			appErrorHandlerState.UsingOtherHandler = false;
		}
		_inMeasure = false;
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "global error handling")]
	private void MeasureUnhandledException(object sender, ApplicationUnhandledExceptionEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (!_inMeasure)
		{
			return;
		}
		if (!_messageOnce)
		{
			if (_runningVI != null && _runningVI.IsRunning)
			{
				MessageBoxButton button = (MessageBoxButton)1;
				string caption = "Unhandled exception - OK to continue, Cancel to abort";
				string messageBoxText = "An exception was encountered - please verify that the values you are setting properties to are valid.";
				MessageBoxResult val = NIMessageBox.Show(messageBoxText, caption, button);
				if ((int)val == 2)
				{
					if (_runningVI != null && _runningVI.IsRunning)
					{
						_runningVI.Abort();
					}
					_messageOnce = true;
				}
			}
			e.Handled = true;
		}
		else
		{
			e.Handled = false;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void AddContent(Panel p, IExecutionVI vi)
	{
		_runningVI = vi;
		_runtime = new FrontPanelRunTimeSupport((FrameworkElement)(object)p, vi);
		_runtime.UpdateContent(p);
		((UserControl)this).Content = (UIElement)(object)p;
	}
}
