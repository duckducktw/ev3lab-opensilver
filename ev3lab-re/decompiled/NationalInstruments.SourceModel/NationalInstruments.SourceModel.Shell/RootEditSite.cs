using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.SourceModel.Shell;

public class RootEditSite
{
	public static readonly DependencyProperty EditSiteProperty = DependencyProperty.RegisterAttached("EditSite", typeof(RootEditSite), typeof(RootEditSite), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.None));

	public ICompositionHost Host { get; private set; }

	public static RootEditSite GetEditSite(DependencyObject element)
	{
		return element.GetPseudoInheritedValue(EditSiteProperty) as RootEditSite;
	}

	public RootEditSite(ICompositionHost rootHost)
	{
		Host = rootHost;
	}

	public static bool DoNotUseMe(DependencyObject element)
	{
		RootEditSite editSite = GetEditSite(element);
		if (editSite == null)
		{
			return true;
		}
		bool isDisposed = editSite.Host.IsDisposed;
		if (isDisposed)
		{
			X3Log.DebugLog.Assert(condition: false, "Unexpected rootEditSite.Host.IsDisposed");
		}
		return isDisposed;
	}
}
