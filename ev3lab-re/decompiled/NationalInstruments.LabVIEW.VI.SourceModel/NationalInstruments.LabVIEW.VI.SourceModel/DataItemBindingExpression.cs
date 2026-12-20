using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class DataItemBindingExpression : PropertyExpression
{
	private XamlElement _owner;

	private PropertyIdentifier _property;

	public DataItem DataItem { get; private set; }

	public override object CurrentValue => DataItem.CurrentValue;

	public DataItemBindingExpression(XamlElement owner, PropertyIdentifier property, DataItem source)
	{
		_owner = owner;
		_property = property;
		DataItem = source;
		DataItem.PropertyChanged += DataItem_PropertyChanged;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Catch exception until we can report the data binding error to the user.")]
	private void DataItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "CurrentValue")
		{
			try
			{
				_owner.ProxiedObjectManager.PushPropertyToAll(new PropertyPushInfo
				{
					FavorDependencyProperty = true,
					Property = _property,
					Value = DataItem.CurrentValue
				});
			}
			catch (Exception)
			{
			}
		}
	}

	public override object GetXamlWritableValue(XamlGeneratingHints hints)
	{
		MarkupExtension markupExtension = new MarkupExtension();
		markupExtension.Name = "Binding";
		MarkupExtension markupExtension2 = markupExtension;
		markupExtension2.Properties["Path"] = (((hints & XamlGeneratingHints.CompileTime) != 0) ? DataItem.CompiledName : DataItem.Name.Leaf);
		markupExtension2.Properties["Mode"] = "TwoWay";
		return markupExtension2;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Catch exception until we can report the data binding error to the user.")]
	public override void UpdateProxiedEntry(XamlElement owner, ProxiedElementEntry entry, PropertyIdentifier property, bool isNew)
	{
		if (isNew && DataItem.CurrentValue == null && DataItem.DefaultValue == null)
		{
			object propertyObject = property.GetPropertyObject(owner.ReflectedType, favorDependencyProperty: true);
			object source = XamlElement.ExistingValue(propertyObject, entry.ProxiedElement);
			try
			{
				source = DataServices.ConvertData(source, DataItem.DataType);
				DataItem.CurrentValue = source;
				DataItem.DefaultValue = source;
			}
			catch (Exception)
			{
			}
		}
		try
		{
			owner.ProxiedObjectManager.PushPropertyToEntry(entry, new PropertyPushInfo
			{
				FavorDependencyProperty = true,
				Property = property,
				Value = DataItem.CurrentValue
			});
		}
		catch (Exception)
		{
		}
	}

	public override bool TryReplaceValue(object newValue)
	{
		if (DataItem.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.AddItemsDirectly)
		{
			DataItem.CurrentValue = newValue;
		}
		return true;
	}
}
