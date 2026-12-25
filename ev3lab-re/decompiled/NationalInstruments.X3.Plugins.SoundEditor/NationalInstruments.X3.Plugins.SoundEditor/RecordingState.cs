using System;
using System.Windows;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class RecordingState : SoundEditorState
{
	private const string SecondsFormat = ".0";

	private bool stopped;

	public RecordingState(ISoundEditor parent)
		: base(parent)
	{
	}

	public override void InitializeState()
	{
		_parent.PlayBarVisible = (Visibility)1;
		_parent.RecordEnabled = true;
		_parent.PlayEnabled = false;
		_parent.IsBusy = true;
		_parent.PlayOrStop = true;
		_parent.RecordOrStop = false;
		_parent.CanClose = false;
	}

	public override void ClickRecord()
	{
		StopRecording();
		stopped = true;
		_parent.StatusText = string.Format(PluginHost.Environment.GetLocalizedString("SoundEditor", "StatusRecorded"), _parent.Buffer.TotalTimeSeconds.ToString(".0"));
	}

	public override void SampleArrive()
	{
		_parent.UpdateWaveform();
		double remaining = Math.Max(_parent.MaxLoaded - _parent.Buffer.TotalTimeSeconds, 0.0);
		if (remaining > 0.0)
		{
			_parent.Dispatcher.BeginInvoke((Action)(() =>
			{
				if (!stopped)
				{
					_parent.StatusText = string.Format(PluginHost.Environment.GetLocalizedString("SoundEditor", "StatusRecording"), remaining.ToString(".0"));
				}
			}));
		}
		else
		{
			_parent.Dispatcher.BeginInvoke((Action)StopRecording);
		}
	}

	private void StopRecording()
	{
		_parent.Mic.StopRecording();
		if (_parent.Buffer.HasData)
		{
			_parent.State = new LoadedState(_parent);
			return;
		}
		_parent.State = new InitialState(_parent);
		_parent.ClearAudio();
		_parent.ResetSelection();
		_parent.UpdateWaveform();
	}
}
