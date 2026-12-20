using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using NationalInstruments.Controls;

namespace NationalInstruments.PlatformFramework.Diagnostics;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "GPU", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "GPU", Justification = "TODO")]
[Export("NationalInstruments.PlatformFramework.Diagnostics.Debugging.ToolWindow", typeof(UIElement))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public partial class GPUPerformanceCounter : UserControl, INotifyPropertyChanged, IProvideDebuggingMessage
{
	private int _fps;

	private DateTime _lastTime;

	private Settings _settings;












	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "GPU", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "GPU", Justification = "TODO")]
	public Settings GPUSettings
	{
		get
		{
			return _settings;
		}
		set
		{
			_settings = value;
			OnPropertyChanged("GPUSettings");
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public GPUPerformanceCounter()
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = this;
		CompositionTarget.Rendering += CompositionTarget_Rendering;
		_lastTime = DateTime.Now;
		GPUSettings = Application.Current.Host.Settings;
		_maxFramText.Value = _settings.MaxFrameRate;
		_enableGPUAccelerationControl.Value = _settings.EnableGPUAcceleration;
		if (!_enableGPUAccelerationControl.Value)
		{
			((UIElement)_enableCacheVisualizationControl).Visibility = (Visibility)1;
			((UIElement)_enableFrameRateCounterControl).Visibility = (Visibility)1;
		}
		else
		{
			((UIElement)_toolTipsForGPUSetting).Visibility = (Visibility)1;
		}
	}

	private void CompositionTarget_Rendering(object sender, EventArgs e)
	{
		if ((DateTime.Now - _lastTime).Seconds >= 1)
		{
			_currentFrameText.Text = _fps.ToString(CultureInfo.CurrentCulture);
			_fps = -1;
			_lastTime = _lastTime.AddSeconds(1.0);
		}
		_fps++;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void MaxFrameRate_ValueChange(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		_settings.MaxFrameRate = (int)_maxFramText.Value;
	}

	private void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	public void Log(Stream source)
	{
		string s = "Silverlight Frame Rate: " + _currentFrameText.Text + Environment.NewLine;
		byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true).GetBytes(s);
		source.Write(bytes, 0, bytes.Length);
	}

}
