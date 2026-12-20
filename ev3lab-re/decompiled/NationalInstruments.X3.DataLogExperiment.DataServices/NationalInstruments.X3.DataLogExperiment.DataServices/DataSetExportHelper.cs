using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public static class DataSetExportHelper
{
	public static string ExportDataSets(DataLogExperimentDataService dataService)
	{
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		TypeFilteredCollection<DatalogDataSet, Element> dataSetDictionary = dataService.DataSetDictionary;
		int num = Enumerable.Count(dataSetDictionary);
		if (num == 0)
		{
			return null;
		}
		string text = (Enumerable.Contains(1.23.ToString(X3Localizer.CultureForNumericTypes), ',') ? ";" : ",");
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.Unicode);
		streamWriter.AutoFlush = true;
		streamWriter.Write('\ufeff');
		List<int> list = new List<int>();
		for (int i = 0; i < num; i++)
		{
			list.Add(0);
		}
		List<double> list2 = (from a in dataSetDictionary.SelectMany((DatalogDataSet a) => a.DataPoints.Select((Point b) => b.X)).Distinct()
			orderby a
			select a).ToList();
		streamWriter.Write("Time");
		foreach (DatalogDataSet item in dataSetDictionary)
		{
			streamWriter.Write(text + item.Name);
		}
		streamWriter.WriteLine();
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			double num3 = list2[num2];
			streamWriter.Write(string.Format(X3Localizer.CultureForNumericTypes, "{0:0.000}", new object[1] { num3 }) + text);
			int num4 = 0;
			using (IEnumerator<DatalogDataSet> enumerator2 = dataSetDictionary.GetEnumerator())
			{
				for (; enumerator2.MoveNext(); num4++)
				{
					DatalogDataSet current2 = enumerator2.Current;
					int num5 = list[num4];
					if (num5 < current2.DataPoints.Count)
					{
						Point val = current2.DataPoints[num5];
						if (val.X == num3)
						{
							CultureInfo cultureForNumericTypes = X3Localizer.CultureForNumericTypes;
							object[] array = new object[1];
							Point val2 = current2.DataPoints[num5];
							array[0] = val2.Y;
							streamWriter.Write(string.Format(cultureForNumericTypes, "{0:0.000}", array) + text);
							list[num4]++;
							continue;
						}
					}
					streamWriter.Write("-" + text);
				}
			}
			streamWriter.WriteLine();
		}
		memoryStream.Position = 0L;
		memoryStream.Flush();
		using StreamReader streamReader = new StreamReader(memoryStream);
		return streamReader.ReadToEnd();
	}

	private static object StreamReader(MemoryStream ms)
	{
		throw new NotImplementedException();
	}
}
