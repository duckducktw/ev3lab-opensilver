using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.StorageServices.Quota;

public class GetQuotaCompletedEventArgs : AsyncCompletedEventArgs
{
	private long _availableQuotaBytes;

	private long _usedQuotaBytes;

	private long _totalQuotaBytes;

	public long AvailableQuotaBytes
	{
		get
		{
			RaiseExceptionIfNecessary();
			return _availableQuotaBytes;
		}
	}

	public long UsedQuotaBytes
	{
		get
		{
			RaiseExceptionIfNecessary();
			return _usedQuotaBytes;
		}
	}

	public long TotalQuotaBytes
	{
		get
		{
			RaiseExceptionIfNecessary();
			return _totalQuotaBytes;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "cancelled", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "userstate", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "e", Justification = "TODO")]
	public GetQuotaCompletedEventArgs(long availableQuotaBytes, long usedQuotaBytes, long totalQuotaBytes, Exception e, bool cancelled, object userstate)
		: base(e, cancelled, userstate)
	{
		_availableQuotaBytes = availableQuotaBytes;
		_usedQuotaBytes = usedQuotaBytes;
		_totalQuotaBytes = totalQuotaBytes;
	}
}
