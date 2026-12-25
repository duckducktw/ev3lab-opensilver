using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public interface ISoundEditor
{
	Dispatcher Dispatcher { get; }

	AudioBuffer Buffer { get; }

	MicrophoneManager Mic { get; }

	ZoomRange Zoom { get; set; }

	Stack<ZoomRange> ZoomStack { get; }

	double MaxLoaded { get; }

	bool RecordEnabled { get; set; }

	bool PlayEnabled { get; set; }

	bool PlayOrStop { get; set; }

	bool RecordOrStop { get; set; }

	bool CanClose { get; set; }

	double PlayBarLocation { get; set; }

	Visibility PlayBarVisible { get; set; }

	bool IsBusy { get; set; }

	double StartBarFraction { get; }

	double StartBarLocation { get; set; }

	double EndBarFraction { get; }

	double EndBarLocation { get; set; }

	SoundEditorState State { get; set; }

	string StatusText { get; set; }

	WriteableBitmap WaveformBitmap { get; set; }

	void ResetSelection();

	void UpdateWaveform();

	void ClearAudio();
}
