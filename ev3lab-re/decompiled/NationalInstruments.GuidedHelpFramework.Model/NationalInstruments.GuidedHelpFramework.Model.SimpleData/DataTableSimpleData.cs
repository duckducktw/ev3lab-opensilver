using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Xml;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class DataTableSimpleData : AbstractSimpleData, IParseGenerateRaw, IUsesMediaDictionary, IInitialize
{
	public const string UserEditablePropertyName = "UserEditable";

	public const string HideHorizontalGridLinesPropertyName = "HideHorizontalGridLines";

	public const string HideVerticalGridLinesPropertyName = "HideVerticalGridLines";

	public const string ColumnWidthsPropertyName = "ColumnWidths";

	public const string RowHeightsPropertyName = "RowHeights";

	public const string DataTablePropertyName = "DataTable";

	private bool _userEditable;

	private bool _hideHorizontalGridLines;

	private bool _hideVerticalGridLines;

	private List<double> _columnWidths;

	private List<double> _rowHeights;

	private ObservableCollection<ObservableCollection<RichTextTitleSimpleData>> _dataTable;

	public override string Version => "0";

	public bool UserEditable
	{
		get
		{
			return _userEditable;
		}
		set
		{
			if (_userEditable == value)
			{
				return;
			}
			_userEditable = value;
			foreach (ObservableCollection<RichTextTitleSimpleData> item in DataTable)
			{
				foreach (RichTextTitleSimpleData item2 in item)
				{
					item2.SetUserEditableWithoutSimpleDataChanged(value);
				}
			}
			RaiseSimpleDataChanged();
			RaisePropertyChanged("UserEditable");
		}
	}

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
				RaiseSimpleDataChanged();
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
				RaiseSimpleDataChanged();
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

	public ObservableCollection<ObservableCollection<RichTextTitleSimpleData>> DataTable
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

	public DataTableSimpleData()
	{
		UniqueID = "DataTable";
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
		foreach (ObservableCollection<RichTextTitleSimpleData> item in DataTable)
		{
			foreach (RichTextTitleSimpleData item2 in item)
			{
				item2.PropertyChanged += Cell_PropertyChanged;
			}
		}
	}

	private void RemoveCellHandlers()
	{
		foreach (ObservableCollection<RichTextTitleSimpleData> item in DataTable)
		{
			foreach (RichTextTitleSimpleData item2 in item)
			{
				item2.PropertyChanged -= Cell_PropertyChanged;
			}
		}
	}

	private void SetupTable()
	{
		DataTable = new ObservableCollection<ObservableCollection<RichTextTitleSimpleData>>
		{
			new ObservableCollection<RichTextTitleSimpleData>
			{
				new RichTextTitleSimpleData(),
				new RichTextTitleSimpleData()
			},
			new ObservableCollection<RichTextTitleSimpleData>
			{
				new RichTextTitleSimpleData(),
				new RichTextTitleSimpleData()
			}
		};
		ColumnWidths = new List<double> { 80.0, 80.0 };
		RowHeights = new List<double> { 32.0, 32.0 };
		RaiseSimpleDataChanged();
	}

	public void AddRow()
	{
		foreach (ObservableCollection<RichTextTitleSimpleData> item in DataTable)
		{
			RichTextTitleSimpleData richTextTitleSimpleData = new RichTextTitleSimpleData();
			if (UserEditable)
			{
				richTextTitleSimpleData.SetUserEditableWithoutSimpleDataChanged(value: true);
			}
			richTextTitleSimpleData.PropertyChanged += Cell_PropertyChanged;
			item.Add(richTextTitleSimpleData);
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
		foreach (ObservableCollection<RichTextTitleSimpleData> item in DataTable)
		{
			item[item.Count - 1].PropertyChanged -= Cell_PropertyChanged;
			item.RemoveAt(item.Count - 1);
		}
		RowHeights.RemoveAt(RowHeights.Count - 1);
		RaiseSimpleDataChanged();
	}

	public void AddColumn()
	{
		ObservableCollection<RichTextTitleSimpleData> observableCollection = new ObservableCollection<RichTextTitleSimpleData>();
		for (int i = 0; i < DataTable[0].Count; i++)
		{
			RichTextTitleSimpleData richTextTitleSimpleData = new RichTextTitleSimpleData();
			if (UserEditable)
			{
				richTextTitleSimpleData.SetUserEditableWithoutSimpleDataChanged(value: true);
			}
			richTextTitleSimpleData.PropertyChanged += Cell_PropertyChanged;
			observableCollection.Add(richTextTitleSimpleData);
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
		ObservableCollection<RichTextTitleSimpleData> observableCollection = DataTable[DataTable.Count - 1];
		foreach (RichTextTitleSimpleData item in observableCollection)
		{
			item.PropertyChanged -= Cell_PropertyChanged;
		}
		DataTable.RemoveAt(DataTable.Count - 1);
		ColumnWidths.RemoveAt(ColumnWidths.Count - 1);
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

	private bool TryParseDataTable(XmlReader xmlReader, out ObservableCollection<ObservableCollection<RichTextTitleSimpleData>> dataTable)
	{
		dataTable = new ObservableCollection<ObservableCollection<RichTextTitleSimpleData>>();
		if (xmlReader.MoveToFirstAttribute())
		{
			while (xmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (xmlReader.LocalName == "UserEditable")
				{
					if (bool.TryParse(xmlReader.Value, out var result))
					{
						UserEditable = result;
					}
				}
				else if (xmlReader.LocalName == "HideHorizontalGridLines")
				{
					if (bool.TryParse(xmlReader.Value, out var result2))
					{
						HideHorizontalGridLines = result2;
					}
				}
				else if (xmlReader.LocalName == "HideVerticalGridLines")
				{
					if (bool.TryParse(xmlReader.Value, out var result3))
					{
						HideVerticalGridLines = result3;
					}
				}
				else if (xmlReader.LocalName == "ColumnWidths")
				{
					string[] array = xmlReader.Value.Split(new char[1] { ' ' });
					List<double> list = new List<double>();
					string[] array2 = array;
					foreach (string s in array2)
					{
						if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var result4))
						{
							list.Add(result4);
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
						if (double.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out var result5))
						{
							list2.Add(result5);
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

	private static bool TryParseRow(XmlReader xmlReader, out ObservableCollection<RichTextTitleSimpleData> row)
	{
		row = new ObservableCollection<RichTextTitleSimpleData>();
		if (!xmlReader.IsEmptyElement)
		{
			while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					if (xmlReader.LocalName.Equals("Cell"))
					{
						RichTextTitleSimpleData richTextTitleSimpleData = new RichTextTitleSimpleData();
						richTextTitleSimpleData.TryParse(xmlReader);
						row.Add(richTextTitleSimpleData);
						continue;
					}
					return false;
				}
				return false;
			}
		}
		return true;
	}

	public void Generate(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("DataTable");
		xmlWriter.WriteAttributeString("UserEditable", UserEditable.ToString());
		xmlWriter.WriteAttributeString("HideHorizontalGridLines", HideHorizontalGridLines.ToString());
		xmlWriter.WriteAttributeString("HideVerticalGridLines", HideVerticalGridLines.ToString());
		xmlWriter.WriteAttributeString("ColumnWidths", string.Join(" ", ColumnWidths));
		xmlWriter.WriteAttributeString("RowHeights", string.Join(" ", RowHeights));
		foreach (ObservableCollection<RichTextTitleSimpleData> item in DataTable)
		{
			VisitRow(xmlWriter, item);
		}
		xmlWriter.WriteEndElement();
	}

	private void VisitRow(XmlWriter xmlWriter, ObservableCollection<RichTextTitleSimpleData> row)
	{
		xmlWriter.WriteStartElement("Row");
		foreach (RichTextTitleSimpleData item in row)
		{
			WriteCell(xmlWriter, item);
		}
		xmlWriter.WriteEndElement();
	}

	private void WriteCell(XmlWriter xmlWriter, RichTextTitleSimpleData cell)
	{
		xmlWriter.WriteStartElement("Cell");
		cell.Generate(xmlWriter);
		xmlWriter.WriteEndElement();
	}

	public IEnumerable<string> GetFileNameList()
	{
		if (DataTable == null)
		{
			return new List<string>();
		}
		IEnumerable<string> enumerable = new List<string>();
		foreach (ObservableCollection<RichTextTitleSimpleData> item in DataTable)
		{
			foreach (RichTextTitleSimpleData item2 in item)
			{
				enumerable = enumerable.Concat(item2.GetFileNameList());
			}
		}
		return enumerable;
	}
}
