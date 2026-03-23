using System;
using System.Reflection;
using UnityEngine;

namespace CriMana.Detail
{
	public static class AutoResisterRendererResourceFactories
	{
		[RendererResourceFactoryPriority(7050)]
		public class RendererResourceFactoryH264Yuv : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				if (movieInfo.codecType != CodecType.H264)
				{
					return null;
				}
				return new RendererResourceH264Yuv(playerId, movieInfo, additive, userShader);
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[RendererResourceFactoryPriority(5000)]
		public class RendererResourceFactorySofdecPrimeYuv : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				if (movieInfo.codecType != CodecType.SofdecPrime)
				{
					return null;
				}
				return new RendererResourceSofdecPrimeYuv(playerId, movieInfo, additive, userShader);
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[RendererResourceFactoryPriority(9000)]
		public class RendererResourceFactoryySofdecVp9Yuv : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				if (movieInfo.codecType != CodecType.VP9)
				{
					return null;
				}
				return new RendererResourceSofdecPrimeYuv(playerId, movieInfo, additive, userShader);
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		public static void InvokeAutoRegister()
		{
			Type[] nestedTypes = typeof(AutoResisterRendererResourceFactories).GetNestedTypes(BindingFlags.Public);
			foreach (Type type in nestedTypes)
			{
				if (!type.IsSubclassOf(typeof(RendererResourceFactory)))
				{
					Debug.LogError("[CRIWARE] internal logic error. " + type.Name + " is required to be a subclass of RendererResourceFactory.");
					continue;
				}
				RendererResourceFactoryPriorityAttribute rendererResourceFactoryPriorityAttribute = (RendererResourceFactoryPriorityAttribute)Attribute.GetCustomAttribute(type, typeof(RendererResourceFactoryPriorityAttribute));
				if (rendererResourceFactoryPriorityAttribute == null)
				{
					Debug.LogError("[CRIWARE] internal logic error. need priority attribute. (" + type.Name + ")");
				}
				else
				{
					RendererResourceFactory.RegisterFactory((RendererResourceFactory)Activator.CreateInstance(type), rendererResourceFactoryPriorityAttribute.priority);
				}
			}
		}
	}
}
