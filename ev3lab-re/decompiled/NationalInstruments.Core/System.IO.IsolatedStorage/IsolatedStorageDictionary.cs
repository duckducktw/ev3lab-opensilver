using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.IO.IsolatedStorage;

public class IsolatedStorageDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IXmlSerializable, IDisposable
{
	public delegate IsolatedStorageFile StorageProviderCallback(IsolatedStorageScope scope);

	private static readonly Dictionary<string, object> _openDictionaryMap = new Dictionary<string, object>();

	private SerializableDictionary<TKey, TValue> _dictionary;

	private string _fileName;

	private IsolatedStorageScope _storageScope = IsolatedStorageScope.User | IsolatedStorageScope.Assembly;

	private bool _saveOnDestruct;

	private bool _lockedFile;

	private bool _closed;

	public IsolatedStorageScope StorageScope
	{
		get
		{
			return _storageScope;
		}
		set
		{
			_storageScope = value;
		}
	}

	public bool SaveOnDestruct
	{
		get
		{
			return _saveOnDestruct;
		}
		set
		{
			_saveOnDestruct = value;
		}
	}

	public bool LockedFile
	{
		get
		{
			return _lockedFile;
		}
		set
		{
			if (!_lockedFile)
			{
				_lockedFile = value;
			}
			else if (!value)
			{
				throw new InvalidOperationException("This dictionary is locked, and cannot be unlocked.");
			}
		}
	}

	public string FileName
	{
		get
		{
			return _fileName;
		}
		set
		{
			if (LockedFile)
			{
				throw new InvalidOperationException("This dictionary is locked.  Cannot change FileName.");
			}
			if (string.IsNullOrEmpty(FileName))
			{
				_fileName = value;
				return;
			}
			Close(_saveOnDestruct);
			_fileName = value;
			_closed = false;
			Reload();
			_openDictionaryMap.Add(FileName, this);
		}
	}

	public ICollection<TKey> Keys => _dictionary.Keys;

	public ICollection<TValue> Values => _dictionary.Values;

	public TValue this[TKey key]
	{
		get
		{
			return _dictionary[key];
		}
		set
		{
			_dictionary[key] = value;
		}
	}

	public int Count => _dictionary.Count;

	public bool IsReadOnly => false;

	public IsolatedStorageDictionary()
		: this(string.Empty)
	{
	}

	public IsolatedStorageDictionary(string fileName)
		: this(fileName, false)
	{
	}

	public IsolatedStorageDictionary(string fileName, bool saveOnExit)
		: this(fileName, saveOnExit, IsolatedStorageScope.User | IsolatedStorageScope.Assembly)
	{
	}

	public IsolatedStorageDictionary(string fileName, bool saveOnExit, IsolatedStorageScope scope)
	{
		_dictionary = new SerializableDictionary<TKey, TValue>();
		_fileName = fileName;
		StorageScope = scope;
		SaveOnDestruct = saveOnExit;
		if (!CheckOpenDictionaryMap())
		{
			_dictionary = new SerializableDictionary<TKey, TValue>();
			Load();
			_openDictionaryMap.Add(fileName, this);
		}
		Application.Current.Exit += Current_Exit;
	}

	~IsolatedStorageDictionary()
	{
		Dispose(disposeAll: false);
	}

	private bool CheckOpenDictionaryMap()
	{
		if (_openDictionaryMap.ContainsKey(FileName))
		{
			if (_openDictionaryMap[FileName] != null && _openDictionaryMap[FileName].GetType().Equals(GetType()))
			{
				_dictionary = (_openDictionaryMap[FileName] as IsolatedStorageDictionary<TKey, TValue>)._dictionary;
				return true;
			}
			throw new InvalidOperationException("Cannot open another IsolatedStorageDictionary with that filename.  One with a different type is already using that file.");
		}
		return false;
	}

	public bool Close(bool saveChanges)
	{
		if (!_closed && _dictionary != null && _openDictionaryMap.ContainsKey(FileName) && _openDictionaryMap[FileName].Equals(this))
		{
			if (saveChanges)
			{
				Save();
			}
			_closed = true;
			SaveOnDestruct = false;
			_openDictionaryMap.Remove(FileName);
			return true;
		}
		return false;
	}

	private void Current_Exit(object sender, EventArgs e)
	{
		if (SaveOnDestruct)
		{
			Save();
		}
	}

