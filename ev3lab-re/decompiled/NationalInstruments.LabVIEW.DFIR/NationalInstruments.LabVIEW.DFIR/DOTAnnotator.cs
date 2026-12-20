using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class DOTAnnotator
{
	internal class NodeAnnotation
	{
		internal string FillColor { get; set; }

		internal string BorderColor { get; set; }

		internal int FontSize { get; set; }

		internal string FontColor { get; set; }

		internal string Text { get; set; }

		internal NodeAnnotation()
		{
			FillColor = "#ffffff";
			BorderColor = "#000000";
			FontSize = 8;
			FontColor = "#000000";
			Text = string.Empty;
		}
	}

	internal class ConnectionAnnotation
	{
		internal int FontSize { get; set; }

		internal string FontColor { get; set; }

		internal string HeadText { get; set; }

		internal string TailText { get; set; }

		internal bool ShowId { get; set; }

		internal int MinLength { get; set; }

		internal int EdgeWidth { get; set; }

		internal string Color { get; set; }

		internal ConnectionAnnotation()
		{
			FontSize = 8;
			FontColor = "#202080";
			ShowId = false;
			MinLength = 2;
			EdgeWidth = 1;
			Color = "#000000";
			HeadText = string.Empty;
			TailText = string.Empty;
		}
	}

	private static string[] _dataConnectionColorArray = new string[11]
	{
		"#00ffff", "#008000", "#808000", "#008080", "#0000ff", "#00ff00", "#800080", "#ff00ff", "#800000", "#ff0000",
		"#ffa500"
	};

	private static string _orderConnectionColor = "#808080";

	private static int _numberOfDataConnectionColors = _dataConnectionColorArray.Length;

	private int _nextColorIndex;

	internal virtual bool ShowTypeInformation => true;

	internal virtual bool ShowWires => true;

	internal virtual ConnectionAnnotation GetConnectionAnnotation(bool orderConnection)
	{
		ConnectionAnnotation connectionAnnotation = new ConnectionAnnotation();
		connectionAnnotation.EdgeWidth = 1;
		if (orderConnection)
		{
			connectionAnnotation.MinLength = 2;
			connectionAnnotation.Color = _orderConnectionColor;
		}
		else
		{
			connectionAnnotation.MinLength = 3;
			connectionAnnotation.Color = _dataConnectionColorArray[_nextColorIndex];
			_nextColorIndex = (_nextColorIndex + 1) % _numberOfDataConnectionColors;
		}
		return connectionAnnotation;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	internal virtual NodeAnnotation GetNodeAnnotation(Node node)
	{
		node.VerifyArgumentIsNotNull("node");
		NodeAnnotation nodeAnnotation = new NodeAnnotation();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(node.GetType().Name);
		stringBuilder.Append("\\n");
		stringBuilder.Append("src UID ");
		stringBuilder.Append(node.SourceNodeId);
		stringBuilder.Append("\\n");
		stringBuilder.Append("#");
		stringBuilder.Append(node.UniqueId.ToString("X", CultureInfo.InvariantCulture));
		stringBuilder.Append(" clump ");
		stringBuilder.Append(node.ClumpId.ToString("X", CultureInfo.InvariantCulture));
		stringBuilder.Append("\\n");
		if (node is Diagram { ParentStructure: CaseStructure parentStructure } diagram)
		{
			stringBuilder.Append("Range ");
			bool flag = false;
			foreach (CaseSelectorRange range in parentStructure.Selector.Ranges)
			{
				if (range.DiagramIndex == diagram.Index)
				{
					if (flag)
					{
						stringBuilder.Append(", ");
					}
					if (range.Range.IsSingleValue)
					{
						stringBuilder.Append(range.Range.LowValue);
					}
					else
					{
						stringBuilder.Append(range.Range.LowValue);
						stringBuilder.Append("..");
						stringBuilder.Append(range.Range.HighValue);
					}
					flag = true;
				}
			}
			if (parentStructure.Selector.DefaultDiagramIndex == diagram.Index)
			{
				if (flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append("Default");
			}
			stringBuilder.Append("\\n");
		}
		if (node is Tunnel && ((Tunnel)node).IsAutoIndexed)
		{
			stringBuilder.Append("\\n");
			stringBuilder.Append("AutoIndex");
		}
		if (node is Constant)
		{
			object value = ((Constant)node).Value;
			stringBuilder.Append("\\n");
			stringBuilder.Append(DOTGenerator.DOTEscapeString(value.GetDataType().ToString()));
			stringBuilder.Append("='");
			stringBuilder.Append(DOTGenerator.DOTEscapeString(value.ToString()));
			stringBuilder.Append("'");
		}
		nodeAnnotation.Text = stringBuilder.ToString();
		if (node is Structure)
		{
			nodeAnnotation.FillColor = "#f0f0f0";
			nodeAnnotation.BorderColor = "#000000";
		}
		else if (node is Diagram)
		{
			nodeAnnotation.FillColor = "#ffffff";
			nodeAnnotation.BorderColor = "#000000";
		}
		else
		{
			nodeAnnotation.FillColor = "#f5deb3";
			nodeAnnotation.BorderColor = "#000000";
		}
		return nodeAnnotation;
	}

	internal virtual NodeAnnotation GetOrderNodeAnnotation()
	{
		NodeAnnotation nodeAnnotation = new NodeAnnotation();
		nodeAnnotation.FontSize = 8;
		nodeAnnotation.FontColor = "#808080";
		nodeAnnotation.Text = "Order";
		nodeAnnotation.FillColor = "#d0d0d0";
		nodeAnnotation.BorderColor = "#000000";
		return nodeAnnotation;
	}
}
