using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("System.Windows.Controls.ComboBox")]
public class ComboBoxModelElement : FrontPanelModelElement, IDesignerParent
{
	public ComboBox ComboBox
	{
		get
		{
			object proxiedObject = ProxiedObject;
			return (ComboBox)((proxiedObject is ComboBox) ? proxiedObject : null);
		}
	}

	public int SelectedIndex
	{
		get
		{
			return (int)GetValueProperty(new PropertyIdentifier("SelectedIndex"));
		}
		private set
		{
			int val = Math.Min(0, value);
			val = Math.Max(Children.Count - 1, val);
			SetValueProperty(new PropertyIdentifier("SelectedIndex"), val);
		}
	}

	public ComboBoxItemModelElement SelectedProxy
	{
		get
		{
			int selectedIndex = SelectedIndex;
			if (selectedIndex != -1 && selectedIndex < Children.Count)
			{
				return Children[selectedIndex] as ComboBoxItemModelElement;
			}
			return null;
		}
	}

	public object SelectedProxyContent
	{
		get
		{
			if (SelectedProxy != null)
			{
				return SelectedProxy.GetValueProperty(PropertyIdentifier.Content);
			}
			return null;
		}
	}

	public ReparentingStyle ReparentingStyle => ReparentingStyle.OnDrop;

	protected override void FinishInitializing()
	{
		base.FinishInitializing();
	}

	public bool MoveUp(int selItemIndex)
	{
		bool result = false;
		bool flag = SelectedIndex == selItemIndex;
		if (selItemIndex > 0 && selItemIndex < Children.Count)
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Move combobox item up", TransactionPurpose.User);
			Element item = Children[selItemIndex];
			Children.RemoveAt(selItemIndex);
			Children.Insert(selItemIndex - 1, item);
			if (flag)
			{
				SelectedIndex = selItemIndex - 1;
			}
			activeTransaction.Commit();
			result = true;
		}
		return result;
	}

	public bool MoveDown(int selItemIndex)
	{
		bool result = false;
		bool flag = SelectedIndex == selItemIndex;
		if (selItemIndex >= 0 && selItemIndex < Children.Count - 1)
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Move combobox item down", TransactionPurpose.User);
			Element item = Children[selItemIndex];
			Children.RemoveAt(selItemIndex);
			Children.Insert(selItemIndex + 1, item);
			if (flag)
			{
				SelectedIndex = selItemIndex + 1;
			}
			activeTransaction.Commit();
			result = true;
		}
		return result;
	}

	public bool AddAfter(int selItemIndex)
	{
		bool result = false;
		bool flag = SelectedIndex == selItemIndex;
		if (selItemIndex >= 0 && selItemIndex < Children.Count)
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Add combobox item", TransactionPurpose.User);
			CreateNewComboBoxItem(selItemIndex + 1);
			activeTransaction.Commit();
			result = true;
			if (flag)
			{
				using IActiveTransaction activeTransaction2 = TransactionManager.BeginTransaction("Add combobox item", TransactionPurpose.NonUser);
				SelectedIndex = selItemIndex + 1;
				activeTransaction2.Commit();
			}
		}
		return result;
	}

	public bool Remove(int selItemIndex)
	{
		bool result = false;
		bool flag = SelectedIndex == selItemIndex;
		if (selItemIndex >= 0 && selItemIndex < Children.Count)
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Remove combobox item", TransactionPurpose.User);
			Children.RemoveAt(selItemIndex);
			if (flag)
			{
				SelectedIndex = selItemIndex - 1;
			}
			activeTransaction.Commit();
			result = true;
		}
		return result;
	}

	private XamlElement CreateNewComboBoxItem(int index)
	{
		IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Create new combo box item.", TransactionPurpose.User);
		XamlElement result = CreateNewComboBoxItemCore(index);
		activeTransaction.Commit();
		return result;
	}

	private ComboBoxItemModelElement CreateNewComboBoxItemCore(int index)
	{
		if (index > Children.Count || index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		XamlElementFactory exportedValue = Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		ComboBoxItemModelElement comboBoxItemModelElement = exportedValue.FromType(typeof(ComboBoxItem), new object[0]) as ComboBoxItemModelElement;
		Children.Insert(index, comboBoxItemModelElement);
		return comboBoxItemModelElement;
	}

	private void SetSelectedItem(XamlElement child)
	{
		int num = Children.IndexOf(child);
		IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("set selected combo box item.", TransactionPurpose.User);
		SetValueProperty(new PropertyIdentifier("SelectedIndex"), num);
		activeTransaction.Commit();
	}

	private bool CanEditText(ComboBoxItemModelElement proxy)
	{
		object valueProperty = proxy.GetValueProperty(PropertyIdentifier.Content);
		if (valueProperty != null)
		{
			return valueProperty is string;
		}
		return true;
	}

	public void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		foreach (ReparentingInformation info in infos)
		{
			ComboBoxItemModelElement comboBoxItemModelElement = CreateNewComboBoxItemCore(Children.Count);
			comboBoxItemModelElement.AddChildren(new ReparentingInformation[1] { info });
		}
	}

	public bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		return true;
	}

	public bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		return true;
	}

	public void FinishPlacement(IEnumerable<ReparentingInformation> info)
	{
	}

	public void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		foreach (ReparentingInformation info in infos)
		{
			XamlElement xamlElement = info.Element as XamlElement;
			ComboBoxItemModelElement item = info.Element.Parent as ComboBoxItemModelElement;
			xamlElement.Remove();
			Children.Remove(item);
		}
	}

	public void UpdatePositions(IEnumerable<ReparentingInformation> info)
	{
	}

	public override bool CanEditText(FrameworkElement source)
	{
		if (SelectedProxy != null)
		{
			return CanEditText(SelectedProxy);
		}
		return true;
	}

	public override FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)source);
		int num = (int)GetValueProperty(new PropertyIdentifier("SelectedIndex"));
		XamlElement xamlElement = null;
		if (num != -1)
		{
			switch (navigate)
			{
			case TextEditorNavigation.InsertBelow:
				xamlElement = CreateNewComboBoxItem(num + 1);
				((UIElement)designer).UpdateLayout();
				break;
			case TextEditorNavigation.EditUp:
				xamlElement = Children[Math.Max(0, num - 1)] as XamlElement;
				break;
			case TextEditorNavigation.EditDown:
				xamlElement = Children[Math.Min(Children.Count - 1, num + 1)] as XamlElement;
				break;
			}
		}
		if (CanEditText(xamlElement as ComboBoxItemModelElement))
		{
			SetSelectedItem(xamlElement);
		}
		return designer.TryGetVisualForModel(this);
	}

	public override FrameworkElement EditText(FrameworkElement source)
	{
		if (Children.Count == 0)
		{
			CreateNewComboBoxItem(0);
		}
		if (SelectedIndex == -1)
		{
			SetSelectedItem(Children[0] as XamlElement);
		}
		if (!CanEditText(SelectedProxy))
		{
			return null;
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)source);
		return designer.TryGetVisualForModel(this);
	}

	public override string GetText(FrameworkElement source)
	{
		if (SelectedProxyContent is string)
		{
			return SelectedProxyContent as string;
		}
		return string.Empty;
	}

	public override void SetText(FrameworkElement source, string value)
	{
		if (CanEditText(SelectedProxy))
		{
			IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set content.", TransactionPurpose.User);
			SelectedProxy.SetValueProperty(new PropertyIdentifier("Content"), value);
			activeTransaction.Commit();
		}
	}
}
