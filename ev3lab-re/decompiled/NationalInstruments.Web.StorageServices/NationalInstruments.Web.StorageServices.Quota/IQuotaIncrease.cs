namespace NationalInstruments.Web.StorageServices.Quota;

public interface IQuotaIncrease : IQuota
{
	void IncreaseQuota(long bytes);
}
