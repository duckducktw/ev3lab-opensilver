namespace NationalInstruments.ContextHelp;

public class Annotation
{
	public string AnnotationName { get; set; }

	public string AnnotationParameter { get; set; }

	public Annotation()
	{
	}

	public Annotation(string annotation)
		: this(annotation, string.Empty)
	{
	}

	public Annotation(string annotationName, string parameter)
	{
		AnnotationName = annotationName;
		AnnotationParameter = parameter;
	}
}
