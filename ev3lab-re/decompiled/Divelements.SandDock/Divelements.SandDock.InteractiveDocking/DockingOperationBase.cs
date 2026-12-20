using System.Windows;

namespace Divelements.SandDock.InteractiveDocking;

public abstract class DockingOperationBase
{
	internal abstract DockSituation x279bb9926f160988 { get; }

	internal virtual bool x07fc84161e9632ab(ToolWindow xa096e9bd1fdbb4eb, out FrameworkElement x4bbc2c453c470189, out Rect xda73fcb97c77d998, out x4025ca48d3c65c4e x520d41bf4dc059d1)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		x4bbc2c453c470189 = null;
		xda73fcb97c77d998 = Rect.Empty;
		x520d41bf4dc059d1 = x4025ca48d3c65c4e.xba4e4c184d813a0d;
		return false;
	}

	internal abstract void xb82fe19b24eb0010(WindowGroup x45e7b4f4ed4ddeb2);

	internal abstract void x84795d7d5447dcfc(SplitContainer xb400351c70c4d6d6);
}
