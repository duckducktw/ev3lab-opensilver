using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class PlotLegendVisibilityPropertyValueEntry : PropertyInfoAndModelValueEntry
{
	private sealed class PlotLegendVisibilityDataModel : PropertyIdentifierDataModel
	{
		private class PlotLegendVisibilityDataModelCreator : PropertyIdentifierDataModelCreator
		{
			protected override PropertyIdentifierDataModel ConstructDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, bool startTransaction)
			{
				GraphModelElement graphModelElement = models.OfType<GraphModelElement>().FirstOrDefault();
				List<XamlElement> list = new List<XamlElement>();
				if (graphModelElement != null)
				{
					VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(graphModelElement);
					FrontPanel frontPanel = virtualInstrument.FrontPanel;
					foreach (Element item in frontPanel.GetDescendantsBreadthFirst(null))
					{
						if (item is XamlElement xamlElement && xamlElement.GetPropertyExpression(new PropertyIdentifier("ItemsSource")) is MarkupExtensionExpression { Expression: var expression } && (string)expression.Properties["ElementName"] == graphModelElement.XamlName)
						{
							list.Add(xamlElement);
						}
					}
				}
				return new PlotLegendVisibilityDataModel(list);
			}

			protected override Type IdentifyPropertyTypeOnAllModels(IEnumerable<XamlElement> models, PropertyIdentifier property)
			{
				return typeof(Visibility);
			}
		}

		private static readonly PropertyIdentifierDataModelCreator _creator = new PlotLegendVisibilityDataModelCreator();

		public PlotLegendVisibilityDataModel(IEnumerable<XamlElement> models)
			: base(models, VisibilityPropIdentifier, typeof(Visibility), "Plot Legend")
		{
		}

		protected override object GetValueOnOneElement(XamlElement model)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (model != null)
			{
				return (object)(Visibility)model.GetValueProperty(VisibilityPropIdentifier);
			}
			return (object)(Visibility)0;
		}

		protected override void SetValueOnOneElement(XamlElement model, object value)
		{
			model?.SetValueProperty(VisibilityPropIdentifier, value);
		}

		public new static PropertyIdentifierDataModelCreator GetCreator()
		{
			return _creator;
		}
	}

	private const string DisplayName = "Plot Legend";

	public static readonly PropertyIdentifier VisibilityPropIdentifier = new PropertyIdentifier("Visibility");

	public PlotLegendVisibilityPropertyValueEntry()
		: base(VisibilityPropIdentifier, "Plot Legend", typeof(Visibility))
	{
		ModelCreator = PlotLegendVisibilityDataModel.GetCreator();
	}
}
