using System;
using NationalInstruments.Controls.Data;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.IntensityGraph")]
public class IntensityGraphModelElement : FrontPanelModelElement, IProvidePropertyBindingBehavior
{
	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _colorScaleMarkersPropIdentifier = new PropertyIdentifier("Markers");

	private static PropertyIdentifier _rangePropertyIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _highColorPropIdentifier = new PropertyIdentifier("HighColor");

	private static PropertyIdentifier _lowColorPropIdentifier = new PropertyIdentifier("LowColor");

	private static PropertyIdentifier _valuePropIdentifier = new PropertyIdentifier("Value");

	private static PropertyIdentifier _colorPropIdentifier = new PropertyIdentifier("Color");

	private static PropertyIdentifier _colorDataScalePropIdentifier = new PropertyIdentifier("ColorDataScale");

	public override bool ShowDefaultBindingEditor => false;

	public IPropertyTypeModerator CreateModerator()
	{
		return new IntensityGraphPropertyTypeModerator();
	}

	public Type GetControlTypeInCategory(PropertyIdentifier propertyName, IDataType propertyType)
	{
		return ReflectedType;
	}

	public override void SetPropertyValue(PropertyEntry prop, object val)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		if (prop.PropertyName == "ColorDataScale")
		{
			XamlElementFactory exportedValue = Host.GetExportedValue<XamlElementFactory>();
			ColorScaleModelElement colorScaleModelElement = GetReferenceProperty(_colorDataScalePropIdentifier, createIfNotExists: true) as ColorScaleModelElement;
			ColorScaleModelElement colorScaleModelElement2 = exportedValue.CreateModelElement(val) as ColorScaleModelElement;
			ColorDataScale colorDataScale = val as ColorDataScale;
			ListModelElement listModelElement = colorScaleModelElement2.GetReferenceProperty(_colorScaleMarkersPropIdentifier, createIfNotExists: true) as ListModelElement;
			colorScaleModelElement2.SetValueProperty(_highColorPropIdentifier, colorDataScale.HighColor);
			colorScaleModelElement2.SetValueProperty(_lowColorPropIdentifier, colorDataScale.LowColor);
			colorScaleModelElement2.SetValueProperty(_rangePropertyIdentifier, colorDataScale.Range);
			colorScaleModelElement2.SetValueProperty(_adjusterPropIdentifier, colorDataScale.Adjuster);
			ListModelElement listModelElement2 = colorScaleModelElement.GetReferenceProperty(_colorScaleMarkersPropIdentifier, createIfNotExists: true) as ListModelElement;
			double num = (double)colorScaleModelElement.SelectedMarker.GetValueProperty(_valuePropIdentifier);
			int num2 = 0;
			for (int i = 0; i < listModelElement2.Count; i++)
			{
				if (num == (double)listModelElement2[i].GetValueProperty(_valuePropIdentifier))
				{
					num2 = i;
					break;
				}
			}
			for (int j = 0; j < listModelElement.Count; j++)
			{
				listModelElement[j].SetValueProperty(_valuePropIdentifier, colorDataScale.Markers[j].Value);
				listModelElement[j].SetValueProperty(_colorPropIdentifier, colorDataScale.Markers[j].Color);
				if (j == num2)
				{
					colorScaleModelElement2.SelectedMarker = listModelElement[j];
				}
			}
			SetValueProperty(_colorDataScalePropIdentifier, colorScaleModelElement2);
		}
		else
		{
			base.SetPropertyValue(prop, val);
		}
	}
}
