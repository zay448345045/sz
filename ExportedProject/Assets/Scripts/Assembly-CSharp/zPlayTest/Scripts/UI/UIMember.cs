using System.Linq;
using Manager.Party.Party;
using UnityEngine;
using UnityEngine.UI;

namespace zPlayTest.Scripts.UI
{
	public class UIMember : MonoBehaviour
	{
		[SerializeField]
		private GameObject _rig;

		[SerializeField]
		private Text _info;

		[SerializeField]
		private GameObject[] _mechas;

		private void Update()
		{
			if (!TestCore.IsReady)
			{
				return;
			}
			MechaInfo[] mechaInfo = Party.Get().GetPartyMemberInfo().MechaInfo;
			int num = mechaInfo.Count((MechaInfo i) => i.IsJoin);
			if (num == 0)
			{
				_rig.SetActive(false);
				return;
			}
			_rig.SetActive(true);
			_info.text = string.Format("筐体: {0}/2", num);
			for (int num2 = 0; num2 < 2; num2++)
			{
				if (mechaInfo[num2].IsJoin)
				{
					_mechas[num2].SetActive(true);
					Text[] componentsInChildren = _mechas[num2].GetComponentsInChildren<Text>();
					componentsInChildren[0].text = mechaInfo[num2].UserNames[0];
					componentsInChildren[1].text = mechaInfo[num2].UserNames[1];
				}
				else
				{
					_mechas[num2].SetActive(false);
				}
			}
		}
	}
}
