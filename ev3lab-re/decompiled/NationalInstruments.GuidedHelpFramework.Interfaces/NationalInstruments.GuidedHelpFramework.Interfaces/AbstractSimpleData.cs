using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public abstract class AbstractSimpleData : INotifyPropertyChanged, ISimpleDataChanged
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public string UniqueID { get; set; }

	public abstract string Version { get; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<SimpleDataChangedEventArgs> SimpleDataChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "TODO")]
	public void RaiseSimpleDataChanged()
	{
		if (SimpleDataChanged != null)
		{
			SimpleDataChanged(this, new SimpleDataChangedEventArgs(this));
		}
	}

	public virtual AbstractSimpleData CreateCopy(XmlSerializer simpleDataSerializer)
	{
		AbstractSimpleData result = null;
		if (simpleDataSerializer != null)
		{
			using MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = XmlWriter.Create(memoryStream);
			simpleDataSerializer.Serialize(xmlWriter, this);
			memoryStream.Position = 0L;
			result = (AbstractSimpleData)simpleDataSerializer.Deserialize(XmlReader.Create(memoryStream));
		}
		return result;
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
