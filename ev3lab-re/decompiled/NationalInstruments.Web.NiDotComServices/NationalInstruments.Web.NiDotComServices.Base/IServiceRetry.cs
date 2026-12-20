namespace NationalInstruments.Web.NiDotComServices.Base;

public interface IServiceRetry<T> : IServicePreValidate
{
	bool ShouldRetry(ServiceCompletedArgs<T> args);
}
