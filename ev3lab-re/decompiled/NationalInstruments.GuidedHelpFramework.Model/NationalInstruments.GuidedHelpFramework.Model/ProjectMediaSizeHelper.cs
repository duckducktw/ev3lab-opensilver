using System.ComponentModel.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ProjectMediaSizeHelper))]
public class ProjectMediaSizeHelper
{
	public const long ProjectSizeLimit = 31457280L;

	private const string ProjectThumbnailImageFileName = "___ProjectThumbnail";

	private const string ProjectImageFileName = "___ProjectImage";

	private const string ProjectVideoFileName = "___ProjectVideo";

	private const string ProjectVideoOverlayImageFileName = "___ProjectVideoOverlayImage";

	private long _projectThumbnailSizeBytes = -1L;

	private long _projectImageSizeBytes = -1L;

	private long _projectVideoSizeBytes = -1L;

	private long _projectVideoOverlaySizeBytes = -1L;

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	public GuidedHelpModel GuidedHelpModel { get; set; }

	public long MediaDictionarySize
	{
		get
		{
			if (GuidedHelpModel == null)
			{
				return 0L;
			}
			return GuidedHelpModel.MediaDictionary.MediaDictionarySize;
		}
	}

	public long ProjectPropertiesMediaSize => ProjectThumbnailSizeBytes + ProjectImageSizeBytes + ProjectVideoSizeBytes + ProjectVideoOverlaySizeBytes;

	public long ProjectThumbnailSizeBytes
	{
		get
		{
			if (_projectThumbnailSizeBytes != -1)
			{
				return _projectThumbnailSizeBytes;
			}
			if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectThumbnail"))
			{
				return ArbitraryFileHelper.GetFileSize("___ProjectThumbnail");
			}
			return 0L;
		}
		set
		{
			_projectThumbnailSizeBytes = value;
		}
	}

	public long ProjectImageSizeBytes
	{
		get
		{
			if (_projectImageSizeBytes != -1)
			{
				return _projectImageSizeBytes;
			}
			if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectImage"))
			{
				return ArbitraryFileHelper.GetFileSize("___ProjectImage");
			}
			return 0L;
		}
		set
		{
			_projectImageSizeBytes = value;
		}
	}

	public long ProjectVideoSizeBytes
	{
		get
		{
			if (_projectVideoSizeBytes != -1)
			{
				return _projectVideoSizeBytes;
			}
			if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectVideo"))
			{
				return ArbitraryFileHelper.GetFileSize("___ProjectVideo");
			}
			return 0L;
		}
		set
		{
			_projectVideoSizeBytes = value;
		}
	}

	public long ProjectVideoOverlaySizeBytes
	{
		get
		{
			if (_projectVideoOverlaySizeBytes != -1)
			{
				return _projectVideoOverlaySizeBytes;
			}
			if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectVideoOverlayImage"))
			{
				return ArbitraryFileHelper.GetFileSize("___ProjectVideoOverlayImage");
			}
			return 0L;
		}
		set
		{
			_projectVideoOverlaySizeBytes = value;
		}
	}
}
