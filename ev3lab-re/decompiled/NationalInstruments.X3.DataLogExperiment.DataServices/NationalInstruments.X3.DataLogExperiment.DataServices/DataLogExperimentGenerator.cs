using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DataLogExperimentGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/DataLogExperiment.xsd";

	public override void Generate(Element model, PropertyContext propertyContext)
	{
		if (model is DataLogExperiment)
		{
			VisitDataLogExperiment((DataLogExperiment)model);
		}
		XmlWriter.Flush();
	}

	private void VisitDataLogExperiment(DataLogExperiment dataLogExperiment)
	{
		XmlWriter.WriteStartElement("DataLogExperiment", "http://www.ni.com/DataLogExperiment.xsd");
		WriteDataLogExperimentDataService((DataLogExperimentDataService)dataLogExperiment.Children[0]);
		XmlWriter.WriteEndElement();
	}

	private void WriteDataLogExperimentDataService(DataLogExperimentDataService dataService)
	{
		XmlWriter.WriteStartElement("XAxisRange");
		XmlWriter.WriteAttributeString("Min", dataService.XAxisRange.Item1.ToString(CultureInfo.InvariantCulture));
		XmlWriter.WriteAttributeString("Max", dataService.XAxisRange.Item2.ToString(CultureInfo.InvariantCulture));
		XmlWriter.WriteEndElement();
		XmlWriter.WriteStartElement("XAxisUnits");
		XmlWriter.WriteString(dataService.XAxisUnits.ToString());
		XmlWriter.WriteEndElement();
		XmlWriter.WriteStartElement("Duration");
		XmlWriter.WriteString(dataService.Duration.ToString(CultureInfo.InvariantCulture));
		XmlWriter.WriteEndElement();
		XmlWriter.WriteStartElement("DurationUnits");
		XmlWriter.WriteString(dataService.DurationUnits.ToString());
		XmlWriter.WriteEndElement();
		XmlWriter.WriteStartElement("Rate");
		XmlWriter.WriteString(dataService.Rate.ToString(CultureInfo.InvariantCulture));
		XmlWriter.WriteEndElement();
		XmlWriter.WriteStartElement("RateMode");
		XmlWriter.WriteString(dataService.RateMode.ToString());
		XmlWriter.WriteEndElement();
		if (!string.IsNullOrEmpty(dataService.CalculatedDatasetFormula))
		{
			XmlWriter.WriteStartElement("DatasetCalculatorFormula");
			XmlWriter.WriteString(dataService.CalculatedDatasetFormula);
			XmlWriter.WriteEndElement();
		}
		XmlWriter.WriteStartElement("ShowEnabledZones");
		XmlWriter.WriteString(dataService.ShowEnabledZones.ToString(CultureInfo.InvariantCulture));
		XmlWriter.WriteEndElement();
		WriteAxisDictionary(dataService);
		WriteDataSetDictionary(dataService);
		WriteGraphChildDictionary(dataService);
		WriteConfigInfoList(dataService);
	}

	private void WriteConfigInfoList(DataLogExperimentDataService dataService)
	{
		if (dataService.ConfigurationManager.ConfigInfoList.Count <= 1)
		{
			return;
		}
		XmlWriter.WriteStartElement("PortConfigurations");
		foreach (DatalogExpPortConfigInfo configInfo in dataService.ConfigurationManager.ConfigInfoList)
		{
			if (configInfo.IsPortConfigured)
			{
				XmlWriter.WriteStartElement("PortConfiguration");
				if (configInfo.SelectedHardware != null)
				{
					XmlWriter.WriteAttributeString("SelectedHardware", configInfo.SelectedHardware.Name);
				}
				else
				{
					XmlWriter.WriteAttributeString("SelectedHardware", string.Empty);
				}
				if (configInfo.SelectedMode != null)
				{
					XmlWriter.WriteAttributeString("SelectedMode", configInfo.SelectedMode.Name);
				}
				else
				{
					XmlWriter.WriteAttributeString("SelectedMode", string.Empty);
				}
				XmlWriter.WriteAttributeString("SelectedPort", configInfo.SelectedPort);
				XmlWriter.WriteAttributeString("SelectedPlotColor", configInfo.SelectedPlotColor);
				XmlWriter.WriteAttributeString("IsPortConfigured", configInfo.IsPortConfigured.ToString(CultureInfo.InvariantCulture));
				XmlWriter.WriteEndElement();
			}
		}
		XmlWriter.WriteEndElement();
	}

	private void WriteAxisDictionary(DataLogExperimentDataService dataService)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (dataService.Axes.Count <= 0)
		{
			return;
		}
		XmlWriter.WriteStartElement("Axes");
		foreach (DatalogVerticalAxisModel axis in dataService.Axes)
		{
			XmlWriter.WriteStartElement("Axis");
			XmlWriter.WriteStartElement("ID");
			XmlWriter.WriteString(axis.ID);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Label");
			XmlWriter.WriteString(axis.Label);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Orientation");
			XmlWriter.WriteString(((object)axis.Orientation).ToString());
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Min");
			XmlWriter.WriteString(axis.Range.Item1.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Max");
			XmlWriter.WriteString(axis.Range.Item2.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("IsSelected");
			XmlWriter.WriteString(axis.IsSelected.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Port");
			XmlWriter.WriteString(axis.Port);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Name");
			XmlWriter.WriteString(axis.Name);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Mode");
			XmlWriter.WriteString(axis.Mode);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Units");
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < axis.Units.Count; i++)
			{
				if (i < axis.Units.Count - 1)
				{
					stringBuilder.Append(axis.Units[i] + ",");
				}
				else
				{
					stringBuilder.Append(axis.Units[i]);
				}
			}
			XmlWriter.WriteAttributeString("AvailableUnits", stringBuilder.ToString());
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Unit");
			XmlWriter.WriteString(axis.Unit);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Color");
			XmlWriter.WriteString(axis.Color);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("IsAutoScale");
			XmlWriter.WriteString(axis.IsAutoScale.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("IsCalculatedAxis");
			XmlWriter.WriteString(axis.IsCalculatedAxis.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("TriggerLock");
			XmlWriter.WriteString(axis.TriggerLock.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Trigger0");
			XmlWriter.WriteAttributeString("Value", axis.Trigger0Value.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Trigger1");
			XmlWriter.WriteAttributeString("Value", axis.Trigger1Value.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Zone0");
			XmlWriter.WriteAttributeString("IsEnabled", axis.IsZone0Enabled.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteAttributeString("VIName", axis.Zone0VIName);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Zone1");
			XmlWriter.WriteAttributeString("IsEnabled", axis.IsZone1Enabled.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteAttributeString("VIName", axis.Zone1VIName);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Zone2");
			XmlWriter.WriteAttributeString("IsEnabled", axis.IsZone2Enabled.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteAttributeString("VIName", axis.Zone2VIName);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteEndElement();
		}
		XmlWriter.WriteEndElement();
	}

	private void WriteDataSetDictionary(DataLogExperimentDataService dataService)
	{
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		if (dataService.DataSetDictionary.Count <= 0)
		{
			return;
		}
		XmlWriter.WriteStartElement("Datasets");
		foreach (DatalogDataSet item in dataService.DataSetDictionary)
		{
			if (item.Source == DataSetSource.CurveFit)
			{
				continue;
			}
			XmlWriter.WriteStartElement("Dataset");
			XmlWriter.WriteStartElement("ID");
			XmlWriter.WriteString(item.ID);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Units");
			XmlWriter.WriteAttributeString("SelectedUnit", item.SelectedUnit);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < item.Units.Count; i++)
			{
				if (i < item.Units.Count - 1)
				{
					stringBuilder.Append(item.Units[i] + ",");
				}
				else
				{
					stringBuilder.Append(item.Units[i]);
				}
			}
			XmlWriter.WriteAttributeString("AvailableUnits", stringBuilder.ToString());
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Name");
			XmlWriter.WriteString(item.Name);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Port");
			XmlWriter.WriteString(item.Port);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Sensor");
			XmlWriter.WriteString(item.Sensor);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("SensorMode");
			XmlWriter.WriteString(item.SensorMode.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("BaseColor");
			XmlWriter.WriteString(item.BaseColor);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Color");
			XmlWriter.WriteString(item.Color);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("IsColorManuallyConfigured");
			XmlWriter.WriteString(item.IsColorManuallyConfigured.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("PlotColorFadeStep");
			XmlWriter.WriteString(item.PlotColorFadeStep.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("PlotPointShape");
			XmlWriter.WriteString(item.PlotPointShape.ToString());
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("PlotVisibility");
			XmlWriter.WriteString(item.PlotVisibility.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("IsSelected");
			XmlWriter.WriteString(item.IsSelected.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("StartTime");
			XmlWriter.WriteString(item.StartTime);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Duration");
			XmlWriter.WriteString(item.Duration.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Rate");
			XmlWriter.WriteString(item.Rate.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Source");
			XmlWriter.WriteString(item.Source.ToString());
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("VerticalAxisID");
			XmlWriter.WriteString(item.VerticalAxisID);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("CurveFit");
			XmlWriter.WriteString(item.CurveFit.ToString());
			XmlWriter.WriteEndElement();
			if (item.Source == DataSetSource.Calculated || item.Source == DataSetSource.FormulaPrediction)
			{
				XmlWriter.WriteStartElement("Formula");
				XmlWriter.WriteString(item.Formula);
				XmlWriter.WriteEndElement();
			}
			if (item.Source == DataSetSource.Constant)
			{
				XmlWriter.WriteStartElement("ConstantValue");
				XmlWriter.WriteString(item.ConstantValue.ToString(CultureInfo.InvariantCulture));
				XmlWriter.WriteEndElement();
			}
			if (item.Source == DataSetSource.PencilPrediction)
			{
				XmlWriter.WriteStartElement("PencilPredictionIndex");
				XmlWriter.WriteString(item.PencilPredictionIndex.ToString(CultureInfo.InvariantCulture));
				XmlWriter.WriteEndElement();
			}
			if (item.DataPoints.Count > 0)
			{
				XmlWriter.WriteStartElement("DataPoints");
				foreach (Point dataPoint in item.DataPoints)
				{
					Point current2 = dataPoint;
					XmlWriter.WriteStartElement("Point");
					XmlWriter.WriteString(current2.X.ToString(CultureInfo.InvariantCulture) + ":" + current2.Y.ToString(CultureInfo.InvariantCulture));
					XmlWriter.WriteEndElement();
				}
				XmlWriter.WriteEndElement();
			}
			XmlWriter.WriteEndElement();
		}
		XmlWriter.WriteEndElement();
	}

	private void WriteGraphChildDictionary(DataLogExperimentDataService dataService)
	{
		if (dataService.GraphChildDictionary.Count <= 0)
		{
			return;
		}
		XmlWriter.WriteStartElement("GraphChildren");
		foreach (DatalogGraphChild item in dataService.GraphChildDictionary)
		{
			XmlWriter.WriteStartElement("GraphChild");
			XmlWriter.WriteStartElement("GraphChildType");
			XmlWriter.WriteString(item.GraphChildType.ToString());
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("ID");
			XmlWriter.WriteString(item.ID);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("IsWindowCollapsed");
			XmlWriter.WriteString(item.IsWindowCollapsed.ToString());
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Title");
			XmlWriter.WriteString(item.Title);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("WindowTopRelative");
			XmlWriter.WriteString(item.WindowTopRelative.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("WindowLeftRelative");
			XmlWriter.WriteString(item.WindowLeftRelative.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("WindowWidth");
			XmlWriter.WriteString(item.WindowWidth.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("WindowHeight");
			XmlWriter.WriteString(item.WindowHeight.ToString(CultureInfo.InvariantCulture));
			XmlWriter.WriteEndElement();
			switch (item.GraphChildType)
			{
			case DatalogGraphChildType.Annotation:
				XmlWriter.WriteStartElement("Text");
				XmlWriter.WriteString(((DatalogAnnotation)item).Text);
				XmlWriter.WriteEndElement();
				break;
			case DatalogGraphChildType.MultiPlotCursor:
				XmlWriter.WriteStartElement("RelativePosition");
				XmlWriter.WriteString(((DatalogMultiPlotCursor)item).RelativePosition.ToString(CultureInfo.InvariantCulture));
				XmlWriter.WriteEndElement();
				break;
			case DatalogGraphChildType.RangeCursor:
				XmlWriter.WriteStartElement("CursorMaximum");
				XmlWriter.WriteString(((DatalogRangeCursor)item).RelativeHorizontalRange.Item2.ToString(CultureInfo.InvariantCulture));
				XmlWriter.WriteEndElement();
				XmlWriter.WriteStartElement("CursorMinimum");
				XmlWriter.WriteString(((DatalogRangeCursor)item).RelativeHorizontalRange.Item1.ToString(CultureInfo.InvariantCulture));
				XmlWriter.WriteEndElement();
				WriteCurveFitDictionary((DatalogRangeCursor)item);
				break;
			}
			XmlWriter.WriteEndElement();
		}
		XmlWriter.WriteEndElement();
	}

	private void WriteCurveFitDictionary(DatalogRangeCursor rangeCursor)
	{
		if (rangeCursor.CurveFits.Count <= 0)
		{
			return;
		}
		XmlWriter.WriteStartElement("CurveFits");
		foreach (KeyValuePair<string, DatalogCurveFit> curveFit in rangeCursor.CurveFits)
		{
			XmlWriter.WriteStartElement("CurveFit");
			XmlWriter.WriteStartElement("Key");
			XmlWriter.WriteString(curveFit.Key);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Value");
			XmlWriter.WriteString(curveFit.Value.ToString());
			XmlWriter.WriteEndElement();
			XmlWriter.WriteEndElement();
		}
		XmlWriter.WriteEndElement();
	}
}
