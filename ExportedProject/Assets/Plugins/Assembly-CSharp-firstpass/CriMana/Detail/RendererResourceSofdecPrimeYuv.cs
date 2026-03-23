using System;
using UnityEngine;

namespace CriMana.Detail
{
	public class RendererResourceSofdecPrimeYuv : RendererResource
	{
		private int width;

		private int height;

		private bool hasAlpha;

		private bool additive;

		private bool applyTargetAlpha;

		private bool useUserShader;

		private CodecType codecType;

		private Shader shader;

		private Material currentMaterial;

		private Vector4 movieTextureST = Vector4.zero;

		private Vector4 movieChromaTextureST = Vector4.zero;

		private Texture2D[] textureY = new Texture2D[NumTextureSets];

		private Texture2D[] textureU = new Texture2D[NumTextureSets];

		private Texture2D[] textureV = new Texture2D[NumTextureSets];

		private Texture2D[] textureA = new Texture2D[NumTextureSets];

		private IntPtr[][] nativeTextures = new IntPtr[NumTextureSets][];

		private int currentTextureSet;

		private int drawTextureSet;

		private int srcBlendMode;

		private int dstBlendMode;

		private int playerID;

		private bool hasTextureUpdated;

		private bool isTextureReady;

		private static int NumTextureSets
		{
			get
			{
				return 1;
			}
		}

		private static bool IsEditor
		{
			get
			{
				return false;
			}
		}

		public RendererResourceSofdecPrimeYuv(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			width = RendererResource.Ceiling256((int)movieInfo.width);
			height = RendererResource.Ceiling16((int)movieInfo.height);
			this.additive = additive;
			hasAlpha = movieInfo.hasAlpha;
			useUserShader = userShader != null;
			codecType = movieInfo.codecType;
			if (useUserShader)
			{
				shader = userShader;
			}
			else
			{
				string name = "CriMana/SofdecPrimeYuv";
				shader = Shader.Find(name);
			}
			if (hasAlpha)
			{
				srcBlendMode = (additive ? 1 : 5);
				dstBlendMode = 10;
			}
			else
			{
				srcBlendMode = 1;
				dstBlendMode = (additive ? 1 : 0);
			}
			UpdateMovieTextureST(movieInfo.dispWidth, movieInfo.dispHeight);
			for (int i = 0; i < NumTextureSets; i++)
			{
				textureY[i] = new Texture2D(width, height, TextureFormat.Alpha8, false);
				textureY[i].wrapMode = TextureWrapMode.Clamp;
				textureU[i] = new Texture2D(width / 2, height / 2, TextureFormat.Alpha8, false);
				textureU[i].wrapMode = TextureWrapMode.Clamp;
				textureV[i] = new Texture2D(width / 2, height / 2, TextureFormat.Alpha8, false);
				textureV[i].wrapMode = TextureWrapMode.Clamp;
				nativeTextures[i] = new IntPtr[4];
				nativeTextures[i][0] = textureY[i].GetNativeTexturePtr();
				nativeTextures[i][1] = textureU[i].GetNativeTexturePtr();
				nativeTextures[i][2] = textureV[i].GetNativeTexturePtr();
				if (hasAlpha)
				{
					textureA[i] = new Texture2D(width, height, TextureFormat.Alpha8, false);
					textureA[i].wrapMode = TextureWrapMode.Clamp;
					nativeTextures[i][3] = textureA[i].GetNativeTexturePtr();
				}
			}
			playerID = playerId;
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			for (int i = 0; i < NumTextureSets; i++)
			{
				if (textureY[i] != null)
				{
					if (IsEditor)
					{
						UnityEngine.Object.DestroyImmediate(textureY[i]);
					}
					else
					{
						UnityEngine.Object.Destroy(textureY[i]);
					}
					textureY[i] = null;
				}
				if (textureU[i] != null)
				{
					if (IsEditor)
					{
						UnityEngine.Object.DestroyImmediate(textureU[i]);
					}
					else
					{
						UnityEngine.Object.Destroy(textureU[i]);
					}
					textureU[i] = null;
				}
				if (textureV[i] != null)
				{
					if (IsEditor)
					{
						UnityEngine.Object.DestroyImmediate(textureV[i]);
					}
					else
					{
						UnityEngine.Object.Destroy(textureV[i]);
					}
					textureV[i] = null;
				}
				if (textureA[i] != null)
				{
					if (IsEditor)
					{
						UnityEngine.Object.DestroyImmediate(textureA[i]);
					}
					else
					{
						UnityEngine.Object.Destroy(textureA[i]);
					}
					textureA[i] = null;
				}
			}
		}

