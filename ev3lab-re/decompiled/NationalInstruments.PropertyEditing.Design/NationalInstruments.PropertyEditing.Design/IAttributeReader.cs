using System;
using System.Xml;

namespace NationalInstruments.PropertyEditing.Design;

public interface IAttributeReader
{
	Attribute ReadAttribute(XmlReader reader);
}
