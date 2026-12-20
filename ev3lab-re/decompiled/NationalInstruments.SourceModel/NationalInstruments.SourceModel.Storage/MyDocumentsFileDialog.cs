using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Core.Platform;

namespace NationalInstruments.SourceModel.Storage;

public class MyDocumentsFileDialog : BaseWindow
{
	private MyDocumentsFileControl _fileControl;

	private string _filter;

	private string _initialDirectory;

	public bool Canceled { get; protected set; }

	public string FullFileName { get; protected set; }

	public IEnumerable<string> Files => new string[1] { FullFileName };

	public string InitialDirectory
	{
		get
		{
			return _initialDirectory;
		}
		set
		{
			if (_initialDirectory != value)
			{
				_initialDirectory = value;
				if (_fileControl != null)
				{
					_fileControl.InitialDirectory = _initialDirectory;
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multiselect", Justification = "TODO")]
	public bool Multiselect { get; set; }

	public string Filter
	{
		get
		{
			return _filter;
		}
		set
		{
			_filter = value;
			if (_fileControl != null)
			{
				_fileControl.Filter = _filter;
			}
		}
	}

	protected MyDocumentsFileDialog()
	{
	}

	protected void Initialize(MyDocumentsFileControl fileControl)
	{
		Canceled = true;
		_fileControl = fileControl;
		if (string.IsNullOrEmpty(Filter))
		{
			Filter = "All Files|*.*";
		}
		_fileControl.Filter = Filter;
		_fileControl.InitialDirectory = InitialDirectory;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	public void DoOK()
	{
		_fileControl.SaveSettings();
		Close();
	}
}
