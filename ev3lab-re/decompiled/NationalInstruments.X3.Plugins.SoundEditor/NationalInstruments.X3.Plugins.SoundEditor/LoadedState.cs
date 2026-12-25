using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class LoadedState : IdleState
{
	public LoadedState(ISoundEditor parent)
		: base(parent)
	{
	}

	public override void InitializeState()
	{
		_parent.PlayBarVisible = (Visibility)1;
		_parent.RecordEnabled = true;
		_parent.PlayEnabled = true;
		_parent.IsBusy = false;
		_parent.PlayOrStop = true;
		_parent.RecordOrStop = true;
		_parent.CanClose = true;
		_parent.StatusText = SoundEditorViewModel.readyText;
	}

	public override void MediaEnd()
	{
	}

	public override void ClickPlay(MediaElement mediaPlayer)
	{
		if (!_parent.Buffer.HasData)
		{
			return;
		}
		double num = _parent.Zoom.end - _parent.Zoom.start;
		double start = _parent.StartBarFraction * num + _parent.Zoom.start;
		double end = _parent.EndBarFraction * num + _parent.Zoom.start;
		try
		{
			using (MemoryStream ms = new MemoryStream())
			{
				_parent.Buffer.WriteWavToStream(ms, start, end);
				string b64 = Convert.ToBase64String(ms.ToArray());
				OpenSilver.Interop.ExecuteJavaScriptVoid(
					"try { if (window.__ev3Audio) { window.__ev3Audio.pause(); } window.__ev3Audio = new Audio('data:audio/wav;base64,' + $0); window.__ev3Audio.play().catch(function(){}); } catch(e) {}",
					b64);
			}
		}
		catch
		{
			_parent.StatusText = "Audio playback failed in browser.";
		}
	}

	public override void ClickLoad()
	{
		string localizedString = PluginHost.Environment.GetLocalizedString("SoundEditor", "ButtonSaveWarnCancel");
		string localizedString2 = PluginHost.Environment.GetLocalizedString("GeneralEditor", "OkButton");
		string localizedString3 = PluginHost.Environment.GetLocalizedString("MessagesWarningsErrors", "SoundEditorWarningOpeningClears");
		PluginHost.Environment.ShowMessageDialog(localizedString3, localizedString2, localizedString, string.Empty, (Action<IX3EditorDialogResponse>)((IX3EditorDialogResponse response) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)response == 1)
			{
				base.ClickLoad();
			}
		}));
	}

	public override void ClickRecord()
	{
		string localizedString = PluginHost.Environment.GetLocalizedString("SoundEditor", "ButtonSaveWarnCancel");
		string localizedString2 = PluginHost.Environment.GetLocalizedString("GeneralEditor", "OkButton");
		string localizedString3 = PluginHost.Environment.GetLocalizedString("MessagesWarningsErrors", "SoundEditorWarningRecordingClears");
		PluginHost.Environment.ShowMessageDialog(localizedString3, localizedString2, localizedString, string.Empty, (Action<IX3EditorDialogResponse>)((IX3EditorDialogResponse response) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)response == 1)
			{
				base.ClickRecord();
			}
		}));
	}

	public override void ClickSave(Action<bool> onComplete)
	{
		if (_parent.Buffer.Stream.Length == 0)
		{
			onComplete(obj: false);
			return;
		}
		PluginHost.Environment.ShowStringPromptDialog(PluginHost.Environment.GetLocalizedString("SoundEditor", "SaveDialogPrompt"), PluginHost.Environment.GetLocalizedString("SoundEditor", "SaveDialogOk"), PluginHost.Environment.FileNameRegexPattern, string.Format(PluginHost.Environment.GetLocalizedString("SoundEditor", "StringValidationFileName"), PluginHost.Environment.FileNameAllowedCharacters), PluginHost.Environment.MaxFileNameLength - ".rsf".Length, PluginHost.Environment.GetLocalizedString("SoundEditor", "SaveDialogTitle"), string.Empty, (Action<IX3EditorDialogResponse, string>)((IX3EditorDialogResponse response, string inputString) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			if ((int)response != 1)
			{
				onComplete(obj: false);
			}
			else
			{
				string fileName = inputString.Trim() + ".rsf";
				Action finishSave = () =>
				{
					double num = _parent.Zoom.end - _parent.Zoom.start;
					using (MemoryStream memoryStream = new MemoryStream())
					{
						_parent.Buffer.WriteRsoToStream(memoryStream, num * _parent.StartBarFraction + _parent.Zoom.start, num * _parent.EndBarFraction + _parent.Zoom.start);
						PluginHost.Environment.AddFileToCurrentProject(fileName, memoryStream.ToArray(), true);
					}
					onComplete(obj: true);
				};
				if (!PluginHost.Environment.IsFileNameForProjectUnique(fileName))
				{
					PluginHost.Environment.ShowWarningDialog(PluginHost.Environment.GetLocalizedString("SoundEditor", "ConfirmFileOverwriteDialogPrompt"), PluginHost.Environment.GetLocalizedString("SoundEditor", "ConfirmFileOverwriteDialogOk"), PluginHost.Environment.GetLocalizedString("SoundEditor", "ConfirmFileOverwriteDialogCancel"), (string)null, (Action<IX3EditorDialogResponse>)((IX3EditorDialogResponse val) =>
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						//IL_0002: Invalid comparison between Unknown and I4
						if ((int)val == 1)
						{
							finishSave();
						}
					}));
				}
				else
				{
					finishSave();
				}
			}
		}));
	}

	public override void ClickZoomOut()
	{
		if (_parent.ZoomStack.Count > 0)
		{
			_parent.Zoom = _parent.ZoomStack.Pop();
		}
		_parent.StartBarLocation = 0.0;
		_parent.EndBarLocation = ((BitmapSource)_parent.WaveformBitmap).PixelWidth;
		_parent.UpdateWaveform();
	}

	public override void ClickZoomIn()
	{
		double num = _parent.Zoom.end - _parent.Zoom.start;
		double start = _parent.Zoom.start;
		_parent.ZoomStack.Push(_parent.Zoom);
		_parent.Zoom = new ZoomRange
		{
			start = _parent.StartBarFraction * num + start,
			end = _parent.EndBarFraction * num + start
		};
		_parent.StartBarLocation = 0.0;
		_parent.EndBarLocation = ((BitmapSource)_parent.WaveformBitmap).PixelWidth;
		_parent.UpdateWaveform();
	}
}
