using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Xml.Serialization;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(GuidedHelpModel))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class GuidedHelpModel : Content, INotifyPropertyChanged, ISlideModelChanged, IPartImportsSatisfiedNotification
{
	public const string SlidesPropertyName = "Slides";

	private ObservableCollection<Slide> _slides;

	[Import(typeof(MEFAndSerializationHelper))]
	public MEFAndSerializationHelper MEFAndSerializationHelper { get; set; }

	[Import]
	public SigningHelper SigningHelper { get; set; }

	[Import]
	public IRelativePathSupport RelativePathSupport { get; set; }

	[Import]
	public ProjectMediaSizeHelper ProjectMediaSizeHelper { get; set; }

	[Import]
	public IConfigTokens ConfigTokens { get; set; }

	public MediaDictionary MediaDictionary { get; private set; }

	public ObservableCollection<Slide> Slides
	{
		get
		{
			return _slides;
		}
		set
		{
			if (_slides == value)
			{
				return;
			}
			if (Slides != null)
			{
				Slides.CollectionChanged -= Slides_CollectionChanged;
			}
			_slides = value;
			if (Slides != null)
			{
				foreach (Slide slide in _slides)
				{
					slide.SlideProperties.IsSigned = CheckSlideSignature(slide);
					if (!slide.SlideProperties.IsSigned)
					{
						slide.SlideProperties.Signature = null;
					}
					slide.AddModelChangedHandlers();
					slide.SlideModelChanged += Slide_SlideModelChanged;
				}
				Slides.CollectionChanged += Slides_CollectionChanged;
			}
			RaisePropertyChanged("Slides");
		}
	}

	public event EventHandler<SlideModelChangedEventArgs> SlideModelChanged;

	public new event PropertyChangedEventHandler PropertyChanged;

	public GuidedHelpModel()
	{
		Slides = new ObservableCollection<Slide>();
	}

	public void OnImportsSatisfied()
	{
		ProjectMediaSizeHelper.GuidedHelpModel = this;
		MediaDictionary = new MediaDictionary(this);
	}

	public Slide CreateSlideCopy(Slide parentSlide, int index)
	{
		ObservableCollection<Slide> observableCollection = ((parentSlide != null) ? parentSlide.ChildrenSlides : Slides);
		if (index >= 0 && index < observableCollection.Count && observableCollection[index] != null)
		{
			return observableCollection[index].CreateCopy(MEFAndSerializationHelper.GuidedHelpGenerator, MEFAndSerializationHelper.GuidedHelpParser);
		}
		return null;
	}

	public void SignSlideTransaction(int slideIndex)
	{
		Slide slide = Slides[slideIndex];
		SlideProperties slideProperties = slide.SlideProperties.CreateCopy(MEFAndSerializationHelper.GuidedHelpGenerator, MEFAndSerializationHelper.GuidedHelpParser);
		byte[] dataFromSlide = GetDataFromSlide(slide);
		string signature = SigningHelper.CreateSignature(dataFromSlide);
		slideProperties.Signature = signature;
		slideProperties.IsSigned = true;
		ReplaceSlidePropertiesDataTransaction(slide, slideProperties);
	}

	public void RemoveSlideSignatureTransaction(int slideIndex)
	{
		Slide slide = Slides[slideIndex];
		SlideProperties slideProperties = slide.SlideProperties.CreateCopy(MEFAndSerializationHelper.GuidedHelpGenerator, MEFAndSerializationHelper.GuidedHelpParser);
		slideProperties.Signature = string.Empty;
		slideProperties.IsSigned = false;
		ReplaceSlidePropertiesDataTransaction(slide, slideProperties);
	}

	private byte[] GetDataFromSlide(Slide slide)
	{
		List<byte[]> list = new List<byte[]>();
		list.Add(slide.GenerateSlideBytesWithoutSignature(MEFAndSerializationHelper.GuidedHelpGenerator));
		foreach (AbstractSimpleData templatePart in slide.TemplateData.TemplateParts)
		{
			if (!(templatePart is IUsesMediaDictionary))
			{
				continue;
			}
			foreach (string item in from a in ((IUsesMediaDictionary)templatePart).GetFileNameList()
				where a != null
				select a)
			{
				if (MediaDictionary.ContainsKey(item) && !MediaDictionary.FileKeyDictionary[item].IsDiskPath)
				{
					byte[] fileData = MediaDictionary.GetFileData(item);
					if (fileData != null)
					{
						list.Add(fileData);
					}
				}
			}
		}
		int num = 0;
		foreach (byte[] item2 in list)
		{
			num += item2.Length;
		}
		byte[] array = new byte[num];
		int num2 = 0;
		foreach (byte[] item3 in list)
		{
			Buffer.BlockCopy(item3, 0, array, num2, item3.Length);
			num2 += item3.Length;
		}
		return array;
	}

	public bool CheckSlideSignature(Slide slide)
	{
		if (!string.IsNullOrEmpty(slide.SlideProperties.Signature))
		{
			string signature = slide.SlideProperties.Signature;
			byte[] dataFromSlide = GetDataFromSlide(slide);
			return SigningHelper.CheckSignature(signature, dataFromSlide);
		}
		return false;
	}

	private void Slides_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			foreach (Slide newItem in e.NewItems)
			{
				newItem.AddModelChangedHandlers();
				newItem.SlideModelChanged += Slide_SlideModelChanged;
			}
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			foreach (Slide oldItem in e.OldItems)
			{
				oldItem.RemoveModelChangedHandlers();
				oldItem.SlideModelChanged -= Slide_SlideModelChanged;
			}
			return;
		}
		throw new NotImplementedException("NotifyCollectionChangedAction: " + e.Action.ToString() + " hit but not implemented");
	}

	private void Slide_SlideModelChanged(object sender, SlideModelChangedEventArgs e)
	{
		RaiseSlideModelChanged(e);
	}

	protected void RaiseSlideModelChanged(SlideModelChangedEventArgs e)
	{
		if (SlideModelChanged != null)
		{
			SlideModelChanged(this, e);
		}
	}

	public void ReplaceSimpleDataTransaction(Slide modelSlide, AbstractSimpleData updatedViewSimpleData, int slideIndex, int templatePartIndex)
	{
		if (templatePartIndex >= 0 || slideIndex >= 0)
		{
			ObservableCollection<AbstractSimpleData> templateParts = modelSlide.TemplateData.TemplateParts;
			AbstractSimpleData oldValue = templateParts[templatePartIndex];
			XmlSerializer xmlSimpleDataSerializerWithMEFTypes = MEFAndSerializationHelper.XmlSimpleDataSerializerWithMEFTypes;
			AbstractSimpleData abstractSimpleData = updatedViewSimpleData.CreateCopy(xmlSimpleDataSerializerWithMEFTypes);
			modelSlide.ModelEventFireDisabled = true;
			templateParts[templatePartIndex] = abstractSimpleData;
			modelSlide.ModelEventFireDisabled = false;
			TransactionRecruiter.EnlistListItem(this, templateParts, ListChangeTypes.Replace, oldValue, abstractSimpleData, templatePartIndex, TransactionHints.Semantic);
		}
	}

	public void ReplaceSlidePropertiesDataTransaction(Slide modelSlide, SlideProperties updatedViewSlideProperties)
	{
		SlideProperties slideProperties = updatedViewSlideProperties.CreateCopy(MEFAndSerializationHelper.GuidedHelpGenerator, MEFAndSerializationHelper.GuidedHelpParser);
		SlideProperties slideProperties2 = modelSlide.SlideProperties;
		modelSlide.ModelEventFireDisabled = true;
		modelSlide.SlideProperties = slideProperties;
		modelSlide.ModelEventFireDisabled = false;
		TransactionRecruiter.EnlistPropertyItem(modelSlide, "SlideProperties", slideProperties2, slideProperties, (SlideProperties sp, TransactionItemCallbackReason _) =>
		{
			modelSlide.SlideProperties = sp;
		}, TransactionHints.Semantic);
	}

	public void AddSlide(Slide parentSlide, Slide newSlide)
	{
		if (parentSlide == null)
		{
			InsertSlideTransaction(null, newSlide, Slides.Count);
		}
		else
		{
			InsertSlideTransaction(parentSlide, newSlide, parentSlide.ChildrenSlides.Count);
		}
	}

	public void InsertSlide(Slide parentSlide, Slide newSlide, int index)
	{
		InsertSlideTransaction(parentSlide, newSlide, index);
	}

	private void InsertSlideTransaction(Slide parentSlide, Slide newSlide, int index)
	{
		ObservableCollection<Slide> observableCollection = ((parentSlide != null) ? parentSlide.ChildrenSlides : Slides);
		observableCollection.Insert(index, newSlide);
		TransactionRecruiter.EnlistListItem(this, observableCollection, ListChangeTypes.Insert, null, newSlide, index, TransactionHints.Semantic);
	}

	public void MoveRootSlide(int oldIndex, int newIndex)
	{
		MoveSlide(null, oldIndex, newIndex);
	}

	public void MoveSlide(Slide parentSlide, int oldIndex, int newIndex)
	{
		ObservableCollection<Slide> observableCollection = ((parentSlide != null) ? parentSlide.ChildrenSlides : Slides);
		if (oldIndex >= 0 && oldIndex < observableCollection.Count && newIndex >= 0 && newIndex < observableCollection.Count)
		{
			Slide newSlide = observableCollection[oldIndex];
			DeleteSlide(parentSlide, oldIndex);
			InsertSlide(parentSlide, newSlide, newIndex);
		}
	}

	public void MoveTeacherSlideToNewStudentSlide(Slide oldParentSlide, Slide newStudentSlide, int oldIndex, bool trueBeginningFalseEnd)
	{
		ObservableCollection<Slide> childrenSlides = oldParentSlide.ChildrenSlides;
		if (trueBeginningFalseEnd)
		{
			Slide newSlide = childrenSlides[oldIndex];
			DeleteSlide(oldParentSlide, oldIndex);
			InsertSlide(newStudentSlide, newSlide, 0);
		}
		else
		{
			Slide newSlide2 = childrenSlides[oldIndex];
			DeleteSlide(oldParentSlide, oldIndex);
			AddSlide(newStudentSlide, newSlide2);
		}
		if (oldParentSlide.ChildrenSlides.Count == 0)
		{
			Slide slide = new Slide();
			slide.SlideProperties.GuidedHelpSize = GuidedHelpSize.Large;
			TemplateData mEFObject = MEFAndSerializationHelper.GetMEFObject<TemplateData>("Full");
			mEFObject.InitializeParts();
			slide.TemplateData = mEFObject;
			AddSlide(oldParentSlide, slide);
		}
	}

	public void MoveSlideDown(Slide parentSlide, int index)
	{
		MoveSlide(parentSlide, index, index + 1);
	}

	public void MoveSlideUp(Slide parentSlide, int index)
	{
		MoveSlide(parentSlide, index, index - 1);
	}

	public void DeleteSlide(Slide parentSlide, int index)
	{
		ObservableCollection<Slide> observableCollection = ((parentSlide != null) ? parentSlide.ChildrenSlides : Slides);
		DeleteSlideTransaction(parentSlide, observableCollection[index]);
	}

	public void DeleteSlide(Slide parentSlide, Slide slideData)
	{
		DeleteSlideTransaction(parentSlide, slideData);
	}

	private void DeleteSlideTransaction(Slide parentSlide, Slide modelSlide)
	{
		ObservableCollection<Slide> observableCollection = ((parentSlide != null) ? parentSlide.ChildrenSlides : Slides);
		int num = observableCollection.IndexOf(modelSlide);
		if (num >= 0)
		{
			observableCollection.RemoveAt(num);
			TransactionRecruiter.EnlistListItem(this, observableCollection, ListChangeTypes.Remove, modelSlide, null, num, TransactionHints.Semantic);
		}
	}

	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
