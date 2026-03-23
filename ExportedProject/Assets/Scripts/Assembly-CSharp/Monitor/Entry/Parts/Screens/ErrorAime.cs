using DB;
using Mai2.Mai2Cue;
using Monitor.Common;

namespace Monitor.Entry.Parts.Screens
{
	public class ErrorAime : EntryScreen
	{
		public const int ErrorAimeLogin = 256;

		public const int ErrorAimeOverlap = 512;

		public override void Open(params object[] args)
		{
			WindowMessageID windowMessageID;
			switch ((int)args[0])
			{
			case 1:
				windowMessageID = WindowMessageID.EntryErrorAimeUnknown;
				break;
			case 2:
				windowMessageID = WindowMessageID.EntryErrorAimeNetwork;
				break;
			case 256:
				windowMessageID = WindowMessageID.EntryErrorAimeLogin;
				break;
			case 512:
				windowMessageID = WindowMessageID.EntryErrorAimeOverlap;
				break;
			default:
				windowMessageID = WindowMessageID.EntryErrorAimeFatal;
				break;
			}
			WindowMessageID windowMessageID2 = windowMessageID;
			base.Open(args);
			OpenCommonWindow(windowMessageID2);
			OpenOperationInformation(OperationInformationController.InformationType.Hide);
			EntryMonitor.OpenPromotion(PromotionType.None);
			PlaySE(Cue.SE_ENTRY_AIME_ERROR);
			Delay.StartDelay(3f, delegate
			{
				EntryMonitor.ResponseYes();
			});
		}
	}
}
