using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Threading;

namespace NationalInstruments.Web.NiDotComServices;

public class ServiceState : INotifyPropertyChanged
{
	private Dispatcher _dispatcher;

	private Credentials _credentials;

	private Session _session;

	private Dictionary<string, Uri> _serviceEndpoints = new Dictionary<string, Uri>();

	public bool IsLoggedIn
	{
		get
		{
			if (Credentials != null)
			{
				return Session != null;
			}
			return false;
		}
	}

	public IProvideCredentials CredentialProvider { get; private set; }

	public string ClientId { get; internal set; }

	public Uri EndpointUrl { get; internal set; }

	public Credentials Credentials
	{
		get
		{
			return _credentials;
		}
		set
		{
			bool isLoggedIn = IsLoggedIn;
			_credentials = value;
			NotifyPropertyChanged("Credentials");
			if (isLoggedIn != IsLoggedIn)
			{
				NotifyPropertyChanged("IsLoggedIn");
			}
		}
	}

	public Session Session
	{
		get
		{
			return _session;
		}
		internal set
		{
			bool isLoggedIn = IsLoggedIn;
			_session = value;
			NotifyPropertyChanged("Session");
			if (isLoggedIn != IsLoggedIn)
			{
				NotifyPropertyChanged("IsLoggedIn");
			}
		}
	}

	internal bool InitializedEndpoints { get; set; }

	public Dictionary<string, Uri> ServiceEndpoints => _serviceEndpoints;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged == null)
		{
			return;
		}
		if (_dispatcher == null || _dispatcher.CheckAccess())
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			return;
		}
		_dispatcher.BeginInvoke((Action)(() =>
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}));
	}

	public ServiceState(Uri endpointUrl, string clientId, Credentials credentials, IProvideCredentials credentialProvider)
		: this(endpointUrl, clientId, credentials)
	{
		CredentialProvider = credentialProvider;
	}

	public ServiceState(Uri endpointUrl, string clientId, Credentials credentials)
	{
		EndpointUrl = endpointUrl;
		ClientId = clientId;
		Credentials = credentials;
		_dispatcher = ((DependencyObject)Deployment.Current).Dispatcher;
	}
}
