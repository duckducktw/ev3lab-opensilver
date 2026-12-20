using System.IO;

namespace NationalInstruments.Web.StorageServices.Project;

public class ZipData
{
	public Stream Stream { get; private set; }

	public string Name { get; private set; }

	public ZipData(string name, Stream stream)
	{
		Name = name;
		Stream = stream;
	}
}
