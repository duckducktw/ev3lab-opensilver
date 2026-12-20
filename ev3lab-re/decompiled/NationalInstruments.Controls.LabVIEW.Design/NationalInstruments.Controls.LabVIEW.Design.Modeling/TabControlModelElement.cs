using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.LVTabControl")]
public class TabControlModelElement : FrontPanelModelElement, IProvidePropertyBindingBehavior
{
	private static PropertyIdentifier _headerID = new PropertyIdentifier("Header");

	private static readonly PropertyIdentifier _relativeClipRectId = new PropertyIdentifier("ToRect", typeof(RelativeRectangleClip));

	private IPropertyTypeModerator _cachedModerator;

	public override bool ShowDefaultBindingEditor => false;

	private string NextTabName()
	{
		int num = 0;
		string text = "TabItem";
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 0; i < Children.Count; i++)
			{
				string text2 = (string)((XamlElement)Children[i]).GetValueProperty(_headerID);
				if (text2 == text + num)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				num++;
			}
		}
		return text + num;
	}

	public bool Add(int selItemIndex)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		object valueProperty = GetValueProperty(PropertyIdentifier.Background);
		object valueProperty2 = GetValueProperty(new PropertyIdentifier("HeaderForeground"));
		object valueProperty3 = GetValueProperty(new PropertyIdentifier("BorderThickness"));
		object valueProperty4 = GetValueProperty(new PropertyIdentifier("UnselectedBrush"));
		XamlElementFactory exportedValue = Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Add tab to tab control", TransactionPurpose.User))
		{
			XamlElement xamlElement = exportedValue.FromType(typeof(LVTabItem), new object[0]);
			string value = NextTabName();
			xamlElement.SetValueProperty(_headerID, value, useTransactions: true);
			xamlElement.SetValueProperty(PropertyIdentifier.Background, valueProperty);
			xamlElement.SetValueProperty(new PropertyIdentifier("HeaderForeground"), valueProperty2);
			xamlElement.SetValueProperty(new PropertyIdentifier("BorderThickness"), valueProperty3);
			xamlElement.SetValueProperty(new PropertyIdentifier("UnselectedBrush"), valueProperty4);
			Children.Insert(selItemIndex + 1, xamlElement);
			SetValueProperty(new PropertyIdentifier("SelectedIndex"), selItemIndex + 1);
			XamlElement xamlElement2 = exportedValue.FromType(typeof(Canvas), new object[0]);
			xamlElement2.SetValueProperty(PropertyIdentifier.Background, Brushes.Transparent);
			xamlElement2.SetValueProperty(_relativeClipRectId, (object)new Rect(0.0, 0.0, 1.0, 1.0));
			xamlElement.Children.Add(xamlElement2);
			xamlElement.SetValueProperty(new PropertyIdentifier("Content"), xamlElement2, useTransactions: true);
			activeTransaction.Commit();
		}
		return true;
	}

	public bool MoveUp(int selItemIndex)
	{
		bool result = false;
		if (selItemIndex > 0 && selItemIndex < Children.Count)
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Move tabitem item up", TransactionPurpose.User))
			{
				Element item = Children[selItemIndex];
				Children.RemoveAt(selItemIndex);
				Children.Insert(selItemIndex - 1, item);
				activeTransaction.Commit();
			}
			result = true;
		}
		return result;
	}

	public bool MoveDown(int selItemIndex)
	{
		bool result = false;
		if (selItemIndex >= 0 && selItemIndex <= Children.Count - 2)
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Move tabitem item down", TransactionPurpose.User))
			{
				Element item = Children[selItemIndex];
				Children.RemoveAt(selItemIndex);
				Children.Insert(selItemIndex + 1, item);
				activeTransaction.Commit();
			}
			result = true;
		}
		return result;
	}

	public bool Remove(int selItemIndex)
	{
		bool result = false;
		int count = Children.Count;
		if (count > 1 && selItemIndex >= 0 && selItemIndex < count)
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Remove item", TransactionPurpose.User))
			{
				Element element = Children[selItemIndex];
				element.Delete();
				activeTransaction.Commit();
			}
			result = true;
		}
		return result;
	}

	public override void SetValueProperty(PropertyIdentifier propIdent, object value, bool useTransactions)
	{
		if (IsPureModel)
		{
			base.SetValueProperty(propIdent, value, useTransactions);
			return;
		}
		if (propIdent.Name == "Background" || propIdent.Name == "HeaderForeground" || propIdent.Name == "FontFamily" || propIdent.Name == "FontSize" || propIdent.Name == "FontStretch" || propIdent.Name == "UnselectedBrush" || propIdent.Name == "BorderBrush")
		{
			for (int i = 0; i < Children.Count; i++)
			{
				((XamlElement)Children[i]).SetValueProperty(propIdent, value, useTransactions);
			}
		}
		base.SetValueProperty(propIdent, value, useTransactions);
	}

	public IPropertyTypeModerator CreateModerator()
	{
		if (_cachedModerator == null)
		{
			_cachedModerator = new SelectorPropertyTypeModerator();
		}
		return _cachedModerator;
	}

	public Type GetControlTypeInCategory(PropertyIdentifier propertyName, IDataType propertyType)
	{
		return ReflectedType;
	}
}
