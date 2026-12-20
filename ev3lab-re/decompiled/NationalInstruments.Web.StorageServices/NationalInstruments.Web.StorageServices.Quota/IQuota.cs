using System;

namespace NationalInstruments.Web.StorageServices.Quota;

public interface IQuota
{
	event EventHandler<GetQuotaCompletedEventArgs> GetQuotaCompleted;

	void GetQuotaAsync(object userState);
}
