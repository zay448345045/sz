using System;
using CriMana;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Mana
{
	public class CriManaClip : PlayableAsset, ITimelineClipAsset
	{
		private struct MovieInfoStruct
		{
			public uint width;

			public uint height;

			public uint dispWidth;

			public uint dispHeight;

			public uint framerateN;

			public uint framerateD;

			public uint totalFrames;

			public CodecType _codecType;

			public CodecType _alphaCodecType;
		}

		public readonly Guid guid = Guid.NewGuid();

		public string m_moviePath = "";

		public bool m_loopWithinClip;

		[SerializeField]
		private double m_movieFrameRate;

		[SerializeField]
		private double m_clipDuration;

		public CriManaBehaviour m_manaBehaviour = new CriManaBehaviour();

		private MovieInfoStruct? m_movieInfoStruct;

		public ClipCaps clipCaps
		{
			get
			{
				return ClipCaps.Looping;
			}
		}

		public bool IsMovieInfoReady
		{
			get
			{
				return m_movieInfoStruct.HasValue;
			}
		}

		public override double duration
		{
			get
			{
				if (!(m_clipDuration > 0.0))
				{
					return 10.0;
				}
				return m_clipDuration;
			}
		}

		private MovieInfoStruct? StructToMovieInfo(MovieInfo movieInfo)
		{
			if (movieInfo == null)
			{
				return null;
			}
			return new MovieInfoStruct
			{
				width = movieInfo.width,
				height = movieInfo.height,
				dispWidth = movieInfo.dispWidth,
				dispHeight = movieInfo.dispHeight,
				framerateN = movieInfo.framerateN,
				framerateD = movieInfo.framerateD,
				totalFrames = movieInfo.totalFrames,
				_codecType = movieInfo.codecType,
				_alphaCodecType = movieInfo.alphaCodecType
			};
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<CriManaBehaviour>.Create(graph, m_manaBehaviour);
		}

		public void ReplaceMovieInfo(MovieInfo movieInfo)
		{
			MovieInfoStruct? movieInfoStruct = StructToMovieInfo(movieInfo);
			if (movieInfo != null && !movieInfoStruct.Equals(m_movieInfoStruct))
			{
				m_movieInfoStruct = movieInfoStruct;
				m_movieFrameRate = (double)m_movieInfoStruct.Value.framerateN / (double)m_movieInfoStruct.Value.framerateD;
				m_clipDuration = (double)m_movieInfoStruct.Value.totalFrames * 1000.0 / (double)m_movieInfoStruct.Value.framerateN;
			}
		}

		public int GetSeekFrame(double seekTimeSec, bool loop)
		{
			if (m_movieInfoStruct.HasValue)
			{
				double num = seekTimeSec * m_movieFrameRate;
				num = (loop ? (num % (double)m_movieInfoStruct.Value.totalFrames) : Math.Min(num, m_movieInfoStruct.Value.totalFrames - 1));
				return (int)num;
			}
			return 0;
		}
	}
}
