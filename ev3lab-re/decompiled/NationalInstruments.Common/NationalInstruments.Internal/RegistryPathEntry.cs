namespace NationalInstruments.Internal;

internal class RegistryPathEntry
{
	private string _registryPath;

	private string _keyName;

	private string _appendFilePath;

	public string RegistyPath => _registryPath;

	public string KeyName => _keyName;

	public string AppendFilePath => _appendFilePath;

	public RegistryPathEntry(string registryPath)
		: this(registryPath, string.Empty)
	{
	}

	public RegistryPathEntry(string registryPath, string keyName)
		: this(registryPath, keyName, string.Empty)
	{
	}

	public RegistryPathEntry(string registryPath, string keyName, string appendFilePath)
	{
		_registryPath = registryPath;
		_keyName = keyName;
		_appendFilePath = appendFilePath;
	}
}
