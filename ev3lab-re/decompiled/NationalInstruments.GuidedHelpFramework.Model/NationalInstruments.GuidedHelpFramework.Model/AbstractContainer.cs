using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model;

public abstract class AbstractContainer : ITemplateContainer, IPartImportsSatisfiedNotification
{
	public string Name { get; set; }

	public string ButtonImagePath { get; set; }

	public string ButtonImagePathMouseOver { get; set; }

	public string ButtonImagePathSelected { get; set; }

	public string TemplateDataUniqueID { get; set; }

	public string ThumbnailTooltip { get; set; }

	[Import(typeof(IProductInfo))]
	public IProductInfo ProductResources { get; set; }

	protected string ButtonImagePathTag { get; set; }

	public virtual TemplateData CreateTemplate(MEFAndSerializationHelper serializationHelper)
	{
		TemplateData mEFObject = serializationHelper.GetMEFObject<TemplateData>(TemplateDataUniqueID);
		mEFObject?.InitializeParts();
		return mEFObject;
	}

	public void OnImportsSatisfied()
	{
		string value = string.Empty;
		if (ProductResources.ProductInfo.TryGetValue(ButtonImagePathTag, out value))
		{
			ButtonImagePath = value;
			if (value != null)
			{
				ButtonImagePathMouseOver = AddSuffixToImagePath(ButtonImagePath, "MouseOver");
				ButtonImagePathSelected = AddSuffixToImagePath(ButtonImagePath, "Selected");
			}
		}
		else
		{
			ButtonImagePath = "/NationalInstruments.GuidedHelpFramework.Model;component/ActivityEditor/Resources/ImageNotFound.png";
		}
	}

	private static string AddSuffixToImagePath(string path, string suffix)
	{
		int num = path.LastIndexOf('.');
		return path.Substring(0, num) + "_" + suffix + path.Substring(num);
	}
}
