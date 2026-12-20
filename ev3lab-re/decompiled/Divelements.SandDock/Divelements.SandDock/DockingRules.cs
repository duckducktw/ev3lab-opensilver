using System.Collections.Generic;
using System.Globalization;

namespace Divelements.SandDock;

public class DockingRules
{
	private bool x33b0d41936d07496 = true;

	private bool x608234746b921e23 = true;

	private bool x22d61e656653012c = true;

	private bool xf2ea876cc567e81e = true;

	private bool x789b1ef056ebb726 = true;

	private bool xadbc8fe70595ade0 = true;

	private bool xd81a36bac1bd4fad = true;

	public bool AllowMerge
	{
		get
		{
			return xd81a36bac1bd4fad;
		}
		set
		{
			xd81a36bac1bd4fad = value;
		}
	}

	public bool AllowDockLeft
	{
		get
		{
			return x33b0d41936d07496;
		}
		set
		{
			x33b0d41936d07496 = value;
		}
	}

	public bool AllowDockRight
	{
		get
		{
			return x608234746b921e23;
		}
		set
		{
			x608234746b921e23 = value;
		}
	}

	public bool AllowDockTop
	{
		get
		{
			return x22d61e656653012c;
		}
		set
		{
			x22d61e656653012c = value;
		}
	}

	public bool AllowDockBottom
	{
		get
		{
			return xf2ea876cc567e81e;
		}
		set
		{
			xf2ea876cc567e81e = value;
		}
	}

	public bool AllowTab
	{
		get
		{
			return x789b1ef056ebb726;
		}
		set
		{
			x789b1ef056ebb726 = value;
		}
	}

	public bool AllowFloat
	{
		get
		{
			return xadbc8fe70595ade0;
		}
		set
		{
			xadbc8fe70595ade0 = value;
		}
	}

	public DockingRules()
	{
	}

	public DockingRules(bool allowDock, bool allowTab, bool allowFloat)
	{
		AllowDockLeft = allowDock;
		AllowDockRight = allowDock;
		AllowDockTop = allowDock;
		AllowDockBottom = allowDock;
		AllowTab = allowTab;
		AllowFloat = allowFloat;
	}

	internal void xd5da23b762ce52a2(DockingRules[] x7c92c43084985bae)
	{
		foreach (DockingRules dockingRules in x7c92c43084985bae)
		{
			AllowDockLeft = AllowDockLeft && dockingRules.AllowDockLeft;
			AllowDockRight = AllowDockRight && dockingRules.AllowDockRight;
			AllowDockTop = AllowDockTop && dockingRules.AllowDockTop;
			AllowDockBottom = AllowDockBottom && dockingRules.AllowDockBottom;
			AllowTab = AllowTab && dockingRules.AllowTab;
			AllowFloat = AllowFloat && dockingRules.AllowFloat;
			AllowMerge = AllowMerge && dockingRules.AllowMerge;
		}
	}

	public override string ToString()
	{
		List<string> list = new List<string>();
		if (AllowDockTop == AllowDockBottom && AllowDockBottom == AllowDockLeft && AllowDockLeft == AllowDockRight)
		{
			if (AllowDockTop)
			{
				list.Add("Dock");
			}
		}
		else
		{
			if (AllowDockTop)
			{
				list.Add("Dock Top");
			}
			if (AllowDockLeft)
			{
				list.Add("Dock Left");
			}
			if (AllowDockBottom)
			{
				list.Add("Dock Bottom");
			}
			if (AllowDockRight)
			{
				list.Add("Dock Right");
			}
		}
		if (AllowTab)
		{
			list.Add("Tab");
		}
		if (AllowFloat)
		{
			list.Add("Float");
		}
		string separator = CultureInfo.CurrentUICulture.TextInfo.ListSeparator + " ";
		return string.Join(separator, list.ToArray());
	}
}
