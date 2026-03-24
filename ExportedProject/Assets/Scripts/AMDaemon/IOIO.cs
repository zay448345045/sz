using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	static class IOIO
	{
		// To be implemented per game

		public static void Setup(Dictionary<string, long> state)
		{
			state["system_test"] = 0;
			state["system_service"] = 0;
			state["system_coin_blocker"] = 0;
			state["player0_service"] = 0;
			state["player0_button_01"] = 1;
			state["player0_button_02"] = 1;
			state["player0_button_03"] = 1;
			state["player0_button_04"] = 1;
			state["player0_button_05"] = 1;
			state["player0_button_06"] = 1;
			state["player0_button_07"] = 1;
			state["player0_button_08"] = 1;
			state["player0_select"] = 0;
			state["player1_button_01"] = 1;
			state["player1_button_02"] = 1;
			state["player1_button_03"] = 1;
			state["player1_button_04"] = 1;
			state["player1_button_05"] = 1;
			state["player1_button_06"] = 1;
			state["player1_button_07"] = 1;
			state["player1_button_08"] = 1;
			state["player1_select"] = 0;
		}

		public static void Loop(Dictionary<string, long> state)
		{
			state["system_test"] =  DebugInput.GetKey(UnityEngine.KeyCode.Alpha1) ? 1 : 0;
			state["system_service"] = DebugInput.GetKey(UnityEngine.KeyCode.Alpha2) ? 1 : 0;
            // state["player0_service"] = state["system_service"];
            // state["player0_button_01"] = GetAsyncKeyState(0x45) != 0 ? 0 : 1;
            // state["player0_button_02"] = GetAsyncKeyState(0x44) != 0 ? 0 : 1;
            // state["player0_button_03"] = GetAsyncKeyState(0x43) != 0 ? 0 : 1;
            // state["player0_button_04"] = GetAsyncKeyState(0x58) != 0 ? 0 : 1;
            // state["player0_button_05"] = GetAsyncKeyState(0x5a) != 0 ? 0 : 1;
            // state["player0_button_06"] = GetAsyncKeyState(0x41) != 0 ? 0 : 1;
            // state["player0_button_07"] = GetAsyncKeyState(0x51) != 0 ? 0 : 1;
            // state["player0_button_08"] = GetAsyncKeyState(0x57) != 0 ? 0 : 1;
            // state["player0_select"] = GetAsyncKeyState(0x33) != 0 ? 1 : 0;
        }

		public static IOHook.UsbIOTopology ReportUSBIO()
		{
			IOHook.UsbIOTopology topology = new IOHook.UsbIOTopology();
			topology.Nodes = 1;
			topology.Analogs = new int[] { 0 };
			topology.PWMs = new int[] { 0 };
			topology.Rotaries = new int[] { 0 };
			return topology;
		}
	}
}