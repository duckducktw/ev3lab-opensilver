using System;

namespace NationalInstruments.X3.Base;

public interface IPage
{
	event EventHandler<EventArgs> RootAppLostFocus;
}
