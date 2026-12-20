using ICSharpCode.SharpZipLib.Silverlight.Core;

namespace Salient.SharpZipLib.Core;

public class IsolatedPathFilter : IScanFilter
{
	private readonly NameFilter nameFilter_;

	public IsolatedPathFilter(string filter)
	{
		nameFilter_ = new NameFilter(filter);
	}

	public virtual bool IsMatch(string name)
	{
		bool result = false;
		if (name != null)
		{
			result = nameFilter_.IsMatch(name);
		}
		return result;
	}
}
