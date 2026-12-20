using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Shell;

public abstract class ToolWindowEditSite
{
	public static readonly DependencyProperty EditSiteProperty = DependencyProperty.RegisterAttached("EditSite", typeof(ToolWindowEditSite), typeof(ToolWindowEditSite), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.None));

	public abstract bool Pinned { get; set; }

	public abstract FrameworkElement RootVisual { get; }

	public static void SetEditSite(DependencyObject target, ToolWindowEditSite site)
	{
		target.SetValue(EditSiteProperty, (object)site);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	public static ToolWindowEditSite GetEditSite(DependencyObject src)
	{
		return src.GetPseudoInheritedValue(EditSiteProperty) as ToolWindowEditSite;
	}

	public abstract void Show();

	public abstract void Hide();

	public abstract void HideIfNotPinned();
}
