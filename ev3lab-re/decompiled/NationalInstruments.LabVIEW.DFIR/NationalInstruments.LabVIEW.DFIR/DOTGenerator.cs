using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DOT", Justification = "TODO")]
public sealed class DOTGenerator
{
	private DOTAnnotator _annotator;

	private int _indexCount;

	private Dictionary<Node, int> _pointerToIndexMap;

	private StringBuilder _stringBuilder;

	private DOTGenerator(DOTAnnotator annotator)
	{
		annotator.VerifyArgumentIsNotNull("annotator");
		_annotator = annotator;
		_indexCount = 0;
		_pointerToIndexMap = new Dictionary<Node, int>();
		_stringBuilder = new StringBuilder();
	}

	public void Generate(VirtualInstrument vi, string fileName)
	{
		fileName.VerifyArgumentIsNotNull("fileName");
		using StreamWriter streamWriter = new StreamWriter(fileName);
		streamWriter.Write(GenerateString(vi));
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "This is a logical enforcement of the VirtualInstrument type.")]
	public string GenerateString(VirtualInstrument vi)
	{
		vi.VerifyArgumentIsNotNull("vi");
		CreateDOTString(vi);
		return _stringBuilder.ToString();
	}

	private string CreateDOTString(VirtualInstrument vi)
	{
		DOTAnnotator.NodeAnnotation nodeAnnotation = _annotator.GetNodeAnnotation(vi);
		_stringBuilder.AppendLine("digraph G {");
		_stringBuilder.AppendLine("\trankdir=LR;");
		_stringBuilder.AppendLine("\tranksep=0.2;");
		_stringBuilder.AppendLine("\tnodesep=0.2;");
		_stringBuilder.Append("\tfontsize=");
		_stringBuilder.Append(nodeAnnotation.FontSize);
		_stringBuilder.AppendLine(";");
		GenerateNodes(vi, "\t");
		GenerateEdges(vi, "\t");
		_stringBuilder.AppendLine("}");
		return _stringBuilder.ToString();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void GenerateEdges(Structure structure, string indentString)
	{
		structure.VerifyArgumentIsNotNull("structure");
		indentString.VerifyArgumentIsNotNull("indentString");
		foreach (Diagram diagram in structure.Diagrams)
		{
			foreach (Terminal item in diagram.Terminals.Where(Terminal.IsOutput))
			{
				Terminal connectedTerminal = item.ConnectedTerminal;
				if (connectedTerminal == null)
				{
					continue;
				}
				if (!_annotator.ShowWires && connectedTerminal.ParentNode is Wire)
				{
					Wire wire = (Wire)connectedTerminal.ParentNode;
					foreach (Terminal item2 in wire.Terminals.Where(Terminal.IsOutput))
					{
						if (item2.IsConnected)
						{
							GenerateEdge(item, item2.ConnectedTerminal, indentString);
						}
					}
				}
				else
				{
					GenerateEdge(item, connectedTerminal, indentString);
				}
			}
			foreach (Node node in diagram.Nodes)
			{
				if (!_annotator.ShowWires && node is Wire)
				{
					continue;
				}
				foreach (Terminal item3 in node.Terminals.Where(Terminal.IsOutput))
				{
					Terminal connectedTerminal2 = item3.ConnectedTerminal;
					if (connectedTerminal2 == null)
					{
						continue;
					}
					if (!_annotator.ShowWires && connectedTerminal2.ParentNode is Wire)
					{
						Wire wire2 = (Wire)connectedTerminal2.ParentNode;
						foreach (Terminal item4 in wire2.Terminals.Where(Terminal.IsOutput))
						{
							if (item4.IsConnected)
							{
								GenerateEdge(item3, item4.ConnectedTerminal, indentString);
							}
						}
					}
					else
					{
						GenerateEdge(item3, connectedTerminal2, indentString);
					}
				}
				GenerateOrderEdges(node, indentString);
				if (node is Structure)
				{
					GenerateEdges((Structure)node, indentString);
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void GenerateOrderEdges(Node source, string indentString)
	{
		source.VerifyValueIsNotNull("source");
		indentString.VerifyArgumentIsNotNull("indentString");
		for (int i = 0; i < source.OrderDownstreamNodes.Count; i++)
		{
			Node node = source.OrderDownstreamNodes[i];
			int value = node.OrderUpstreamNodes.IndexOf(source);
			_stringBuilder.Append(indentString);
			_stringBuilder.Append("n");
			_stringBuilder.Append(NodeDotIndex(source));
			if (source is Diagram)
			{
				_stringBuilder.Append("oo");
			}
			_stringBuilder.Append(":oot");
			_stringBuilder.Append(i);
			_stringBuilder.Append(":e");
			_stringBuilder.Append("->");
			_stringBuilder.Append("n");
			_stringBuilder.Append(NodeDotIndex(node));
			if (source is Diagram)
			{
				_stringBuilder.Append("io");
			}
			_stringBuilder.Append(":iot");
			_stringBuilder.Append(value);
			_stringBuilder.Append(":w");
			DOTAnnotator.ConnectionAnnotation connectionAnnotation = _annotator.GetConnectionAnnotation(orderConnection: true);
			_stringBuilder.Append(" [penwidth=\"");
			_stringBuilder.Append(connectionAnnotation.EdgeWidth);
			_stringBuilder.Append("\" minlen=\"");
			_stringBuilder.Append(connectionAnnotation.MinLength);
			_stringBuilder.Append("\" style=\"");
			_stringBuilder.Append("dashed");
			_stringBuilder.Append("\" color=\"");
			_stringBuilder.Append(connectionAnnotation.Color);
			_stringBuilder.Append("\"");
			if (connectionAnnotation.TailText.Length != 0 || connectionAnnotation.ShowId)
			{
				_stringBuilder.Append(" taillabel=\"");
				_stringBuilder.Append(connectionAnnotation.TailText);
				if (connectionAnnotation.ShowId)
				{
					_stringBuilder.Append("\\n(");
					_stringBuilder.Append(i);
					_stringBuilder.Append(") ");
					_stringBuilder.Append("order");
				}
				_stringBuilder.Append("\"");
			}
			if (connectionAnnotation.HeadText.Length != 0 || connectionAnnotation.ShowId)
			{
				_stringBuilder.Append(" headlabel=\"");
				_stringBuilder.Append(connectionAnnotation.HeadText);
				if (connectionAnnotation.ShowId)
				{
					_stringBuilder.Append("\\n(");
					_stringBuilder.Append(value);
					_stringBuilder.Append(")");
					_stringBuilder.Append(" ");
					_stringBuilder.Append("order");
				}
				_stringBuilder.Append("\"");
			}
			if (connectionAnnotation.TailText.Length != 0 || connectionAnnotation.HeadText.Length != 0 || connectionAnnotation.ShowId)
			{
				_stringBuilder.Append(" labelfontcolor=\"");
				_stringBuilder.Append(connectionAnnotation.FontColor);
				_stringBuilder.Append("\" labelfontsize=\"");
				_stringBuilder.Append(connectionAnnotation.FontSize);
				_stringBuilder.Append("\" labelfontname=\"Helvetica\"");
			}
			_stringBuilder.AppendLine(" arrowhead=\"open\"];");
		}
	}

	private void GenerateEdge(Terminal terminal, Terminal connectedTerminal, string indentString)
	{
		terminal.VerifyArgumentIsNotNull("terminal");
		connectedTerminal.VerifyArgumentIsNotNull("connectedTerminal");
		indentString.VerifyArgumentIsNotNull("indentString");
		_stringBuilder.Append(indentString);
		_stringBuilder.Append("n");
		_stringBuilder.Append(NodeDotIndex(terminal.ParentNode));
		_stringBuilder.Append(":t");
		_stringBuilder.Append(terminal.Index);
		_stringBuilder.Append(Terminal.IsInput(terminal) ? ":w" : ":e");
		_stringBuilder.Append("->");
		_stringBuilder.Append("n");
		_stringBuilder.Append(NodeDotIndex(connectedTerminal.ParentNode));
		_stringBuilder.Append(":t");
		_stringBuilder.Append(connectedTerminal.Index);
		_stringBuilder.Append(Terminal.IsInput(connectedTerminal) ? ":w" : ":e");
		DOTAnnotator.ConnectionAnnotation connectionAnnotation = _annotator.GetConnectionAnnotation(orderConnection: false);
		_stringBuilder.Append(" [penwidth=\"");
		_stringBuilder.Append(connectionAnnotation.EdgeWidth);
		_stringBuilder.Append("\" minlen=\"");
		_stringBuilder.Append(connectionAnnotation.MinLength);
		_stringBuilder.Append("\" style=\"");
		_stringBuilder.Append("solid");
		_stringBuilder.Append("\" color=\"");
		_stringBuilder.Append(connectionAnnotation.Color);
		_stringBuilder.Append("\"");
		if (connectionAnnotation.TailText.Length != 0 || connectionAnnotation.ShowId)
		{
			_stringBuilder.Append(" taillabel=\"");
			_stringBuilder.Append(connectionAnnotation.TailText);
			if (connectionAnnotation.ShowId)
			{
				_stringBuilder.Append("\\n(");
				_stringBuilder.Append(terminal.Index);
				_stringBuilder.Append(") ");
				_stringBuilder.Append(terminal.DataType.ToString());
			}
			_stringBuilder.Append("\"");
		}
		if (connectionAnnotation.HeadText.Length != 0 || connectionAnnotation.ShowId)
		{
			_stringBuilder.Append(" headlabel=\"");
			_stringBuilder.Append(connectionAnnotation.HeadText);
			if (connectionAnnotation.ShowId)
			{
				_stringBuilder.Append("\\n(");
				_stringBuilder.Append(connectedTerminal.Index);
				_stringBuilder.Append(")");
				_stringBuilder.Append(" ");
				_stringBuilder.Append(connectedTerminal.DataType.ToString());
			}
			_stringBuilder.Append("\"");
		}
		if (connectionAnnotation.TailText.Length != 0 || connectionAnnotation.HeadText.Length != 0 || connectionAnnotation.ShowId)
		{
			_stringBuilder.Append(" labelfontcolor=\"");
			_stringBuilder.Append(connectionAnnotation.FontColor);
			_stringBuilder.Append("\" labelfontsize=\"");
			_stringBuilder.Append(connectionAnnotation.FontSize);
			_stringBuilder.Append("\" labelfontname=\"Helvetica\"");
		}
		_stringBuilder.AppendLine(" arrowhead=\"open\"];");
	}

	private void GenerateNode(Node node, string indentString)
	{
		node.VerifyArgumentIsNotNull("node");
		indentString.VerifyArgumentIsNotNull("indentString");
		DOTAnnotator.NodeAnnotation nodeAnnotation = _annotator.GetNodeAnnotation(node);
		if (!_annotator.ShowWires && node is Wire)
		{
			return;
		}
		_stringBuilder.Append(indentString);
		_stringBuilder.Append("\"n");
		_stringBuilder.Append(NodeDotIndex(node));
		_stringBuilder.Append("\" [shape=Mrecord label=\"{{{");
		if (node.Terminals.Find(Terminal.IsInput) != null)
		{
			_stringBuilder.Append("{");
			bool flag = true;
			foreach (Terminal item in node.Terminals.Where(Terminal.IsInput))
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					_stringBuilder.Append("|");
				}
				_stringBuilder.Append("<t");
				_stringBuilder.Append(item.Index);
				_stringBuilder.Append(">");
				_stringBuilder.Append(item.Index);
				if (_annotator.ShowTypeInformation)
				{
					_stringBuilder.Append(":");
					_stringBuilder.Append(DOTEscapeString(item.DataType.ToString()));
				}
			}
			_stringBuilder.Append("}|");
		}
		_stringBuilder.Append(nodeAnnotation.Text);
		if (node.Terminals.Find(Terminal.IsOutput) != null)
		{
			_stringBuilder.Append("|{");
			bool flag2 = true;
			foreach (Terminal item2 in node.Terminals.Where(Terminal.IsOutput))
			{
				if (flag2)
				{
					flag2 = false;
				}
				else
				{
					_stringBuilder.Append("|");
				}
				_stringBuilder.Append("<t");
				_stringBuilder.Append(item2.Index);
				_stringBuilder.Append(">");
				_stringBuilder.Append(item2.Index);
				if (_annotator.ShowTypeInformation)
				{
					_stringBuilder.Append(":");
					_stringBuilder.Append(DOTEscapeString(item2.DataType.ToString()));
				}
			}
			_stringBuilder.Append("}");
		}
		_stringBuilder.Append("}");
		if (node.OrderUpstreamNodes.Count > 0 || node.OrderDownstreamNodes.Count > 0)
		{
			_stringBuilder.Append("|{");
			int num = 0;
			int num2 = 0;
			while (num < node.OrderUpstreamNodes.Count || num2 < node.OrderDownstreamNodes.Count)
			{
				if (num < node.OrderUpstreamNodes.Count)
				{
					_stringBuilder.Append("<iot");
					_stringBuilder.Append(num);
					_stringBuilder.Append(">(");
					_stringBuilder.Append(num);
					_stringBuilder.Append(")");
					num++;
				}
				else
				{
					_stringBuilder.Append("(/)");
				}
				_stringBuilder.Append("|");
				if (num2 < node.OrderDownstreamNodes.Count)
				{
					_stringBuilder.Append("<oot");
					_stringBuilder.Append(num2);
					_stringBuilder.Append(">(");
					_stringBuilder.Append(num2);
					_stringBuilder.Append(")");
					num2++;
				}
				else
				{
					_stringBuilder.Append("(/)");
				}
				if (num < node.OrderUpstreamNodes.Count || num2 < node.OrderDownstreamNodes.Count)
				{
					_stringBuilder.Append("}|{");
				}
			}
			_stringBuilder.Append("}");
		}
		_stringBuilder.Append("}}\" margin=\"0.07,0.05\" style=filled fillcolor=\"");
		_stringBuilder.Append(nodeAnnotation.FillColor);
		_stringBuilder.Append("\" color=\"");
		_stringBuilder.Append(nodeAnnotation.BorderColor);
		_stringBuilder.Append("\"");
		_stringBuilder.Append(" fontname=\"Helvetica\" fontsize=");
		_stringBuilder.Append(nodeAnnotation.FontSize);
		_stringBuilder.AppendLine("];");
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void GenerateNodes(Structure structure, string indentString)
	{
		structure.VerifyArgumentIsNotNull("structure");
		indentString.VerifyArgumentIsNotNull("indentString");
		DOTAnnotator.NodeAnnotation nodeAnnotation = _annotator.GetNodeAnnotation(structure);
		_stringBuilder.Append(indentString);
		_stringBuilder.Append("subgraph \"cluster_n");
		_stringBuilder.Append(NodeDotIndex(structure));
		_stringBuilder.AppendLine("\" {");
		_stringBuilder.Append(indentString);
		_stringBuilder.Append("\tlabel=\"");
		_stringBuilder.Append(nodeAnnotation.Text);
		_stringBuilder.Append("\"; style=filled; fillcolor=\"");
		_stringBuilder.Append(nodeAnnotation.FillColor);
		_stringBuilder.Append("\";");
		_stringBuilder.Append(" color=\"");
		_stringBuilder.Append(nodeAnnotation.BorderColor);
		_stringBuilder.Append("\"; fontname=\"Helvetica\"; fontsize=");
		_stringBuilder.Append(nodeAnnotation.FontSize);
		_stringBuilder.AppendLine(";");
		if (structure.OrderUpstreamNodes.Count > 0 || structure.OrderDownstreamNodes.Count > 0)
		{
			DOTAnnotator.NodeAnnotation orderNodeAnnotation = _annotator.GetOrderNodeAnnotation();
			_stringBuilder.Append(indentString);
			_stringBuilder.Append("\t\"n");
			_stringBuilder.Append(NodeDotIndex(structure));
			_stringBuilder.Append("\" [shape=Mrecord label=\"{{{");
			_stringBuilder.Append(orderNodeAnnotation.Text);
			_stringBuilder.Append("}|{");
			int num = 0;
			int num2 = 0;
			while (num < structure.OrderUpstreamNodes.Count || num2 < structure.OrderDownstreamNodes.Count)
			{
				if (num < structure.OrderUpstreamNodes.Count)
				{
					_stringBuilder.Append("<iot");
					_stringBuilder.Append(num);
					_stringBuilder.Append(">(");
					_stringBuilder.Append(num);
					_stringBuilder.Append(")");
					num++;
				}
				else
				{
					_stringBuilder.Append("(/)");
				}
				_stringBuilder.Append("|");
				if (num2 < structure.OrderDownstreamNodes.Count)
				{
					_stringBuilder.Append("<oot");
					_stringBuilder.Append(num2);
					_stringBuilder.Append(">(");
					_stringBuilder.Append(num2);
					_stringBuilder.Append(")");
					num2++;
				}
				else
				{
					_stringBuilder.Append("(/)");
				}
				if (num < structure.OrderUpstreamNodes.Count || num2 < structure.OrderDownstreamNodes.Count)
				{
					_stringBuilder.Append("}|{");
				}
			}
			_stringBuilder.Append("}}}\" margin=\"0.07,0.05\" style=filled fillcolor=\"");
			_stringBuilder.Append(orderNodeAnnotation.FillColor);
			_stringBuilder.Append("\" color=\"");
			_stringBuilder.Append(orderNodeAnnotation.BorderColor);
			_stringBuilder.Append("\"");
			_stringBuilder.Append(" fontname=\"Helvetica\" fontsize=");
			_stringBuilder.Append(orderNodeAnnotation.FontSize);
			_stringBuilder.Append("];\n");
		}
		foreach (BorderNode borderNode in structure.BorderNodes)
		{
			GenerateNode(borderNode, indentString + "\t");
		}
		foreach (Diagram diagram in structure.Diagrams)
		{
			DOTAnnotator.NodeAnnotation nodeAnnotation2 = _annotator.GetNodeAnnotation(diagram);
			_stringBuilder.Append(indentString);
			_stringBuilder.Append("\tsubgraph \"cluster_n");
			_stringBuilder.Append(NodeDotIndex(diagram));
			_stringBuilder.AppendLine("\" {");
			_stringBuilder.Append(indentString);
			_stringBuilder.Append("\t\tlabel=\"");
			_stringBuilder.Append(nodeAnnotation2.Text);
			_stringBuilder.Append("\"; style=filled; fillcolor=\"");
			_stringBuilder.Append(nodeAnnotation2.FillColor);
			_stringBuilder.Append("\";");
			_stringBuilder.Append(" color=\"");
			_stringBuilder.Append(nodeAnnotation2.BorderColor);
			_stringBuilder.Append("\"; fontname=\"Helvetica\"; fontsize=\"");
			_stringBuilder.Append(nodeAnnotation2.FontSize);
			_stringBuilder.AppendLine("\";");
			foreach (Node node in diagram.Nodes)
			{
				if (!(node is Diagram))
				{
					if (node is Structure)
					{
						GenerateNodes((Structure)node, indentString + "\t\t");
					}
					else
					{
						GenerateNode(node, indentString + "\t\t");
					}
				}
			}
			_stringBuilder.Append(indentString);
			_stringBuilder.AppendLine("\t}");
		}
		_stringBuilder.Append(indentString);
		_stringBuilder.AppendLine("}");
	}

	internal static string DOTEscapeString(string s)
	{
		s.VerifyArgumentIsNotNull("s");
		StringBuilder stringBuilder = new StringBuilder(s.Length * 2);
		foreach (char c in s)
		{
			switch (c)
			{
			case '"':
			case '&':
			case '<':
			case '>':
			case '\\':
			case '{':
			case '}':
				stringBuilder.Append('\\');
				break;
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}

	private int NodeDotIndex(Node node)
	{
		node.VerifyArgumentIsNotNull("node");
		if (_pointerToIndexMap.TryGetValue(node, out var value))
		{
			return value;
		}
		value = _indexCount;
		_pointerToIndexMap[node] = _indexCount++;
		return value;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DOT", Justification = "TODO")]
	public static void WriteDOTFile(VirtualInstrument vi, string fileName)
	{
		WriteDOTFile(vi, fileName, new DOTAnnotator());
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DOT", Justification = "TODO")]
	public static string GetDOTString(VirtualInstrument vi)
	{
		vi.VerifyArgumentIsNotNull("vi");
		DOTGenerator dOTGenerator = new DOTGenerator(new DOTAnnotator());
		return dOTGenerator.CreateDOTString(vi);
	}

	internal static void WriteDOTFile(VirtualInstrument vi, string fileName, DOTAnnotator dotAnnotator)
	{
		vi.VerifyArgumentIsNotNull("vi");
		fileName.VerifyArgumentIsNotNull("fileName");
		dotAnnotator.VerifyArgumentIsNotNull("dotAnnotator");
		DOTGenerator dOTGenerator = new DOTGenerator(dotAnnotator);
		dOTGenerator.Generate(vi, fileName);
	}
}
