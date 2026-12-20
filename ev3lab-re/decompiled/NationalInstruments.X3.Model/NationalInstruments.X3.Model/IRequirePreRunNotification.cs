using System;

namespace NationalInstruments.X3.Model;

public interface IRequirePreRunNotification
{
	void GoingToRun(Action action);
}
