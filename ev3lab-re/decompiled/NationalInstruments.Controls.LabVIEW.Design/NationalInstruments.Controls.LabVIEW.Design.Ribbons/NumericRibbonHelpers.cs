using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Animation;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public static class NumericRibbonHelpers
{
	private const string ChangeNumericControlTypeTag = "change numeric control type";

	private static bool IsInsideArray(FrameworkElement element, out ArrayViewerProxy owner)
	{
		XamlElement model = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)element);
		return IsInsideArray(model, out owner);
	}

	internal static bool IsInsideArray(XamlElement model, out ArrayViewerProxy owner)
	{
		XamlElement xamlElement = model.Parent as XamlElement;
		owner = ((xamlElement == null) ? null : (xamlElement.OwningXamlElement as ArrayViewerProxy));
		return owner != null;
	}

	public static void ChangeNumericRepresentation(IEnumerable<FrameworkElement> selectedElements, Type[] genericArgs, Dictionary<FrameworkElement, TypeArrayToTDictionary<Type>> coreAdaptableTypes)
	{
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElements.First()).TransactionManager.BeginTransaction("Change Data Type", TransactionPurpose.User);
		activeTransaction.AddTag(new BasicTag("change numeric control type"));
		ChangeNumericRepresentationCore(selectedElements, genericArgs, coreAdaptableTypes);
		activeTransaction.Commit();
	}

	private static void ChangeNumericRepresentationCore(IEnumerable<FrameworkElement> selectedElements, Type[] genericArgs, Dictionary<FrameworkElement, TypeArrayToTDictionary<Type>> coreAdaptableTypes)
	{
		Dictionary<DataItem, Type> allEntangledDataItems = new Dictionary<DataItem, Type>();
		foreach (FrameworkElement selectedElement in selectedElements)
		{
			TypeArrayToTDictionary<Type> typeArrayToTDictionary = coreAdaptableTypes[selectedElement];
			Type newControlType = typeArrayToTDictionary[genericArgs];
			IEnumerable<Type> values = typeArrayToTDictionary.Values;
			ReplaceTypeOrUpdateDataItemDictionary(allEntangledDataItems, selectedElement, newControlType, values);
		}
		ChangeTypeOfAllDataItems(allEntangledDataItems);
	}

	public static void ChangeNumericRepresentation(FrameworkElement selectedElement, Type newFrameworkType)
	{
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement).TransactionManager.BeginTransaction("Change Data Type", TransactionPurpose.User);
		ChangeNumericRepresentationCore(selectedElement, newFrameworkType);
		activeTransaction.Commit();
	}

	private static void ChangeNumericRepresentationCore(FrameworkElement selected, Type newControlType)
	{
		Dictionary<DataItem, Type> allEntangledDataItems = new Dictionary<DataItem, Type>();
		List<Type> list = new List<Type>();
		list.Add(((object)selected).GetType());
		list.Add(newControlType);
		ReplaceTypeOrUpdateDataItemDictionary(allEntangledDataItems, selected, newControlType, list);
		ChangeTypeOfAllDataItems(allEntangledDataItems);
	}

	private static void ReplaceTypeOrUpdateDataItemDictionary(Dictionary<DataItem, Type> allEntangledDataItems, FrameworkElement selected, Type newControlType, IEnumerable<Type> adaptableControlTypes)
	{
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selected);
		VirtualInstrument.GetVirtualInstrument(xamlElement);
		Type type = ((object)selected).GetType();
		if ((object)newControlType == null || type.Equals(newControlType))
		{
			return;
		}
		if (IsInsideArray(selected, out var owner))
		{
			string text = ((!(xamlElement is IProvidePropertyBindingBehavior providePropertyBindingBehavior)) ? null : providePropertyBindingBehavior.CreateModerator())?.GetDefaultProperty();
			Type type2 = ((text == null) ? null : newControlType.GetProperty(text).PropertyType);
			if ((object)type2 == null)
			{
				return;
			}
			type2 = ((owner.NumDimensions != 1) ? type2.MakeArrayType(owner.NumDimensions) : type2.MakeArrayType());
			IEnumerable<DataItem> enumerable = from idAndBinding in owner.BoundProperties()
				where idAndBinding.Property.Name.Equals("Value")
				select idAndBinding.DataItem;
			if (enumerable.Any())
			{
				foreach (DataItem item in enumerable)
				{
					allEntangledDataItems[item] = type2;
				}
				return;
			}
			owner.ReplaceElementWithType(newControlType);
			return;
		}
		HashSet<string> entangledProperties = new HashSet<string>(DataTypeChangeHelper.GetEntangledProperties(adaptableControlTypes));
		foreach (DictionaryEntry resource in selected.Resources)
		{
			object? value = resource.Value;
			Storyboard val = (Storyboard)((value is Storyboard) ? value : null);
			if (val == null)
			{
				continue;
			}
			bool flag = false;
			foreach (Timeline item2 in (PresentationFrameworkCollection<Timeline>)(object)val.Children)
			{
				if (entangledProperties.Contains(Storyboard.GetTargetProperty(item2).Path))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			PropertyEntry propertyEntry = xamlElement.Properties.Where((PropertyEntry p) => p.PropertyType.Equals(typeof(ResourceDictionary))).First();
			ModelExpression modelExpression = (ModelExpression)xamlElement.GetPropertyExpression(new PropertyIdentifier(propertyEntry.DisplayName));
			ResourceDictionaryModelElement resourceDictionaryModelElement = (ResourceDictionaryModelElement)modelExpression.Model;
			resourceDictionaryModelElement.Remove(resource.Key);
			PropertyEntry prop = xamlElement.Properties.Where((PropertyEntry p) => p.PropertyName.Equals("AnimationProperties.Animations", StringComparison.Ordinal)).First();
			PropertyValue propertyValue = xamlElement.GetPropertyValue(prop);
			AnimationsContainer animationsContainer = (AnimationsContainer)propertyValue.Value;
			List<GenericAnimation> animations = animationsContainer.Animations;
			for (int num = 0; num < animations.Count; num++)
			{
				if (animations[num].Name.Equals(resource.Key.ToString(), StringComparison.Ordinal))
				{
					animations.RemoveAt(num);
					break;
				}
			}
		}
		IEnumerable<DataItemBinding> enumerable2 = from idAndBinding in xamlElement.BoundProperties()
			where entangledProperties.Contains(idAndBinding.Property.Name)
			select idAndBinding;
		if (enumerable2.Any())
		{
			foreach (DataItemBinding item3 in enumerable2)
			{
				Type propertyType = newControlType.GetProperty(item3.Property.Name).PropertyType;
				allEntangledDataItems[item3.DataItem] = propertyType;
			}
			return;
		}
		xamlElement.ReplaceWithType(newControlType, entangledProperties.First());
	}

	private static void ChangeTypeOfAllDataItems(Dictionary<DataItem, Type> allEntangledDataItems)
	{
		foreach (KeyValuePair<DataItem, Type> allEntangledDataItem in allEntangledDataItems)
		{
			DataItem key = allEntangledDataItem.Key;
			IDataType dataType = BuiltinDataType.FromType(allEntangledDataItem.Value);
			if (dataType != null)
			{
				key.AdaptToDiagramType = false;
				key.DataType = dataType;
			}
		}
	}

	public static bool TypeInheritsFromAnyGenericDefinition(Type type, params Type[] genericTypeDefinitions)
	{
		Type type2 = type;
		while ((object)type2 != null)
		{
			if (type2.IsGenericType)
			{
				Type genericTypeDefinition = type2.GetGenericTypeDefinition();
				for (int i = 0; i < genericTypeDefinitions.Length; i++)
				{
					if ((object)genericTypeDefinition == genericTypeDefinitions[i])
					{
						return true;
					}
				}
			}
			type2 = type2.BaseType;
		}
		return false;
	}

	public static void InitializeToggleButtonForSelection(IList<FrameworkElement> selectedElements, GetBooleanFromFrameworkElement function, ToggleButton checkBox)
	{
		bool flag = function(selectedElements[0]);
		foreach (FrameworkElement selectedElement in selectedElements)
		{
			if (flag != function(selectedElement))
			{
				checkBox.IsChecked = null;
				return;
			}
		}
		checkBox.IsChecked = flag;
	}
}
