using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace NationalInstruments.X3.X3VI.Design.View.MyBlockBuilder;

public class MyBlockBuilderViewModel : INotifyPropertyChanged
{
	public const string NamePropertyName = "Name";

	public const string DescriptionPropertyName = "Description";

	public const string IconUriPropertyName = "IconUri";

	public const string CurrentTerminalPropertyName = "CurrentTerminal";

	public const string TerminalsPropertyName = "Terminals";

	private string _name;

	private string _description;

	private Uri _iconUri;

	private MyBlockBuilderTerminalViewModel _currentTerminal;

	private ObservableCollection<MyBlockBuilderTerminalViewModel> _terminals;

	public string NameOriginalValue { get; set; }

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (!(_name == value))
			{
				string text = value;
				if (text.Length > 26)
				{
					text = text.Substring(0, 26);
				}
				_name = text;
				RaisePropertyChanged("Name");
			}
		}
	}

	public bool IsNewMyBlock { get; set; }

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			if (!(_description == value))
			{
				_description = value;
				RaisePropertyChanged("Description");
			}
		}
	}

	public Uri IconUri
	{
		get
		{
			return _iconUri;
		}
		set
		{
			if (!(_iconUri == value))
			{
				_iconUri = value;
				RaisePropertyChanged("IconUri");
			}
		}
	}

	public MyBlockBuilderTerminalViewModel CurrentTerminal
	{
		get
		{
			return _currentTerminal;
		}
		set
		{
			if (_currentTerminal != value)
			{
				_currentTerminal = value;
				RaisePropertyChanged("CurrentTerminal");
			}
		}
	}

	public ObservableCollection<MyBlockBuilderTerminalViewModel> Terminals
	{
		get
		{
			return _terminals;
		}
		private set
		{
			if (_terminals != value)
			{
				_terminals = value;
				RaisePropertyChanged("Terminals");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public MyBlockBuilderViewModel()
	{
		Terminals = new ObservableCollection<MyBlockBuilderTerminalViewModel>();
	}

	protected void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
