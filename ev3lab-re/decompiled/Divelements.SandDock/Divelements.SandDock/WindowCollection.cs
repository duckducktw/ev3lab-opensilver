using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock;

public class WindowCollection : Collection<ToolWindow>
{
	private WindowGroup x2df2648551d39285;

	internal WindowCollection(WindowGroup windowGroup)
	{
		x2df2648551d39285 = windowGroup;
	}

	protected override void InsertItem(int index, ToolWindow item)
	{
		base.InsertItem(index, item);
		if (!((PresentationFrameworkCollection<object>)(object)((ItemsControl)x2df2648551d39285).Items).Contains((object)item))
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)x2df2648551d39285).Items).Insert(index, (object)item);
		}
		x2df2648551d39285.x0677da706f928f90(index, item);
	}

	protected override void RemoveItem(int index)
	{
		ToolWindow toolWindow = base[index];
		base.RemoveItem(index);
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)x2df2648551d39285).Items).Contains((object)toolWindow))
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)x2df2648551d39285).Items).Remove((object)toolWindow);
		}
		x2df2648551d39285.x08de27cd9c45cdac(toolWindow);
	}

	protected override void ClearItems()
	{
		ToolWindow[] array = new ToolWindow[Count];
		CopyTo(array, 0);
		base.ClearItems();
		ToolWindow[] array2 = array;
		foreach (ToolWindow xccb63ca5f63dc in array2)
		{
			x2df2648551d39285.x08de27cd9c45cdac(xccb63ca5f63dc);
		}
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)x2df2648551d39285).Items).Count != 0)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)x2df2648551d39285).Items).Clear();
		}
	}
}
