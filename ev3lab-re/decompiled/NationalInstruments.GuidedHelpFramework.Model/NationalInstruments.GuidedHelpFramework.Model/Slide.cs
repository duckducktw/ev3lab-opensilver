using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Xml;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class Slide : Content, INotifyPropertyChanged
{
	public const string SlidePropertiesPropertyName = "SlideProperties";

	public const string TemplateDataPropertyName = "TemplateData";

	public const string TeacherSlidesPropertyName = "ChildrenSlides";

	private SlideProperties _slideProperties;

	private TemplateData _templateData;

	private ObservableCollection<Slide> _childrenSlides;

	public SlideProperties SlideProperties
	{
		get
		{
			return _slideProperties;
		}
		set
		{
			if (_slideProperties != value)
			{
				_slideProperties = value;
				RaisePropertyChanged("SlideProperties");
			}
		}
	}

	public TemplateData TemplateData
	{
		get
		{
			return _templateData;
		}
		set
		{
			if (_templateData != value)
			{
				_templateData = value;
				RaisePropertyChanged("TemplateData");
			}
		}
	}

	public ObservableCollection<Slide> ChildrenSlides
	{
		get
		{
			return _childrenSlides;
		}
		private set
		{
			if (_childrenSlides != value)
			{
				_childrenSlides = value;
				RaisePropertyChanged("ChildrenSlides");
			}
		}
	}

	public bool ModelEventFireDisabled { get; set; }

	public event EventHandler<SlideModelChangedEventArgs> SlideModelChanged;

	public event EventHandler<SlideViewChangedEventArgs> SlideViewChanged;

	public new event PropertyChangedEventHandler PropertyChanged;

	public Slide()
	{
		SlideProperties = new SlideProperties();
		ChildrenSlides = new ObservableCollection<Slide>();
	}

	public void AddModelChangedHandlers()
	{
		PropertyChanged += Slide_PropertyChanged;
		foreach (Slide childrenSlide in ChildrenSlides)
		{
			childrenSlide.SlideModelChanged += ChildSlide_SlideModelChanged;
		}
		ChildrenSlides.CollectionChanged += ModelChildrenSlides_CollectionChanged;
		TemplateData.TemplateParts.CollectionChanged += SimpleData_CollectionChanged;
	}

	public void RemoveModelChangedHandlers()
	{
		PropertyChanged -= Slide_PropertyChanged;
		foreach (Slide childrenSlide in ChildrenSlides)
		{
			childrenSlide.SlideModelChanged -= ChildSlide_SlideModelChanged;
		}
		ChildrenSlides.CollectionChanged -= ModelChildrenSlides_CollectionChanged;
		TemplateData.TemplateParts.CollectionChanged -= SimpleData_CollectionChanged;
	}

	public void RaiseSlideModelChanged(Slide slide, SlideModelChangedType slideModelChangedType, object args)
	{
		if (SlideModelChanged != null)
		{
			SlideModelChanged(this, new SlideModelChangedEventArgs(slide, slideModelChangedType, args));
		}
	}

	private void ModelChildrenSlides_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			foreach (Slide newItem in e.NewItems)
			{
				newItem.SlideModelChanged += ChildSlide_SlideModelChanged;
				newItem.AddModelChangedHandlers();
			}
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			foreach (Slide oldItem in e.OldItems)
			{
				oldItem.SlideModelChanged -= ChildSlide_SlideModelChanged;
				oldItem.RemoveModelChangedHandlers();
			}
			return;
		}
		throw new NotImplementedException("NotifyCollectionChangedAction: " + e.Action.ToString() + " hit but not implemented");
	}

	private void ChildSlide_SlideModelChanged(object sender, SlideModelChangedEventArgs e)
	{
		if (!ModelEventFireDisabled)
		{
			RaiseSlideModelChanged(this, SlideModelChangedType.ChildSlide, e);
		}
	}

	private void Slide_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!ModelEventFireDisabled && e.PropertyName == "SlideProperties")
		{
			RaiseSlideModelChanged(this, SlideModelChangedType.SlideProperties, SlideProperties);
		}
	}

	public void SimpleData_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (!ModelEventFireDisabled)
		{
			RaiseSlideModelChanged(this, SlideModelChangedType.SimpleData, (AbstractSimpleData)e.NewItems[0]);
		}
	}

	public void AddViewChangedHandlers()
	{
		SlideProperties.SlidePropertiesDataChanged += Slide_SlidePropertiesDataChanged;
		foreach (AbstractSimpleData templatePart in TemplateData.TemplateParts)
		{
			templatePart.SimpleDataChanged += Slide_SimpleDataChanged;
		}
	}

	public void RemoveViewChangedHandlers()
	{
		SlideProperties.SlidePropertiesDataChanged -= Slide_SlidePropertiesDataChanged;
		foreach (AbstractSimpleData templatePart in TemplateData.TemplateParts)
		{
			templatePart.SimpleDataChanged -= Slide_SimpleDataChanged;
		}
	}

	public void OnSlideViewChanged(Slide slide, SlideViewChangedType slideViewChangedType, object args)
	{
		if (SlideViewChanged != null)
		{
			SlideViewChanged(this, new SlideViewChangedEventArgs(slide, slideViewChangedType, args));
		}
	}

	public void Slide_SimpleDataChanged(object sender, SimpleDataChangedEventArgs e)
	{
		OnSlideViewChanged(this, SlideViewChangedType.SimpleData, e.SimpleData);
	}

	public void Slide_SlidePropertiesDataChanged(object sender, SlidePropertiesDataChangedEventArgs e)
	{
		OnSlideViewChanged(this, SlideViewChangedType.SlideProperties, e.SlideProperties);
	}

	public int FindSimpleDataIndexesInSlide(AbstractSimpleData simpleData)
	{
		return TemplateData.TemplateParts.IndexOf(simpleData);
	}

	public Slide CreateCopy(GuidedHelpGenerator generator, GuidedHelpParser parser)
	{
		Slide slide = null;
		bool isSigned = SlideProperties.IsSigned;
		if (generator != null && parser != null)
		{
			using MemoryStream memoryStream = new MemoryStream();
			using XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
			{
				CloseOutput = false
			});
			generator.Initialize(xmlWriter, null);
			generator.VisitSlide(this);
			xmlWriter.Flush();
			memoryStream.Position = 0L;
			using XmlReader xmlReader = XmlReader.Create(memoryStream);
			xmlReader.Read();
			xmlReader.Read();
			parser.Initialize(xmlReader, default);
			ModelParserResult modelParserResult = parser.Parse();
			slide = (Slide)modelParserResult.RootElement;
		}
		slide.SlideProperties.IsSigned = isSigned;
		return slide;
	}

	public byte[] GenerateSlideBytesWithoutSignature(GuidedHelpGenerator generator)
	{
		string signature = SlideProperties.Signature;
		SlideProperties.Signature = null;
		BinaryReader binaryReader;
		byte[] result;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
			{
				CloseOutput = false
			});
			generator.Initialize(xmlWriter, null);
			generator.VisitSlide(this);
			xmlWriter.Flush();
			memoryStream.Position = 0L;
			binaryReader = new BinaryReader(memoryStream);
			result = binaryReader.ReadBytes((int)memoryStream.Length);
		}
		binaryReader.Dispose();
		SlideProperties.Signature = signature;
		return result;
	}

	public void TurnOffSignatureWithoutUpdate()
	{
		SlideProperties.SlidePropertiesDataChanged -= Slide_SlidePropertiesDataChanged;
		SlideProperties.IsSigned = false;
		SlideProperties.SlidePropertiesDataChanged += Slide_SlidePropertiesDataChanged;
	}

	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
