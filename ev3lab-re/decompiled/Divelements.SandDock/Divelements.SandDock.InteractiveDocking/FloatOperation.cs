using System.Windows;
using Divelements.SandDock.Primitives;

namespace Divelements.SandDock.InteractiveDocking;

public class FloatOperation : DockingOperationBase
{
	private DockSite x7f72cb59f44fe44c;

	private Rect xda73fcb97c77d998;

	private bool x24b4f2eb5ae48e93;

	internal override DockSituation x279bb9926f160988 => DockSituation.Floating;

	public Rect Bounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return xda73fcb97c77d998;
		}
	}

	internal FloatOperation(DockSite dockSite, Rect bounds, bool draggingEntireWindow)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		x7f72cb59f44fe44c = dockSite;
		xda73fcb97c77d998 = bounds;
		x24b4f2eb5ae48e93 = draggingEntireWindow;
	}

	internal override bool x07fc84161e9632ab(ToolWindow xa096e9bd1fdbb4eb, out FrameworkElement x4bbc2c453c470189, out Rect xda73fcb97c77d998, out x4025ca48d3c65c4e x520d41bf4dc059d1)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		x4bbc2c453c470189 = (FrameworkElement)(object)x7f72cb59f44fe44c;
		xda73fcb97c77d998 = this.xda73fcb97c77d998;
		x520d41bf4dc059d1 = x4025ca48d3c65c4e.x0c60a6a0825c8336;
		if (xa096e9bd1fdbb4eb.DockSituation == DockSituation.Floating && x24b4f2eb5ae48e93)
		{
			xa8c6fcd34ae0e2fe xa8c6fcd34ae0e2fe2 = xd679d9fc970c8f10.x94eafc5f4a9a0734((FrameworkElement)(object)xa096e9bd1fdbb4eb);
			xa8c6fcd34ae0e2fe2.x12992900724b93dc = new Point(xda73fcb97c77d998.X, xda73fcb97c77d998.Y);
			return false;
		}
		return true;
	}

	internal override void xb82fe19b24eb0010(WindowGroup x45e7b4f4ed4ddeb2)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		x45e7b4f4ed4ddeb2.Float(xda73fcb97c77d998, WindowOpenMethod.OpenSelectActivate);
	}

	internal override void x84795d7d5447dcfc(SplitContainer xb400351c70c4d6d6)
	{
	}
}
