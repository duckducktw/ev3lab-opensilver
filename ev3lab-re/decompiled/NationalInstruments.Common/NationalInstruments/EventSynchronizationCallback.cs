using System;

namespace NationalInstruments;

public delegate void EventSynchronizationCallback<TEventArgs>(TEventArgs e) where TEventArgs : EventArgs;
