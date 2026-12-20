using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.NiDotComServices.Auth;

namespace NationalInstruments.Shell;

[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
public partial class LoginDialog : BaseWindow, INotifyPropertyChanged, IPartImportsSatisfiedNotification
{
	[SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "TODO")]
	private class LoginStates
	{
		public const string LoginInitializing = "_LoginInitializingState";

		public const string AutoLoggingIn = "_AutoLoggingInState";

		public const string LoginInitialized = "_LoginInitializedState";

		public const string LoggingIn = "_LoggingInState";

		public const string LoginFailed = "_LoginFailedState";

		public const string InformLoginRequired = "_InformLoginRequiredState";

		public const string LoginFailedBadCredentials = "_LoginFailedBadCredentialsState";
	}

	private const string UsernamePreferenceKey = "LoginRememberMeUsername";

	private const string RememberMeTokenPreferenceKey = "LoginRememberMeToken";

	private AuthServiceClient _authClient;

	private Credentials _credentials;

	private string _rememberMeToken;

	private string _previousState = "_LoginInitializedState";

	private string _currentState;

	private string _username = string.Empty;

	private string _password = string.Empty;

	private bool _rememberMe;




























	[Import]
	public ICompositionHost Host { get; set; }

	[Import(AllowDefault = true)]
	public IProvideLinks LinkProvider { get; set; }

	[Import(AllowDefault = true)]
	public ServiceState ServiceState { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	public bool DialogOK { get; private set; }

	public Credentials Credentials => _credentials;

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
	public bool RequireLogin { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Username", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Username", Justification = "TODO")]
	public string Username
	{
		get
		{
			return _username;
		}
		set
		{
			_username = value;
			NotifyPropertyChanged("Username");
		}
	}

	public string Password
	{
		get
		{
			return _password;
		}
		set
		{
			_password = value;
			NotifyPropertyChanged("Password");
		}
	}

	public bool RememberMe
	{
		get
		{
			return _rememberMe;
		}
		set
		{
			_rememberMe = value;
			NotifyPropertyChanged("RememberMe");
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public LoginDialog()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		InitializeComponent();
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		((UIElement)this).KeyUp += LoginDialog_KeyUp;
		((FrameworkElement)this).Loaded += LoginDialog_Loaded;
		Closing += LoginDialog_Closing;
		((UIElement)_UsernameBox).GotFocus += OnTextBoxGotFocus;
		((UIElement)_PasswordBox).GotFocus += OnPasswordBoxGotFocus;
		string preference = PreferencesHelper.GetPreference(typeof(LoginDialog), "LoginRememberMeUsername", string.Empty);
		_rememberMeToken = PreferencesHelper.GetPreference(typeof(LoginDialog), "LoginRememberMeToken", string.Empty);
		if (!string.IsNullOrEmpty(preference))
		{
			Username = preference;
		}
		if (!string.IsNullOrEmpty(_rememberMeToken))
		{
			RememberMe = true;
		}
	}

	private void OnTextBoxGotFocus(object sender, RoutedEventArgs e)
	{
		object originalSource = e.OriginalSource;
		TextBox val = (TextBox)((originalSource is TextBox) ? originalSource : null);
		if (val != null)
		{
			val.SelectAll();
		}
	}

	private void OnPasswordBoxGotFocus(object sender, RoutedEventArgs e)
	{
		object originalSource = e.OriginalSource;
		PasswordBox val = (PasswordBox)((originalSource is PasswordBox) ? originalSource : null);
		if (val != null)
		{
			val.SelectAll();
		}
	}

	public void Initialize(bool forceNewCredentials)
	{
		if (forceNewCredentials)
		{
			PreferencesHelper.ClearPreference(typeof(LoginDialog), "LoginRememberMeToken");
			_rememberMeToken = string.Empty;
			RememberMe = false;
		}
	}

	public static void ClearAllSavedCredentials()
	{
		PreferencesHelper.ClearPreference(typeof(LoginDialog), "LoginRememberMeUsername");
		PreferencesHelper.ClearPreference(typeof(LoginDialog), "LoginRememberMeToken");
	}

	private void LoginDialog_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= LoginDialog_Loaded;
		if (LinkProvider != null)
		{
			if (!LinkProvider.LinksAvailable)
			{
				GoToState("_LoginInitializingState");
				LinkProvider.LoadLinks(((DependencyObject)this).Dispatcher, (bool success) =>
				{
					if (success)
					{
						InitializeLinks();
					}
					OnLoginInitialized();
				});
			}
			else
			{
				InitializeLinks();
				OnLoginInitialized();
			}
		}
		else
		{
			OnLoginInitialized();
		}
	}

	private void LoginDialog_Closing(object sender, CancelEventArgs e)
	{
		if (RequireLogin)
		{
			if (_currentState == "_LoginInitializedState" || _currentState == "_LoginFailedBadCredentialsState")
			{
				GoToState("_InformLoginRequiredState");
			}
			if (_currentState != "_LoginFailedState" && !DialogOK)
			{
				e.Cancel = true;
			}
		}
		if (!e.Cancel)
		{
			Save();
			_initProgressBar.IsIndeterminate = false;
			_autoLogInProgressBar.IsIndeterminate = false;
		}
	}

	private void LoginDialog_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			if (_currentState == "_LoginFailedState")
			{
				DialogOK = true;
				Close();
				e.Handled = true;
			}
			else if (_currentState == "_LoginInitializedState" || _currentState == "_LoginFailedBadCredentialsState")
			{
				Username = _UsernameBox.Text;
				Password = _PasswordBox.Password;
				OnLogin(null, null);
				e.Handled = true;
			}
		}
	}

	public void OnImportsSatisfied()
	{
		_authClient = new AuthServiceClient(ServiceState);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void OnLoginInitialized()
	{
		if (RememberMe && !string.IsNullOrEmpty(_rememberMeToken))
		{
			GoToState("_AutoLoggingInState");
			_credentials = Credentials.CreateFromRememberMeToken(_rememberMeToken);
			_authClient.LoginAsync(_credentials, RememberMe, ((DependencyObject)this).Dispatcher, (Session session, Exception error) =>
			{
				if (error != null)
				{
					if (error is ServiceException && (((ServiceException)error).ErrorCode == ErrorCode.NotAuthenticated || ((ServiceException)error).ErrorCode == ErrorCode.NotAuthorized))
					{
						_rememberMeToken = null;
						PreferencesHelper.ClearPreference(typeof(LoginDialog), "LoginRememberMeToken");
						GoToState("_LoginInitializedState");
					}
					else
					{
						GoToState("_LoginFailedState");
					}
				}
				else
				{
					DialogOK = true;
					Close();
				}
			});
		}
		else
		{
			GoToState("_LoginInitializedState");
		}
	}

	private void InitializeLinks()
	{
		_ResetPasswordLink.NavigateUri = LinkProvider.GetLink("uibuilder-2010-pw-reset");
		_CreateAccountButton.NavigateUri = LinkProvider.GetLink("uibuilder-2010-manage-account");
		_StatusPageLink.NavigateUri = LinkProvider.GetLink("uibuilder-2010-hosted-services-status");
	}

	private void GoToState(string state)
	{
		_previousState = _currentState;
		_currentState = state;
		VisualStateManager.GoToState((Control)(object)this, state, true);
		switch (state)
		{
		case "_LoginInitializedState":
			if (string.IsNullOrEmpty(_username))
			{
				((Control)_UsernameBox).Focus();
			}
			else
			{
				((Control)_PasswordBox).Focus();
			}
			break;
		case "_LoginFailedBadCredentialsState":
			((Control)_PasswordBox).Focus();
			break;
		case "_LoginFailedState":
			((Control)_LoginFailedOKButton).Focus();
			break;
		case "_InformLoginRequiredState":
			((Control)_InformLoginRequiredOKButton).Focus();
			break;
		}
	}

	private void OnReturnToLogin(object sender, RoutedEventArgs e)
	{
		GoToState("_LoginInitializedState");
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void OnLogin(object sender, RoutedEventArgs e)
	{
		if (!(_currentState != "_LoggingInState"))
		{
			return;
		}
		GoToState("_LoggingInState");
		_credentials = Credentials.CreateFromUsernamePassword(Username, Password);
		_authClient.LoginAsync(_credentials, RememberMe, ((DependencyObject)this).Dispatcher, (Session session, Exception error) =>
		{
			if (error != null)
			{
				if (error is ServiceException && (((ServiceException)error).ErrorCode == ErrorCode.NotAuthenticated || ((ServiceException)error).ErrorCode == ErrorCode.NotAuthorized))
				{
					GoToState("_LoginFailedBadCredentialsState");
				}
				else
				{
					GoToState("_LoginFailedState");
				}
			}
			else
			{
				if (RememberMe && !string.IsNullOrEmpty(session.RememberMeToken))
				{
					_rememberMeToken = session.RememberMeToken;
				}
				DialogOK = true;
				Close();
			}
		});
	}

	private void OnOK(object sender, RoutedEventArgs e)
	{
		if (_currentState == "_LoginFailedState")
		{
			DialogOK = true;
			Close();
		}
		else if (_currentState == "_InformLoginRequiredState")
		{
			GoToState(_previousState);
		}
	}

	public void Save()
	{
		if (!string.IsNullOrEmpty(Username))
		{
			PreferencesHelper.SetPreference(typeof(LoginDialog), "LoginRememberMeUsername", Username);
		}
		if (RememberMe && !string.IsNullOrEmpty(_rememberMeToken))
		{
			PreferencesHelper.SetPreference(typeof(LoginDialog), "LoginRememberMeToken", _rememberMeToken);
		}
		else
		{
			PreferencesHelper.ClearPreference(typeof(LoginDialog), "LoginRememberMeToken");
		}
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
