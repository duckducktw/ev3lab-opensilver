using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Modeling.Persistence;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

[Export(typeof(IModelParser))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://www.ni.com/DataLogExperiment.xsd")]
public class DataLogExperimentParser : XmlModelParser
{
	private int _mutationPencilPredictionIndex;

	private Dictionary<string, DatalogVerticalAxisModel> _tempAxes = new Dictionary<string, DatalogVerticalAxisModel>();

	private Dictionary<string, string> _mutateAxisIDMap = new Dictionary<string, string>();

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IProjectImportDependencyRedirector ProjectImportDependencyRedirector { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName.Equals("DataLogExperiment"))
		{
			Result.RootElement = ParseDataLogExperiment();
			return true;
		}
		return false;
	}

	private Element ParseDataLogExperiment()
	{
		DataLogExperiment dataLogExperiment = Host.CreateInstance<DataLogExperiment>();
		DataLogExperimentDataService dataLogExperimentDataService = (DataLogExperimentDataService)dataLogExperiment.Children[0];
		dataLogExperimentDataService.ImportExperimentMode = true;
		do
		{
			switch (XmlReader.LocalName)
			{
			case "XAxisRange":
			{
				if (X3Serialization.TryParseDouble(XmlReader.GetAttribute("Min"), out var result5) && X3Serialization.TryParseDouble(XmlReader.GetAttribute("Max"), out var result6))
				{
					dataLogExperimentDataService.XAxisRange = new Tuple<double, double>(result5, result6);
				}
				XmlReader.Read();
				break;
			}
			case "XAxisUnits":
			{
				string value2 = XmlReader.ReadElementContentAsString();
				if (Enum.TryParse<DatalogDurationUnit>(value2, out var result3))
				{
					dataLogExperimentDataService.XAxisUnits = result3;
				}
				break;
			}
			case "Duration":
				dataLogExperimentDataService.Duration = XmlReader.ReadElementContentAsDouble();
				break;
			case "DurationUnits":
			{
				string value3 = XmlReader.ReadElementContentAsString();
				if (Enum.TryParse<DatalogDurationUnit>(value3, out var result4))
				{
					dataLogExperimentDataService.DurationUnits = result4;
				}
				break;
			}
			case "Rate":
				dataLogExperimentDataService.Rate = XmlReader.ReadElementContentAsDouble();
				break;
			case "RateMode":
			{
				string value = XmlReader.ReadElementContentAsString();
				if (Enum.TryParse<DatalogRateMode>(value, out var result2))
				{
					dataLogExperimentDataService.RateMode = result2;
				}
				break;
			}
			case "DatasetCalculatorFormula":
				dataLogExperimentDataService.CalculatedDatasetFormula = XmlReader.ReadElementContentAsString();
				break;
			case "ShowEnabledZones":
			{
				if (bool.TryParse(XmlReader.ReadElementContentAsString(), out var result))
				{
					dataLogExperimentDataService.ShowEnabledZones = result;
				}
				break;
			}
			case "PortConfigurations":
				ParseConfigInfoList(dataLogExperimentDataService);
				break;
			case "Axes":
				ParseAxisDictionary(dataLogExperimentDataService);
				break;
			case "Datasets":
				ParseDataSetDictionary(dataLogExperimentDataService);
				break;
			case "GraphChildren":
				ParseGraphChildDictionary(dataLogExperimentDataService);
				break;
			default:
				XmlReader.Read();
				break;
			}
		}
		while (XmlReader.NodeType != XmlNodeType.EndElement);
		foreach (KeyValuePair<string, DatalogVerticalAxisModel> tempAxis in _tempAxes)
		{
			Mutation_AddAxisModeAndBlockDefinition(dataLogExperimentDataService, tempAxis.Value);
			dataLogExperimentDataService.AddVerticalAxis(tempAxis.Value);
		}
		foreach (DatalogDataSet item in dataLogExperimentDataService.DataSetDictionary)
		{
			if (_mutateAxisIDMap.ContainsKey(item.VerticalAxisID))
			{
				string verticalAxisID = item.VerticalAxisID;
				item.VerticalAxisID = _mutateAxisIDMap[item.VerticalAxisID];
				item.Unit = _tempAxes[verticalAxisID].BlockDefinition.HardwareModeInfo.Unit;
				item.Units = _tempAxes[verticalAxisID].BlockDefinition.PolyGroup.Hardware.Units;
			}
		}
		_tempAxes.Clear();
		dataLogExperimentDataService.ImportExperimentMode = false;
		dataLogExperimentDataService.UpdateIsDatasetCalculationFormulaValid(dataLogExperimentDataService.CalculatedDatasetName, dataLogExperimentDataService.CalculatedDatasetFormula);
		dataLogExperimentDataService.RefreshIsExperimentConfigured();
		return dataLogExperiment;
	}

	private void ParseConfigInfoList(DataLogExperimentDataService dataService)
	{
		XmlReader.Read();
		while (XmlReader.LocalName == "PortConfiguration")
		{
			ParseConfigInfo(dataService);
			XmlReader.Read();
		}
		XmlReader.Read();
	}

	private void ParseConfigInfo(DataLogExperimentDataService dataService)
	{
		DatalogExpPortConfigInfo datalogExpPortConfigInfo = dataService.ConfigurationManager.ConfigInfoList[dataService.ConfigurationManager.ConfigInfoList.Count - 1];
		string selectedHardware = XmlReader.GetAttribute("SelectedHardware");
		ModeSelectorCategory modeSelectorCategory = ListHelper.Find(dataService.RootCategory.Categories, (ModeSelectorCategory hardware) => hardware.Name == selectedHardware);
		if (modeSelectorCategory != null)
		{
			dataService.ConfigurationManager.ModifyConfiguration(datalogExpPortConfigInfo, "SelectedHardware", modeSelectorCategory);
			string selectedMode = XmlReader.GetAttribute("SelectedMode");
			ModeSelectorBlock modeSelectorBlock = datalogExpPortConfigInfo.SelectedHardware.AllBlocks.Where((ModeSelectorBlock mode) => mode.Name == selectedMode).FirstOrDefault();
			dataService.ConfigurationManager.ModifyConfiguration(datalogExpPortConfigInfo, "SelectedMode", modeSelectorBlock);
			string diagramIconPath = modeSelectorBlock.BlockDefinition.PolyGroup.GetDiagramIconPath();
			dataService.ConfigurationManager.ModifyConfiguration(datalogExpPortConfigInfo, "SelectedHardwareIconPath", diagramIconPath);
			string value = Mutation_AddLayerToPort(XmlReader.GetAttribute("SelectedPort"));
			dataService.ConfigurationManager.ModifyConfiguration(datalogExpPortConfigInfo, "SelectedPort", value);
			string attribute = XmlReader.GetAttribute("SelectedPlotColor");
			dataService.ConfigurationManager.ModifyConfiguration(datalogExpPortConfigInfo, "SelectedPlotColor", attribute);
			dataService.ConfigurationManager.ModifyConfiguration(datalogExpPortConfigInfo, "IsPortConfigured", true);
		}
	}

	private void ParseAxisDictionary(DataLogExperimentDataService dataService)
	{
		XmlReader.Read();
		while (XmlReader.LocalName == "Axis")
		{
			DatalogVerticalAxisModel datalogVerticalAxisModel = ParseAxis(dataService);
			_tempAxes.Add(datalogVerticalAxisModel.ID, datalogVerticalAxisModel);
		}
		XmlReader.Read();
	}

	private string ParseZoneNameAndCreateDependency(DataLogExperimentDataService dataService)
	{
		string attribute = XmlReader.GetAttribute("VIName");
		attribute = ProjectImportDependencyRedirector.GetRedirectedDependency(attribute);
		if (!string.IsNullOrEmpty(attribute))
		{
			dataService.Children.Add(new VIDependency
			{
				Name = new QualifiedName(attribute)
			});
		}
		return attribute;
	}

	private DatalogVerticalAxisModel ParseAxis(DataLogExperimentDataService dataService)
	{
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		DatalogVerticalAxisModel axis = Host.CreateInstance<DatalogVerticalAxisModel>();
		double num = double.NaN;
		double num2 = double.NaN;
		do
		{
			switch (XmlReader.LocalName)
			{
			case "ID":
				axis.ID = XmlReader.ReadElementContentAsString();
				break;
			case "Label":
				axis.Label = XmlReader.ReadElementContentAsString();
				break;
			case "Orientation":
			{
				if (Enum.TryParse<Orientation>(XmlReader.ReadElementContentAsString(), out Orientation result8))
				{
					axis.Orientation = result8;
				}
				break;
			}
			case "Min":
				num = XmlReader.ReadElementContentAsDouble();
				axis.FitToScaleMin = num;
				break;
			case "Max":
				num2 = XmlReader.ReadElementContentAsDouble();
				axis.FitToScaleMax = num2;
				break;
			case "IsSelected":
			{
				if (bool.TryParse(XmlReader.ReadElementContentAsString(), out var result3))
				{
					axis.IsSelected = result3;
				}
				break;
			}
			case "Port":
				axis.Port = Mutation_AddLayerToPort(XmlReader.ReadElementContentAsString());
				break;
			case "Name":
			{
				axis.Name = XmlReader.ReadElementContentAsString();
				ModeSelectorCategory modeSelectorCategory = ListHelper.Find(dataService.RootCategory.Categories, (ModeSelectorCategory hardware) => hardware.Name == axis.Name);
				if (modeSelectorCategory != null)
				{
					axis.HardwareIconPath = modeSelectorCategory.PolyGroup.GetDiagramIconPath();
				}
				else
				{
					axis.IsCalculatedAxis = true;
				}
				break;
			}
			case "Mode":
				axis.Mode = XmlReader.ReadElementContentAsString();
				break;
			case "Unit":
				axis.Unit = XmlReader.ReadElementContentAsString();
				break;
			case "Units":
			{
				string attribute = XmlReader.GetAttribute("AvailableUnits");
				string[] array = attribute.Split(new char[1] { ',' });
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (!string.IsNullOrEmpty(text))
					{
						axis.Units.Add(text);
					}
				}
				XmlReader.Read();
				break;
			}
			case "Color":
				axis.Color = XmlReader.ReadElementContentAsString();
				break;
			case "IsAutoScale":
			{
				if (bool.TryParse(XmlReader.ReadElementContentAsString(), out var result10))
				{
					axis.IsAutoScale = result10;
				}
				break;
			}
			case "IsCalculatedAxis":
			{
				if (bool.TryParse(XmlReader.ReadElementContentAsString(), out var result9))
				{
					axis.IsCalculatedAxis = result9;
				}
				break;
			}
			case "TriggerLock":
			{
				if (bool.TryParse(XmlReader.ReadElementContentAsString(), out var result7))
				{
					axis.TriggerLock = result7;
				}
				break;
			}
			case "Trigger0":
			{
				if (X3Serialization.TryParseDouble(XmlReader.GetAttribute("Value"), out var result6))
				{
					axis.Trigger0Value = result6;
				}
				XmlReader.Read();
				break;
			}
			case "Trigger1":
			{
				if (X3Serialization.TryParseDouble(XmlReader.GetAttribute("Value"), out var result5))
				{
					axis.Trigger1Value = result5;
				}
				XmlReader.Read();
				break;
			}
			case "Zone0":
			{
				if (bool.TryParse(XmlReader.GetAttribute("IsEnabled"), out var result4))
				{
					axis.IsZone0Enabled = result4;
				}
				axis.Zone0VIName = ParseZoneNameAndCreateDependency(dataService);
				XmlReader.Read();
				break;
			}
			case "Zone1":
			{
				if (bool.TryParse(XmlReader.GetAttribute("IsEnabled"), out var result2))
				{
					axis.IsZone1Enabled = result2;
				}
				axis.Zone1VIName = ParseZoneNameAndCreateDependency(dataService);
				XmlReader.Read();
				break;
			}
			case "Zone2":
			{
				if (bool.TryParse(XmlReader.GetAttribute("IsEnabled"), out var result))
				{
					axis.IsZone2Enabled = result;
				}
				axis.Zone2VIName = ParseZoneNameAndCreateDependency(dataService);
				XmlReader.Read();
				break;
			}
			default:
				XmlReader.Read();
				break;
			}
		}
		while (XmlReader.NodeType != XmlNodeType.EndElement);
		XmlReader.Read();
		if (!double.IsNaN(num) && !double.IsNaN(num2))
		{
			axis.Range = new Tuple<double, double>(num, num2);
		}
		else
		{
			axis.Range = new Tuple<double, double>(0.0, 10.0);
		}
		return axis;
	}

	private void Mutation_AddAxisModeAndBlockDefinition(DataLogExperimentDataService dataService, DatalogVerticalAxisModel axis)
	{
		if (string.IsNullOrEmpty(axis.Name))
		{
			return;
		}
		ModeSelectorCategory modeSelectorCategory = ListHelper.Find(dataService.RootCategory.Categories, (ModeSelectorCategory hardware) => hardware.Name == axis.Name);
		if (modeSelectorCategory != null)
		{
			if (string.IsNullOrEmpty(axis.Mode))
			{
				bool flag = false;
				foreach (DatalogExpPortConfigInfo configuredEntry in dataService.ConfigurationManager.ConfiguredEntries)
				{
					if (configuredEntry.SelectedHardware.Name == axis.Name && configuredEntry.SelectedPort == axis.Port)
					{
						axis.Mode = configuredEntry.SelectedMode.BlockDefinition.Mode;
						axis.BlockDefinition = configuredEntry.SelectedMode.BlockDefinition;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					foreach (ModeSelectorBlock allBlock in modeSelectorCategory.AllBlocks)
					{
						if (allBlock.BlockDefinition.HardwareModeInfo.RangeMin == axis.FitToScaleMin && allBlock.BlockDefinition.HardwareModeInfo.RangeMax == axis.FitToScaleMax)
						{
							axis.Mode = allBlock.BlockDefinition.Mode;
							axis.BlockDefinition = allBlock.BlockDefinition;
							break;
						}
					}
				}
				if (axis.Mode == null)
				{
					if (!modeSelectorCategory.AllBlocks.Any())
					{
						axis.Mode = string.Empty;
						axis.BlockDefinition = null;
						return;
					}
					axis.Mode = modeSelectorCategory.AllBlocks.First().BlockDefinition.Mode;
					axis.BlockDefinition = modeSelectorCategory.AllBlocks.First().BlockDefinition;
				}
			}
			if (axis.BlockDefinition == null)
			{
				ModeSelectorBlock modeSelectorBlock = modeSelectorCategory.AllBlocks.Where((ModeSelectorBlock b) => b.BlockDefinition.Mode == axis.Mode).FirstOrDefault();
				if (modeSelectorBlock != null)
				{
					axis.BlockDefinition = modeSelectorBlock.BlockDefinition;
				}
			}
			string[] array = axis.ID.Split(new char[1] { '_' });
			string text = string.Empty;
			if (array.Length == 2)
			{
				text = "_" + array[1];
			}
			string text2 = axis.BlockDefinition.PolyGroupName + ":" + axis.BlockDefinition.Mode + ":" + PortClaimerModel.GetPorts(axis.Port) + text;
			if (!_mutateAxisIDMap.ContainsKey(axis.ID))
			{
				_mutateAxisIDMap.Add(axis.ID, text2);
			}
			axis.ID = text2;
			string text3 = axis.BlockDefinition.ShortDisplayName.Replace(" ", string.Empty);
			bool usingBlockShortDisplayName = true;
			if (text3.Contains("MISSING"))
			{
				text3 = axis.BlockDefinition.DisplayName.Replace(" ", string.Empty);
				usingBlockShortDisplayName = false;
			}
			axis.Label = axis.BlockDefinition.PolyGroup.DisplayNamePrefix + ":" + text3 + ":" + PortClaimerModel.GetPorts(axis.Port) + text;
			axis.UsingBlockShortDisplayName = usingBlockShortDisplayName;
			axis.ToolTipDisplayName = axis.Label;
			axis.Unit = axis.BlockDefinition.HardwareModeInfo.Unit;
			axis.Units = axis.BlockDefinition.PolyGroup.Hardware.Units;
		}
		else
		{
			axis.Mode = string.Empty;
			axis.BlockDefinition = null;
		}
	}

	private void ParseDataSetDictionary(DataLogExperimentDataService dataService)
	{
		XmlReader.Read();
		while (XmlReader.LocalName == "Dataset")
		{
			DatalogDataSet dataSet = ParseDataSet(dataService);
			dataService.AddDataSet(dataSet);
		}
		XmlReader.Read();
	}

	private DatalogDataSet ParseDataSet(DataLogExperimentDataService dataService)
	{
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		DatalogDataSet dataset = new DatalogDataSet();
		bool flag = false;
		do
		{
			switch (XmlReader.LocalName)
			{
			case "ID":
				dataset.ID = XmlReader.ReadElementContentAsString();
				break;
			case "HardwareIconPath":
				dataset.HardwareIconPath = XmlReader.ReadElementContentAsString();
				break;
			case "Units":
			{
				dataset.SelectedUnit = XmlReader.GetAttribute("SelectedUnit");
				dataset.Unit = dataset.SelectedUnit;
				string attribute = XmlReader.GetAttribute("AvailableUnits");
				string[] array = attribute.Split(new char[1] { ',' });
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (!string.IsNullOrEmpty(text))
					{
						dataset.Units.Add(text);
					}
				}
				XmlReader.Read();
				break;
			}
			case "Name":
				dataset.Name = XmlReader.ReadElementContentAsString();
				break;
			case "Port":
				dataset.Port = Mutation_AddLayerToPort(XmlReader.ReadElementContentAsString());
				break;
			case "Sensor":
			{
				dataset.Sensor = XmlReader.ReadElementContentAsString();
				ModeSelectorCategory modeSelectorCategory = ListHelper.Find(dataService.RootCategory.Categories, (ModeSelectorCategory hardware) => hardware.Name == dataset.Sensor);
				if (modeSelectorCategory != null)
				{
					dataset.HardwareIconPath = modeSelectorCategory.PolyGroup.GetDiagramIconPath();
				}
				break;
			}
			case "SensorMode":
				dataset.SensorMode = (byte)XmlReader.ReadElementContentAsInt();
				break;
			case "BaseColor":
				dataset.BaseColor = XmlReader.ReadElementContentAsString();
				break;
			case "Color":
				dataset.Color = XmlReader.ReadElementContentAsString();
				break;
			case "IsColorManuallyConfigured":
			{
				if (bool.TryParse(XmlReader.ReadElementContentAsString(), out var result6))
				{
					dataset.IsColorManuallyConfigured = result6;
				}
				break;
			}
			case "PlotColorFadeStep":
				dataset.PlotColorFadeStep = XmlReader.ReadElementContentAsInt();
				flag = true;
				break;
			case "PlotPointShape":
			{
				if (Enum.TryParse<DatalogPointShape>(XmlReader.ReadElementContentAsString(), out var result5))
				{
					dataset.PlotPointShape = result5;
				}
				break;
			}
			case "PlotVisibility":
			{
				if (bool.TryParse(XmlReader.ReadElementContentAsString(), out var result4))
				{
					dataset.PlotVisibility = result4;
				}
				break;
			}
			case "IsSelected":
			{
				if (bool.TryParse(XmlReader.ReadElementContentAsString(), out var result3))
				{
					dataset.IsSelected = result3;
				}
				break;
			}
			case "StartTime":
				dataset.StartTime = XmlReader.ReadElementContentAsString();
				break;
			case "Duration":
				dataset.Duration = XmlReader.ReadElementContentAsDouble();
				break;
			case "Rate":
				dataset.Rate = XmlReader.ReadElementContentAsDouble();
				break;
			case "Source":
			{
				if (Enum.TryParse<DataSetSource>(XmlReader.ReadElementContentAsString(), out var result2))
				{
					dataset.Source = result2;
					if (result2 == DataSetSource.PencilPrediction)
					{
						dataset.PencilPredictionIndex = _mutationPencilPredictionIndex;
						_mutationPencilPredictionIndex++;
					}
				}
				break;
			}
			case "VerticalAxisID":
				dataset.VerticalAxisID = XmlReader.ReadElementContentAsString();
				break;
			case "Formula":
				dataset.Formula = XmlReader.ReadElementContentAsString();
				break;
			case "ConstantValue":
				dataset.ConstantValue = XmlReader.ReadElementContentAsDouble();
				break;
			case "PencilPredictionIndex":
				dataset.PencilPredictionIndex = XmlReader.ReadElementContentAsInt();
				break;
			case "CurveFit":
			{
				if (Enum.TryParse<DatalogCurveFit>(XmlReader.ReadElementContentAsString(), out var result))
				{
					dataset.CurveFit = result;
				}
				break;
			}
			case "DataPoints":
				ParseDataPoints(dataset);
				break;
			default:
				XmlReader.Read();
				break;
			}
		}
		while (XmlReader.NodeType != XmlNodeType.EndElement);
		XmlReader.Read();
		if (dataset.Rate == 0.0 && dataset.DataPoints.Count >= 2)
		{
			DatalogDataSet datalogDataSet = dataset;
			Point val = dataset.DataPoints[1];
			double x = val.X;
			Point val2 = dataset.DataPoints[0];
			datalogDataSet.Mutation_SetRateWithoutCreatingNewDataPoints(1.0 / (x - val2.X));
		}
		if (!flag)
		{
			string text2 = DatalogPlotColor.GetIndexFromColor(dataset.Color).ToString();
			string s = text2.Substring(text2.Length - 1);
			if (X3Serialization.TryParseInt32(s, out var result7))
			{
				dataset.PlotColorFadeStep = result7;
			}
			else
			{
				dataset.IsColorManuallyConfigured = true;
			}
		}
		return dataset;
	}

	private void ParseDataPoints(DatalogDataSet dataset)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		XmlReader.Read();
		List<Point> list = new List<Point>();
		while (XmlReader.LocalName == "Point")
		{
			string[] array = XmlReader.ReadElementContentAsString().Split(new char[1] { ':' });
			if (array.Length == 2 && X3Serialization.TryParseDouble(array[0], out var result) && X3Serialization.TryParseDouble(array[1], out var result2))
			{
				Point item = default;
				item.X = result;
				item.Y = result2;
				list.Add(item);
			}
		}
		dataset.ReplaceAllPoints(list);
		XmlReader.Read();
	}

	private void ParseGraphChildDictionary(DataLogExperimentDataService dataService)
	{
		XmlReader.Read();
		while (XmlReader.LocalName == "GraphChild")
		{
			DatalogGraphChild datalogGraphChild = ParseGraphChild(dataService);
			if (!dataService.GraphChildDictionary.Contains(datalogGraphChild))
			{
				dataService.AddDatalogGraphChild(datalogGraphChild.GraphChildType, datalogGraphChild);
			}
		}
		XmlReader.Read();
	}

	private DatalogGraphChild ParseGraphChild(DataLogExperimentDataService dataService)
	{
		DatalogGraphChild datalogGraphChild = null;
		double item = 0.0;
		double item2 = 1.0;
		do
		{
			switch (XmlReader.LocalName)
			{
			case "GraphChildType":
			{
				if (Enum.TryParse<DatalogGraphChildType>(XmlReader.ReadElementContentAsString(), out var result2))
				{
					switch (result2)
					{
					case DatalogGraphChildType.Annotation:
						datalogGraphChild = new DatalogAnnotation();
						break;
					case DatalogGraphChildType.MultiPlotCursor:
						datalogGraphChild = new DatalogMultiPlotCursor();
						break;
					case DatalogGraphChildType.RangeCursor:
						datalogGraphChild = new DatalogRangeCursor();
						break;
					}
					datalogGraphChild.IsNew = false;
					datalogGraphChild.IsNewWindowPosition = false;
					datalogGraphChild.GraphChildType = result2;
				}
				break;
			}
			case "ID":
				datalogGraphChild.ID = XmlReader.ReadElementContentAsString();
				break;
			case "CursorMaximum":
				item2 = XmlReader.ReadElementContentAsDouble();
				break;
			case "CursorMinimum":
				item = XmlReader.ReadElementContentAsDouble();
				break;
			case "IsWindowCollapsed":
			{
				if (bool.TryParse(XmlReader.ReadElementContentAsString(), out var result))
				{
					datalogGraphChild.IsWindowCollapsed = result;
				}
				break;
			}
			case "Title":
				datalogGraphChild.Title = XmlReader.ReadElementContentAsString();
				break;
			case "WindowTopRelative":
				datalogGraphChild.WindowTopRelative = XmlReader.ReadElementContentAsDouble();
				break;
			case "WindowLeftRelative":
				datalogGraphChild.WindowLeftRelative = XmlReader.ReadElementContentAsDouble();
				break;
			case "WindowWidth":
				datalogGraphChild.WindowWidth = XmlReader.ReadElementContentAsDouble();
				break;
			case "WindowHeight":
				datalogGraphChild.WindowHeight = XmlReader.ReadElementContentAsDouble();
				break;
			case "Text":
				((DatalogAnnotation)datalogGraphChild).Text = XmlReader.ReadElementContentAsString();
				break;
			case "RelativePosition":
				((DatalogMultiPlotCursor)datalogGraphChild).RelativePosition = XmlReader.ReadElementContentAsDouble();
				break;
			case "CurveFits":
				ParseCurveFitDictionary((DatalogRangeCursor)datalogGraphChild);
				break;
			default:
				XmlReader.Read();
				break;
			}
		}
		while (XmlReader.NodeType != XmlNodeType.EndElement);
		XmlReader.Read();
		if (datalogGraphChild.GraphChildType == DatalogGraphChildType.RangeCursor)
		{
			((DatalogRangeCursor)datalogGraphChild).RelativeHorizontalRange = new Tuple<double, double>(item, item2);
		}
		return datalogGraphChild;
	}

	private void ParseCurveFitDictionary(DatalogRangeCursor rangeCursor)
	{
		XmlReader.Read();
		while (XmlReader.LocalName == "CurveFit")
		{
			Tuple<string, DatalogCurveFit> tuple = ParseCurveFit(rangeCursor);
			if (tuple != null)
			{
				rangeCursor.CurveFits.Add(tuple.Item1, tuple.Item2);
			}
		}
		XmlReader.Read();
	}

	private Tuple<string, DatalogCurveFit> ParseCurveFit(DatalogRangeCursor rangeCursor)
	{
		string item = string.Empty;
		DatalogCurveFit result = DatalogCurveFit.None;
		bool flag = false;
		do
		{
			switch (XmlReader.LocalName)
			{
			case "Key":
				item = XmlReader.ReadElementContentAsString();
				break;
			case "Value":
				if (Enum.TryParse<DatalogCurveFit>(XmlReader.ReadElementContentAsString(), out result))
				{
					flag = true;
				}
				break;
			default:
				XmlReader.Read();
				break;
			}
		}
		while (XmlReader.NodeType != XmlNodeType.EndElement);
		XmlReader.Read();
		if (flag)
		{
			return new Tuple<string, DatalogCurveFit>(item, result);
		}
		return null;
	}

	private string Mutation_AddLayerToPort(string port)
	{
		if (!port.Contains("."))
		{
			return "1." + port;
		}
		return port;
	}
}
