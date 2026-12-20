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

public class GraphToolPaletteVisibilityPropertyValueEntry : PropertyInfoAndModelValueEntry
{
	private sealed class GraphToolPaletteVisibilityDataModel : PropertyIdentifierDataModel
	{
		private class GraphToolPaletteVisibilityDataModelCreator : PropertyIdentifierDataModelCreator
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
						if (item is XamlElement xamlElement && xamlElement.GetPropertyExpression(new PropertyIdentifier("Graph")) is MarkupExtensionExpression { Expression: var expression } && (string)expression.Properties["ElementName"] == graphModelElement.XamlName)
						{
							list.Add(xamlElement);
						}
					}
				}
				return new GraphToolPaletteVisibilityDataModel(list);
			}
		}

		private static readonly PropertyIdentifierDataModelCreator _creator = new GraphToolPaletteVisibilityDataModelCreator();

		public GraphToolPaletteVisibilityDataModel(IEnumerable<XamlElement> models)
			: base(models, VisibilityPropIdentifier, typeof(Visibility), "Graph Tools")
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

	private const string DisplayName = "Graph Tools";

	public static readonly PropertyIdentifier VisibilityPropIdentifier = new PropertyIdentifier("Visibility");

	public GraphToolPaletteVisibilityPropertyValueEntry()
		: base(VisibilityPropIdentifier, "Graph Tools", typeof(Visibility))
	{
		ModelCreator = GraphToolPaletteVisibilityDataModel.GetCreator();
	}
}
