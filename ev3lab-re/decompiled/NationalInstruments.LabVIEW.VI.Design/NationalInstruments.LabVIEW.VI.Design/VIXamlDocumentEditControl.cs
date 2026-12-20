using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Design.CommandBar;
using NationalInstruments.LabVIEW.VI.Designer.CommandBar;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public abstract class VIXamlDocumentEditControl : DocumentEditControl
{
	protected const int DesignRibbonIndex = 1;

	protected const int ConfigRibbonIndex = 0;

	public static readonly string FrontPanelEditingContext = "FrontPanelEditingContext";

	private Lazy<ShowHideRibbonGroup> _showHideRibbonGroup = new Lazy<ShowHideRibbonGroup>();

	private Lazy<TabStopRibbonGroup> _tabStopRibbonGroup = new Lazy<TabStopRibbonGroup>();

	private Lazy<StandardShowPropertiesRibbonGroup> _standardShowPropertiesRibbonGroup = new Lazy<StandardShowPropertiesRibbonGroup>();

	private Lazy<FrontPanelFindRibbonGroup> _findRibbonGroup = new Lazy<FrontPanelFindRibbonGroup>();

	private Lazy<FrontPanelIORibbonGroup> _frontPanelIORibbonGroup = new Lazy<FrontPanelIORibbonGroup>();

	private Lazy<FrontPanelLabelRibbonGroup> _frontPanelLabelRibbonGroup = new Lazy<FrontPanelLabelRibbonGroup>();

	[Import]
	public IStyleRibbonGroup StyleRibbonGroup { get; set; }

	[ImportMany]
	public IEnumerable<Lazy<IProvideStyleRibbonContent, IProvideRibbonContentInfo>> CustomStyleRibbons { get; set; }

	[ImportMany]
	public IEnumerable<Lazy<IProvideShowHideRibbonContent, IProvideRibbonContentInfo>> CustomShowHideRibbons { get; set; }

	public static DesignerPaletteBase GetFrontPanelPalette(ICompositionHost host)
	{
		DesignerPaletteController exportedValue = host.CompositionContainer.GetExportedValue<DesignerPaletteController>();
		return exportedValue.GetPaletteBase("Panel");
	}

	private IEnumerable<Control> CreateRibbonsAndSatisfyImports(IProvideRibbonContent ribbon, IList<FrameworkElement> elements)
	{
		return ribbon.CreateRibbonContent(elements.Select((FrameworkElement view) => new DesignerItem(view)).Cast<IDesignerItem>());
	}

	private static bool ShouldUseThisRibbonForThisFrameworkElement<T>(Type modelType, Type adornedType, T ribbon, XamlElement modelElement, FrameworkElement element)
	{
		if (!modelType.IsInstanceOfType(modelElement))
		{
			return false;
		}
		if ((object)adornedType == null)
		{
			return false;
		}
		if (adornedType.IsInstanceOfType(element))
		{
			if (!(ribbon is IRibbonContentInfoRestrictions ribbonContentInfoRestrictions))
			{
				return true;
			}
			return ribbonContentInfoRestrictions.CanAcceptAdornedType(element) == AdornedTypeAcceptability.Accept;
		}
		return false;
	}

	private static IEnumerable<T> GetCustomRibbonContent<T>(IEnumerable<Lazy<T, IProvideRibbonContentInfo>> customRibbonContent, XamlElement modelElement, FrameworkElement element)
	{
		return from item in customRibbonContent
			where ShouldUseThisRibbonForThisFrameworkElement(item.Metadata.ModelType, item.Metadata.AdornedType, item.Value, modelElement, element)
			select item.Value;
	}

	private static IEnumerable<T> GetCustomRibbonContent<T>(IEnumerable<Lazy<T, IProvideRibbonContentInfo>> customRibbonContent, FrameworkElement element)
	{
		XamlElement modelElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)element);
		return from item in customRibbonContent
			where ShouldUseThisRibbonForThisFrameworkElement(item.Metadata.ModelType, item.Metadata.AdornedType, item.Value, modelElement, element)
			select item.Value;
	}

	private static IEnumerable<T> GetCustomRibbonContent<T>(IEnumerable<Lazy<T, IProvideRibbonContentInfo>> customRibbonContent, Type targetType)
	{
		return from item in customRibbonContent
			where (object)item.Metadata.AdornedType != null && item.Metadata.AdornedType.IsAssignableFrom(targetType)
			select item.Value;
	}

	protected void AddCustomRibbonContent(List<Control> content, FrameworkElement element)
	{
		XamlElement modelElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)element);
		HashSet<Type> hashSet = new HashSet<Type>();
		foreach (IProvideRibbonContent item in GetCustomRibbonContent(CustomRibbons, modelElement, element))
		{
			List<FrameworkElement> list = new List<FrameworkElement>();
			list.Add(element);
			IEnumerable<Control> enumerable = CreateRibbonsAndSatisfyImports(item, list);
			if (enumerable == null)
			{
				continue;
			}
			foreach (Control item2 in enumerable)
			{
				Type type = ((object)item2).GetType();
				if (!hashSet.Contains(type))
				{
					content.Add(item2);
					hashSet.Add(type);
				}
			}
		}
	}

	private void FilterLabels(FrameworkElement[] elements, List<FrameworkElement> usedElements, List<FrontPanelModelElement> usedModels)
	{
		IEnumerable<FrontPanelModelElement> enumerable = elements.Select((FrameworkElement f) => (FrontPanelModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)f));
		int num = 0;
		foreach (FrontPanelModelElement item in enumerable)
		{
			if (item.GetOwnerElement() == null || !enumerable.Contains((FrontPanelModelElement)item.GetOwnerElement()))
			{
				usedModels.Add(item);
				usedElements.Add(elements[num]);
			}
			num++;
		}
	}

	protected void AddStyleRibbonContent(List<Control> content, FrameworkElement[] elements)
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		List<FrontPanelModelElement> list2 = new List<FrontPanelModelElement>();
		RibbonGroup ribbonGroup = StyleRibbonGroup as RibbonGroup;
		RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)ribbonGroup, FrontPanelEditingContext);
		RibbonPlacementProperties.SetContextualTabIndex((DependencyObject)(object)ribbonGroup, 1);
		XamlElementStyleInfo xamlElementStyleInfo = null;
		bool flag = false;
		FilterLabels(elements, list, list2);
		int num = 0;
		foreach (FrontPanelModelElement item in list2)
		{
			IProvideStyleRibbonContent provideStyleRibbonContent = GetCustomRibbonContent(CustomStyleRibbons, item, elements[num]).FirstOrDefault();
			if (provideStyleRibbonContent != null && provideStyleRibbonContent.StyleInfo != null && !provideStyleRibbonContent.StyleInfo.IsEmpty)
			{
				if (xamlElementStyleInfo == null)
				{
					xamlElementStyleInfo = provideStyleRibbonContent.StyleInfo;
				}
				if (provideStyleRibbonContent.StyleInfo != xamlElementStyleInfo)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			num++;
		}
		if (xamlElementStyleInfo != null)
		{
			if (flag)
			{
				DefaultStyleInfo defaultStyleInfo = new DefaultStyleInfo();
				(ribbonGroup as IStyleRibbonGroup).UpdateFromElements(list, defaultStyleInfo.StyleInfo);
			}
			else
			{
				(ribbonGroup as IStyleRibbonGroup).UpdateFromElements(list, xamlElementStyleInfo);
			}
			if (!content.Contains((Control)(object)ribbonGroup))
			{
				content.Add((Control)(object)ribbonGroup);
			}
		}
	}

	protected void AddShowHideRibbonContent(List<Control> content, FrameworkElement[] elements)
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		List<FrontPanelModelElement> list2 = new List<FrontPanelModelElement>();
		bool flag = false;
		ShowHideInfo showHideInfo = null;
		ShowHideRibbonGroup value = _showHideRibbonGroup.Value;
		RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)value, FrontPanelEditingContext);
		RibbonPlacementProperties.SetContextualTabIndex((DependencyObject)(object)value, 1);
		FilterLabels(elements, list, list2);
		int num = 0;
		foreach (FrontPanelModelElement item in list2)
		{
			IProvideShowHideRibbonContent provideShowHideRibbonContent = GetCustomRibbonContent(CustomShowHideRibbons, item, elements[num]).FirstOrDefault();
			if (provideShowHideRibbonContent != null && provideShowHideRibbonContent.ShowHideInfo != null)
			{
				_ = provideShowHideRibbonContent.ShowHideInfo;
				if (showHideInfo == null)
				{
					showHideInfo = provideShowHideRibbonContent.ShowHideInfo;
				}
				if (provideShowHideRibbonContent.ShowHideInfo != showHideInfo)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			num++;
		}
		if (showHideInfo == null || flag)
		{
			ShowHideInfo info = new ShowHideInfo(new PropertyInfoAndModelValueEntry[0], showLabelCheck: true);
			value.Initialize((IList<FrameworkElement>)list, info);
			content.Add((Control)(object)value);
		}
		else
		{
			value.Initialize((IList<FrameworkElement>)list, showHideInfo);
		}
		if (!content.Contains((Control)(object)value))
		{
			content.Add((Control)(object)value);
		}
	}

	protected void AddTabStopRibbonContent(List<Control> content, FrameworkElement[] elements, bool usePrimaryTab)
	{
		if (elements.Length == 0)
		{
			return;
		}
		List<FrameworkElement> list = new List<FrameworkElement>();
		List<FrontPanelModelElement> list2 = new List<FrontPanelModelElement>();
		bool flag = true;
		FilterLabels(elements, list, list2);
		int num = 0;
		foreach (FrontPanelModelElement item in list2)
		{
			if (item.GetOwnerElement() != null)
			{
				flag = false;
				break;
			}
			if (item is ISuppressTabStopRibbonContent { HideTabStop: not false })
			{
				flag = false;
				break;
			}
			num++;
		}
		if (flag)
		{
			TabStopRibbonGroup value = _tabStopRibbonGroup.Value;
			value.Initialize(list);
			RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)value, FrontPanelEditingContext);
			RibbonPlacementProperties.SetContextualTabIndex((DependencyObject)(object)value, 0);
			content.Add((Control)(object)value);
		}
	}

	protected void AddAdvancedPropertiesRibbonContent(List<Control> content)
	{
		StandardShowPropertiesRibbonGroup value = _standardShowPropertiesRibbonGroup.Value;
		RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)value, FrontPanelEditingContext);
		RibbonPlacementProperties.SetContextualTabIndex((DependencyObject)(object)value, 0);
		content.Add((Control)(object)value);
	}

	protected void AddDataItemInputOutputRibbonContent(List<Control> content, FrameworkElement[] elements)
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		List<FrontPanelModelElement> usedModels = new List<FrontPanelModelElement>();
		FilterLabels(elements, list, usedModels);
		if (list.Count == 1)
		{
			FrameworkElement val = list[0];
			if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val) is XamlElement xamlElement && xamlElement.BoundProperties().Any())
			{
				FrontPanelFindRibbonGroup value = _findRibbonGroup.Value;
				value.Initialize(val);
				RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)value, FrontPanelEditingContext);
				RibbonPlacementProperties.SetContextualTabIndex((DependencyObject)(object)value, 0);
				content.Add((Control)(object)value);
				FrontPanelIORibbonGroup value2 = _frontPanelIORibbonGroup.Value;
				value2.Initialize((DependencyObject)(object)val);
				RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)value2, FrontPanelEditingContext);
				RibbonPlacementProperties.SetContextualTabIndex((DependencyObject)(object)value2, 0);
				content.Add((Control)(object)value2);
			}
		}
	}

	protected void AddFrontPanelLabelRibbonContent(List<Control> content, FrameworkElement[] selection)
	{
		IEnumerable<FrontPanelModelElement> source = selection.Select((FrameworkElement s) => (FrontPanelModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)s));
		bool flag = true;
		if (!source.Any((FrontPanelModelElement m) => (object)m.ReflectedType == typeof(TextBlock) && m.GetOwnerElement() == null))
		{
			_frontPanelLabelRibbonGroup.Value.UpdateSelection(selection);
			content.Add((Control)(object)_frontPanelLabelRibbonGroup.Value);
		}
	}

	protected void AddArrangementRibbonContent(List<Control> content, bool setForPrimaryTab)
	{
		StandardArrangementRibbonGroup standardArrangementRibbonGroup = new StandardArrangementRibbonGroup();
		RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)standardArrangementRibbonGroup, FrontPanelEditingContext);
		RibbonPlacementProperties.SetContextualTabIndex((DependencyObject)(object)standardArrangementRibbonGroup, 1);
		content.Add((Control)(object)standardArrangementRibbonGroup);
	}

	protected void AddCandidatePathRibbonContent(List<Control> content, FrameworkElement[] selection)
	{
		if (selection.Length == 0)
		{
			return;
		}
		foreach (FrameworkElement visualElement in selection)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement);
			if (xamlElement == null || !(xamlElement is IPathHelper { IsCandidatePath: not false }))
			{
				return;
			}
		}
		IEnumerable<IProvideRibbonContent> enumerable = from item in CustomRibbons
			where (object)item.Metadata.AdornedType != null && (object)item.Metadata.AdornedType == typeof(Path)
			select item.Value;
		foreach (IProvideRibbonContent item in enumerable)
		{
			IEnumerable<Control> enumerable2 = CreateRibbonsAndSatisfyImports(item, selection);
			if (enumerable2 != null)
			{
				content.AddRange(enumerable2);
			}
		}
	}

	protected void AddFilteredCustomRibbonContent(List<Control> content, FrameworkElement[] selection)
	{
		if (selection.Length == 0)
		{
			return;
		}
		Dictionary<IProvideRibbonContent, List<FrameworkElement>> dictionary = new Dictionary<IProvideRibbonContent, List<FrameworkElement>>();
		foreach (FrameworkElement val in selection)
		{
			foreach (IProvideRibbonContent item in GetCustomRibbonContent(CustomRibbons, ((object)val).GetType()))
			{
				if (item is IRibbonContentInfoRestrictions ribbonContentInfoRestrictions)
				{
					AdornedTypeAcceptability adornedTypeAcceptability = ribbonContentInfoRestrictions.CanAcceptAdornedType(val);
					if (adornedTypeAcceptability == AdornedTypeAcceptability.Reject || adornedTypeAcceptability == AdornedTypeAcceptability.Ignore)
					{
						continue;
					}
				}
				if (!dictionary.TryGetValue(item, out var value))
				{
					value = new List<FrameworkElement>();
					dictionary.Add(item, value);
				}
				value.Add(val);
			}
		}
		foreach (KeyValuePair<IProvideRibbonContent, List<FrameworkElement>> item2 in dictionary)
		{
			IProvideRibbonContent key = item2.Key;
			List<FrameworkElement> value2 = item2.Value;
			IEnumerable<Control> enumerable = CreateRibbonsAndSatisfyImports(key, value2);
			if (enumerable == null)
			{
				continue;
			}
			IEnumerable<Control> collection = enumerable.Where((Control c) => !content.Any((Control val2) => (object)((object)val2).GetType() == ((object)c).GetType()));
			content.AddRange(collection);
		}
	}
}
