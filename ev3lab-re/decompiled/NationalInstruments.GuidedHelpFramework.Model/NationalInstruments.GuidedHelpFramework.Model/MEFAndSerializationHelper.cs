using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Xml.Serialization;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.GuidedHelpFramework.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(MEFAndSerializationHelper))]
public class MEFAndSerializationHelper : IPartImportsSatisfiedNotification
{
	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public GuidedHelpParser GuidedHelpParser { get; set; }

	[Import]
	public GuidedHelpGenerator GuidedHelpGenerator { get; set; }

	public XmlSerializer XmlSimpleDataSerializerWithMEFTypes { get; private set; }

	[ImportMany]
	public IEnumerable<Lazy<ISimpleControlType, ISimpleControlTypeMetaData>> SimpleEditControlsLazy { get; set; }

	[ImportMany]
	public IEnumerable<Lazy<ITemplateLayoutControlType, ITemplateLayoutControlTypeMetaData>> TemplateLayoutControlsLazy { get; set; }

	[ImportMany]
	public IEnumerable<Lazy<ITemplateDataType, ITemplateDataTypeMetaData>> TemplateDataListLazy { get; set; }

	[ImportMany]
	public IEnumerable<Lazy<ISimpleDataType, ISimpleDataTypeMetaData>> SimpleDataLazy { get; set; }

	public Type[] SerializationDataTypeArray { get; private set; }

	public void OnImportsSatisfied()
	{
		InitializeTypeList();
		DateTime now = DateTime.Now;
		XmlSimpleDataSerializerWithMEFTypes = new XmlSerializer(typeof(AbstractSimpleData), SerializationDataTypeArray);
		DateTime now2 = DateTime.Now;
		X3Log.DebugLog.WriteLine("Time to create XmlSerializer for MEFAndSerializationHelper (seconds): " + (now2 - now).TotalSeconds);
	}

	public void InitializeTypeList()
	{
		List<Type> list = new List<Type>();
		foreach (Lazy<ISimpleDataType, ISimpleDataTypeMetaData> item in SimpleDataLazy)
		{
			Type type = item.Value.CreateData().GetType();
			if (!list.Contains(type))
			{
				list.Add(type);
				continue;
			}
			throw new TypeLoadException("Warning: There is a naming conflict between MEF imported classes. Do you have a duplicate plug-in in your plug-in directory?");
		}
		SerializationDataTypeArray = list.ToArray();
	}

	public T GetMEFObject<T>(string uniqueID) where T : class
	{
		if (uniqueID == null)
		{
			return null;
		}
		if ((object)typeof(T) == typeof(ITemplateLayoutControl))
		{
			ITemplateLayoutControlType mEFIObjectTemplateLayoutControl = GetMEFIObjectTemplateLayoutControl(uniqueID);
			if (mEFIObjectTemplateLayoutControl != null)
			{
				return mEFIObjectTemplateLayoutControl.CreateControl() as T;
			}
		}
		else if ((object)typeof(T) == typeof(ISimpleControl))
		{
			ISimpleControlType mEFObjectSimpleEditControl = GetMEFObjectSimpleEditControl(uniqueID);
			if (mEFObjectSimpleEditControl != null)
			{
				return mEFObjectSimpleEditControl.CreateControl() as T;
			}
			ISimpleControlType mEFObjectSimpleEditControl2 = GetMEFObjectSimpleEditControl("NoControlFound");
			if (mEFObjectSimpleEditControl2 != null)
			{
				return mEFObjectSimpleEditControl2.CreateControl() as T;
			}
		}
		else if ((object)typeof(T) == typeof(TemplateData))
		{
			ITemplateDataType mEFObjectTemplateData = GetMEFObjectTemplateData(uniqueID);
			if (mEFObjectTemplateData != null)
			{
				return mEFObjectTemplateData.CreateData() as T;
			}
		}
		else if ((object)typeof(T) == typeof(AbstractSimpleData))
		{
			ISimpleDataType mEFObjectISimpleDataType = GetMEFObjectISimpleDataType(uniqueID);
			if (mEFObjectISimpleDataType != null)
			{
				T val = mEFObjectISimpleDataType.CreateData() as T;
				if (val is IInitialize)
				{
					((IInitialize)val).Initialize();
				}
				return val;
			}
		}
		return null;
	}

	private ISimpleControlType GetMEFObjectSimpleEditControl(string uniqueID)
	{
		IEnumerable<ISimpleControlType> source = from lazyObject in SimpleEditControlsLazy
			let metadata = lazyObject.Metadata
			where metadata.UniqueID.Equals(uniqueID)
			select lazyObject.Value;
		if (source.Count() > 0)
		{
			return source.FirstOrDefault();
		}
		return null;
	}

	private ITemplateLayoutControlType GetMEFIObjectTemplateLayoutControl(string uniqueID)
	{
		IEnumerable<ITemplateLayoutControlType> source = from lazyObject in TemplateLayoutControlsLazy
			let metadata = lazyObject.Metadata
			where metadata.UniqueID.Equals(uniqueID)
			select lazyObject.Value;
		if (source.Count() > 0)
		{
			return source.FirstOrDefault();
		}
		return null;
	}

	private ITemplateDataType GetMEFObjectTemplateData(string uniqueID)
	{
		IEnumerable<ITemplateDataType> source = from lazyObject in TemplateDataListLazy
			let metadata = lazyObject.Metadata
			where metadata.UniqueID.Equals(uniqueID)
			select lazyObject.Value;
		if (source.Count() > 0)
		{
			return source.FirstOrDefault();
		}
		return null;
	}

	private ISimpleDataType GetMEFObjectISimpleDataType(string uniqueID)
	{
		IEnumerable<ISimpleDataType> source = from lazyObject in SimpleDataLazy
			let metadata = lazyObject.Metadata
			where metadata.UniqueID.Equals(uniqueID)
			select lazyObject.Value;
		if (source.Count() > 0)
		{
			return source.FirstOrDefault();
		}
		return null;
	}
}
