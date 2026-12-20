using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public partial class GeneralOperationContainer : UserControl, INotifyPropertyChanged
{
	private const int RefreshInterval = 2000;

	private readonly DispatcherTimer _refreshTimer;

	private Stream _fs;

	private List<IProvideDebuggingMessage> _debuggingMessageLogger = new List<IProvideDebuggingMessage>();

	private bool _isStarted;



	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<IProvideDebuggingMessage> DebuggingMessageLogger => _debuggingMessageLogger;

	public bool StartLog
	{
		get
		{
			return _isStarted;
		}
		set
		{
			if (_isStarted != value)
			{
				_isStarted = value;
				((ContentControl)_log).Content = (_isStarted ? "Stop Logging" : "Start logging");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public GeneralOperationContainer()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		InitializeComponent();
		_refreshTimer = new DispatcherTimer();
		_refreshTimer.Interval = TimeSpan.FromMilliseconds(2000.0);
	}

	~GeneralOperationContainer()
	{
		try
		{
			if (_fs != null)
			{
				_fs.Close();
				_fs.Dispose();
			}
		}
		finally
		{
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void NotifyPropertyChanged(string info)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(info));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void LogButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		if (!StartLog)
		{
			SaveFileDialog val = new SaveFileDialog();
			val.Filter = "Text Files (.txt)|*.txt|All Files|*.*";
			val.FilterIndex = 1;
			if (val.ShowDialog() == true)
			{
				_fs = val.OpenFile();
				StartLog = true;
				_refreshTimer.Tick += LogInformations;
				_refreshTimer.Start();
			}
		}
		else
		{
			_refreshTimer.Stop();
			_refreshTimer.Tick -= LogInformations;
			_fs.Close();
			_fs.Dispose();
			StartLog = false;
		}
	}

	private void LogInformations(object sender, EventArgs e)
	{
		if (_fs == null)
		{
			return;
		}
		byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true).GetBytes(Environment.NewLine + DateTime.Now.ToString() + Environment.NewLine);
		_fs.Write(bytes, 0, bytes.Length);
		foreach (IProvideDebuggingMessage item in _debuggingMessageLogger)
		{
			item.Log(_fs);
		}
		_fs.Flush();
	}

}
