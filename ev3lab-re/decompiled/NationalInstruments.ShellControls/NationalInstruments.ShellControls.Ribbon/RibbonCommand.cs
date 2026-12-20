using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonCommand : RoutedCommand, INotifyPropertyChanged
{
	private CommandBinding _commandBinding;

	private ImageSource _largeImageSource;

	private ImageSource _smallImageSource;

	private string _labelTitle;

	private string _toolTipDescription;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ExecutedRoutedEventHandler _executed;

	public ImageSource LargeImageSource
	{
		get
		{
			return _largeImageSource;
		}
		set
		{
			if (value != _largeImageSource)
			{
				_largeImageSource = value;
				NotifyPropertyChanged("LargeImageSource");
			}
		}
	}

	public ImageSource SmallImageSource
	{
		get
		{
			return _smallImageSource;
		}
		set
		{
			if (value != _smallImageSource)
			{
				_smallImageSource = value;
				NotifyPropertyChanged("SmallImageSource");
			}
		}
	}

	public string LabelTitle
	{
		get
		{
			return _labelTitle;
		}
		set
		{
			if (value != _labelTitle)
			{
				_labelTitle = value;
				NotifyPropertyChanged("LabelTitle");
			}
		}
	}

	public string ToolTipDescription
	{
		get
		{
			return _toolTipDescription;
		}
		set
		{
			if (value != _toolTipDescription)
			{
				_toolTipDescription = value;
				NotifyPropertyChanged("ToolTipDescription");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event ExecutedRoutedEventHandler Executed
	{
		add
		{
			if (_commandBinding == null)
			{
				_commandBinding = new CommandBinding(this, value);
			}
			else
			{
				_commandBinding.Executed -= value;
				_commandBinding.Executed += value;
			}
			_executed = value;
		}
		remove
		{
			if (_commandBinding != null)
			{
				_commandBinding.Executed -= value;
			}
			_executed = null;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public RibbonCommand()
	{
	}

	public RibbonCommand(string name, Type ownerType)
		: base(name, ownerType, null)
	{
	}

	private void NotifyPropertyChanged(string info)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(info));
		}
	}
}
