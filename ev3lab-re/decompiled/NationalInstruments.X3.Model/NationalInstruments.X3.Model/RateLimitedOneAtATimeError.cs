using System;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Model;

public class RateLimitedOneAtATimeError
{
	private const double RateLimit = 10.0;

	private string _message;

	private bool _isOpen;

	private DateTime? _lastDismissTime;

	private object _synchronization = new object();

	public RateLimitedOneAtATimeError(string message)
	{
		_message = message;
	}

	public void Show()
	{
		DateTime now = DateTime.Now;
		lock (_synchronization)
		{
			if (_isOpen || (_lastDismissTime.HasValue && (now - _lastDismissTime.Value).TotalSeconds < 10.0))
			{
				return;
			}
			_isOpen = true;
		}
		MessageDialog.ShowError(_message, GeneralEditor.OkButton, () =>
		{
			lock (_synchronization)
			{
				_isOpen = false;
				_lastDismissTime = DateTime.Now;
			}
		});
	}
}
