using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class NumericShowRadixPropertyInfoAndModelValueEntry : PropertyInfoAndModelValueEntry
{
	public sealed class NumericShowRadixDataModel : PropertyIdentifierDataModel
	{
		private class NumericShowRadixDataModelCreator : PropertyIdentifierDataModelCreator
		{
			protected override PropertyIdentifierDataModel ConstructDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, bool startTransaction)
			{
				return new NumericShowRadixDataModel(models);
			}

			protected override Type IdentifyPropertyTypeOnAllModels(IEnumerable<XamlElement> models, PropertyIdentifier property)
			{
				Type result = typeof(Visibility);
				foreach (XamlElement model in models)
				{
					if (!NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(model.ReflectedType, typeof(NumericTextBase<, >)))
					{
						result = null;
						break;
					}
				}
				return result;
			}
		}

		private static readonly PropertyIdentifierDataModelCreator _creator = new NumericShowRadixDataModelCreator();

		public bool IsRadixEnabled
		{
			get
			{
				foreach (XamlElement model in Models)
				{
					Type reflectedType = model.ReflectedType;
					if (IsIntegerNumeric(reflectedType) || IsRadixNumeric(reflectedType))
					{
						return true;
					}
				}
				return false;
			}
		}

		private NumericShowRadixDataModel(IEnumerable<XamlElement> models)
			: base(models, RadixVisiblePropertyIdentifier, typeof(Visibility), "Radix")
		{
		}

		protected override object GetValueOnOneElement(XamlElement model)
		{
			if (model != null)
			{
				if (NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(model.ReflectedType, typeof(RadixNumericTextBox<>)))
				{
					return model.GetValueProperty(RadixVisiblePropertyIdentifier);
				}
				return (object)(Visibility)1;
			}
			return (object)(Visibility)1;
		}

		private bool IsRadixNumeric(Type controlType)
		{
			return NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(controlType, typeof(RadixNumericTextBox<>));
		}

		private bool IsIntegerNumeric(Type controlType)
		{
			if ((object)typeof(DoubleNumericTextBox) != controlType)
			{
				return (object)typeof(SingleNumericTextBox) != controlType;
			}
			return false;
		}

		protected override void SetValueOnOneElement(XamlElement model, object value)
		{
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Expected Obj, but got Unknown
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			if (model == null)
			{
				return;
			}
			Type reflectedType = model.ReflectedType;
			if (IsRadixNumeric(reflectedType))
			{
				model.SetValueProperty(RadixVisiblePropertyIdentifier, value);
			}
			else
			{
				if (!IsIntegerNumeric(reflectedType))
				{
					return;
				}
				Type newControlType;
				if ((object)typeof(Int64NumericTextBox) == reflectedType)
				{
					newControlType = typeof(Int64RadixNumericTextBox);
				}
				else if ((object)typeof(Int32NumericTextBox) == reflectedType)
				{
					newControlType = typeof(Int32RadixNumericTextBox);
				}
				else if ((object)typeof(Int16NumericTextBox) == reflectedType)
				{
					newControlType = typeof(Int16RadixNumericTextBox);
				}
				else if ((object)typeof(Int8NumericTextBox) == reflectedType)
				{
					newControlType = typeof(Int8RadixNumericTextBox);
				}
				else if ((object)typeof(UInt64NumericTextBox) == reflectedType)
				{
					newControlType = typeof(UInt64RadixNumericTextBox);
				}
				else if ((object)typeof(UInt32NumericTextBox) == reflectedType)
				{
					newControlType = typeof(UInt32RadixNumericTextBox);
				}
				else if ((object)typeof(UInt16NumericTextBox) == reflectedType)
				{
					newControlType = typeof(UInt16RadixNumericTextBox);
				}
				else
				{
					newControlType = (((object)typeof(UInt8NumericTextBox) != reflectedType) ? typeof(Int32RadixNumericTextBox) : typeof(UInt8RadixNumericTextBox));
				}
				string xamlName = model.XamlName;
				FrontPanel firstAncestorOfType = model.GetFirstAncestorOfType<FrontPanel>();
				SelectionTool tool = SelectionTool.GetSelectionTool((DependencyObject)(Control)model.ProxiedObject);
				if (NumericRibbonHelpers.IsInsideArray(model, out var owner))
				{
					owner.ReplaceElementWithType(newControlType);
				}
				else
				{
					model.ReplaceWithType(newControlType, "Value");
				}
				if (firstAncestorOfType != null && tool != null)
				{
					XamlElement newControlModel = firstAncestorOfType.FindName(xamlName);
					((DependencyObject)(Control)model.ProxiedObject).Dispatcher.BeginInvoke((Action)(() =>
					{
						tool.SelectItem((Element)newControlModel, false);
					}));
				}
			}
		}

		internal new static PropertyIdentifierDataModelCreator GetCreator()
		{
			return _creator;
		}
	}

	private const string DisplayName = "Radix";

	public static readonly PropertyIdentifier RadixVisiblePropertyIdentifier = new PropertyIdentifier("RadixVisibility");

	public NumericShowRadixPropertyInfoAndModelValueEntry()
		: base(RadixVisiblePropertyIdentifier, "Radix", typeof(Visibility))
	{
		ModelCreator = NumericShowRadixDataModel.GetCreator();
	}
}
