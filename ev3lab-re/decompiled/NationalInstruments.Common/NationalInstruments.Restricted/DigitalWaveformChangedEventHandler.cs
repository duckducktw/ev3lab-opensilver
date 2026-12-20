using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public delegate void DigitalWaveformChangedEventHandler(object sender, DigitalWaveformChangedEventArgs e);
