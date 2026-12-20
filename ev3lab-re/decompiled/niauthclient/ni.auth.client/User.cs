using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ni.auth.client;

[DebuggerStepThrough]
[XmlRoot(IsNullable = false)]
[GeneratedCode("xsd", "2.0.50727.3038")]
public class User : Principal
{
	private string passwordHashField;

	private PermissionStringSequence permissionsField;

	private string commentsField;

	private long lastChangedField;

	public string PasswordHash
	{
		get
		{
			return passwordHashField;
		}
		set
		{
			if (passwordHashField != value)
			{
				passwordHashField = value;
				OnPropertyChanged(this, new PropertyChangedEventArgs("PasswordHash"));
			}
		}
	}

	public PermissionStringSequence Permissions
	{
		get
		{
			return permissionsField;
		}
		set
		{
			if (permissionsField != value)
			{
				permissionsField = value;
				OnPropertyChanged(this, new PropertyChangedEventArgs("Permissions"));
			}
		}
	}

	public string Comments
	{
		get
		{
			return commentsField;
		}
		set
		{
			if (commentsField != value)
			{
				commentsField = value;
				OnPropertyChanged(this, new PropertyChangedEventArgs("Comments"));
			}
		}
	}

	public long LastChanged
	{
		get
		{
			return lastChangedField;
		}
		set
		{
			if (lastChangedField != value)
			{
				lastChangedField = value;
				OnPropertyChanged(this, new PropertyChangedEventArgs("LastChanged"));
			}
		}
	}
}
