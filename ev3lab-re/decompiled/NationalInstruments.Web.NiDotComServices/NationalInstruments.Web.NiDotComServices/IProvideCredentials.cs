using System;

namespace NationalInstruments.Web.NiDotComServices;

public interface IProvideCredentials
{
	bool CanProvideCredentials { get; }

	void GetCredentials(bool forceNewCredentials, Action<Credentials> onComplete);
}
