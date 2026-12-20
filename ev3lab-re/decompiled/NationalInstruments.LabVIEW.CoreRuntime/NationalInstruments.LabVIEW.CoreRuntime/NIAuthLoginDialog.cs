using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core.Platform;
using NationalInstruments.LabVIEW.ExecutionFramework;
using ni.auth.client;

namespace NationalInstruments.LabVIEW.CoreRuntime;

[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
public partial class NIAuthLoginDialog : BaseWindow, INotifyPropertyChanged
{
	private bool _isRelogin;

	private bool _hasFocused;

	private bool _loggingIn;

	private INIAuthSessionOperations _niAuth;

	private RunContext _runContext;

	private bool _canSubmit;














	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	public bool DialogOK { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
	public LoginCompletedEventArgs LastLoginResult { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public bool ShouldAbort { get; private set; }

	public bool CanSubmit
	{
		get
		{
			return _canSubmit;
		}
		private set
		{
			_canSubmit = value;
			NotifyPropertyChanged("CanSubmit");
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Relogin", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "username", Justification = "TODO")]
	public NIAuthLoginDialog(RunContext runContext, INIAuthSession session, string username, string title, string prompt, bool isRelogin)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		InitializeComponent();
		if (session == null)
		{
			throw new ArgumentNullException("session");
		}
		LastLoginResult = null;
		_runContext = runContext;
		_niAuth = (INIAuthSessionOperations)session;
		_isRelogin = isRelogin;
		((FrameworkElement)this).DataContext = this;
		UsernameBox.Text = username;
		ValidateInputFields();
		if (!string.IsNullOrEmpty(title))
		{
			Title = title;
		}
		else
		{
			Title = "Login";
		}
		DialogPrompt.Text = prompt;
		((UIElement)this).KeyDown += OnKeyDown;
		((FrameworkElement)this).Loaded += OnLoaded;
		Closing += OnClosing;
		((UIElement)UsernameBox).GotFocus += OnUsernameFocus;
		((UIElement)PasswordBox).GotFocus += OnPasswordFocus;
		UsernameBox.TextChanged += OnTextChanged;
	}

	private void OnClosing(object sender, CancelEventArgs e)
	{
		UsernameBox.Text = string.Empty;
		PasswordBox.Password = string.Empty;
	}

	private void OnTextChanged(object sender, RoutedEventArgs e)
	{
		ValidateInputFields();
	}

	private void ValidateInputFields()
	{
		CanSubmit = !string.IsNullOrEmpty(UsernameBox.Text);
	}

	private void OnUsernameFocus(object sender, RoutedEventArgs e)
	{
		UsernameBox.SelectAll();
	}

	private void OnPasswordFocus(object sender, RoutedEventArgs e)
	{
		PasswordBox.SelectAll();
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (!_hasFocused)
		{
			if (string.IsNullOrEmpty(UsernameBox.Text))
			{
				((Control)UsernameBox).Focus();
			}
			else
			{
				((Control)PasswordBox).Focus();
			}
			_hasFocused = true;
		}
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			OnLogin(sender, (RoutedEventArgs)(object)e);
		}
	}

	private void SetStatus(string message)
	{
		Status.Text = message;
		Error.Text = string.Empty;
	}

	private void SetError(string message)
	{
		Error.Text = message;
		Status.Text = string.Empty;
	}

	private void OnLogin(object sender, RoutedEventArgs e)
	{
		if (!_loggingIn && CanSubmit)
		{
			_loggingIn = true;
			SetStatus("Logging in...");
			string username = UsernameBox.Text;
			string password = PasswordBox.Password;
			ThreadPool.QueueUserWorkItem((object obj) =>
			{
				DoLogin(username, password);
			}, null);
		}
	}

	private void DoLogin(string username, string password)
	{
		LoginCompletedEventArgs e = _niAuth.Login(_runContext, username, password, _isRelogin);
		_loggingIn = false;
		LastLoginResult = e;
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			string text = string.Empty;
			if (e != null)
			{
				if (e.Error == null && e.Code == HttpStatusCode.OK)
				{
					DialogOK = true;
					Close();
					return;
				}
				if (e.Code == HttpStatusCode.Unauthorized || e.Code == HttpStatusCode.Forbidden || e.Code == HttpStatusCode.BadRequest)
				{
					text = "Invalid username or password.";
					PasswordBox.Password = string.Empty;
					((Control)PasswordBox).Focus();
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "Login failed (server error or server unavailable).";
			}
			SetError(text);
		}));
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnCancel(object sender, RoutedEventArgs e)
	{
		((UIElement)MainPanel).Visibility = (Visibility)1;
		((UIElement)CancelledPanel).Visibility = (Visibility)0;
		((Control)ContinueButton).Focus();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnContinue(object sender, RoutedEventArgs e)
	{
		Close();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnAbort(object sender, RoutedEventArgs e)
	{
		ShouldAbort = true;
		Close();
	}

}
