using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class X3MenuItem
{
	public const string SeparatorTag = "{1AF63942-536A-4F89-AC8D-69BC803EB302}";

	public string Title { get; set; }

	public string Tag { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<X3MenuItem> MenuItems { get; set; }

	public bool IsEnabled { get; set; }

	public bool IsHidden { get; set; }

	public bool IsChecked { get; set; }

	public bool IsWindowsOnly { get; set; }

	public bool IsMacOnly { get; set; }

	public X3ShortcutKey WindowsShortcut { get; set; }

	public X3ShortcutKey MacShortcut { get; set; }

	public string LanguageOverrideString { get; set; }

	public X3MenuItem(string title, string tag)
		: this(title, tag, null, enabled: true, hidden: false, ischecked: false, isWindowsOnly: false, isMacOnly: false, null, null)
	{
	}

	public X3MenuItem(string title, string tag, X3ShortcutKey windowsShortcut, X3ShortcutKey macShortcut)
		: this(title, tag, null, enabled: true, hidden: false, ischecked: false, isWindowsOnly: false, isMacOnly: false, windowsShortcut, macShortcut)
	{
	}

	public X3MenuItem()
		: this(string.Empty, string.Empty, null, enabled: true, hidden: false, ischecked: false, isWindowsOnly: false, isMacOnly: false, null, null)
	{
	}

	private X3MenuItem(string title, string tag, List<X3MenuItem> menuItems, bool enabled, bool hidden, bool ischecked, bool isWindowsOnly, bool isMacOnly, X3ShortcutKey windowsShortcut, X3ShortcutKey macShortcut)
	{
		Title = title;
		Tag = tag;
		MenuItems = menuItems;
		IsEnabled = enabled;
		IsHidden = hidden;
		IsChecked = ischecked;
		IsWindowsOnly = isWindowsOnly;
		IsMacOnly = isMacOnly;
		WindowsShortcut = windowsShortcut;
		MacShortcut = macShortcut;
	}

	public void AddItem(X3MenuItem item)
	{
		if (MenuItems == null)
		{
			MenuItems = new List<X3MenuItem>();
		}
		MenuItems.Add(item);
	}

	public void RemoveItemByTag(string tag)
	{
		if (MenuItems == null)
		{
			return;
		}
		IEnumerable<X3MenuItem> enumerable = MenuItems.Where((X3MenuItem menu) => menu.Tag.Equals(tag)).ToList();
		foreach (X3MenuItem item in enumerable)
		{
			MenuItems.Remove(item);
		}
	}

	public void RemoveItemAt(int index)
	{
		if (MenuItems != null && index < MenuItems.Count)
		{
			MenuItems.RemoveAt(index);
		}
	}

	public void RemoveAllItems()
	{
		if (MenuItems != null)
		{
			MenuItems.Clear();
		}
	}
}
