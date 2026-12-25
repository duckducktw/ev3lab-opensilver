using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Media;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class AudioBuffer
{
	// OpenSilver/WASM port: Silverlight MediaStreamSource and AudioSink are not available in browser WASM.
	// Audio playback uses WriteWavToStream + browser Audio element in LoadedState.
	private class CustomSource
	{
		public CustomSource(AudioBuffer parent, double startAsFraction, double endAsFraction)
		{
		}
	}

	private class CustomAudioSink
	{
		public CustomAudioSink(AudioBuffer parent)
		{
		}
	}

	private class AudioDataIntStream : IntStream
	{
		private AudioBuffer p;

		public int Length => (int)(p._buffer.Length / p._format.BlockSize);

		public AudioDataIntStream(AudioBuffer parent)
		{
			p = parent;
		}

		public uint? ReadNext()
		{
			if (p._format.Channels == 1)
			{
				if (p._format.BytesPerSample == 1)
				{
					int num = p._buffer.ReadByte();
					if (num == -1)
					{
						return null;
					}
					return (uint)(num << 8);
				}
				if (p._format.BytesPerSample == 2)
				{
					int num2 = p._buffer.ReadByte();
					if (num2 == -1)
					{
						return null;
					}
					int num3 = p._buffer.ReadByte();
					if (num3 == -1)
					{
						return null;
					}
					return (uint)(num2 + ((num3 ^ 0x80) << 8));
				}
				if (p._format.BytesPerSample == 4)
				{
					int num4 = p._buffer.ReadByte();
					if (num4 == -1)
					{
						return null;
					}
					int num5 = p._buffer.ReadByte();
					if (num5 == -1)
					{
						return null;
					}
					int num6 = p._buffer.ReadByte();
					if (num6 == -1)
					{
						return null;
					}
					int num7 = p._buffer.ReadByte();
					if (num7 == -1)
					{
						return null;
					}
					return (uint)(num4 + ((num5 ^ 0x80) << 8) + ((num6 ^ 0x80) << 16) + ((num7 ^ 0x80) << 24));
				}
				throw new NotSupportedException();
			}
			if (p._format.Channels == 2)
			{
				if (p._format.BytesPerSample == 1)
				{
					int num8 = p._buffer.ReadByte();
					if (num8 == -1)
					{
						return null;
					}
					int num9 = p._buffer.ReadByte();
					if (num9 == -1)
					{
						return null;
					}
					return (uint)(num8 + num9 << 7);
				}
				if (p._format.BytesPerSample == 2)
				{
					int num10 = p._buffer.ReadByte();
					if (num10 == -1)
					{
						return null;
					}
					int num11 = p._buffer.ReadByte();
					if (num11 == -1)
					{
						return null;
					}
					int num12 = p._buffer.ReadByte();
					if (num12 == -1)
					{
						return null;
					}
					int num13 = p._buffer.ReadByte();
					if (num13 == -1)
					{
						return null;
					}
					return (uint)((num10 + ((num11 ^ 0x80) << 8) + num12 + ((num13 ^ 0x80) << 8)) / 2);
				}
				if (p._format.BytesPerSample == 4)
				{
					int num14 = p._buffer.ReadByte();
					if (num14 == -1)
					{
						return null;
					}
					int num15 = p._buffer.ReadByte();
					if (num15 == -1)
					{
						return null;
					}
					int num16 = p._buffer.ReadByte();
					if (num16 == -1)
					{
						return null;
					}
					int num17 = p._buffer.ReadByte();
					if (num17 == -1)
					{
						return null;
					}
					int num18 = p._buffer.ReadByte();
					if (num18 == -1)
					{
						return null;
					}
					int num19 = p._buffer.ReadByte();
					if (num19 == -1)
					{
						return null;
					}
					int num20 = p._buffer.ReadByte();
					if (num20 == -1)
					{
						return null;
					}
					int num21 = p._buffer.ReadByte();
					if (num21 == -1)
					{
						return null;
					}
					return (uint)((num14 + ((num15 ^ 0x80) << 8) + num16 + ((num17 ^ 0x80) << 8) + num18 + ((num19 ^ 0x80) << 8) + num20 + ((num21 ^ 0x80) << 8)) / 4);
				}
				throw new NotSupportedException();
			}
			throw new NotSupportedException();
		}

		public void seekTo(int loc)
		{
			p._buffer.Position = loc * p._format.BlockSize;
		}
	}

	private MemoryStream _buffer;

	private CustomAudioFormat _format;

	public bool HasData => _buffer.Length > 0;

	public double TotalTimeSeconds
	{
		get
		{
			if (_format != null)
			{
				return (double)_buffer.Length / (double)_format.BytesPerSecond;
			}
			return 0.0;
		}
	}

	public IntStream Stream { get; private set; }

	public object Sink { get; private set; }

	public event OnSampleArrive ArriveEvent;

	public event OnDataClear ClearEvent;

	public AudioBuffer()
	{
		Sink = new CustomAudioSink(this);
		Stream = new AudioDataIntStream(this);
		_buffer = new MemoryStream();
		_format = new CustomAudioFormat(8, 1, 44100);
	}

	public void ReadFromFileStream(Stream fs, AudioFileReader afr)
	{
		ClearMemoryStream();
		_format = afr.CopyStream(fs, _buffer);
		_buffer.Seek(0L, SeekOrigin.Begin);
	}

	public void WriteRsoToStream(Stream fs, double startFraction, double endFraction)
	{
		byte value = 1;
		byte value2 = 0;
		ushort num = 8000;
		ushort num2 = 0;
		double num3 = (double)(int)num / (double)_format.SamplesPerSecond;
		long num4 = _format.AlignToBlock((long)(startFraction * (double)_buffer.Length));
		long num5 = _format.AlignToBlock((long)(endFraction * (double)_buffer.Length));
		int num6 = (int)((double)((num5 - num4) / _format.BlockSize) * num3);
		if (num6 >= 65536)
		{
			num6 = 65535;
		}
		ushort length = (ushort)num6;
		_buffer.Seek(num4, SeekOrigin.Begin);
		fs.WriteByte(value);
		fs.WriteByte(value2);
		fs.WriteByte((byte)(length >> 8));
		fs.WriteByte((byte)(length & 0xFF));
		fs.WriteByte((byte)(num >> 8));
		fs.WriteByte((byte)(num & 0xFF));
		fs.WriteByte((byte)(num2 >> 8));
		fs.WriteByte((byte)(num2 & 0xFF));
		Resampler resampler = new DumbResampler();
		int written = 0;
		SampleSink sink = (byte b) =>
		{
			if (written < length)
			{
				written++;
				fs.WriteByte(b);
			}
		};
		SampleSource source;
		if (_format.BitsPerSample == 8)
		{
			if (_format.Channels == 1)
			{
				source = () => (written >= length) ? (-1) : _buffer.ReadByte();
			}
			else
			{
				if (_format.Channels != 2)
				{
					throw new NotSupportedException();
				}
				source = () => (written >= length) ? (-1) : ((_buffer.ReadByte() + _buffer.ReadByte()) / 2);
			}
		}
		else if (_format.BitsPerSample == 16)
		{
			if (_format.Channels == 1)
			{
				source = () =>
				{
					if (written == length)
					{
						return -1;
					}
					_buffer.ReadByte();
					return 0x80 ^ _buffer.ReadByte();
				};
			}
			else
			{
				if (_format.Channels != 2)
				{
					throw new NotSupportedException();
				}
				source = () =>
				{
					if (written >= length)
					{
						return -1;
					}
					_buffer.ReadByte();
					int num7 = 0x80 ^ _buffer.ReadByte();
					_buffer.ReadByte();
					int num8 = 0x80 ^ _buffer.ReadByte();
					return (num7 + num8) / 2;
				};
			}
		}
		else
		{
			if (_format.BitsPerSample != 32)
			{
				throw new NotSupportedException();
			}
			if (_format.Channels == 1)
			{
				source = () =>
				{
					if (written >= length)
					{
						return -1;
					}
					_buffer.ReadByte();
					_buffer.ReadByte();
					_buffer.ReadByte();
					return _buffer.ReadByte();
				};
			}
			else
			{
				if (_format.Channels != 2)
				{
					throw new NotSupportedException();
				}
				source = () =>
				{
					if (written >= length)
					{
						return -1;
					}
					_buffer.ReadByte();
					_buffer.ReadByte();
					_buffer.ReadByte();
					int num7 = 0x80 ^ _buffer.ReadByte();
					_buffer.ReadByte();
					_buffer.ReadByte();
					_buffer.ReadByte();
					int num8 = 0x80 ^ _buffer.ReadByte();
					return (num7 + num8) / 2;
				};
			}
		}
		resampler.Resample(source, sink, num3);
		_buffer.Seek(0L, SeekOrigin.Begin);
		fs.Close();
	}

	public void WriteWavToStream(Stream fs, double startFraction, double endFraction)
	{
		byte[] buffer = new byte[4] { 82, 73, 70, 70 };
		byte[] buffer2 = new byte[4] { 87, 65, 86, 69 };
		byte[] buffer3 = new byte[4] { 70, 77, 84, 32 };
		byte[] buffer4 = new byte[4] { 68, 65, 84, 65 };
		_ = _format.Channels;
		_ = _format.SamplesPerSecond;
		long num = _format.AlignToBlock((long)(startFraction * (double)_buffer.Length));
		long num2 = _format.AlignToBlock((long)(endFraction * (double)_buffer.Length));
		long num3 = (num2 - num) / _format.BlockSize;
		_buffer.Seek(num, SeekOrigin.Begin);
		fs.Write(buffer, 0, 4);
		fs.Write(BitConverter.GetBytes((int)num3 + 36), 0, 4);
		fs.Write(buffer2, 0, 4);
		fs.Write(buffer3, 0, 4);
		fs.Write(BitConverter.GetBytes(16), 0, 4);
		fs.Write(BitConverter.GetBytes((short)1), 0, 2);
		fs.Write(BitConverter.GetBytes((short)_format.Channels), 0, 2);
		fs.Write(BitConverter.GetBytes(_format.SamplesPerSecond), 0, 4);
		fs.Write(BitConverter.GetBytes(0), 0, 4);
		fs.Write(BitConverter.GetBytes((short)0), 0, 2);
		fs.Write(BitConverter.GetBytes((short)_format.BitsPerSample), 0, 2);
		fs.Write(buffer4, 0, 4);
		fs.Write(BitConverter.GetBytes((int)num3), 0, 4);
		fs.WriteBytes(_buffer, num3);
		_buffer.Seek(0L, SeekOrigin.Begin);
		fs.Close();
	}

	public object GenerateSource(double start, double end)
	{
		return new CustomSource(this, start, end);
	}

	public void ClearMemoryStream()
	{
		_buffer = new MemoryStream();
		ClearEvent();
	}
}
