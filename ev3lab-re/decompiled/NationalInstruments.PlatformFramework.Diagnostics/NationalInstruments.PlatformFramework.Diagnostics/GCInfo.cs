using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace NationalInstruments.PlatformFramework.Diagnostics;

[Export("NationalInstruments.PlatformFramework.Diagnostics.Debugging.ToolWindow", typeof(UIElement))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public partial class GCInfo : UserControl, INotifyPropertyChanged, IProvideDebuggingMessage
{
	private const int RefreshInterval = 2000;

	private readonly DispatcherTimer _refreshTimer;

	private int _maxGeneration;

	private long _memoryUsage;

	private long _maxMemoryUsage;

	private ObservableCollection<string> _collectionNumbers = new ObservableCollection<string>();





	public int MaxGeneration
	{
		get
		{
			return _maxGeneration;
		}
		set
		{
			_maxGeneration = value;
			NotifyPropertyChanged("MaxGeneration");
		}
	}

	public long MemoryUsage
	{
		get
		{
			return _memoryUsage;
		}
		set
		{
			_memoryUsage = value;
			if (_memoryUsage > _maxMemoryUsage)
			{
				MaxMemoryUsage = _memoryUsage;
				NotifyPropertyChanged("MaxMemoryUsage");
			}
			NotifyPropertyChanged("MemoryUsage");
		}
	}

	public long MaxMemoryUsage
	{
		get
		{
			return _maxMemoryUsage;
		}
		set
		{
			_maxMemoryUsage = value;
			NotifyPropertyChanged("MaxMemoryUsage");
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<string> CollectionNumbers
	{
		get
		{
			return _collectionNumbers;
		}
		set
		{
			_collectionNumbers = value;
			NotifyPropertyChanged("CollectionNumbers");
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public GCInfo()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		_refreshTimer = new DispatcherTimer();
		_refreshTimer.Interval = TimeSpan.FromMilliseconds(2000.0);
		_refreshTimer.Tick += RefreshTimer_Tick;
		InitializeComponent();
		((FrameworkElement)this).Loaded += GC_Info_Loaded;
		((FrameworkElement)this).Unloaded += GC_Info_UnLoaded;
		((FrameworkElement)_memUsage).DataContext = this;
		((FrameworkElement)_maxMemUsage).DataContext = this;
		((FrameworkElement)_collectionTable).DataContext = this;
	}

	private void GC_Info_Loaded(object sender, RoutedEventArgs e)
	{
		_refreshTimer.Start();
		GetGCInformation();
	}

	private void GC_Info_UnLoaded(object sender, RoutedEventArgs e)
	{
		_refreshTimer.Stop();
	}

	private void RefreshTimer_Tick(object sender, EventArgs e)
	{
		GetGCInformation();
	}

	private void GetGCInformation()
	{
		MaxGeneration = GC.MaxGeneration;
		MemoryUsage = GC.GetTotalMemory(forceFullCollection: false) / 1024;
		((UIElement)_collectionTable).Visibility = (Visibility)1;
	}

	private void NotifyPropertyChanged(string info)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(info));
		}
	}

	public void Log(Stream source)
	{
		string s = "Memory Usage: " + _memUsage.Text + Environment.NewLine;
		byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true).GetBytes(s);
		source.Write(bytes, 0, bytes.Length);
	}

}
