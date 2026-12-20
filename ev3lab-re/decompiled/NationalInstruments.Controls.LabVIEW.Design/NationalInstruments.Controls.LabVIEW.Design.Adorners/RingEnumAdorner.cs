using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.Core.Platform;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public partial class RingEnumAdorner : UserControl
{
	private FrameworkElement _adornedElement;


	public RingEnumAdorner(FrameworkElement el)
	{
		_adornedElement = el;
		InitializeComponent();
	}

	private void CloseHandler(BaseWindow who, object userState)
	{
		HandleClose((RingValuesDialog)userState);
	}

	internal void HandleClose(IRingValuesDialog dlg)
	{
		if (!dlg.DialogOK)
		{
			return;
		}
		RingDict ringDict = new RingDict();
		foreach (RingValue items in dlg.ItemsList)
		{
			int result = 0;
			int.TryParse(items.Value, out result);
			try
			{
				ringDict.Add(items.Name, result);
			}
			catch (ArgumentException)
			{
			}
		}
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_adornedElement);
		using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Update ring", TransactionPurpose.User);
		if (_adornedElement is IRingValues)
		{
			int num = (int)xamlElement.GetValueProperty(new PropertyIdentifier("Index"));
			RingValue ringValue = null;
			if (num >= 0 && num < dlg.ItemsList.Count)
			{
				ringValue = dlg.ItemsList[num];
			}
			else if (dlg.ItemsList.Count > 0)
			{
				ringValue = dlg.ItemsList[0];
			}
			if (ringDict.Count > 0)
			{
				xamlElement.SetValueProperty(new PropertyIdentifier("RingInfo"), ringDict);
			}
			else
			{
				xamlElement.ClearValueProperty(new PropertyIdentifier("RingInfo"), useTransactions: true);
			}
			if (ringValue != null)
			{
				xamlElement.SetValueProperty(new PropertyIdentifier("Value"), ringDict[ringValue.Name]);
			}
			else
			{
				xamlElement.ClearValueProperty(new PropertyIdentifier("Value"), useTransactions: true);
			}
			DataItem defaultPropertyDataItem = xamlElement.GetDefaultPropertyDataItem();
			if (ringValue != null)
			{
				defaultPropertyDataItem?.SetDefaultValueFromProperty(xamlElement, new PropertyIdentifier("Value"));
			}
		}
		else
		{
			_ = (IEnumType)_adornedElement;
		}
		activeTransaction.Commit();
	}

	private void Button_Click(object sender, ActivateEventArgs e)
	{
		HandleButtonClick(new RingValuesDialog());
	}

	internal void HandleButtonClick(IRingValuesDialog dlg)
	{
		if (_adornedElement is IRingValues)
		{
			IRingValues ringValues = (IRingValues)_adornedElement;
			if (ringValues.RingInfo != null)
			{
				foreach (KeyValuePair<string, object> item3 in ringValues.RingInfo)
				{
					RingValue item = new RingValue(item3.Key, item3.Value.ToString());
					dlg.ItemsList.Add(item);
				}
			}
		}
		else
		{
			IEnumType enumType = (IEnumType)_adornedElement;
			Type enumType2 = enumType.EnumType;
			if ((object)enumType2 != null)
			{
				FieldInfo[] fields = enumType2.GetFields(BindingFlags.Static | BindingFlags.Public);
				new RingDict();
				int num = 0;
				FieldInfo[] array = fields;
				foreach (FieldInfo fieldInfo in array)
				{
					RingValue item2 = new RingValue(fieldInfo.Name, num.ToString(CultureInfo.CurrentCulture));
					dlg.ItemsList.Add(item2);
					num++;
				}
			}
		}
		if (_adornedElement is IEnumType)
		{
			dlg.EditableValues = false;
		}
		else
		{
			dlg.EditableValues = true;
		}
		dlg.ShowModal((DependencyObject)(object)this, CloseHandler, dlg);
	}

}
