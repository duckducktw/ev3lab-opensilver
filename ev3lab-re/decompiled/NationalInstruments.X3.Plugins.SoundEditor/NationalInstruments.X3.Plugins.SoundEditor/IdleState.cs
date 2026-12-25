using System;
using System.IO;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public abstract class IdleState : SoundEditorState
{
	public IdleState(ISoundEditor parent)
		: base(parent)
	{
	}

	public override void ClickRecord()
	{
		if (OperatingSystem.IsBrowser())
		{
			_parent.StatusText = "Live microphone recording is not available in the browser build. Use Open to load a sound file.";
			return;
		}
		if (_parent.Mic.RequestDeviceAccess())
		{
			_parent.ClearAudio();
			_parent.ResetSelection();
			_parent.UpdateWaveform();
			try
			{
				_parent.Mic.StartRecording(_parent.Buffer.Sink);
				_parent.State = new RecordingState(_parent);
				return;
			}
			catch
			{
				_parent.StatusText = PluginHost.Environment.GetLocalizedString("FakeEmpire", "SoundEditorNoRecordingDeviceAvailable");
				return;
			}
		}
		_parent.StatusText = PluginHost.Environment.GetLocalizedString("FakeEmpire", "SoundEditorMicrophoneAccessDenied");
	}

	public override void ClickLoad()
	{
		IX3OpenFileDialog ofd = PluginHost.Environment.CreateOpenFileDialog();
		ofd.Filter = string.Format("{0} (*.rso,*.rsf,*.wav,*.mp3)|*.rso;*.rsf;*.wav;*.mp3", PluginHost.Environment.GetLocalizedString("SoundEditor", "AudioFilesFilter"));
		ofd.Multiselect = false;
		ofd.ShowDialog((Action<bool>)((bool result) =>
		{
			if (result)
			{
				FileInfo file = ofd.File;
				if (file.Length > 10240000)
				{
					_parent.StatusText = PluginHost.Environment.GetLocalizedString("FakeEmpire", "SoundEditorFileTooBig");
				}
				else
				{
					_parent.IsBusy = true;
					if (file.Extension.ToLowerInvariant().Equals(".mp3"))
					{
						_parent.StatusText = SoundEditorViewModel.loadingText;
						PluginHost.Environment.MP3ToWavConvert(file.FullName, (Action<byte[]>)((byte[] bytes) =>
						{
							try
							{
								Stream fs = new MemoryStream(bytes)
								{
									Position = 0L
								};
								_parent.Buffer.ReadFromFileStream(fs, WaveFileReader.only);
								_parent.ResetSelection();
								_parent.UpdateWaveform();
								_parent.State = new LoadedState(_parent);
							}
							catch (Exception e2)
							{
								_parent.State = new InitialState(_parent);
								_parent.ClearAudio();
								_parent.ResetSelection();
								_parent.UpdateWaveform();
								SetStatusMessage(e2, isMp3: true);
							}
							_parent.IsBusy = false;
						}));
					}
					else
					{
						try
						{
							Stream stream = file.OpenRead();
							if (file.Extension.ToLowerInvariant().Equals(".wav"))
							{
								_parent.Buffer.ReadFromFileStream(stream, WaveFileReader.only);
							}
							else
							{
								if (!file.Extension.ToLowerInvariant().Equals(".rso") && !file.Extension.ToLowerInvariant().Equals(".rsf"))
								{
									throw new Exception("Opened bad file!");
								}
								_parent.Buffer.ReadFromFileStream(stream, RsoFileReader.only);
							}
							stream.Close();
							_parent.ResetSelection();
							_parent.UpdateWaveform();
							_parent.State = new LoadedState(_parent);
						}
						catch (Exception e)
						{
							_parent.State = new InitialState(_parent);
							_parent.ClearAudio();
							_parent.ResetSelection();
							_parent.UpdateWaveform();
							SetStatusMessage(e, isMp3: false);
						}
						_parent.IsBusy = false;
					}
				}
			}
		}));
	}

	private void SetStatusMessage(Exception e, bool isMp3)
	{
		if (e.Message == "SoundEditorChannelError")
		{
			_parent.StatusText = PluginHost.Environment.GetLocalizedString("FakeEmpire", "SoundEditorChannelError");
		}
		else if (e.Message == "SoundEditorBitsPerSampleError")
		{
			_parent.StatusText = PluginHost.Environment.GetLocalizedString("FakeEmpire", "SoundEditorBitsPerSampleError");
		}
		else if (isMp3)
		{
			_parent.StatusText = PluginHost.Environment.GetLocalizedString("FakeEmpire", "SoundEditorCouldNotReadMP3");
		}
		else
		{
			_parent.StatusText = PluginHost.Environment.GetLocalizedString("FakeEmpire", "SoundEditorCouldNotReadWAV");
		}
	}
}
