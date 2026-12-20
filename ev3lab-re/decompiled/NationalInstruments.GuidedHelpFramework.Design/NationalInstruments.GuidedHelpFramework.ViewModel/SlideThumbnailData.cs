using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows.Media.Imaging;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.GuidedHelpFramework.ViewModel;

public class SlideThumbnailData : INotifyPropertyChanged
{
	public const string IsStudentOrTeacherHilightedPropertyName = "IsStudentOrTeacherHilighted";

	private SlideThumbnailData _parentThumbnailData;

	private WriteableBitmap _thumbnail;

	private string _slideNumber;

	private bool _hilighted;

	private ObservableCollection<SlideThumbnailData> _childrenThumbnails;

	public Slide ParentStudentSlide { get; private set; }

	public Slide Slide { get; private set; }

	public string SlideDescription { get; set; }

	public WriteableBitmap Thumbnail
	{
		get
		{
			return _thumbnail;
		}
		set
		{
			if (_thumbnail != value)
			{
				_thumbnail = value;
				RaisePropertyChanged("Thumbnail");
			}
		}
	}

	public string SlideNumber
	{
		get
		{
			return _slideNumber;
		}
		set
		{
			if (!(_slideNumber == value))
			{
				_slideNumber = value;
				RaisePropertyChanged("SlideNumber");
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Hilighted", Justification = "TODO")]
	public bool Hilighted
	{
		get
		{
			return _hilighted;
		}
		set
		{
			if (value != _hilighted)
			{
				_hilighted = value;
				RaisePropertyChanged("Hilighted");
				RaisePropertyChanged("IsStudentOrTeacherHilighted");
				if (_parentThumbnailData != null)
				{
					_parentThumbnailData.RaiseIsStudentOrTeacherHilighted();
				}
			}
		}
	}

	public bool IsStudentOrTeacherHilighted
	{
		get
		{
			if (!Hilighted)
			{
				return ChildrenThumbnails.Where((SlideThumbnailData a) => a.Hilighted).Any();
			}
			return true;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<SlideThumbnailData> ChildrenThumbnails
	{
		get
		{
			if (_childrenThumbnails == null)
			{
				_childrenThumbnails = new ObservableCollection<SlideThumbnailData>();
			}
			return _childrenThumbnails;
		}
		set
		{
			_childrenThumbnails = value;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Nope this is a special case")]
	public void RaiseIsStudentOrTeacherHilighted()
	{
		RaisePropertyChanged("IsStudentOrTeacherHilighted");
	}

	public SlideThumbnailData(Slide parentStudentSlide, SlideThumbnailData parentThumbnailData, Slide slide)
	{
		ParentStudentSlide = parentStudentSlide;
		_parentThumbnailData = parentThumbnailData;
		Slide = slide;
		SlideDescription = slide.SlideProperties.GuidedHelpSize.ToString() + "\n" + slide.TemplateData.UniqueID + "\n";
		foreach (AbstractSimpleData templatePart in slide.TemplateData.TemplateParts)
		{
			SlideDescription = SlideDescription + templatePart.UniqueID + "\n";
		}
		foreach (Slide childrenSlide in slide.ChildrenSlides)
		{
			ChildrenThumbnails.Add(new SlideThumbnailData(slide, this, childrenSlide));
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "TODO")]
	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
