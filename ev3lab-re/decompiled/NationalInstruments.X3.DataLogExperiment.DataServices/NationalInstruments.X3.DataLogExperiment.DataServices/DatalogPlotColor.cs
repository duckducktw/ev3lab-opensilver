using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public static class DatalogPlotColor
{
	private static Dictionary<DatalogPlotColorIndex, string> _plotColors;

	static DatalogPlotColor()
	{
		_plotColors = new Dictionary<DatalogPlotColorIndex, string>();
		_plotColors.Add(DatalogPlotColorIndex.Black0, "#FF5D5D5D");
		_plotColors.Add(DatalogPlotColorIndex.Black1, "#FF838383");
		_plotColors.Add(DatalogPlotColorIndex.Black2, "#FFBDBDBD");
		_plotColors.Add(DatalogPlotColorIndex.Black3, "#FFD5D5D5");
		_plotColors.Add(DatalogPlotColorIndex.Red0, "#FF9F0000");
		_plotColors.Add(DatalogPlotColorIndex.Red1, "#FFD20202");
		_plotColors.Add(DatalogPlotColorIndex.Red2, "#FFE04141");
		_plotColors.Add(DatalogPlotColorIndex.Red3, "#FFED7A7A");
		_plotColors.Add(DatalogPlotColorIndex.Purple0, "#FF6B3099");
		_plotColors.Add(DatalogPlotColorIndex.Purple1, "#FF7E40DA");
		_plotColors.Add(DatalogPlotColorIndex.Purple2, "#FFA37AE0");
		_plotColors.Add(DatalogPlotColorIndex.Purple3, "#FFC4B1E0");
		_plotColors.Add(DatalogPlotColorIndex.Magenta0, "#FFAB0043");
		_plotColors.Add(DatalogPlotColorIndex.Magenta1, "#FFCC0050");
		_plotColors.Add(DatalogPlotColorIndex.Magenta2, "#FFF50865");
		_plotColors.Add(DatalogPlotColorIndex.Magenta3, "FFD8799E");
		_plotColors.Add(DatalogPlotColorIndex.Yellow0, "#FFFFC800");
		_plotColors.Add(DatalogPlotColorIndex.Yellow1, "#FFFBD95C");
		_plotColors.Add(DatalogPlotColorIndex.Yellow2, "#FFFFE68B");
		_plotColors.Add(DatalogPlotColorIndex.Yellow3, "#FFFFEDAA");
		_plotColors.Add(DatalogPlotColorIndex.Orange0, "#FFD46800");
		_plotColors.Add(DatalogPlotColorIndex.Orange1, "#FFFF7D00");
		_plotColors.Add(DatalogPlotColorIndex.Orange2, "#FFFF9A38");
		_plotColors.Add(DatalogPlotColorIndex.Orange3, "#FFFBB776");
		_plotColors.Add(DatalogPlotColorIndex.Brown0, "#FF785028");
		_plotColors.Add(DatalogPlotColorIndex.Brown1, "#FFBE7C13");
		_plotColors.Add(DatalogPlotColorIndex.Brown2, "#FFC89D52");
		_plotColors.Add(DatalogPlotColorIndex.Brown3, "#FFC8B083");
		_plotColors.Add(DatalogPlotColorIndex.Blue0, "#FF026EBA");
		_plotColors.Add(DatalogPlotColorIndex.Blue1, "#FF1DA2FF");
		_plotColors.Add(DatalogPlotColorIndex.Blue2, "#FF57BAFF");
		_plotColors.Add(DatalogPlotColorIndex.Blue3, "#FFABDBFD");
		_plotColors.Add(DatalogPlotColorIndex.Green0, "#FF49BA00");
		_plotColors.Add(DatalogPlotColorIndex.Green1, "#FF5BE700");
		_plotColors.Add(DatalogPlotColorIndex.Green2, "#FFA0FF64");
		_plotColors.Add(DatalogPlotColorIndex.Green3, "#FFA8FF70");
		_plotColors.Add(DatalogPlotColorIndex.HighlightColor, "#FF42B0EB");
	}

	public static string GetColorFromIndex(DatalogPlotColorIndex index)
	{
		if (_plotColors.ContainsKey(index))
		{
			return _plotColors[index];
		}
		return "#FF000000";
	}

	public static DatalogPlotColorIndex GetIndexFromColor(string color)
	{
		foreach (KeyValuePair<DatalogPlotColorIndex, string> plotColor in _plotColors)
		{
			if (plotColor.Value.Equals(color))
			{
				return plotColor.Key;
			}
		}
		return DatalogPlotColorIndex.Unknown;
	}
}
