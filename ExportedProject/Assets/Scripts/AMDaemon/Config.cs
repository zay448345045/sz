using System;
using System.IO;
using UnityEngine;

[Serializable]
public class Config
{
	[Serializable]
	public struct Common {
		public int max_player;
		public string[] custom_resource_id;
	}

	public Common common;

	[Serializable]
	public struct Error {
		public bool auto_reset;
	}

	public Error error;

	[Serializable]
	public struct Sequence {
		public string play_accounting_timing;
		public bool save_total_time_on_playing;
	}

	public Sequence sequence;

	[Serializable]
	public struct Video {
		[Serializable]
		public struct Monitor {
			public int width, height, angle;
		}

		public bool enable;
		public string mode;
		public Monitor[] monitor;
		bool ignore_unconnected;
	}

	public Video video;

	[Serializable]
	public struct UsbIO {
		[Serializable]
		public struct IO4Node {
			[Serializable]
			public struct IO4Function {

				[Serializable]
				public struct IO4Coin {
					public bool enable;
					public int slot;
				}

				[Serializable]
				public struct IO4Switch {
					public bool enable;
					public int player;
					public int button;
				}

				[Serializable]
				public struct IO4GeneralOutput {
					public bool enable;
					public int slot;
				}

				[Serializable]
				public struct IO4UniqueIO {
					public int command;
					public int[] param;
					public bool input;
					public bool output;
				}

				public IO4Coin coin_input;
				public IO4Switch switch_input;
				public IO4GeneralOutput general_output;
				public IO4UniqueIO[] unique_io;

			}

			public int id;
			public IO4Function required_function;
		}

		public bool enable;
		public bool share_coin_slot;
		public IO4Node[] node;
	}

	public UsbIO usb_io;

	[Serializable]
	public struct Input {
		[Serializable]
		public struct InputDevice {
			public string id;
			public string type;
			public int usb_player;
			public int index;
		}

		public InputDevice[] system;
		public InputDevice[][] players;
	}

	public Input input;

	[Serializable]
	public struct Output {
		[Serializable]
		public struct OutputDevice {
			public string id;
			public string type;
			public int usb_node;
			public int index;
			public int count;
		}
	}

	public Output output;

	[Serializable]
	public struct Credit {
		[Serializable]
		public struct CreditConfig {
			public bool coin_chute_type_common;
			public bool service_type_common;
			public bool freeplay;
			public uint[] coin_chute_multiplier;
			public uint coin_to_credit;
			public uint bonus_adder;
			public uint[] game_cost;
			public uint coin_amount;
		}

		public bool enable;
		public int max_credit;
		public CreditConfig config;
	}

	public Credit credit;

	[Serializable]
	public struct Network {
		[Serializable]
		public struct NetworkProperty {
			public bool save, dhcp;
		}

		public bool enable;
		public bool support_standalone;
		public bool use_gateway;
		public bool use_location_router;
		public string location_router_directly;
		public NetworkProperty property;
	}

	public Network network;

	[Serializable]
	public struct AllnetAuth {
		[Serializable]
		public struct AllnetLineSupport {
			public bool broadband, mobile, xdsl;
		}

		public bool enable;
		public AllnetLineSupport support_line;
		public string type;
	}

	public AllnetAuth allnet_auth;

	[Serializable]
	public struct AllnetAccounting {
		public bool enable;
		public string mode;
	}

	public AllnetAccounting allnet_accounting;

	[Serializable]
	public struct Aime {
		[Serializable]
		public struct AimeUnit {
			int port;
			int id;
		}

		public bool enable;
		public AimeUnit[] unit;
		public bool high_baudrate;
	}

	public Aime aime;

	[Serializable]
	public struct EMoney {
		[Serializable]
		public struct EMoneyLog {
			public int level;
			public string root_path;
		}

		public bool enable;
		public string resource_path;
		public int aime_unit;
		public int display_port;
		public EMoneyLog log;
		public string[] ignore_brand;
	}

	public EMoney emoney;

	[Serializable]
	public struct LanInstall {
		public bool enable;
		public bool server;
		public int interval;
	}

	public LanInstall lan_install;

	[Serializable]
	public struct NetDelivery {
		public bool enable;
	}

	public NetDelivery net_delivery;
}
