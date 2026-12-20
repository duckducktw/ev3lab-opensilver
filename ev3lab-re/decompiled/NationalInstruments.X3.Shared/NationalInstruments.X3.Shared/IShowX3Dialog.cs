using System;

namespace NationalInstruments.X3.Shared;

public interface IShowX3Dialog
{
	void ShowErrorDialog(ErrorType errorType);

	void ShowCrashDialog(string crashPath, Action action);
}