		public override bool IsPrepared()
		{
			return isTextureReady;
		}

		public override bool ContinuePreparing()
		{
			return true;
		}

		public override bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			bool num = movieInfo.codecType == codecType;
			bool flag = width >= (int)movieInfo.width && height >= (int)movieInfo.height;
			bool flag2 = hasAlpha == movieInfo.hasAlpha;
			bool flag3 = this.additive == additive;
			bool flag4 = !useUserShader || userShader == shader;
			return num && flag && flag2 && flag3 && flag4;
		}

		public override void SetApplyTargetAlpha(bool flag)
		{
			applyTargetAlpha = flag;
			if (hasAlpha || applyTargetAlpha)
			{
				srcBlendMode = (additive ? 1 : 5);
				dstBlendMode = 10;
			}
			else
			{
				srcBlendMode = 1;
				dstBlendMode = (additive ? 1 : 0);
			}
			if (currentMaterial != null)
			{
				currentMaterial.SetInt("_SrcBlendMode", srcBlendMode);
				currentMaterial.SetInt("_DstBlendMode", dstBlendMode);
				if (applyTargetAlpha)
				{
					currentMaterial.EnableKeyword("CRI_APPLY_TARGET_ALPHA");
				}
				else
				{
					currentMaterial.DisableKeyword("CRI_APPLY_TARGET_ALPHA");
				}
			}
		}

		public override bool OnPlayerStopForSeek()
		{
			return true;
		}

		public override void AttachToPlayer(int playerId)
		{
			hasTextureUpdated = false;
			isTextureReady = false;
		}

		public override bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop)
		{
			bool num = RendererResource.CRIWARE597BC8D5(playerId, 0, null, frameInfo, ref frameDrop);
			if (num && !frameDrop)
			{
				UpdateMovieTextureST(frameInfo.dispWidth, frameInfo.dispHeight);
				drawTextureSet = currentTextureSet;
				currentTextureSet = (currentTextureSet + 1) % NumTextureSets;
			}
			if (hasTextureUpdated)
			{
				isTextureReady = true;
			}
			return num;
		}

		public override bool UpdateMaterial(Material material)
		{
			if (!isTextureReady && NumTextureSets > 1)
			{
				return false;
			}
			if (currentMaterial != material)
			{
				if (material.shader != shader)
				{
					material.shader = shader;
				}
				material.SetInt("_SrcBlendMode", srcBlendMode);
				material.SetInt("_DstBlendMode", dstBlendMode);
				if (hasAlpha)
				{
					material.EnableKeyword("CRI_ALPHA_MOVIE");
				}
				if (applyTargetAlpha)
				{
					material.EnableKeyword("CRI_APPLY_TARGET_ALPHA");
				}
				if (QualitySettings.activeColorSpace == ColorSpace.Linear)
				{
					material.EnableKeyword("CRI_LINEAR_COLORSPACE");
				}
				currentMaterial = material;
			}
			material.SetTexture("_TextureY", textureY[drawTextureSet]);
			material.SetTexture("_TextureU", textureU[drawTextureSet]);
			material.SetTexture("_TextureV", textureV[drawTextureSet]);
			material.SetVector("_MovieTexture_ST", movieTextureST);
			material.SetVector("_MovieChromaTexture_ST", movieChromaTextureST);
			if (hasAlpha)
			{
				material.SetTexture("_TextureA", textureA[drawTextureSet]);
				material.SetVector("_MovieAlphaTexture_ST", movieTextureST);
			}
			return true;
		}

		private void UpdateMovieTextureST(uint dispWidth, uint dispHeight)
		{
			float x = ((dispWidth != width) ? ((float)(dispWidth - 1) / (float)width) : 1f);
			float num = ((dispHeight != height) ? ((float)(dispHeight - 1) / (float)height) : 1f);
			movieTextureST.x = x;
			movieTextureST.y = 0f - num;
			movieTextureST.z = 0f;
			movieTextureST.w = num;
			x = ((dispWidth != width) ? ((float)(dispWidth / 2 - 1) / (float)width * 2f) : 1f);
			num = ((dispHeight != height) ? ((float)(dispHeight / 2 - 1) / (float)height * 2f) : 1f);
			movieChromaTextureST.x = x;
			movieChromaTextureST.y = 0f - num;
			movieChromaTextureST.z = 0f;
			movieChromaTextureST.w = num;
		}

		public override void UpdateTextures()
		{
			int num_textures = 3;
			if (hasAlpha)
			{
				num_textures = 4;
			}
			hasTextureUpdated |= RendererResource.CRIWARE09E7841E(playerID, num_textures, nativeTextures[currentTextureSet]);
		}
	}
}
