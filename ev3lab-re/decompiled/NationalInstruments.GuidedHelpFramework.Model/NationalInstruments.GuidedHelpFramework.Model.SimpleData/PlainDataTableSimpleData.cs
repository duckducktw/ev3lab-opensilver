using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class PlainDataTableSimpleData : AbstractSimpleData, IParseGenerateRaw, IInitialize
{
	public const string HideHorizontalGridLinesPropertyName = "HideHorizontalGridLines";

	public const string HideVerticalGridLinesPropertyName = "HideVerticalGridLines";

	public const string ColumnWidthsPropertyName = "ColumnWidths";

	public const string RowHeightsPropertyName = "RowHeights";

	public const string DataTablePropertyName = "DataTable";

	private bool _hideHorizontalGridLines;

	private bool _hideVerticalGridLines;

	private List<double> _columnWidths;

	private List<double> _rowHeights;

	private ObservableCollection<ObservableCollection<PlainDataTableCell>> _dataTable;

	public override string Version => "0";

	public bool HideHorizontalGridLines
	{
		get
		{
			return _hideHorizontalGridLines;
		}
		set
		{
			if (_hideHorizontalGridLines != value)
			{
				_hideHorizontalGridLines = value;
				RaisePropertyChanged("HideHorizontalGridLines");
			}
		}
	}

	public bool HideVerticalGridLines
	{
		get
		{
			return _hideVerticalGridLines;
		}
		set
		{
			if (_hideVerticalGridLines != value)
			{
				_hideVerticalGridLines = value;
				RaisePropertyChanged("HideVerticalGridLines");
			}
		}
	}

	public List<double> ColumnWidths
	{
		get
		{
			return _columnWidths;
		}
		set
		{
			if (_columnWidths != value)
			{
				_columnWidths = value;
				RaisePropertyChanged("ColumnWidths");
			}
		}
	}

	public List<double> RowHeights
	{
		get
		{
			return _rowHeights;
		}
		set
		{
			if (_rowHeights != value)
			{
				_rowHeights = value;
				RaisePropertyChanged("RowHeights");
			}
		}
	}

	public ObservableCollection<ObservableCollection<PlainDataTableCell>> DataTable
	{
		get
		{
			return _dataTable;
		}
		set
		{
			if (_dataTable != value)
			{
				if (_dataTable != null)
				{
					RemoveCellHandlers();
				}
				_dataTable = value;
				if (_dataTable != null)
				{
					AddCellHandlers();
				}
				RaisePropertyChanged("DataTable");
			}
		}
	}

	public PlainDataTableSimpleData()
	{
		UniqueID = "PlainDataTable";
	}

	public void Initialize()
	{
		SetupTable();
	}

	public void UpdateColumnWidths(int columnIndex, double newWidth)
	{
		ColumnWidths[columnIndex] = newWidth;
		RaiseSimpleDataChanged();
	}

	public void UpdateRowHeight(int row, double newHeight)
	{
		RowHeights[row] = newHeight;
		RaiseSimpleDataChanged();
	}

	private void AddCellHandlers()
	{
		foreach (ObservableCollection<PlainDataTableCell> item in DataTable)
		{
			foreach (PlainDataTableCell item2 in item)
			{
				item2.PropertyChanged += Cell_PropertyChanged;
			}
		}
	}

	private void RemoveCellHandlers()
	{
		foreach (ObservableCollection<PlainDataTableCell> item in DataTable)
		{
			foreach (PlainDataTableCell item2 in item)
			{
				item2.PropertyChanged -= Cell_PropertyChanged;
			}
		}
	}

	private void SetupTable()
	{
		DataTable = new ObservableCollection<ObservableCollection<PlainDataTableCell>>
		{
			new ObservableCollection<PlainDataTableCell>
			{
				new PlainDataTableCell(DataTableCellType.None),
				new PlainDataTableCell(DataTableCellType.SideLabel)
			},
			new ObservableCollection<PlainDataTableCell>
			{
				new PlainDataTableCell(DataTableCellType.TopLabel),
				new PlainDataTableCell(DataTableCellType.String)
			}
		};
		ColumnWidths = new List<double> { 80.0, 80.0 };
		RowHeights = new List<double> { 30.0, 30.0 };
		RaiseSimpleDataChanged();
	}

	public void AddRow()
	{
		bool flag = false;
		foreach (ObservableCollection<PlainDataTableCell> item in DataTable)
		{
			PlainDataTableCell plainDataTableCell = new PlainDataTableCell(DataTableCellType.String);
			if (!flag)
			{
				plainDataTableCell.DataTableCellType = DataTableCellType.SideLabel;
				flag = true;
			}
			plainDataTableCell.PropertyChanged += Cell_PropertyChanged;
			item.Add(plainDataTableCell);
		}
		RowHeights.Add(30.0);
		RaiseSimpleDataChanged();
	}

	public void DeleteRow()
	{
		if (DataTable[0].Count <= 2)
		{
			return;
		}
		foreach (ObservableCollection<PlainDataTableCell> item in DataTable)
		{
			item[item.Count - 1].PropertyChanged -= Cell_PropertyChanged;
			item.RemoveAt(item.Count - 1);
		}
		RowHeights.RemoveAt(RowHeights.Count - 1);
		RaiseSimpleDataChanged();
	}

	public void AddColumn()
	{
		ObservableCollection<PlainDataTableCell> observableCollection = new ObservableCollection<PlainDataTableCell>();
		for (int i = 0; i < DataTable[0].Count; i++)
		{
			PlainDataTableCell plainDataTableCell = new PlainDataTableCell(DataTableCellType.String);
			if (i == 0)
			{
				plainDataTableCell.DataTableCellType = DataTableCellType.TopLabel;
			}
			plainDataTableCell.PropertyChanged += Cell_PropertyChanged;
			observableCollection.Add(plainDataTableCell);
		}
		DataTable.Add(observableCollection);
		ColumnWidths.Add(80.0);
		RaiseSimpleDataChanged();
	}

	public void DeleteColumn()
	{
		if (DataTable.Count <= 2)
		{
			return;
		}
		ObservableCollection<PlainDataTableCell> observableCollection = DataTable[DataTable.Count - 1];
		foreach (PlainDataTableCell item in observableCollection)
		{
			item.PropertyChanged -= Cell_PropertyChanged;
		}
		DataTable.RemoveAt(DataTable.Count - 1);
		ColumnWidths.RemoveAt(RowHeights.Count - 1);
		RaiseSimpleDataChanged();
	}

	private void Cell_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		RaiseSimpleDataChanged();
	}

	public bool TryParse(XmlReader xmlReader)
	{
		while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			if (xmlReader.NodeType == XmlNodeType.Element)
			{
				if (xmlReader.LocalName.Equals("DataTable"))
				{
					if (TryParseDataTable(xmlReader, out var dataTable))
					{
						DataTable = dataTable;
						continue;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	private bool TryParseDataTable(XmlReader xmlReader, out ObservableCollection<ObservableCollection<PlainDataTableCell>> dataTable)
	{
		dataTable = new ObservableCollection<ObservableCollection<PlainDataTableCell>>();
		if (xmlReader.MoveToFirstAttribute())
		{
			while (xmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (xmlReader.LocalName == "HideHorizontalGridLines")
				{
					if (bool.TryParse(xmlReader.Value, out var result))
					{
						HideHorizontalGridLines = result;
					}
				}
				else if (xmlReader.LocalName == "HideVerticalGridLines")
				{
					if (bool.TryParse(xmlReader.Value, out var result2))
					{
						HideVerticalGridLines = result2;
					}
				}
				else if (xmlReader.LocalName == "ColumnWidths")
				{
					string[] array = xmlReader.Value.Split(new char[1] { ' ' });
					List<double> list = new List<double>();
					string[] array2 = array;
					foreach (string s in array2)
					{
						if (double.TryParse(s, out var result3))
						{
							list.Add(result3);
							continue;
						}
						return false;
					}
					ColumnWidths = list;
				}
				else if (xmlReader.LocalName == "RowHeights")
				{
					string[] array3 = xmlReader.Value.Split(new char[1] { ' ' });
					List<double> list2 = new List<double>();
					string[] array4 = array3;
					foreach (string s2 in array4)
					{
						if (double.TryParse(s2, out var result4))
						{
							list2.Add(result4);
							continue;
						}
						return false;
					}
					RowHeights = list2;
				}
				if (!xmlReader.MoveToNextAttribute())
				{
					break;
				}
			}
		}
		xmlReader.MoveToElement();
		if (!xmlReader.IsEmptyElement)
		{
			while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					if (xmlReader.LocalName.Equals("Row"))
					{
						if (TryParseRow(xmlReader, out var row))
						{
							dataTable.Add(row);
							continue;
						}
						return false;
					}
					return false;
				}
				return false;
			}
		}
		return true;
	}

	private bool TryParseRow(XmlReader xmlReader, out ObservableCollection<PlainDataTableCell> row)
	{
		row = new ObservableCollection<PlainDataTableCell>();
		if (!xmlReader.IsEmptyElement)
		{
			while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					if (xmlReader.LocalName.Equals("Cell"))
					{
						PlainDataTableCell plainDataTableCell = new PlainDataTableCell();
						ParseCell(xmlReader, plainDataTableCell);
						row.Add(plainDataTableCell);
						continue;
					}
					return false;
				}
				return false;
			}
		}
		return true;
	}

	private void ParseCell(XmlReader xmlReader, PlainDataTableCell cell)
	{
		if (!xmlReader.MoveToFirstAttribute())
		{
			return;
		}
		while (xmlReader.NodeType != XmlNodeType.EndElement)
		{
			if (xmlReader.LocalName == "Type")
			{
				if (Enum.TryParse<DataTableCellType>(xmlReader.Value, ignoreCase: true, out var result))
				{
					cell.DataTableCellType = result;
				}
			}
			else if (xmlReader.LocalName == "Text")
			{
				cell.Text = xmlReader.Value;
			}
			if (!xmlReader.MoveToNextAttribute())
			{
				break;
			}
		}
	}

	public void Generate(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("DataTable");
		xmlWriter.WriteAttributeString("HideHorizontalGridLines", HideHorizontalGridLines.ToString());
		xmlWriter.WriteAttributeString("HideVerticalGridLines", HideVerticalGridLines.ToString());
		xmlWriter.WriteAttributeString("ColumnWidths", string.Join(" ", ColumnWidths));
		xmlWriter.WriteAttributeString("RowHeights", string.Join(" ", RowHeights));
		foreach (ObservableCollection<PlainDataTableCell> item in DataTable)
		{
			VisitRow(xmlWriter, item);
		}
		xmlWriter.WriteEndElement();
	}

	private void VisitRow(XmlWriter xmlWriter, ObservableCollection<PlainDataTableCell> row)
	{
		xmlWriter.WriteStartElement("Row");
		foreach (PlainDataTableCell item in row)
		{
			WriteCell(xmlWriter, item);
		}
		xmlWriter.WriteEndElement();
	}

	private void WriteCell(XmlWriter xmlWriter, PlainDataTableCell cell)
	{
		xmlWriter.WriteStartElement("Cell");
		xmlWriter.WriteAttributeString("Type", cell.DataTableCellType.ToString());
		xmlWriter.WriteAttributeString("Text", cell.Text);
		xmlWriter.WriteEndElement();
	}
}
