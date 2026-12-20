using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock.InteractiveDocking;

public class TabOperation : DockingOperationBase
{
	private DocumentContainer x1f1a3b29d7ed7776;

	internal override DockSituation x279bb9926f160988 => DockSituation.Document;

	internal TabOperation(DocumentContainer documentContainer)
	{
		x1f1a3b29d7ed7776 = documentContainer;
	}

	internal override void xb82fe19b24eb0010(WindowGroup x45e7b4f4ed4ddeb2)
	{
		ToolWindow[] array = new ToolWindow[((PresentationFrameworkCollection<object>)(object)((ItemsControl)x45e7b4f4ed4ddeb2).Items).Count];
		x45e7b4f4ed4ddeb2.Windows.CopyTo(array, 0);
		ToolWindow[] array2 = array;
		foreach (ToolWindow x76b3d9d2638e5ecd in array2)
		{
			xd679d9fc970c8f10.x8efc33a82e1d8d84(x76b3d9d2638e5ecd);
		}
		ToolWindow[] array3 = array;
		foreach (ToolWindow toolWindow in array3)
		{
			toolWindow.Document(WindowOpenMethod.OpenSelectActivate);
		}
	}

	internal override void x84795d7d5447dcfc(SplitContainer xb400351c70c4d6d6)
	{
		ToolWindow[] array = xd679d9fc970c8f10.x19fa3ae70a75ea3c(xb400351c70c4d6d6);
		ToolWindow[] array2 = array;
		foreach (ToolWindow x76b3d9d2638e5ecd in array2)
		{
			xd679d9fc970c8f10.x8efc33a82e1d8d84(x76b3d9d2638e5ecd);
		}
		ToolWindow[] array3 = array;
		foreach (ToolWindow toolWindow in array3)
		{
			toolWindow.Document(WindowOpenMethod.OpenSelectActivate);
		}
	}

	internal override bool x07fc84161e9632ab(ToolWindow xa096e9bd1fdbb4eb, out FrameworkElement x4bbc2c453c470189, out Rect xda73fcb97c77d998, out x4025ca48d3c65c4e x520d41bf4dc059d1)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		x4bbc2c453c470189 = (FrameworkElement)(object)x1f1a3b29d7ed7776;
		xda73fcb97c77d998 = new Rect(0.0, 0.0, x4bbc2c453c470189.ActualWidth, x4bbc2c453c470189.ActualHeight);
		x520d41bf4dc059d1 = x4025ca48d3c65c4e.xba4e4c184d813a0d;
		return true;
	}
}
