using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.Projects;

namespace NationalInstruments.Shell;

public partial class StudioWindowTitleOverlay : UserControl
{
	private StudioWindow _studioWindow;

	private IProvideLinks _linkProvider;

	private readonly DependencyProperty _serviceStateProperty = DependencyProperty.Register("ServiceState", typeof(ServiceState), typeof(StudioWindowTitleOverlay), new PropertyMetadata((PropertyChangedCallback)null));






	public ServiceState ServiceState
	{
		get
		{
			return ((DependencyObject)this).GetValue(_serviceStateProperty) as ServiceState;
		}
		set
		{
			((DependencyObject)this).SetValue(_serviceStateProperty, (object)value);
		}
	}

	public StudioWindowTitleOverlay()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += StudioWindowTitleOverlay_Loaded;
	}

	private void SetStudioWindow()
	{
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		if (_studioWindow != null)
		{
			return;
		}
		if (((FrameworkElement)this).DataContext is BindingHelper)
		{
			_studioWindow = ((BindingHelper)((FrameworkElement)this).DataContext).Value as StudioWindow;
		}
		if (_studioWindow == null)
		{
			return;
		}
		if (ServiceState == null)
		{
			ServiceState = _studioWindow.Host.GetExportedValueOrDefault<ServiceState>();
		}
		if (_linkProvider == null && ServiceState != null)
		{
			_linkProvider = _studioWindow.Host.GetExportedValueOrDefault<IProvideLinks>();
			if (_linkProvider != null)
			{
				_linkProvider.LinksUpdated += OnLinksUpdated;
			}
		}
	}

	private void OnLinksUpdated(object sender, EventArgs e)
	{
		_helpLink.NavigateUri = _linkProvider.HelpLink;
		_usernameLink.NavigateUri = _linkProvider.GetLink("uibuilder-2010-account-portal");
	}

	private void StudioWindowTitleOverlay_Loaded(object sender, RoutedEventArgs e)
	{
		SetStudioWindow();
	}

	private void OnLogin(object sender, RoutedEventArgs e)
	{
		SetStudioWindow();
		if (_studioWindow != null)
		{
			LoginDialog loginDialog = _studioWindow.Host.CreateInstance<LoginDialog>();
			loginDialog.ShowModal(_studioWindow.Host.GetExportedValue<IUserInterface>().ActiveRootVisual, null, null);
		}
	}

	private void OnLogout(object sender, RoutedEventArgs e)
	{
		SetStudioWindow();
		if (_studioWindow == null)
		{
			return;
		}
		Action logout = () =>
		{
			LoginDialog.ClearAllSavedCredentials();
			ServiceState exportedValueOrDefault = _studioWindow.Host.GetExportedValueOrDefault<ServiceState>();
			if (exportedValueOrDefault != null)
			{
				AuthServiceClient authServiceClient = new AuthServiceClient(exportedValueOrDefault);
				if (Application.Current.IsRunningOutOfBrowser)
				{
					authServiceClient.LogoutAsync(null, null);
				}
				else
				{
					authServiceClient.LogoutAsync(_studioWindow.Host.Dispatcher, (bool logoutSuccess, Exception logoutError) =>
					{
						LoginDialog loginDialog = _studioWindow.Host.CreateInstance<LoginDialog>();
						loginDialog.RequireLogin = true;
						loginDialog.ShowModal(_studioWindow.Host.GetExportedValue<IUserInterface>().ActiveRootVisual, null, null);
					});
				}
			}
		};
		IDocumentManager exportedValue = _studioWindow.Host.GetExportedValue<IDocumentManager>();
		bool flag = false;
		if (!Application.Current.IsRunningOutOfBrowser || (exportedValue.ActiveProject != null && !string.IsNullOrEmpty(exportedValue.ActiveProject.StoragePath) && exportedValue.ActiveProject.StorageManager is NiWebStorageManager))
		{
			exportedValue.CloseProject(promptToSave: true, (bool success) =>
			{
				if (success)
				{
					logout();
				}
			});
		}
		else
		{
			logout();
		}
	}

	private void OnSubmitFeedback(object sender, RoutedEventArgs e)
	{
		SetStudioWindow();
		if (_studioWindow != null)
		{
			SubmitFeedbackPopup submitFeedbackPopup = _studioWindow.Host.CreateInstance<SubmitFeedbackPopup>();
			PopupOverlay popupOverlay = _studioWindow.ShowPopup((UIElement)(object)submitFeedbackPopup, (UIElement)(object)_studioWindow, Placement.LeftOfTopRight);
			submitFeedbackPopup.PopupOverlay = popupOverlay;
		}
	}

}
