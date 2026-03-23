using System.Linq;
using System.Reflection;
using MAI2.Util;
using Manager;
using Net.Packet;
using Net.Packet.Mai2;

namespace Net
{
	public static class NetPacketUtil
	{
		public static string GetUserAgent(INetQuery query)
		{
			if (query.UserId != 0L)
			{
				return string.Format("{0}#{1}", query.Api, query.UserId);
			}
			return query.Api + "#" + NetConfig.ClientId;
		}

		public static void ForcedUserLogout()
		{
			if (Singleton<OperationManager>.Instance.NetIconStatus != OperationManager.NetStatus.Online)
			{
				return;
			}
			int i;
			for (i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData.IsEntry)
				{
					string accessToken = Singleton<OperationManager>.Instance.GetAccessToken(i);
					((!UserID.IsGuest(userData.Detail.UserID)) ? ((Net.Packet.Packet)new PacketUserLogout(userData.Detail.UserID, accessToken, delegate
					{
						Singleton<OperationManager>.Instance.ClearAccessTokenList(i);
					})) : ((Net.Packet.Packet)new PacketRemoveToken(userData.Detail.UserID, accessToken, delegate
					{
						Singleton<OperationManager>.Instance.ClearAccessTokenList(i);
					}))).Proc();
				}
			}
		}

		public static void ForcedUserLogout(int id)
		{
			if (Singleton<OperationManager>.Instance.NetIconStatus != OperationManager.NetStatus.Online || id < 0 || id >= 2)
			{
				return;
			}
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(id);
			if (userData.IsEntry)
			{
				string accessToken = Singleton<OperationManager>.Instance.GetAccessToken(id);
				((!UserID.IsGuest(userData.Detail.UserID)) ? ((Net.Packet.Packet)new PacketUserLogout(userData.Detail.UserID, accessToken, delegate
				{
					Singleton<OperationManager>.Instance.ClearAccessTokenList(id);
				})) : ((Net.Packet.Packet)new PacketRemoveToken(userData.Detail.UserID, accessToken, delegate
				{
					Singleton<OperationManager>.Instance.ClearAccessTokenList(id);
				}))).Proc();
			}
		}

		public static void CopyMember<TDst, TSrc>(ref TDst dst, TSrc src)
		{
			var first = from f in src.GetType().GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)
				where f.FieldType == typeof(char) || f.FieldType == typeof(byte) || f.FieldType == typeof(short) || f.FieldType == typeof(ushort) || f.FieldType == typeof(int) || f.FieldType == typeof(uint) || f.FieldType == typeof(long) || f.FieldType == typeof(ulong) || f.FieldType == typeof(float) || f.FieldType == typeof(double) || f.FieldType == typeof(bool) || f.FieldType == typeof(string) || f.FieldType.IsEnum
				select new
				{
					name = char.ToUpper(f.Name[0]) + f.Name.Substring(1),
					type = f.FieldType,
					data = f.GetValue(src)
				};
			var second = from p in src.GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)
				where p.PropertyType == typeof(char) || p.PropertyType == typeof(byte) || p.PropertyType == typeof(short) || p.PropertyType == typeof(ushort) || p.PropertyType == typeof(int) || p.PropertyType == typeof(uint) || p.PropertyType == typeof(long) || p.PropertyType == typeof(ulong) || p.PropertyType == typeof(float) || p.PropertyType == typeof(double) || p.PropertyType == typeof(bool) || p.PropertyType == typeof(string) || p.PropertyType.IsEnum
				select new
				{
					name = char.ToUpper(p.Name[0]) + p.Name.Substring(1),
					type = p.PropertyType,
					data = p.GetValue(src)
				};
			var list = first.Concat(second).ToList();
			object obj = dst;
			var source = (from f in dst.GetType().GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)
				select new
				{
					name = char.ToUpper(f.Name[0]) + f.Name.Substring(1),
					info = f
				}).ToArray();
			var source2 = (from p in dst.GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)
				select new
				{
					name = char.ToUpper(p.Name[0]) + p.Name.Substring(1),
					info = p
				}).ToArray();
			foreach (var s in list)
			{
				var anon = source.FirstOrDefault(f => f.name == s.name && f.info.FieldType == s.type);
				if (anon != null)
				{
					anon.info.SetValue(obj, s.data);
				}
				var anon2 = source2.FirstOrDefault(f => f.name == s.name && f.info.PropertyType == s.type);
				if (anon2 != null)
				{
					anon2.info.SetValue(obj, s.data);
				}
			}
			dst = (TDst)obj;
		}
	}
}
