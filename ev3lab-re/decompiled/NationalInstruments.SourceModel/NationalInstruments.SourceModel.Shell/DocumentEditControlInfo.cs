using System;
using System.ComponentModel.Composition;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public class DocumentEditControlInfo<T> : IDocumentEditControlInfo where T : DocumentEditControl, new()
{
	private Document _document;

	private string _name;

	private ImageSource _largeImage;

	private ImageSource _mediumImage;

	private ImageSource _smallImage;

	private IDocumentEditControlInfo _nextLevelOfDetailEditor;

	private Element _rootElement;

	public virtual string RibbonTabName => string.Empty;

	public string Name => _name;

	public ImageSource LargeImage => _largeImage;

	public ImageSource MediumImage => _mediumImage;

	public ImageSource SmallImage => _smallImage;

	public Document Document => _document;

	public IDocumentEditControlInfo NextLevelOfDetailEditor => _nextLevelOfDetailEditor;

	public bool PrincipalEditor { get; set; }

	public object DataContext => _rootElement;

	public Type EditorType => typeof(T);

	public DocumentEditControlInfo(Document document, Element rootElement, string name, string largeImagePath, string smallImagePath)
		: this(document, rootElement, name, largeImagePath, string.Empty, smallImagePath, (IDocumentEditControlInfo)null)
	{
	}

	public DocumentEditControlInfo(Document document, Element rootElement, string name, string largeImagePath, string mediumImagePath, string smallImagePath)
		: this(document, rootElement, name, largeImagePath, mediumImagePath, smallImagePath, (IDocumentEditControlInfo)null)
	{
	}

	public DocumentEditControlInfo(Document document, Element rootElement, string name, string largeImagePath, string smallImagePath, IDocumentEditControlInfo nextEditor)
		: this(document, rootElement, name, largeImagePath, string.Empty, smallImagePath, nextEditor)
	{
	}

	public DocumentEditControlInfo(Document document, Element rootElement, string name, string largeImagePath, string mediumImagePath, string smallImagePath, IDocumentEditControlInfo nextEditor)
	{
		_document = document;
		_rootElement = rootElement;
		_name = name;
		if (!string.IsNullOrEmpty(largeImagePath))
		{
			_largeImage = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(T), largeImagePath);
		}
		if (!string.IsNullOrEmpty(mediumImagePath))
		{
			_mediumImage = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(T), mediumImagePath);
		}
		if (!string.IsNullOrEmpty(smallImagePath))
		{
			_smallImage = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(T), smallImagePath);
		}
		_nextLevelOfDetailEditor = nextEditor;
		PrincipalEditor = true;
	}

	public virtual DocumentEditControl CreateEditor()
	{
		DocumentEditControl documentEditControl = new T();
		Document.Host.CompositionContainer.SatisfyImportsOnce(documentEditControl);
		documentEditControl.EditorInfo = this;
		Document.Editors.Add(documentEditControl);
		return documentEditControl;
	}

	public bool EditsModelElement(Element element)
	{
		if (_rootElement == null)
		{
			return true;
		}
		if (element.IsDescendantOf(_rootElement) || element == _rootElement)
		{
			return true;
		}
		return false;
	}
}
