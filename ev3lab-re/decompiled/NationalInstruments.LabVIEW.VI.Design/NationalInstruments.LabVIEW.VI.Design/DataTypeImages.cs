using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace NationalInstruments.LabVIEW.VI.Design;

public sealed class DataTypeImages
{
	private static readonly Dictionary<Type, ImageSource> _smallTypeImages = GenerateTypeSmallImageMap();

	private static readonly ImageSource _smallUnknownType = GenerateSmallUnknownTypeImage();

	private static readonly ImageSource _smallMixedTypes = GenerateSmallMixedTypesImage();

	private static readonly Dictionary<Type, ImageSource> _largeTypeImages = GenerateTypeLargeImageMap();

	private static readonly ImageSource _largeUnknownType = GenerateLargeUnknownTypeImage();

	private static readonly ImageSource _largeMixedTypes = GenerateLargeMixedTypesImage();

	private DataTypeImages()
	{
	}

	private static Dictionary<Type, ImageSource> GenerateTypeSmallImageMap()
	{
		DataTypeImages assemblySource = new DataTypeImages();
		Dictionary<Type, ImageSource> dictionary = new Dictionary<Type, ImageSource>();
		dictionary[typeof(double)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.double_16.png");
		dictionary[typeof(float)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.single_16.png");
		dictionary[typeof(decimal)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.decimal_16.png");
		dictionary[typeof(ulong)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.uint64_16.png");
		dictionary[typeof(uint)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.uint32_16.png");
		dictionary[typeof(ushort)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.uint16_16.png");
		dictionary[typeof(byte)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.uint08_16.png");
		dictionary[typeof(long)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.int64_16.png");
		dictionary[typeof(int)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.int32_16.png");
		dictionary[typeof(short)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.int16_16.png");
		dictionary[typeof(sbyte)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.int08_16.png");
		dictionary[typeof(string)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.string_16.png");
		dictionary[typeof(bool)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.bool_16.png");
		return dictionary;
	}

	private static Dictionary<Type, ImageSource> GenerateTypeLargeImageMap()
	{
		DataTypeImages assemblySource = new DataTypeImages();
		Dictionary<Type, ImageSource> dictionary = new Dictionary<Type, ImageSource>();
		dictionary[typeof(double)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.double_32.png");
		dictionary[typeof(float)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.single_32.png");
		dictionary[typeof(decimal)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.decimal_32.png");
		dictionary[typeof(ulong)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.uint64_32.png");
		dictionary[typeof(uint)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.uint32_32.png");
		dictionary[typeof(ushort)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.uint16_32.png");
		dictionary[typeof(byte)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.uint08_32.png");
		dictionary[typeof(long)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.int64_32.png");
		dictionary[typeof(int)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.int32_32.png");
		dictionary[typeof(short)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.int16_32.png");
		dictionary[typeof(sbyte)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.int08_32.png");
		dictionary[typeof(string)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.string_32.png");
		dictionary[typeof(bool)] = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.system.bool_32.png");
		return dictionary;
	}

	private static ImageSource GenerateLargeUnknownTypeImage()
	{
		DataTypeImages assemblySource = new DataTypeImages();
		return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/BlockDiagram/used_type32.png");
	}

	private static ImageSource GenerateLargeMixedTypesImage()
	{
		DataTypeImages assemblySource = new DataTypeImages();
		return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.multipletypes_32.png");
	}

	private static ImageSource GenerateSmallUnknownTypeImage()
	{
		DataTypeImages assemblySource = new DataTypeImages();
		return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/BlockDiagram/used_type16.png");
	}

	private static ImageSource GenerateSmallMixedTypesImage()
	{
		DataTypeImages assemblySource = new DataTypeImages();
		return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, "Designer/Resources/datatype.multipletypes_16.png");
	}

	public static ImageSource GetSmallImage(Type type)
	{
		if (_smallTypeImages.TryGetValue(type, out var value))
		{
			return value;
		}
		return _smallUnknownType;
	}

	public static ImageSource GetLargeImage(Type type)
	{
		if (_largeTypeImages.TryGetValue(type, out var value))
		{
			return value;
		}
		return _largeUnknownType;
	}

	public static ImageSource GetSmallMixedTypesImage()
	{
		return _smallMixedTypes;
	}

	public static ImageSource GetLargeMixedTypesImage()
	{
		return _largeMixedTypes;
	}
}
