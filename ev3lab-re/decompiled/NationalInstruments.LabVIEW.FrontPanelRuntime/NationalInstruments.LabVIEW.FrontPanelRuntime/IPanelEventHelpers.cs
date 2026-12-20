using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public interface IPanelEventHelpers
{
	Canvas FindFrontPanelCanvas(FrameworkElement el);

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	List<string> PopulateAnimationList(Canvas parent, string controlName);

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	List<string> PopulatePropertyNameList(Canvas parent, string controlName, Type typeMatch);

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	List<string> PopulatePropertyNameList(Canvas parent, string controlName, Type typeMatch, bool mustConvertFromString);

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	List<string> PopulateControlList(Canvas parent);

	bool CanConvertString(FrameworkElement element, string name, string value);

	string ControlNameFromDisplayName(Panel parent, string displayName);
}
