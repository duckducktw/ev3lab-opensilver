using System.ComponentModel;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class PlainDataTableCell : INotifyPropertyChanged
{
	public const string DataTableCellTypePropertyName = "DataTableCellType";

	public const string TextPropertyName = "Text";

	private DataTableCellType _dataTableCellType;

	private string _text;

	public DataTableCellType DataTableCellType
	{
		get
		{
			return _dataTableCellType;
		}
		set
		{
			if (_dataTableCellType != value)
			{
				_dataTableCellType = value;
				SetupText(_dataTableCellType);
				RaisePropertyChanged("DataTableCellType");
			}
		}
	}

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			if (!(_text == value))
			{
				_text = value;
				RaisePropertyChanged("Text");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public PlainDataTableCell()
	{
	}

	public PlainDataTableCell(DataTableCellType dataTableCellType)
	{
		DataTableCellType = dataTableCellType;
	}

	private void SetupText(DataTableCellType dataTableCellType)
	{
		switch (dataTableCellType)
		{
		case DataTableCellType.TopLabel:
		case DataTableCellType.SideLabel:
			Text = "Label";
			break;
		case DataTableCellType.None:
		case DataTableCellType.String:
			Text = "Text";
			break;
		}
	}

	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
