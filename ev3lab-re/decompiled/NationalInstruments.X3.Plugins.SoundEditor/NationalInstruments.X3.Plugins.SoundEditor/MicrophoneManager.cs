using System;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class MicrophoneManager
{
	public bool RequestDeviceAccess()
	{
		// OpenSilver/WASM port: Silverlight CaptureDeviceConfiguration/AudioSink is unavailable.
		return false;
	}

	public void StartRecording(object sink)
	{
		throw new NotSupportedException("Live microphone recording is not available in the browser build.");
	}

	public void StopRecording()
	{
	}
}
