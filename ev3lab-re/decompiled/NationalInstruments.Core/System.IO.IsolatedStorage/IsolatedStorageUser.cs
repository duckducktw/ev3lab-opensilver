namespace System.IO.IsolatedStorage;

internal class IsolatedStorageUser
{
	public IsolatedStorageFile DefaultStorage(IsolatedStorageScope scope)
	{
		if (!IsolatedStorageFile.IsEnabled)
		{
			throw new IsolatedStorageException("Isolated storage has been disabled.");
		}
		IsolatedStorageFile result = null;
		if ((scope & (IsolatedStorageScope.Assembly | IsolatedStorageScope.Application)) != 0)
		{
			result = IsolatedStorageFile.GetUserStoreForApplication();
		}
		else if ((scope & IsolatedStorageScope.Domain) == IsolatedStorageScope.Domain)
		{
			result = IsolatedStorageFile.GetUserStoreForSite();
		}
		else if ((scope & IsolatedStorageScope.User) == IsolatedStorageScope.User)
		{
			result = IsolatedStorageFile.GetUserStoreForApplication();
		}
		return result;
	}
}
