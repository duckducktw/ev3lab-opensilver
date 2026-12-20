using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Designer;

public static class TerminalVisualSupport
{
	public static readonly DependencyProperty TerminalVisualProviderProperty = DependencyProperty.RegisterAttached("TerminalVisualProvider", typeof(IProvideTerminalVisuals), typeof(TerminalVisualSupport), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly string TerminalResourceName = "TerminalVisual";

	public static readonly string WireTerminalResourceName = "WireTerminalVisual";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetTerminalVisualProvider(DependencyObject d, IProvideTerminalVisuals provider)
	{
		d.SetValue(TerminalVisualProviderProperty, (object)provider);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static IProvideTerminalVisuals GetTerminalVisualProvider(DependencyObject d)
	{
		return d.GetInheritedValue(TerminalVisualProviderProperty) as IProvideTerminalVisuals;
	}
}
