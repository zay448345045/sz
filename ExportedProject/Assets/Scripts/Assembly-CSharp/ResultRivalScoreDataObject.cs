using System.Collections.Generic;
using DB;
using Manager.UserDatas;
using TMPro;
using UI;
using UnityEngine;

public class ResultRivalScoreDataObject : MonoBehaviour
{
	[SerializeField]
	[Header("ユーザー名")]
	private TextMeshProUGUI _userNameText;

	[SerializeField]
	[Header("達成率表示の親オブジェクト")]
	private GameObject _achivementObject;

	[SerializeField]
	[Header("達成率表示")]
	private TextMeshProUGUI _achivementInt;

	[SerializeField]
	private TextMeshProUGUI _achivementDecimal;

	[SerializeField]
	[Header("AP/FC表示")]
	private MultipleImage _apFcMedal;

	[SerializeField]
	[Header("下地")]
	private MultipleImage _base;

	[SerializeField]
	private MultipleImage _baseUser;

	[SerializeField]
	[Header("順位")]
	private MultipleImage _order;

	[SerializeField]
	[Header("順位変動表示")]
	private MultipleImage _orderArrow;

	[SerializeField]
	[Header("アニメーター")]
	private Animator _animator;

	private Dictionary<PlayComboflagID, int> apFcMedalPlayComboflagIDToDesignIndex = new Dictionary<PlayComboflagID, int>
	{
		{
			PlayComboflagID.Silver,
			3
		},
		{
			PlayComboflagID.Gold,
			4
		},
		{
			PlayComboflagID.AllPerfect,
			1
		},
		{
			PlayComboflagID.AllPerfectPlus,
			2
		}
	};

	public void SetRivalScore(UserRivalScoreData rivalScoreData, OrderType orderType)
	{
		base.gameObject.SetActive(rivalScoreData.isView);
		if (rivalScoreData.isView)
		{
			_animator.SetBool("isMyScore", rivalScoreData.isMyScore);
			_userNameText.SetText(rivalScoreData.UserName);
			_base.ChangeSprite(rivalScoreData.Rank);
			_baseUser.ChangeSprite(rivalScoreData.Rank);
			_order.ChangeSprite(rivalScoreData.Rank);
			SetApFcMedal(rivalScoreData.ComboStatus);
			if (orderType == OrderType.None)
			{
				_orderArrow.gameObject.SetActive(false);
			}
			else
			{
				_orderArrow.gameObject.SetActive(true);
				_orderArrow.ChangeSprite((int)orderType);
			}
			if (rivalScoreData.Achievement >= 0)
			{
				int num = rivalScoreData.Achievement / 10000;
				_achivementInt.SetText(num.ToString());
				_achivementDecimal.SetText("." + rivalScoreData.Achievement.ToString("0000000").Substring(3, 4));
			}
			else
			{
				_achivementInt.SetText("");
				_achivementDecimal.SetText("―");
			}
		}
	}

	private void SetApFcMedal(PlayComboflagID comboStatus)
	{
		int value;
		if (apFcMedalPlayComboflagIDToDesignIndex.TryGetValue(comboStatus, out value))
		{
			_apFcMedal.ChangeSprite(value);
		}
		else
		{
			_apFcMedal.ChangeSprite(0);
		}
	}
}
