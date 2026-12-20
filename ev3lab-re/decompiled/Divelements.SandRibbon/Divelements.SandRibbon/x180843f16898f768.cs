using System.Collections;

namespace Divelements.SandRibbon;

internal class x180843f16898f768 : IComparer
{
	public int Compare(object xObject, object yObject)
	{
		RibbonTab ribbonTab = (RibbonTab)xObject;
		RibbonTab ribbonTab2 = (RibbonTab)yObject;
		if (ribbonTab.EditingContext == null && ribbonTab2.EditingContext != null)
		{
			return -1;
		}
		if (ribbonTab.EditingContext != null && ribbonTab2.EditingContext == null)
		{
			return 1;
		}
		if (ribbonTab.EditingContext == null && ribbonTab2.EditingContext == null)
		{
			return ribbonTab.xcf8c46153207efe3.Tabs.IndexOf(ribbonTab).CompareTo(ribbonTab2.xcf8c46153207efe3.Tabs.IndexOf(ribbonTab2));
		}
		int num = ribbonTab.EditingContext.SortKey.CompareTo(ribbonTab2.EditingContext.SortKey);
		if (num == 0)
		{
			num = ribbonTab.EditingContext.Text.CompareTo(ribbonTab2.EditingContext.Text);
		}
		if (num == 0)
		{
			return ribbonTab.xcf8c46153207efe3.Tabs.IndexOf(ribbonTab).CompareTo(ribbonTab2.xcf8c46153207efe3.Tabs.IndexOf(ribbonTab2));
		}
		return num;
	}
}
