using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class NumericShowArrowsPropertyInfoAndModelValueEntry : PropertyInfoAndModelValueEntry
{
	private sealed class NumericShowArrowsDataModel : PropertyIdentifierDataModel
	{
		private class NumericShowArrowsDataModelCreator : PropertyIdentifierDataModelCreator
		{
			protected override PropertyIdentifierDataModel ConstructDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, bool startTransaction)
			{
				return new NumericShowArrowsDataModel(models);
			}
		}

		private static readonly PropertyIdentifierDataModelCreator _creator = new NumericShowArrowsDataModelCreator();

		public NumericShowArrowsDataModel(IEnumerable<XamlElement> models)
			: base(models, InteractionModeIdentifier, typeof(NumericTextBoxInteractionModes), "Buttons")
		{
		}

		protected override object GetValueOnOneElement(XamlElement model)
		{
			if (model != null)
			{
				NumericTextBoxInteractionModes numericTextBoxInteractionModes = (NumericTextBoxInteractionModes)model.GetValueProperty(InteractionModeIdentifier);
				if ((numericTextBoxInteractionModes & NumericTextBoxInteractionModes.ButtonClicks) == NumericTextBoxInteractionModes.ButtonClicks)
				{
					return true;
				}
			}
			return false;
		}

		protected override void SetValueOnOneElement(XamlElement model, object value)
		{
			if (model != null)
			{
				NumericTextBoxInteractionModes numericTextBoxInteractionModes = (NumericTextBoxInteractionModes)model.GetValueProperty(InteractionModeIdentifier);
				model.SetValueProperty(value: (!(bool)value) ? (numericTextBoxInteractionModes & ~NumericTextBoxInteractionModes.ButtonClicks) : (numericTextBoxInteractionModes | NumericTextBoxInteractionModes.ButtonClicks), identifier: InteractionModeIdentifier);
			}
		}

		public new static PropertyIdentifierDataModelCreator GetCreator()
		{
			return _creator;
		}
	}

	private const string DisplayName = "Buttons";

	public static readonly PropertyIdentifier InteractionModeIdentifier = new PropertyIdentifier("InteractionMode");

	public NumericShowArrowsPropertyInfoAndModelValueEntry()
		: base(InteractionModeIdentifier, "Buttons", typeof(NumericTextBoxInteractionModes))
	{
		ModelCreator = NumericShowArrowsDataModel.GetCreator();
	}
}