	public virtual IIsolatedStorageInput CreateInput()
	{
		return new IsolatedStorageInput(_fileName, StorageScope);
	}

	public virtual IIsolatedStorageOutput CreateOutput()
	{
		return new IsolatedStorageOutput(_fileName, StorageScope);
	}

	private void Load()
	{
		if (_closed)
		{
			throw new InvalidOperationException("Cannot Load, this IsolatedStorageDictionary has already been closed");
		}
		using IIsolatedStorageInput isolatedStorageInput = CreateInput();
		if (isolatedStorageInput.InputStream == null)
		{
			return;
		}
		XmlReader xmlReader = XmlReader.Create(isolatedStorageInput.InputStream);
		if (isolatedStorageInput.InputStream.Length > 0)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(SerializableDictionary<TKey, TValue>));
			if (xmlSerializer.CanDeserialize(xmlReader))
			{
				_dictionary = xmlSerializer.Deserialize(xmlReader) as SerializableDictionary<TKey, TValue>;
			}
		}
	}

	public void Reload()
	{
		Clear();
		Load();
	}

	public void Save()
	{
		if (_closed)
		{
			_saveOnDestruct = false;
			throw new InvalidOperationException("Cannot Save, this IsolatedStorageDictionary has already been closed");
		}
		if (string.IsNullOrEmpty(FileName))
		{
			_saveOnDestruct = false;
			throw new InvalidOperationException("Cannot Save, no file name specified");
		}
		using IIsolatedStorageOutput isolatedStorageOutput = CreateOutput();
		using MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = XmlWriter.Create(memoryStream);
		if (isolatedStorageOutput.OutputStream != null)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(SerializableDictionary<TKey, TValue>));
			xmlSerializer.Serialize(xmlWriter, _dictionary);
			if (memoryStream.Length > isolatedStorageOutput.Quota + isolatedStorageOutput.OutputStream.Length)
			{
				_saveOnDestruct = false;
				throw new IsolatedStorageException("Not enough storage space for save operation.");
			}
			byte[] array = memoryStream.ToArray();
			isolatedStorageOutput.OutputStream.Write(array, 0, array.Length);
			isolatedStorageOutput.OutputStream.Flush();
		}
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(string));
		reader.Read();
		reader.ReadStartElement("Filename");
		string fileName = xmlSerializer.Deserialize(reader) as string;
		reader.ReadEndElement();
		reader.ReadEndElement();
		_fileName = fileName;
		Load();
	}

	public void WriteXml(XmlWriter writer)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(string));
		writer.WriteStartElement("Filename");
		xmlSerializer.Serialize(writer, _fileName);
		writer.WriteEndElement();
		Save();
	}

	public void Add(TKey key, TValue value)
	{
		_dictionary.Add(key, value);
	}

	public bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public bool Remove(TKey key)
	{
		return _dictionary.Remove(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return _dictionary.TryGetValue(key, out value);
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		_dictionary.Add(item.Key, item.Value);
	}

	public void Clear()
	{
		_dictionary.Clear();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		if (_dictionary.ContainsKey(item.Key))
		{
			return _dictionary.ContainsValue(item.Value);
		}
		return false;
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("arrayIndex", "arrayIndex cannot be negative");
		}
		int num = arrayIndex;
		foreach (KeyValuePair<TKey, TValue> item in _dictionary)
		{
			if (num < array.Length)
			{
				array[num] = item;
				num++;
				continue;
			}
			break;
		}
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return _dictionary.Remove(item.Key);
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}

	public void Dispose()
	{
		Dispose(disposeAll: true);
	}

	protected virtual void Dispose(bool disposeAll)
	{
		Current_Exit(this, EventArgs.Empty);
		GC.SuppressFinalize(this);
	}
}
public class IsolatedStorageDictionary : IsolatedStorageDictionary<object, object>
{
	public IsolatedStorageDictionary()
		: this(string.Empty)
	{
	}

	public IsolatedStorageDictionary(string fileName)
		: this(fileName, saveOnExit: true)
	{
	}

	public IsolatedStorageDictionary(string fileName, bool saveOnExit)
		: this(fileName, saveOnExit, IsolatedStorageScope.User | IsolatedStorageScope.Assembly)
	{
	}

	public IsolatedStorageDictionary(string fileName, bool saveOnExit, IsolatedStorageScope scope)
		: base(fileName, saveOnExit, scope)
	{
	}
}
