using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;

namespace NationalInstruments.X3.ClientInterfaces;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Constructable", Justification = "TODO")]
public class ConstructableOpenReadCompletedEventArgs : AsyncCompletedEventArgs
{
	private Stream _result;

	public Stream Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return _result;
		}
		private set
		{
			_result = value;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "cancelled", Justification = "TODO")]
	public ConstructableOpenReadCompletedEventArgs(Stream result, Exception error, bool cancelled, object userState)
		: base(error, cancelled, userState)
	{
		Result = result;
	}

	public ConstructableOpenReadCompletedEventArgs(OpenReadCompletedEventArgs e)
		: base(e.Error, e.Cancelled, e.UserState)
	{
		if (!e.Cancelled && e.Error == null)
		{
			Result = e.Result;
		}
	}
}
