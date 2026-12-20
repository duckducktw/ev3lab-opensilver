using System;
using System.Windows;

namespace System.Windows.Media
{
    public enum CaptureState { Stopped = 0, Started = 1 }

    public class VideoCaptureDevice { }

    public class CaptureImageCompletedEventArgs : System.ComponentModel.AsyncCompletedEventArgs
    {
        public CaptureImageCompletedEventArgs() : base(null, false, null) { }
        public System.Windows.Media.Imaging.WriteableBitmap Result { get; set; }
    }

    public class CaptureSource
    {
        public VideoCaptureDevice VideoCaptureDevice { get; set; }
        public CaptureState State => CaptureState.Stopped;
        public event EventHandler<CaptureImageCompletedEventArgs> CaptureImageCompleted;
        public event EventHandler<ExceptionRoutedEventArgs> CaptureFailed;
        public void Start() { }
        public void Stop() { }
        public void CaptureImageAsync() { }
    }

    public static class CaptureDeviceConfiguration
    {
        public static bool AllowedDeviceAccess => false;
        public static bool RequestDeviceAccess() => false;
        public static VideoCaptureDevice GetDefaultVideoCaptureDevice() => null;
    }

    public static class VideoBrushCaptureExtensions
    {
        public static void SetSource(this VideoBrush brush, CaptureSource source) { }
    }
}
