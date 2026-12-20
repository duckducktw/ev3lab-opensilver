using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class StudioWindowToolEditSite : ToolWindowEditSite
{
	private WeakReference _dockableWindowParent;

	private StudioWindow _rootWindow;

	public override bool Pinned
	{
		get
		{
			if (_dockableWindowParent.Target is PluginToolWindowWrapper pluginToolWindowWrapper)
			{
				return pluginToolWindowWrapper.Pinned;
			}
			return false;
		}
		set
		{
			if (_dockableWindowParent.Target is PluginToolWindowWrapper pluginToolWindowWrapper)
			{
				pluginToolWindowWrapper.Pinned = value;
			}
		}
	}

	public override FrameworkElement RootVisual => (FrameworkElement)(object)_rootWindow;

	internal StudioWindowToolEditSite(PluginToolWindowWrapper owner, StudioWindow root)
	{
		_dockableWindowParent = new WeakReference(owner);
		_rootWindow = root;
	}

	public override void Show()
	{
		if (_dockableWindowParent.Target is PluginToolWindowWrapper pluginToolWindowWrapper)
		{
			pluginToolWindowWrapper.Open();
		}
	}

	public override void Hide()
	{
		if (_dockableWindowParent.Target is PluginToolWindowWrapper pluginToolWindowWrapper)
		{
			if (!Pinned)
			{
				pluginToolWindowWrapper.Close();
			}
		}
		else
		{
			((Control)_rootWindow).Focus();
		}
	}

	public override void HideIfNotPinned()
	{
		if (!Pinned)
		{
			Hide();
		}
	}
}
