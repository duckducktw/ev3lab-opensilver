namespace NationalInstruments.Web.NiDotComServices.Base;

public interface IServicePreValidate
{
	void ValidateAsync(ValidateComplete onComplete);
}
