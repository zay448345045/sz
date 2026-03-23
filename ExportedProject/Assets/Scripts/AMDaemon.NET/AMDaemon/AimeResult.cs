using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class AimeResult
	{
		private IntPtr Pointer { get; set; }

		public bool IsValid
		{
			get
			{
				return Api.Call(Pointer, Api.AimeResult_valid);
			}
		}

		public bool IsReaderDetected
		{
			get
			{
				return Api.Call(Pointer, Api.AimeResult_isReaderDetected);
			}
		}

		public string HardVersion
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.AimeResult_getHardVersion));
			}
		}

		public string FirmVersion
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.AimeResult_getFirmVersion));
			}
		}

		public AimeOfflineId OfflineId
		{
			get
			{
				AimeOfflineId result = AimeOfflineId.MakeZero();
				byte[] values = result.Values;
				Api.CallAction(delegate
				{
					Api.AimeResult_getOfflineId(Pointer, values, values.Length);
				});
				return result;
			}
		}

		public bool IsMobile
		{
			get
			{
				return Api.Call(Pointer, Api.AimeResult_isMobile);
			}
		}

		public AccessCode AccessCode
		{
			get
			{
				AccessCode result = AccessCode.MakeZero();
				byte[] values = result.Values;
				Api.CallAction(delegate
				{
					Api.AimeResult_getAccessCode(Pointer, values, values.Length);
				});
				return result;
			}
		}

		public AimeId AimeId
		{
			get
			{
				return new AimeId(Api.Call(Pointer, Api.AimeResult_getAimeId));
			}
		}

		public bool IsSegaIdRegistered
		{
			get
			{
				return Api.Call(Pointer, Api.AimeResult_isSegaIdRegistered);
			}
		}

		public string SegaIdAuthKey
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.AimeResult_getSegaIdAuthKey));
			}
		}

		public int RelatedAimeIdCount
		{
			get
			{
				return RelatedAimeIds.Count;
			}
		}

		public LazyCollection<AimeId> RelatedAimeIds { get; private set; }

		internal AimeResult(IntPtr pointer)
		{
			Pointer = pointer;
			RelatedAimeIds = new LazyCollection<AimeId>(() => Api.Call(pointer, Api.AimeResult_getRelatedAimeIdCount), (int index) => new AimeId(Api.Call(pointer, index, Api.AimeResult_getRelatedAimeId)), false);
		}
	}
}
