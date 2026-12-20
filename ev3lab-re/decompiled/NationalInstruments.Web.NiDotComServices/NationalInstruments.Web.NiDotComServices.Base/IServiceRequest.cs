namespace NationalInstruments.Web.NiDotComServices.Base;

public interface IServiceRequest
{
	void GetRequestStreamAsync(GetStreamComplete getComplete);

	void GetResponseStreamAsync(GetStreamComplete getComplete);
}
