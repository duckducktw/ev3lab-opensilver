using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public class FrontPanelHelpers
{
	public static readonly RibbonCommand LockLabel = DocumentCommands.CreateRibbonCommand("Lock Label", typeof(FrontPanelHelpers), null, null);

	public static readonly RibbonCommand UnlockLabel = DocumentCommands.CreateRibbonCommand("Unlock Label", typeof(FrontPanelHelpers), null, null);

	public static readonly RibbonCommand ShowLabel = DocumentCommands.CreateRibbonCommand("Show Label", typeof(FrontPanelHelpers), null, null);

	public static readonly RibbonCommand HideLabel = DocumentCommands.CreateRibbonCommand("Hide Label", typeof(FrontPanelHelpers), null, null);

	public static readonly RibbonCommand SwitchControlToIndicatorCommand = DocumentCommands.CreateRibbonCommand("Indicator", typeof(FrontPanelHelpers), "Designer/CommandBar/Images/indicator16x16.png", "Designer/CommandBar/Images/indicator16x16.png");

	public static readonly RibbonCommand SwitchIndicatorToControlCommand = DocumentCommands.CreateRibbonCommand("Control", typeof(FrontPanelHelpers), "Designer/CommandBar/Images/control16x16.png", "Designer/CommandBar/Images/control16x16.png");

	public DocumentEditControl EditControl { get; set; }

	public Panel EditCanvas { get; set; }

	public void OnUpdateUngroup(object sender, CanExecuteRoutedEventArgs e)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)EditControl);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> enumerable = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		if (enumerable == null || !enumerable.Any())
		{
			e.CanExecute = false;
			return;
		}
		bool canExecute = true;
		foreach (FrameworkElement item in enumerable)
		{
			if (!(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)item) is XamlElement xamlElement) || !(xamlElement is GrouperModelElement))
			{
				canExecute = false;
				break;
			}
		}
		e.CanExecute = canExecute;
	}

	public void OnUngroup(object sender, ExecutedRoutedEventArgs e)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)EditControl);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> source = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		List<XamlElement> list = new List<XamlElement>();
		FrameworkElement[] array = source.ToArray();
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)array[0]);
		int num = source.Count();
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)array[0]);
		for (int num2 = 0; num2 < num; num2++)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)array[num2]);
			if (xamlElement is GrouperModelElement)
			{
				PanelGrouper.Ungroup(parentPanel, (Panel)array[num2], list);
			}
		}
		if (list.Count > 0)
		{
			DesignerEditControl.GetDesigner((DependencyObject)(object)EditCanvas);
			selectionTool?.SelectItems(list.Cast<Element>());
		}
	}

	public void OnUpdateGroup(object sender, CanExecuteRoutedEventArgs e)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)EditControl);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> selectionList = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		e.CanExecute = selectionList != null && selectionList.Count() > 1 && !selectionList.Any((FrameworkElement f) => !object.ReferenceEquals(f.Parent, selectionList.First().Parent));
	}

	public void OnGroup(object sender, ExecutedRoutedEventArgs e)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)EditControl);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> enumerable = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		if (enumerable != null && enumerable.Any())
		{
			FrameworkElement[] array = enumerable.ToArray();
			Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)array[0]);
			GrouperModelElement modelElement = PanelGrouper.CreateGroup(parentPanel, array, enumerable.Count());
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)parentPanel);
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)parentPanel);
			selectionTool.SelectItem(designer.TryGetVisualForModel(modelElement), deselectOthers: false);
		}
	}

	private void LockLabels(bool locked)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)EditControl);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> enumerable = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		if (enumerable == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)EditCanvas).TransactionManager.BeginTransaction("Lock/Unlock label", TransactionPurpose.User);
		foreach (FrameworkElement item in enumerable)
		{
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)item);
			FrontPanelModelElement frontPanelModelElement2 = (FrontPanelModelElement)frontPanelModelElement.GetOwnerElement();
			if (frontPanelModelElement2 != null && frontPanelModelElement2.GetBuddyElement("Label") == frontPanelModelElement)
			{
				frontPanelModelElement.SetBuddyElementLocked(locked);
				if (locked)
				{
					FrontPanelModelElementHelper.SetLabelAnimations(frontPanelModelElement2, frontPanelModelElement);
				}
				else
				{
					FrontPanelModelElementHelper.ClearLabelAnimations(frontPanelModelElement);
				}
				continue;
			}
			FrontPanelModelElement frontPanelModelElement3 = (FrontPanelModelElement)frontPanelModelElement.GetBuddyElement("Label");
			if (frontPanelModelElement3 != null)
			{
				frontPanelModelElement3.SetBuddyElementLocked(locked);
				if (locked)
				{
					FrontPanelModelElementHelper.SetLabelAnimations(frontPanelModelElement, frontPanelModelElement3);
				}
				else
				{
					FrontPanelModelElementHelper.ClearLabelAnimations(frontPanelModelElement3);
				}
			}
		}
		activeTransaction.Commit();
	}

	public void OnLockLabel(object sender, ExecutedRoutedEventArgs e)
	{
		LockLabels(locked: true);
	}

	public void OnUnlockLabel(object sender, ExecutedRoutedEventArgs e)
	{
		LockLabels(locked: false);
	}

	private void ShowHideLabel(bool visible)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)EditControl);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> enumerable = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		if (enumerable == null || !enumerable.Any())
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)EditCanvas).TransactionManager.BeginTransaction("Show label", TransactionPurpose.User);
		foreach (FrameworkElement item in enumerable)
		{
			if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)item) is FrontPanelModelElement frontPanelModelElement)
			{
				FrontPanelModelElement frontPanelModelElement2 = null;
				if (frontPanelModelElement.HasBuddy("Label"))
				{
					frontPanelModelElement2 = (FrontPanelModelElement)frontPanelModelElement.GetBuddyElement("Label");
				}
				else if (frontPanelModelElement.GetOwnerElement() != null)
				{
					frontPanelModelElement2 = frontPanelModelElement;
				}
				frontPanelModelElement2?.SetBuddyElementVisible(visible);
			}
		}
		activeTransaction.Commit();
	}

	public void OnShowLabel(object sender, ExecutedRoutedEventArgs e)
	{
		ShowHideLabel(visible: true);
	}

	public void OnHideLabel(object sender, ExecutedRoutedEventArgs e)
	{
		ShowHideLabel(visible: false);
	}

	public void OnUpdateSwitchControlToIndicator(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		bool? flag = CanSwitchControlsAndIndicators(toIndicator: false);
		if (flag.HasValue)
		{
			if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
			{
				checkableCommandParameter.IsChecked = flag == true;
			}
		}
		else
		{
			e.CanExecute = false;
		}
	}

	public void OnUpdateSwitchIndicatorToControl(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		bool? flag = CanSwitchControlsAndIndicators(toIndicator: true);
		if (flag.HasValue)
		{
			if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
			{
				checkableCommandParameter.IsChecked = flag == true;
			}
		}
		else
		{
			e.CanExecute = false;
		}
	}

	private bool? CanSwitchControlsAndIndicators(bool toIndicator)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)EditControl);
		if (editSite == null)
		{
			return false;
		}
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> enumerable = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		if (enumerable == null || !enumerable.Any())
		{
			return false;
		}
		bool flag = true;
		bool flag2 = false;
		bool? flag3 = null;
		foreach (FrameworkElement item in enumerable)
		{
			if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)item) is FrontPanelModelElement frontPanelModelElement)
			{
				if (flag)
				{
					flag3 = frontPanelModelElement.IsControl();
					flag = false;
				}
				if (frontPanelModelElement.IsControl() != flag3)
				{
					flag2 = true;
					break;
				}
			}
		}
		if (flag2 || !flag3.HasValue)
		{
			return null;
		}
		bool? flag4 = flag3;
		return (flag4 == true && flag4.HasValue && toIndicator) || (flag3 == false && !toIndicator);
	}

	public void SwitchControlToIndicator(object sender, ExecutedRoutedEventArgs e)
	{
		SwitchControlsAndIndicators(toIndicator: true);
	}

	public void SwitchIndicatorToControl(object sender, ExecutedRoutedEventArgs e)
	{
		SwitchControlsAndIndicators(toIndicator: false);
	}

	public void SwitchControlsAndIndicators(bool toIndicator)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)EditControl);
		if (editSite == null)
		{
			return;
		}
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> enumerable = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		if (enumerable == null || !enumerable.Any())
		{
			return;
		}
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)enumerable.First());
		using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Switch control to indicator", TransactionPurpose.User);
		foreach (FrameworkElement item in enumerable)
		{
			((object)item).GetType();
			if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)item) is FrontPanelModelElement dp)
			{
				SwitchControlAndIndicator(dp, toIndicator);
			}
		}
		activeTransaction.Commit();
	}

	public static bool SwitchControlAndIndicator(XamlElement dp, bool toIndicator)
	{
		bool? flag = ((FrontPanelModelElement)dp).IsControl();
		bool? flag2 = flag;
		if (flag2 != true || !flag2.HasValue || !toIndicator)
		{
			bool? flag3 = flag;
			if (flag3 == true || !flag3.HasValue || toIndicator)
			{
				return false;
			}
		}
		bool flag4 = flag == false;
		ChangeParameterDirection(dp, flag4, !flag4);
		return ((FrontPanelModelElement)dp).SwitchControlAndIndicator(toIndicator);
	}

	public static void ChangeParameterDirection(XamlElement el, bool toIndicator)
	{
		ChangeParameterDirection(el, !toIndicator, toIndicator);
	}

	private static void ChangeParameterDirection(XamlElement el, bool oldReadOnly, bool newReadOnly)
	{
		if (oldReadOnly == newReadOnly)
		{
			return;
		}
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(el);
		DataItem defaultPropertyDataItem = el.GetDefaultPropertyDataItem();
		if (virtualInstrument == null || defaultPropertyDataItem == null)
		{
			return;
		}
		if (newReadOnly)
		{
			if (defaultPropertyDataItem.CallDirection == ParameterCallDirection.Input)
			{
				defaultPropertyDataItem.CallDirection = ParameterCallDirection.Output;
			}
			if (defaultPropertyDataItem.DefaultTerminalDirection == Direction.Output)
			{
				defaultPropertyDataItem.DefaultTerminalDirection = Direction.Input;
			}
		}
		else
		{
			if (defaultPropertyDataItem.CallDirection == ParameterCallDirection.Output)
			{
				defaultPropertyDataItem.CallDirection = ParameterCallDirection.Input;
			}
			if (defaultPropertyDataItem.DefaultTerminalDirection == Direction.Input)
			{
				defaultPropertyDataItem.DefaultTerminalDirection = Direction.Output;
			}
		}
		IEnumerable<DataAccessor> dataAccessors = defaultPropertyDataItem.DataAccessors;
		if (dataAccessors.Count() == 1)
		{
			DataAccessor dataAccessor = dataAccessors.First();
			if (!newReadOnly && dataAccessor.Direction == Direction.Input)
			{
				dataAccessor.Direction = Direction.Output;
			}
			else if (newReadOnly && dataAccessor.Direction == Direction.Output)
			{
				dataAccessor.Direction = Direction.Input;
			}
		}
	}

	private IEnumerable<FrameworkElement> GetSelectionList()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)EditControl);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		return exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
	}

	private void ReselectItems(IList<FrameworkElement> items)
	{
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)items[0]);
		if (selectionTool != null)
		{
			for (int num = items.Count - 1; num >= 0; num--)
			{
				FrameworkElement source = items[num];
				selectionTool.SelectItem(source, deselectOthers: false);
			}
		}
	}

	private bool CanChangeZOrder()
	{
		bool flag = false;
		IEnumerable<FrameworkElement> selectionList = GetSelectionList();
		flag = selectionList?.Any() ?? false;
		if (flag)
		{
			FrameworkElement visualElement = selectionList.First();
			new List<FrameworkElement>();
			Element parent = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement).Parent;
			if (parent != null)
			{
				flag = parent.Children.Count > 1;
			}
		}
		return flag;
	}

	private int ChangePosition(Element modelParent, FrontPanelModelElement model, int delta)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		if (delta == 0)
		{
			return modelParent.Children.IndexOf(model);
		}
		int num = 0;
		Dictionary<FrontPanelModelElement, int> dictionary = new Dictionary<FrontPanelModelElement, int>();
		List<FrontPanelModelElement> list = new List<FrontPanelModelElement>();
		foreach (FrontPanelModelElement child in modelParent.Children)
		{
			if (child.GetOwnerElement() != null)
			{
				num++;
				continue;
			}
			Visibility val = (Visibility)child.GetValueProperty(new PropertyIdentifier("Visibility"));
			if ((int)val == 1)
			{
				num++;
				continue;
			}
			dictionary.Add(child, num);
			list.Add(child);
			num++;
		}
		int num2 = list.IndexOf(model) + delta;
		if (delta > 0 && num2 > list.Count - 1)
		{
			num2 = list.Count - 1;
		}
		else if (delta < 0 && num2 < 0)
		{
			num2 = 0;
		}
		return dictionary[list[num2]];
	}

	private void ChangeZOrder(Element modelParent, FrontPanelModelElement model, int delta)
	{
		int num = modelParent.Children.IndexOf(model);
		if ((num == 0 && delta < 0) || (num == modelParent.Children.Count - 1 && delta > 0))
		{
			return;
		}
		int num2 = -1;
		num2 = delta switch
		{
			int.MaxValue => modelParent.Children.Count, 
			int.MinValue => 0, 
			_ => ChangePosition(modelParent, model, delta), 
		};
		if (num2 < 0)
		{
			num2 = 0;
		}
		else if (num2 > modelParent.Children.Count)
		{
			num2 = modelParent.Children.Count;
		}
		if (num == num2)
		{
			return;
		}
		using (IActiveTransaction activeTransaction = modelParent.TransactionManager.BeginTransaction("ChangeZOrder", TransactionPurpose.User))
		{
			modelParent.Children.Remove(model);
			if (num2 > modelParent.Children.Count)
			{
				num2 = modelParent.Children.Count;
			}
			modelParent.Children.Insert(num2, model);
			activeTransaction.Commit();
		}
		FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)model.GetBuddyElement("Label");
		if (frontPanelModelElement == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction2 = modelParent.TransactionManager.BeginTransaction("ChangeZOrder", TransactionPurpose.User);
		modelParent.Children.Remove(frontPanelModelElement);
		if (num2 > modelParent.Children.Count)
		{
			num2 = modelParent.Children.Count;
		}
		modelParent.Children.Insert(num2, frontPanelModelElement);
		activeTransaction2.Commit();
	}

	public void OnUpdateMoveToFront(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanChangeZOrder();
	}

	public void OnMoveToFront(object sender, ExecutedRoutedEventArgs e)
	{
		IEnumerable<FrameworkElement> selectionList = GetSelectionList();
		if (selectionList == null || !selectionList.Any())
		{
			return;
		}
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.AddRange(selectionList);
		Element parent = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectionList.First()).Parent;
		List<Element> models = new List<Element>();
		selectionList.ForEach((FrameworkElement f) =>
		{
			models.Add(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)f));
		});
		using (IActiveTransaction activeTransaction = parent.TransactionManager.BeginTransaction("Move element to front", TransactionPurpose.User))
		{
			bool flag = false;
			do
			{
				flag = false;
				for (int num = 0; num < parent.Children.Count; num++)
				{
					Element element = parent.Children[num];
					if (models.Contains(element))
					{
						ChangeZOrder(parent, (FrontPanelModelElement)element, int.MaxValue);
						models.Remove(element);
						flag = true;
						break;
					}
				}
			}
			while (flag);
			activeTransaction.Commit();
		}
		ReselectItems(list);
	}

	public void OnUpdateBringForward(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanChangeZOrder();
	}

	public void OnBringForward(object sender, ExecutedRoutedEventArgs e)
	{
		IEnumerable<FrameworkElement> selectionList = GetSelectionList();
		if (selectionList == null || !selectionList.Any())
		{
			return;
		}
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.AddRange(selectionList);
		Element parent = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectionList.First()).Parent;
		List<Element> models = new List<Element>();
		selectionList.ForEach((FrameworkElement f) =>
		{
			models.Add(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)f));
		});
		using (IActiveTransaction activeTransaction = parent.TransactionManager.BeginTransaction("Move element forwards", TransactionPurpose.User))
		{
			bool flag = false;
			do
			{
				flag = false;
				for (int num = parent.Children.Count - 1; num >= 0; num--)
				{
					Element element = parent.Children[num];
					if (models.Contains(element))
					{
						ChangeZOrder(parent, (FrontPanelModelElement)element, 1);
						models.Remove(element);
						flag = true;
						break;
					}
				}
			}
			while (flag);
			activeTransaction.Commit();
		}
		ReselectItems(list);
	}

	public void OnUpdateMoveToBack(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanChangeZOrder();
	}

	public void OnMoveToBack(object sender, ExecutedRoutedEventArgs e)
	{
		IEnumerable<FrameworkElement> selectionList = GetSelectionList();
		if (selectionList == null || !selectionList.Any())
		{
			return;
		}
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.AddRange(selectionList);
		Element parent = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectionList.First()).Parent;
		List<Element> models = new List<Element>();
		selectionList.ForEach((FrameworkElement f) =>
		{
			models.Add(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)f));
		});
		using (IActiveTransaction activeTransaction = parent.TransactionManager.BeginTransaction("Move element to back", TransactionPurpose.User))
		{
			bool flag = false;
			do
			{
				flag = false;
				for (int num = parent.Children.Count - 1; num >= 0; num--)
				{
					Element element = parent.Children[num];
					if (models.Contains(element))
					{
						ChangeZOrder(parent, (FrontPanelModelElement)element, int.MinValue);
						models.Remove(element);
						flag = true;
						break;
					}
				}
			}
			while (flag);
			activeTransaction.Commit();
		}
		ReselectItems(list);
	}

	public void OnUpdateSendBackwards(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanChangeZOrder();
	}

	public void OnSendBackwards(object sender, ExecutedRoutedEventArgs e)
	{
		IEnumerable<FrameworkElement> selectionList = GetSelectionList();
		if (selectionList == null || !selectionList.Any())
		{
			return;
		}
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.AddRange(selectionList);
		Element parent = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectionList.First()).Parent;
		List<Element> models = new List<Element>();
		selectionList.ForEach((FrameworkElement f) =>
		{
			models.Add(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)f));
		});
		using (IActiveTransaction activeTransaction = parent.TransactionManager.BeginTransaction("Move element backwards", TransactionPurpose.User))
		{
			bool flag = false;
			do
			{
				flag = false;
				for (int num = 0; num < parent.Children.Count; num++)
				{
					Element element = parent.Children[num];
					if (models.Contains(element))
					{
						ChangeZOrder(parent, (FrontPanelModelElement)element, -1);
						models.Remove(element);
						flag = true;
						break;
					}
				}
			}
			while (flag);
			activeTransaction.Commit();
		}
		ReselectItems(list);
	}
}
