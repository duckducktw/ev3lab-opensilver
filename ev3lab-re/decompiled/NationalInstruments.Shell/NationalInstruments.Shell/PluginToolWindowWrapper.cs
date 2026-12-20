using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandDock;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class PluginToolWindowWrapper : ToolWindow
{
	public Guid UniqueID
	{
		get
		{
			return LayoutSerialization.GetGuid((FrameworkElement)(object)this);
		}
		set
		{
			LayoutSerialization.SetGuid((FrameworkElement)(object)this, value);
		}
	}

	public bool Pinned
	{
		get
		{
			return IsPinned;
		}
		set
		{
			IsPinned = value;
		}
	}

	public Control ToolWindow
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			return (Control)((ContentControl)this).Content;
		}
		set
		{
			((ContentControl)this).Content = value;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "info", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "info", Justification = "TODO")]
	public PluginToolWindowWrapper(IToolWindowTypeInfo info, DockSite dockSite, string title)
		: base(dockSite, title)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		CloseMethod = WindowCloseMethod.Detach;
		((Control)this).IsTabStop = true;
		((FrameworkElement)this).Loaded += PluginToolWindowWrapper_Loaded;
	}

	private void PluginToolWindowWrapper_Loaded(object sender, RoutedEventArgs e)
	{
		if (!IsPinned)
		{
			((Control)this).Focus();
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "imagePath", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "imagePath", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "host", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "host", Justification = "TODO")]
	public void InitializeImage(string imagePath, ICompositionHost host)
	{
	}

	public IEnumerable<Control> CreateRibbonContent()
	{
		if (ToolWindow is IProvideToolWindowRibbonContent provideToolWindowRibbonContent)
		{
			return provideToolWindowRibbonContent.CreateRibbonContent();
		}
		return null;
	}
}
