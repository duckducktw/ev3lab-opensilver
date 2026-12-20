using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.LauncherShared;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.ViewModel.App;

namespace NationalInstruments.X3.X3VI.Design.View.Lobby;

public partial class Lobby : UserControl
{
	private bool _appFullyLoadedSent;




	[Import(AllowDefault = true)]
	public ICreateLobby ICreateLobby { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigItemsManager ConfigItemsManager { get; set; }

	[Import]
	public ConfigDialogManager ConfigDialogManager { get; set; }

	[Import]
	public RootCompositionHostWrapper HostWrapper { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public MultiProjectSupport MultiProjectSupport { get; set; }

	[Import]
	public RootViewModel RootViewModel { get; set; }

	[Import]
	public AdobeAnalyticsLogger Logger { get; set; }

	public Lobby()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += Lobby_FirstLoaded;
	}

	private void Lobby_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)this).Loaded -= Lobby_FirstLoaded;
		((RootViewModel)((FrameworkElement)Application.Current.RootVisual).DataContext).HostWrapper.Host.CompositionContainer.SatisfyImportsOnce(this);
		RootViewModel.InvokeActionWhenEditorReadyToShowDialogs();
		CheckForCrashLog(() =>
		{
			FinishLoadingLobby();
		});
	}

	private void FinishLoadingLobby()
	{
		if (RootViewModel.EditorShuttingDown)
		{
			SendAppFullyLoadedIfNecessary();
			return;
		}
		MultiProjectSupport.DoLaunchEditorCaching(() =>
		{
			Control val = null;
			DateTime now = DateTime.Now;
			if (ICreateLobby != null && !ConfigTokens.SimpleLobby)
			{
				val = ICreateLobby.Create();
			}
			if (val == null)
			{
				val = (Control)(object)new DefaultLobbyContent();
			}
			HostWrapper.Host.CompositionContainer.SatisfyImportsOnce(val);
			LobbyContent.Content = val;
			DateTime now2 = DateTime.Now;
			X3Log.DebugLog.WriteLine("Time to load lobby (seconds): " + (now2 - now).TotalSeconds);
			RootViewModel.EditorLoading = false;
			SendAppFullyLoadedIfNecessary();
			try
			{
				ConfigItemsManager.InitializeConfig(HandleConfigCallback);
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		});
	}

	private void SendAppFullyLoadedIfNecessary()
	{
		if (!_appFullyLoadedSent)
		{
			Client.IssueRequest(new AppFullyLoadedRequest(), null);
			_appFullyLoadedSent = true;
		}
	}

	private void CheckForCrashLog(Action action)
	{
		if (!string.IsNullOrEmpty(ConfigTokens.CrashReportPath))
		{
			SendAppFullyLoadedIfNecessary();
			IShowX3Dialog showX3Dialog = (IShowX3Dialog)UIHelpers.RootVisual;
			showX3Dialog.ShowCrashDialog(ConfigTokens.CrashReportPath, action);
		}
		else
		{
			action?.Invoke();
		}
	}

	private void HandleConfigCallback()
	{
		if (ConfigItemsManager.LoadedConfigSource == ConfigItemsManager.ConfigSource.Web)
		{
			ConfigDialogManager.TryShowConfigDialogs(performWebChecks: true);
		}
		else if (ConfigItemsManager.LoadedConfigSource == ConfigItemsManager.ConfigSource.Cache)
		{
			ConfigDialogManager.TryShowConfigDialogs(performWebChecks: false);
		}
	}

	public void Connect(int connectionId, object target)
	{
	}

}
