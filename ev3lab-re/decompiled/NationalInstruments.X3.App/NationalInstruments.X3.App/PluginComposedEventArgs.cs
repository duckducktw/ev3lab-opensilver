using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.App;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
public class PluginComposedEventArgs : AsyncCompletedEventArgs
{
	private object _instancedPlugin;

	private string _userVisibleName;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
	public object InstancedPlugin
	{
		get
		{
			RaiseExceptionIfNecessary();
			return _instancedPlugin;
		}
	}

	public string UserVisibleName => _userVisibleName;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "cancelled", Justification = "TODO")]
	public PluginComposedEventArgs(Exception error, bool cancelled, object userState, object instancedPlugin, string userVisibleName)
		: base(error, cancelled, userState)
	{
		_instancedPlugin = instancedPlugin;
		_userVisibleName = userVisibleName;
	}
}
