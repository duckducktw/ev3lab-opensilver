using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock;

public class DocumentWindow : ToolWindow
{
	public DocumentWindow()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		DockingRules = new DockingRules(allowDock: false, allowTab: true, allowFloat: false);
		FloatingSize = new Size(400.0, 300.0);
		CloseMethod = WindowCloseMethod.Detach;
		Metadata.LastOpenDockSituation = DockSituation.Document;
		Metadata.LastFixedDockSituation = DockSituation.Document;
	}

	public DocumentWindow(DockSite dockSite, string title)
		: this()
	{
		DockSite = dockSite;
		Title = title;
	}

	public DocumentWindow(DockSite dockSite, string title, UIElement content)
		: this(dockSite, title)
	{
		((ContentControl)this).Content = content;
	}
}
