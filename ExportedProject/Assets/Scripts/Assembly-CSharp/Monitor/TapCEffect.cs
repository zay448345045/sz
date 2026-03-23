using Fx;
using MAI2.Util;
using MAI2System;
using Manager;
using UnityEngine;

namespace Monitor
{
	public class TapCEffect : MonoBehaviour
	{
		private GameObject _particleRootObject;

		private FX_Mai2_Note_Color _particleControler;

		private int initializeCounter;

		public void Intialize(Vector3 posVec)
		{
			base.gameObject.SetActive(true);
			_particleRootObject.SetActive(true);
			_particleControler.transform.SetPositionAndRotation(posVec, Quaternion.identity);
			FX_Mai2_Note_Color particleControler = _particleControler;
			if ((object)particleControler != null)
			{
				particleControler.Play();
			}
		}

		public void SetUpParticle(int monitorIndex)
		{
			_particleRootObject = Object.Instantiate(GameParticleContainer.CenterBackEffect[(int)Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).UserOption.TapDesign], base.transform);
			_particleRootObject.SetActive(false);
			_particleControler = _particleRootObject.GetComponent<FX_Mai2_Note_Color>();
			if (Singleton<SystemConfig>.Instance.config.DisplayType != 0)
			{
				ParticleSystemRenderer[] componentsInChildren = _particleControler.GetComponentsInChildren<ParticleSystemRenderer>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].maxParticleSize = 1f;
				}
			}
			FX_Mai2_Note_Color particleControler = _particleControler;
			if ((object)particleControler != null)
			{
				particleControler.Play();
			}
		}

		public void PreLoad()
		{
			base.gameObject.SetActive(true);
			FX_Mai2_Note_Color particleControler = _particleControler;
			if ((object)particleControler != null)
			{
				particleControler.Play();
			}
		}

		public void Execute()
		{
			if (_particleControler.IsStop())
			{
				base.gameObject.SetActive(false);
				_particleRootObject.SetActive(false);
			}
		}

		public bool IsStop()
		{
			initializeCounter++;
			if (initializeCounter > 10)
			{
				_particleControler.Stop();
			}
			return _particleControler.IsStop();
		}

		public void Stop()
		{
			base.gameObject.SetActive(false);
			_particleControler.Stop();
		}
	}
}
