using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.Core.Localization.Restricted;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonTab : Divelements.SandRibbon.RibbonTab
{
	public IEnumerable<RibbonGroup> Groups => ((IEnumerable)((ItemsControl)this).Items).OfType<RibbonGroup>();

	public string Header
	{
		get
		{
			return Text;
		}
		set
		{
			Text = value;
		}
	}

	public RibbonTab()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(Divelements.SandRibbon.RibbonTab));
		((FrameworkElement)this).Loaded += RibbonTab_Loaded;
	}

	public bool IsEmpty()
	{
		return ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count == 0;
	}

	public void ClearGroups()
	{
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Clear();
	}

	public void AddGroup(RibbonGroup group)
	{
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)group);
	}

	public void InsertGroup(int index, RibbonGroup group)
	{
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Insert(index, (object)group);
	}

	public void RemoveGroup(RibbonGroup group)
	{
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Remove((object)group);
	}

	public void SetName(string name)
	{
		Header = name;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Common class for WPF / SL")]
	public void SetContext(RibbonContextualTabGroup context)
	{
		EditingContextReference = context.Reference;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	public static void RemoveFromContext(RibbonContextualTabGroup context)
	{
	}

	private void RibbonTab_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= RibbonTab_Loaded;
		string localizedString = LocalizationHelpers.GetLocalizedString(((object)this).GetType());
		if (localizedString != null)
		{
			Header = localizedString;
		}
	}
}
