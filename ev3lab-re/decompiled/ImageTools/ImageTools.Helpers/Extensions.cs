using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Resources;

namespace ImageTools.Helpers;

public static class Extensions
{
	public static readonly Rect ZeroRect = new Rect(0.0, 0.0, 0.0, 0.0);

	public static byte[] ToArrayByBitsLength(this byte[] bytes, int bits)
	{
		__ContractsRuntime.Requires<ArgumentNullException>(bytes != null, "Bytes cannot be null.", "bytes != null");
		__ContractsRuntime.Requires<ArgumentException>(bits > 0, "Bits must be greater than zero.", "bits > 0");
		byte[] array = null;
		if (bits < 8)
		{
			array = new byte[bytes.Length * 8 / bits];
			int num = (int)Math.Pow(2.0, bits) - 1;
			int num2 = 255 >> 8 - bits;
			int num3 = 0;
			for (int i = 0; i < bytes.Length; i++)
			{
				for (int j = 0; j < 8; j += bits)
				{
					int num4 = ((bytes[i] >> 8 - bits - j) & num2) * (255 / num);
					array[num3] = (byte)num4;
					num3++;
				}
			}
		}
		else
		{
			array = bytes;
		}
		return array;
	}

	public static Stream GetLocalResourceStream(Uri uri)
	{
		if (__ContractsRuntime.insideContractEvaluation <= 4)
		{
			try
			{
				__ContractsRuntime.insideContractEvaluation++;
				__ContractsRuntime.Requires<ArgumentNullException>(uri != null, "Uri cannot be null.", "uri != null");
			}
			finally
			{
				__ContractsRuntime.insideContractEvaluation--;
			}
		}
		StreamResourceInfo resourceStream = Application.GetResourceStream(uri).Result;
		if (resourceStream == null)
		{
			Application current = Application.Current;
			if (current != null)
			{
				Type type = ((object)current).GetType();
				string text = type.Assembly.FullName.Split(new char[1] { ',' })[0];
				string originalString = uri.OriginalString;
				originalString = string.Format(CultureInfo.CurrentCulture, "{0};component/{1}", new object[2] { text, originalString });
				originalString = originalString.Replace("\\", "/");
				originalString = originalString.Replace("//", "/");
				Uri uri2 = new Uri(originalString, UriKind.Relative);
				resourceStream = Application.GetResourceStream(uri2).Result;
			}
		}
		return (resourceStream != null) ? resourceStream.Stream : null;
	}

	public static Rectangle Multiply(Rectangle rectangle, double factor)
	{
		rectangle.X = (int)((double)rectangle.X * factor);
		rectangle.Y = (int)((double)rectangle.Y * factor);
		rectangle.Width = (int)((double)rectangle.Width * factor);
		rectangle.Height = (int)((double)rectangle.Height * factor);
		return rectangle;
	}

	public static Rect Multiply(Rect rectangle, double factor)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		rectangle.X *= factor;
		rectangle.Y *= factor;
		rectangle.Width *= factor;
		rectangle.Height *= factor;
		return rectangle;
	}

	public static bool IsNumber(this double value)
	{
		return !double.IsInfinity(value) && !double.IsNaN(value);
	}

	public static bool IsNumber(this float value)
	{
		return !float.IsInfinity(value) && !float.IsNaN(value);
	}

	public static void Foreach<T>(this IEnumerable<T> items, Action<T> action)
	{
		__ContractsRuntime.Requires<ArgumentNullException>(items != null, "Items cannot be null", "items != null");
		__ContractsRuntime.Requires<ArgumentNullException>(action != null, "Action cannot be null.", "action != null");
		foreach (T item in items)
		{
			if (item != null)
			{
				action(item);
			}
		}
	}

	public static void Foreach(this IEnumerable items, Action<object> action)
	{
		__ContractsRuntime.Requires<ArgumentNullException>(items != null, "Items cannot be null", "items != null");
		__ContractsRuntime.Requires<ArgumentNullException>(action != null, "Action cannot be null.", "action != null");
		foreach (object item in items)
		{
			if (item != null)
			{
				action(item);
			}
		}
	}

	public static void AddRange<TItem>(this ObservableCollection<TItem> target, IEnumerable<TItem> elements)
	{
		__ContractsRuntime.Requires<ArgumentNullException>(target != null, "Target cannot be null", "target != null");
		__ContractsRuntime.Requires<ArgumentNullException>(elements != null, "Elements cannot be null.", "elements != null");
		foreach (TItem element in elements)
		{
			target.Add(element);
		}
	}

	public static void AddRange<TItem>(this Collection<TItem> target, IEnumerable<TItem> elements)
	{
		__ContractsRuntime.Requires<ArgumentNullException>(target != null, "Target cannot be null", "target != null");
		__ContractsRuntime.Requires<ArgumentNullException>(elements != null, "Elements cannot be null.", "elements != null");
		foreach (TItem element in elements)
		{
			target.Add(element);
		}
	}

	public static bool IsBetween<TValue>(this TValue value, TValue low, TValue high) where TValue : IComparable
	{
		return Comparer<TValue>.Default.Compare(low, value) <= 0 && Comparer<TValue>.Default.Compare(high, value) >= 0;
	}

	public static TValue RemainBetween<TValue>(this TValue value, TValue low, TValue high) where TValue : IComparable
	{
		TValue result = value;
		if (Comparer<TValue>.Default.Compare(high, low) < 0)
		{
			result = low;
		}
		else if (Comparer<TValue>.Default.Compare(value, low) <= 0)
		{
			result = low;
		}
		else if (Comparer<TValue>.Default.Compare(value, high) >= 0)
		{
			result = high;
		}
		return result;
	}

	public static void Swap<TRef>(ref TRef lhs, ref TRef rhs) where TRef : class
	{
		TRef val = lhs;
		lhs = rhs;
		rhs = val;
	}

	static Extensions()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
	}
}
