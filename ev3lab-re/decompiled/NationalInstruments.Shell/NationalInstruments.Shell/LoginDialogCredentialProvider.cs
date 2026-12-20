using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.Web.NiDotComServices;

namespace NationalInstruments.Shell;

[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
public class LoginDialogCredentialProvider : IProvideCredentials
{
	[Import]
	public ICompositionHost Host { get; set; }

	public bool CanProvideCredentials
	{
		get
		{
			if (Host != null)
			{
				IUserInterface exportedValue = Host.GetExportedValue<IUserInterface>();
				if (exportedValue != null && exportedValue.ActiveRootVisual != null)
				{
					return true;
				}
			}
			return false;
		}
	}

	public void GetCredentials(bool forceNewCredentials, Action<Credentials> onComplete)
	{
		Host.Dispatcher.PlatformBeginInvokeBackground(() =>
		{
			LoginDialog dlg = Host.CreateInstance<LoginDialog>();
			dlg.Initialize(forceNewCredentials);
			IUserInterface exportedValue = Host.GetExportedValue<IUserInterface>();
			dlg.ShowModal(exportedValue.ActiveRootVisual, (BaseWindow window, object obj) =>
			{
				onComplete(dlg.Credentials);
			}, null);
		});
	}
}
