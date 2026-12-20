namespace NationalInstruments.Web.StorageServices.Internal;

internal class LocalClientArgs : ClientArgs
{
	public LocalClientArgs()
		: base(StorageType.LocalStorage)
	{
	}
}
