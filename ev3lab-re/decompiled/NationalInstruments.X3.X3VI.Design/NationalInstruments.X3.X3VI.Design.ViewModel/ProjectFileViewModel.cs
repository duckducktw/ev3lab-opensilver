using System;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class ProjectFileViewModel : ProjectPropertiesViewModel
{
	public const string ShowPropertyName = "Show";

	public const string TeacherOnlyPropertyName = "TeacherOnly";

	private bool _show = true;

	private bool _teacherOnly;

	public FileType FileType { get; private set; }

	public Envoy Envoy { get; private set; }

	public override string Name
	{
		get
		{
			string result = string.Empty;
			if (Envoy != null)
			{
				result = Envoy.Name.ToString() + (IsDisallowedDatalog ? (" " + MLS.LockIcon) : string.Empty);
			}
			return result;
		}
	}

	public override string NameWeight
	{
		get
		{
			if (!ConfigTokens.DataloggingVersion)
			{
				if (!IsDisallowedDatalog)
				{
					return "Bold";
				}
				return "Extralight";
			}
			return "Normal";
		}
	}

	public bool IsDisallowedDatalog { get; private set; }

	public bool Show
	{
		get
		{
			return _show;
		}
		set
		{
			if (value != _show)
			{
				_show = value;
				RaisePropertyChanged("Show");
			}
		}
	}

	public bool TeacherOnly
	{
		get
		{
			return _teacherOnly;
		}
		set
		{
			if (value != _teacherOnly)
			{
				_teacherOnly = value;
				RaisePropertyChanged("TeacherOnly");
			}
		}
	}

	public ProjectFileViewModel(Envoy envoy)
	{
		Envoy = envoy;
		IsDisallowedDatalog = false;
		if (Name.EndsWith(".ev3p", StringComparison.OrdinalIgnoreCase))
		{
			FileType = FileType.Program;
		}
		else if (Name.EndsWith(".ev3e", StringComparison.OrdinalIgnoreCase))
		{
			FileType = FileType.DataLogger;
			IsDisallowedDatalog = !ConfigTokens.DataloggingVersion;
		}
		else if (Name.EndsWith(".rsf", StringComparison.OrdinalIgnoreCase))
		{
			FileType = FileType.Sound;
		}
		else if (Name.EndsWith(".rgf", StringComparison.OrdinalIgnoreCase))
		{
			FileType = FileType.Image;
		}
	}

	public void Open()
	{
		if (Envoy is SourceFileReference)
		{
			((SourceFileReference)Envoy).Edit();
		}
	}
}
