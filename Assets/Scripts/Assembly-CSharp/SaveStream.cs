using System.IO;

public class SaveStream : Stream
{
	public class Crc32
	{
		public const uint DefaultSeed = uint.MaxValue;

		private static uint[] _table;

		private uint _value;

		public uint Value
		{
			get
			{
				return _value;
			}
		}

		static Crc32()
		{
			uint num = 3988292384u;
			_table = new uint[256];
			uint num2 = 0u;
			for (uint num3 = 0u; num3 < _table.Length; num3++)
			{
				num2 = num3;
				for (int num4 = 8; num4 > 0; num4--)
				{
					num2 = (((num2 & 1) != 1) ? (num2 >> 1) : ((num2 >> 1) ^ num));
				}
				_table[num3] = num2;
			}
		}

		public void Add(byte[] buffer, int offset, int count)
		{
			_value ^= uint.MaxValue;
			while (--count >= 0)
			{
				_value = _table[(_value ^ buffer[offset++]) & 0xFF] ^ (_value >> 8);
			}
			_value ^= uint.MaxValue;
		}
	}

	public class Rc4
	{
		private byte[] _S;

		private int _x;

		private int _y;

		public Rc4(byte[] key)
		{
			SetKey(key);
		}

		public void SetKey(byte[] key)
		{
			int num = key.Length;
			if (_S == null)
			{
				_S = new byte[256];
			}
			for (int i = 0; i < 256; i++)
			{
				_S[i] = (byte)i;
			}
			int j = 0;
			int num2 = 0;
			for (; j < 256; j++)
			{
				num2 = (num2 + key[j % num] + _S[j]) & 0xFF;
				byte b = _S[j];
				_S[j] = _S[num2];
				_S[num2] = b;
			}
			Reset();
		}

		public void Reset()
		{
			_x = (_y = 0);
		}

		private byte GetNextMask()
		{
			_x = (_x + 1) & 0xFF;
			_y = (_y + _S[_x]) & 0xFF;
			byte b = _S[_x];
			_S[_x] = _S[_y];
			_S[_y] = b;
			return _S[(_S[_x] + _S[_y]) & 0xFF];
		}

		public void ProcessInPlace(byte[] buffer, int offset, int count)
		{
			while (--count >= 0)
			{
				buffer[offset++] ^= GetNextMask();
			}
		}
	}

	private Stream _decoratedStream;

	private Crc32 _crc32;

	private Rc4 _rc4;

	public uint Crc
	{
		get
		{
			return _crc32.Value;
		}
	}

	public override bool CanRead
	{
		get
		{
			return _decoratedStream.CanRead;
		}
	}

	public override bool CanSeek
	{
		get
		{
			return _decoratedStream.CanRead;
		}
	}

	public override bool CanWrite
	{
		get
		{
			return _decoratedStream.CanWrite;
		}
	}

	public override long Length
	{
		get
		{
			return _decoratedStream.Length;
		}
	}

	public override long Position
	{
		get
		{
			return _decoratedStream.Position;
		}
		set
		{
			_decoratedStream.Position = value;
		}
	}

	public SaveStream(Stream decoratedStream)
	{
		_decoratedStream = decoratedStream;
		_crc32 = new Crc32();
	}

	public SaveStream(Stream decoratedStream, byte[] key)
	{
		_decoratedStream = decoratedStream;
		_crc32 = new Crc32();
		if (key != null)
		{
			_rc4 = new Rc4(key);
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = _decoratedStream.Read(buffer, offset, count);
		_crc32.Add(buffer, offset, num);
		if (_rc4 != null)
		{
			_rc4.ProcessInPlace(buffer, offset, num);
		}
		return num;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (_rc4 != null)
		{
			_rc4.ProcessInPlace(buffer, offset, count);
		}
		_crc32.Add(buffer, offset, count);
		_decoratedStream.Write(buffer, offset, count);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return _decoratedStream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		_decoratedStream.SetLength(value);
	}

	public override void Flush()
	{
		_decoratedStream.Flush();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}

	public static uint GetCrc(Stream stream)
	{
		long position = stream.Position;
		byte[] array = new byte[512];
		Crc32 crc = new Crc32();
		int num = 0;
		do
		{
			num = stream.Read(array, 0, array.Length);
			crc.Add(array, 0, num);
		}
		while (num == array.Length);
		stream.Position = position;
		return crc.Value;
	}
}
