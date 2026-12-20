using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(IPropertyEditorIconRegistry))]
public class PropertyEditorIconRegistry : IPropertyEditorIconRegistry
{
	private class SubClassOrdering : IComparer<Type>
	{
		public int Compare(Type x, Type y)
		{
			if ((object)x == y)
			{
				return 0;
			}
			if (x.IsSubclassOf(y))
			{
				return -1;
			}
			if (y.IsSubclassOf(x))
			{
				return 1;
			}
			return string.Compare(x.AssemblyQualifiedName, y.AssemblyQualifiedName, StringComparison.OrdinalIgnoreCase);
		}
	}

	private IPropertyEditorIconLoader _iconSource;

	private SortedSet<Type> _sortedTypeToIconMapKeys = new SortedSet<Type>(TypeOrder);

	private Dictionary<Type, Uri> _typeToIconMap = new Dictionary<Type, Uri>();

	private Dictionary<Type, ImageSource> _resolvedTypeImages = new Dictionary<Type, ImageSource>();

	private Dictionary<Uri, ImageSource> _resolvedImages = new Dictionary<Uri, ImageSource>();

	private static IComparer<Type> _typeOrder;

	[Import(AllowDefault = true)]
	public IPropertyEditorIconLoader IconSource
	{
		get
		{
			return _iconSource;
		}
		set
		{
			if (!object.ReferenceEquals(value, _iconSource))
			{
				_iconSource = value;
				if (_iconSource != null)
				{
					PropertyEditorIconLoader.RegisterIcons(this, _iconSource);
				}
			}
		}
	}

	public ImageSource DefaultImage => GetImageForUri(DefaultImageUri);

	public ImageSource MultiTypeImage => GetImageForUri(MultiSelectImageUri);

	private static IComparer<Type> TypeOrder
	{
		get
		{
			if (_typeOrder == null)
			{
				_typeOrder = new SubClassOrdering();
			}
			return _typeOrder;
		}
	}

	internal Uri MultiSelectImageUri { get; set; }

	internal Uri DefaultImageUri { get; set; }

	private ImageSource GetImageForUri(Uri uri)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		if (uri == null)
		{
			return null;
		}
		if (_resolvedImages.TryGetValue(uri, out var value))
		{
			return value;
		}
		ImageSource val = (ImageSource)new BitmapImage(uri);
		_resolvedImages[uri] = val;
		return val;
	}

	public ImageSource GetImageForType(Type t)
	{
		if (_resolvedTypeImages.TryGetValue(t, out var value))
		{
			return value;
		}
		return ResolveImageForType(t);
	}

	private ImageSource ResolveImageForType(Type t)
	{
		Type type = FindKeyForType(t);
		if ((object)type == null)
		{
			return DefaultImage;
		}
		if ((object)t != type && _resolvedTypeImages.TryGetValue(type, out var value))
		{
			_resolvedTypeImages.Add(t, value);
			return value;
		}
		if (_typeToIconMap.TryGetValue(type, out var value2))
		{
			value = GetImageForUri(value2);
			_resolvedTypeImages.Add(type, value);
			if ((object)t != type)
			{
				_resolvedTypeImages.Add(t, value);
			}
		}
		else
		{
			value = DefaultImage;
		}
		return value;
	}

	private Type FindKeyForType(Type t)
	{
		if (_typeToIconMap.ContainsKey(t))
		{
			return t;
		}
		return _sortedTypeToIconMapKeys.FirstOrDefault((Type type) => t.IsSubclassOf(type));
	}

	internal void AddIconForType(Type type, Uri imageUri)
	{
		_typeToIconMap[type] = imageUri;
		_sortedTypeToIconMapKeys.Add(type);
		_resolvedTypeImages.Remove(type);
	}
}
