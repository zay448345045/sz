using System.Runtime.InteropServices;

namespace CriMana
{
	[StructLayout(LayoutKind.Sequential)]
	public class MovieInfo
	{
		private uint _reserved1;

		private uint _hasAlpha;

		public uint width;

		public uint height;

		public uint dispWidth;

		public uint dispHeight;

		public uint framerateN;

		public uint framerateD;

		public uint totalFrames;

		private uint _codecType;

		private uint _alphaCodecType;

		public uint numAudioStreams;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public AudioInfo[] audioPrm;

		public uint numSubtitleChannels;

		public uint maxSubtitleSize;

		public uint maxChunkSize;

		public bool hasAlpha
		{
			get
			{
				return _hasAlpha == 1;
			}
			set
			{
				_hasAlpha = (value ? 1u : 0u);
			}
		}

		public CodecType codecType
		{
			get
			{
				return (CodecType)_codecType;
			}
			set
			{
				_codecType = (uint)value;
			}
		}

		public CodecType alphaCodecType
		{
			get
			{
				return (CodecType)_alphaCodecType;
			}
			set
			{
				_alphaCodecType = (uint)value;
			}
		}
	}
}
