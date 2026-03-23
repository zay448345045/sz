using System.Collections.Generic;
using DB;
using Manager.MaiStudio;
using TMPro;
using UI;
using UnityEngine;

public class FestaPointIconController : MonoBehaviour
{
	public enum IconSpriteType
	{
		MusicClear = 0,
		Rally = 1,
		Daliy = 2,
		Ticket = 3,
		Bonus2P = 4,
		GrayMusicClear = 5,
		GrayRally = 6,
		GrayDaliy = 7,
		GrayTicket = 8,
		GrayBonus2P = 9,
		Max = 10
	}

	public enum TicketSpriteType
	{
		NoTicket = 0,
		Free = 1,
		Event = 2,
		Paid01 = 3,
		Paid02 = 4,
		Paid03 = 5,
		Paid04 = 6,
		Paid05 = 7,
		Link = 8,
		Free02 = 9,
		FreeLvUp01 = 10,
		Max = 11
	}

	public enum AnimState
	{
		In = 0,
		Max = 1
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	[SerializeField]
	private MultipleImage iconImage;

	[SerializeField]
	private MultipleImage ticketImage;

	[SerializeField]
	private TextMeshProUGUI pointText;

	[SerializeField]
	private TextMeshProUGUI bonusText;

	[SerializeField]
	private GameObject effectObj;

	private void Awake()
	{
		animHashList.Add(AnimDefine.AnimInHash);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			if (!animator.gameObject.activeSelf)
			{
				animator.gameObject.SetActive(true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void ChangeIconSprite(IconSpriteType spriteType)
	{
		if (spriteType >= IconSpriteType.MusicClear && (int)spriteType < iconImage.MultiSprites.Count)
		{
			iconImage.ChangeSprite((int)spriteType);
		}
	}

	public void UpdateTicketShowState(IconSpriteType spriteType)
	{
		if (spriteType == IconSpriteType.Ticket)
		{
			ticketImage.gameObject.SetActive(true);
		}
		else
		{
			ticketImage.gameObject.SetActive(false);
		}
	}

	public void UpdatePointAndBonusShowState(IconSpriteType spriteType)
	{
		switch (spriteType)
		{
		case IconSpriteType.MusicClear:
		case IconSpriteType.Rally:
		case IconSpriteType.Daliy:
		case IconSpriteType.Bonus2P:
			pointText.gameObject.SetActive(true);
			bonusText.gameObject.SetActive(false);
			break;
		case IconSpriteType.Ticket:
			pointText.gameObject.SetActive(false);
			bonusText.gameObject.SetActive(true);
			break;
		default:
			pointText.gameObject.SetActive(false);
			bonusText.gameObject.SetActive(false);
			break;
		}
	}

	public void ChangeTicketSprite(TicketSpriteType spriteType)
	{
		if (spriteType >= TicketSpriteType.NoTicket && (int)spriteType < ticketImage.MultiSprites.Count)
		{
			ticketImage.ChangeSprite((int)spriteType);
		}
	}

	public void SetPointNum(int num)
	{
		string text = string.Format(CirclefestaID.PointIconNumPoint.GetName(), num.ToString("N0"));
		pointText.SetText(text);
	}

	public void SetBonusNum(int num)
	{
		string text = string.Format(CirclefestaID.PointIconNumBonus.GetName(), num.ToString("N0"));
		bonusText.SetText(text);
	}

	public void SetEffectObjectVisable(bool visable)
	{
		effectObj.SetActive(visable);
	}

	public static TicketSpriteType GetTicketSpriteTypeFromTicketData(TicketData ticketData)
	{
		TicketSpriteType result = TicketSpriteType.NoTicket;
		switch (ticketData.ticketKind.id)
		{
		case 0:
			result = TicketSpriteType.NoTicket;
			break;
		case 1:
			result = ConvertCreditNumToTicketSpriteType(ticketData.creditNum);
			break;
		case 2:
			result = TicketSpriteType.Event;
			break;
		case 3:
			result = TicketSpriteType.Free;
			break;
		case 4:
			result = TicketSpriteType.Link;
			break;
		case 5:
			result = TicketSpriteType.Free02;
			break;
		case 6:
			result = TicketSpriteType.FreeLvUp01;
			break;
		}
		return result;
	}

	private static TicketSpriteType ConvertCreditNumToTicketSpriteType(int creditNum)
	{
		switch (creditNum)
		{
		case 1:
			return TicketSpriteType.Paid01;
		case 2:
			return TicketSpriteType.Paid02;
		case 3:
			return TicketSpriteType.Paid03;
		case 4:
			return TicketSpriteType.Paid04;
		case 5:
			return TicketSpriteType.Paid05;
		default:
			return TicketSpriteType.NoTicket;
		}
	}
}
