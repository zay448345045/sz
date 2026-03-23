using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriMana.Detail
{
	public abstract class RendererResource : IDisposable
	{
		private bool disposed;

		~RendererResource()
		{
			Dispose(false);
		}

		public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (!disposed)
			{
				if (disposing)
				{
					OnDisposeManaged();
				}
				OnDisposeUnmanaged();
				disposed = true;
			}
		}

		public int GetNumberOfFrameBeforeDestroy(int playerId)
		{
			return CRIWAREA77B4237(playerId);
		}

		protected abstract void OnDisposeManaged();

		protected abstract void OnDisposeUnmanaged();

		public abstract bool IsPrepared();

		public abstract bool ContinuePreparing();

		public abstract void AttachToPlayer(int playerId);

		public abstract bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop);

		public abstract bool UpdateMaterial(Material material);

		public abstract void UpdateTextures();

		public abstract bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, Shader userShader);

		public abstract void SetApplyTargetAlpha(bool flag);

		public virtual void OnPlayerPause(bool pauseStatus)
		{
		}

		public virtual bool OnPlayerStopForSeek()
		{
			return false;
		}

		public virtual void OnPlayerStart()
		{
		}

		public virtual bool ShouldSkipDestroyOnStopForSeek()
		{
			return false;
		}

		public static uint NextPowerOfTwo(uint x)
		{
			x--;
			x |= x >> 1;
			x |= x >> 2;
			x |= x >> 4;
			x |= x >> 8;
			x |= x >> 16;
			return x + 1;
		}

		public static int NextPowerOfTwo(int x)
		{
			return (int)NextPowerOfTwo((uint)x);
		}

		public static int CeilingWith(int x, int ceilingValue)
		{
			return (x + ceilingValue - 1) & -ceilingValue;
		}

		public static int Ceiling16(int x)
		{
			return (x + 15) & -16;
		}

		public static int Ceiling32(int x)
		{
			return (x + 31) & -32;
		}

		public static int Ceiling64(int x)
		{
			return (x + 63) & -64;
		}

		public static int Ceiling256(int x)
		{
			return (x + 255) & -256;
		}

		protected static void DisposeTextures(Texture[] textures)
		{
			if (textures == null)
			{
				return;
			}
			for (int i = 0; i < textures.Length; i++)
			{
				if (textures[i] != null)
				{
					UnityEngine.Object.Destroy(textures[i]);
					textures[i] = null;
				}
			}
		}

		[DllImport("cri_ware_unity")]
		protected static extern bool CRIWARE597BC8D5(int player_id, int num_textures, IntPtr[] tex_ptrs, [In][Out] FrameInfo frame_info, ref bool frame_drop);

		[DllImport("cri_ware_unity")]
		protected static extern bool CRIWARE09E7841E(int player_id, int num_textures, [In][Out] IntPtr[] tex_ptrs);

		[DllImport("cri_ware_unity")]
		protected static extern bool CRIWAREA3ECA824(int player_id, int num_textures, [In][Out] IntPtr[] tex_ptrs);

		[DllImport("cri_ware_unity")]
		protected static extern bool CRIWARE20C11B9A(int player_id, int num_textures, [In][Out] IntPtr[] tex_ptrs);

		[DllImport("cri_ware_unity")]
		protected static extern sbyte CRIWAREA77B4237(int player_id);
	}
}
