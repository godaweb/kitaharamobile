using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='PiccManager']"
	[global::Android.Runtime.Register ("android/device/PiccManager", DoNotGenerateAcw=true)]
	public partial class PiccManager : global::Java.Lang.Object {
		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/PiccManager", typeof (PiccManager));

		internal static IntPtr class_ref {
			get { return _members.JniPeerType.PeerReference.Handle; }
		}

		[global::System.Diagnostics.DebuggerBrowsable (global::System.Diagnostics.DebuggerBrowsableState.Never)]
		[global::System.ComponentModel.EditorBrowsable (global::System.ComponentModel.EditorBrowsableState.Never)]
		public override global::Java.Interop.JniPeerMembers JniPeerMembers {
			get { return _members; }
		}

		[global::System.Diagnostics.DebuggerBrowsable (global::System.Diagnostics.DebuggerBrowsableState.Never)]
		[global::System.ComponentModel.EditorBrowsable (global::System.ComponentModel.EditorBrowsableState.Never)]
		protected override IntPtr ThresholdClass {
			get { return _members.JniPeerType.PeerReference.Handle; }
		}

		[global::System.Diagnostics.DebuggerBrowsable (global::System.Diagnostics.DebuggerBrowsableState.Never)]
		[global::System.ComponentModel.EditorBrowsable (global::System.ComponentModel.EditorBrowsableState.Never)]
		protected override global::System.Type ThresholdType {
			get { return _members.ManagedPeerType; }
		}

		protected PiccManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/constructor[@name='PiccManager' and count(parameter)=0]"
		[Register (".ctor", "()V", "")]
		public unsafe PiccManager () : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
		{
			const string __id = "()V";

			if (((global::Java.Lang.Object) this).Handle != IntPtr.Zero)
				return;

			try {
				var __r = _members.InstanceMethods.StartCreateInstance (__id, ((object) this).GetType (), null);
				SetHandle (__r.Handle, JniHandleOwnership.TransferLocalRef);
				_members.InstanceMethods.FinishCreateInstance (__id, this, null);
			} finally {
			}
		}

		static Delegate cb_SetTimeOutFelica_I;
#pragma warning disable 0169
		static Delegate GetSetTimeOutFelica_IHandler ()
		{
			if (cb_SetTimeOutFelica_I == null)
				cb_SetTimeOutFelica_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_SetTimeOutFelica_I);
			return cb_SetTimeOutFelica_I;
		}

		static void n_SetTimeOutFelica_I (IntPtr jnienv, IntPtr native__this, int timeout)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.SetTimeOutFelica (timeout);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='SetTimeOutFelica' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("SetTimeOutFelica", "(I)V", "GetSetTimeOutFelica_IHandler")]
		public virtual unsafe void SetTimeOutFelica (int timeout)
		{
			const string __id = "SetTimeOutFelica.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (timeout);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_activate;
#pragma warning disable 0169
		static Delegate GetActivateHandler ()
		{
			if (cb_activate == null)
				cb_activate = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Activate);
			return cb_activate;
		}

		static int n_Activate (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Activate ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='activate' and count(parameter)=0]"
		[Register ("activate", "()I", "GetActivateHandler")]
		public virtual unsafe int Activate ()
		{
			const string __id = "activate.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_activateEx_arrayB;
#pragma warning disable 0169
		static Delegate GetActivateEx_arrayBHandler ()
		{
			if (cb_activateEx_arrayB == null)
				cb_activateEx_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_ActivateEx_arrayB);
			return cb_activateEx_arrayB;
		}

		static int n_ActivateEx_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_art)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var art = (byte[]) JNIEnv.GetArray (native_art, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ActivateEx (art);
			if (art != null)
				JNIEnv.CopyArray (art, native_art);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='activateEx' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("activateEx", "([B)I", "GetActivateEx_arrayBHandler")]
		public virtual unsafe int ActivateEx (byte[] art)
		{
			const string __id = "activateEx.([B)I";
			IntPtr native_art = JNIEnv.NewArray (art);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_art);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (art != null) {
					JNIEnv.CopyArray (native_art, art);
					JNIEnv.DeleteLocalRef (native_art);
				}
				global::System.GC.KeepAlive (art);
			}
		}

		static Delegate cb_activate_v2_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetActivate_v2_arrayBarrayBHandler ()
		{
			if (cb_activate_v2_arrayBarrayB == null)
				cb_activate_v2_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_Activate_v2_arrayBarrayB);
			return cb_activate_v2_arrayBarrayB;
		}

		static int n_Activate_v2_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_act, IntPtr native_act_len)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var act = (byte[]) JNIEnv.GetArray (native_act, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var act_len = (byte[]) JNIEnv.GetArray (native_act_len, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Activate_v2 (act, act_len);
			if (act != null)
				JNIEnv.CopyArray (act, native_act);
			if (act_len != null)
				JNIEnv.CopyArray (act_len, native_act_len);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='activate_v2' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("activate_v2", "([B[B)I", "GetActivate_v2_arrayBarrayBHandler")]
		public virtual unsafe int Activate_v2 (byte[] act, byte[] act_len)
		{
			const string __id = "activate_v2.([B[B)I";
			IntPtr native_act = JNIEnv.NewArray (act);
			IntPtr native_act_len = JNIEnv.NewArray (act_len);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_act);
				__args [1] = new JniArgumentValue (native_act_len);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (act != null) {
					JNIEnv.CopyArray (native_act, act);
					JNIEnv.DeleteLocalRef (native_act);
				}
				if (act_len != null) {
					JNIEnv.CopyArray (native_act_len, act_len);
					JNIEnv.DeleteLocalRef (native_act_len);
				}
				global::System.GC.KeepAlive (act);
				global::System.GC.KeepAlive (act_len);
			}
		}

		static Delegate cb_antisel_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetAntisel_arrayBarrayBHandler ()
		{
			if (cb_antisel_arrayBarrayB == null)
				cb_antisel_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_Antisel_arrayBarrayB);
			return cb_antisel_arrayBarrayB;
		}

		static int n_Antisel_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_sn, IntPtr native_sak)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var sn = (byte[]) JNIEnv.GetArray (native_sn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var sak = (byte[]) JNIEnv.GetArray (native_sak, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Antisel (sn, sak);
			if (sn != null)
				JNIEnv.CopyArray (sn, native_sn);
			if (sak != null)
				JNIEnv.CopyArray (sak, native_sak);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='antisel' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("antisel", "([B[B)I", "GetAntisel_arrayBarrayBHandler")]
		public virtual unsafe int Antisel (byte[] sn, byte[] sak)
		{
			const string __id = "antisel.([B[B)I";
			IntPtr native_sn = JNIEnv.NewArray (sn);
			IntPtr native_sak = JNIEnv.NewArray (sak);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_sn);
				__args [1] = new JniArgumentValue (native_sak);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (sn != null) {
					JNIEnv.CopyArray (native_sn, sn);
					JNIEnv.DeleteLocalRef (native_sn);
				}
				if (sak != null) {
					JNIEnv.CopyArray (native_sak, sak);
					JNIEnv.DeleteLocalRef (native_sak);
				}
				global::System.GC.KeepAlive (sn);
				global::System.GC.KeepAlive (sak);
			}
		}

		static Delegate cb_antisel_v2_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetAntisel_v2_arrayBarrayBHandler ()
		{
			if (cb_antisel_v2_arrayBarrayB == null)
				cb_antisel_v2_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_Antisel_v2_arrayBarrayB);
			return cb_antisel_v2_arrayBarrayB;
		}

		static int n_Antisel_v2_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_sn, IntPtr native_sak)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var sn = (byte[]) JNIEnv.GetArray (native_sn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var sak = (byte[]) JNIEnv.GetArray (native_sak, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Antisel_v2 (sn, sak);
			if (sn != null)
				JNIEnv.CopyArray (sn, native_sn);
			if (sak != null)
				JNIEnv.CopyArray (sak, native_sak);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='antisel_v2' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("antisel_v2", "([B[B)I", "GetAntisel_v2_arrayBarrayBHandler")]
		public virtual unsafe int Antisel_v2 (byte[] sn, byte[] sak)
		{
			const string __id = "antisel_v2.([B[B)I";
			IntPtr native_sn = JNIEnv.NewArray (sn);
			IntPtr native_sak = JNIEnv.NewArray (sak);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_sn);
				__args [1] = new JniArgumentValue (native_sak);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (sn != null) {
					JNIEnv.CopyArray (native_sn, sn);
					JNIEnv.DeleteLocalRef (native_sn);
				}
				if (sak != null) {
					JNIEnv.CopyArray (native_sak, sak);
					JNIEnv.DeleteLocalRef (native_sak);
				}
				global::System.GC.KeepAlive (sn);
				global::System.GC.KeepAlive (sak);
			}
		}

		static Delegate cb_apduTransmit_arrayBIarrayB;
#pragma warning disable 0169
		static Delegate GetApduTransmit_arrayBIarrayBHandler ()
		{
			if (cb_apduTransmit_arrayBIarrayB == null)
				cb_apduTransmit_arrayBIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIL_I) n_ApduTransmit_arrayBIarrayB);
			return cb_apduTransmit_arrayBIarrayB;
		}

		static int n_ApduTransmit_arrayBIarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_sent, int sentlen, IntPtr native_rsp)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var sent = (byte[]) JNIEnv.GetArray (native_sent, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var rsp = (byte[]) JNIEnv.GetArray (native_rsp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ApduTransmit (sent, sentlen, rsp);
			if (sent != null)
				JNIEnv.CopyArray (sent, native_sent);
			if (rsp != null)
				JNIEnv.CopyArray (rsp, native_rsp);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='apduTransmit' and count(parameter)=3 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("apduTransmit", "([BI[B)I", "GetApduTransmit_arrayBIarrayBHandler")]
		public virtual unsafe int ApduTransmit (byte[] sent, int sentlen, byte[] rsp)
		{
			const string __id = "apduTransmit.([BI[B)I";
			IntPtr native_sent = JNIEnv.NewArray (sent);
			IntPtr native_rsp = JNIEnv.NewArray (rsp);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (native_sent);
				__args [1] = new JniArgumentValue (sentlen);
				__args [2] = new JniArgumentValue (native_rsp);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (sent != null) {
					JNIEnv.CopyArray (native_sent, sent);
					JNIEnv.DeleteLocalRef (native_sent);
				}
				if (rsp != null) {
					JNIEnv.CopyArray (native_rsp, rsp);
					JNIEnv.DeleteLocalRef (native_rsp);
				}
				global::System.GC.KeepAlive (sent);
				global::System.GC.KeepAlive (rsp);
			}
		}

		static Delegate cb_apduTransmit_arrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetApduTransmit_arrayBIarrayBarrayBHandler ()
		{
			if (cb_apduTransmit_arrayBIarrayBarrayB == null)
				cb_apduTransmit_arrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLILL_I) n_ApduTransmit_arrayBIarrayBarrayB);
			return cb_apduTransmit_arrayBIarrayBarrayB;
		}

		static int n_ApduTransmit_arrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_cmd, int cmdlen, IntPtr native_rsp, IntPtr native_sw)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var cmd = (byte[]) JNIEnv.GetArray (native_cmd, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var rsp = (byte[]) JNIEnv.GetArray (native_rsp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var sw = (byte[]) JNIEnv.GetArray (native_sw, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ApduTransmit (cmd, cmdlen, rsp, sw);
			if (cmd != null)
				JNIEnv.CopyArray (cmd, native_cmd);
			if (rsp != null)
				JNIEnv.CopyArray (rsp, native_rsp);
			if (sw != null)
				JNIEnv.CopyArray (sw, native_sw);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='apduTransmit' and count(parameter)=4 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='byte[]']]"
		[Register ("apduTransmit", "([BI[B[B)I", "GetApduTransmit_arrayBIarrayBarrayBHandler")]
		public virtual unsafe int ApduTransmit (byte[] cmd, int cmdlen, byte[] rsp, byte[] sw)
		{
			const string __id = "apduTransmit.([BI[B[B)I";
			IntPtr native_cmd = JNIEnv.NewArray (cmd);
			IntPtr native_rsp = JNIEnv.NewArray (rsp);
			IntPtr native_sw = JNIEnv.NewArray (sw);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (native_cmd);
				__args [1] = new JniArgumentValue (cmdlen);
				__args [2] = new JniArgumentValue (native_rsp);
				__args [3] = new JniArgumentValue (native_sw);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (cmd != null) {
					JNIEnv.CopyArray (native_cmd, cmd);
					JNIEnv.DeleteLocalRef (native_cmd);
				}
				if (rsp != null) {
					JNIEnv.CopyArray (native_rsp, rsp);
					JNIEnv.DeleteLocalRef (native_rsp);
				}
				if (sw != null) {
					JNIEnv.CopyArray (native_sw, sw);
					JNIEnv.DeleteLocalRef (native_sw);
				}
				global::System.GC.KeepAlive (cmd);
				global::System.GC.KeepAlive (rsp);
				global::System.GC.KeepAlive (sw);
			}
		}

		static Delegate cb_apduTransmit_arrayBIarrayBII;
#pragma warning disable 0169
		static Delegate GetApduTransmit_arrayBIarrayBIIHandler ()
		{
			if (cb_apduTransmit_arrayBIarrayBII == null)
				cb_apduTransmit_arrayBIarrayBII = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLILII_I) n_ApduTransmit_arrayBIarrayBII);
			return cb_apduTransmit_arrayBIarrayBII;
		}

		static int n_ApduTransmit_arrayBIarrayBII (IntPtr jnienv, IntPtr native__this, IntPtr native_cmd, int cmdlen, IntPtr native_rsp, int crc, int speed)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var cmd = (byte[]) JNIEnv.GetArray (native_cmd, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var rsp = (byte[]) JNIEnv.GetArray (native_rsp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ApduTransmit (cmd, cmdlen, rsp, crc, speed);
			if (cmd != null)
				JNIEnv.CopyArray (cmd, native_cmd);
			if (rsp != null)
				JNIEnv.CopyArray (rsp, native_rsp);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='apduTransmit' and count(parameter)=5 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='int']]"
		[Register ("apduTransmit", "([BI[BII)I", "GetApduTransmit_arrayBIarrayBIIHandler")]
		public virtual unsafe int ApduTransmit (byte[] cmd, int cmdlen, byte[] rsp, int crc, int speed)
		{
			const string __id = "apduTransmit.([BI[BII)I";
			IntPtr native_cmd = JNIEnv.NewArray (cmd);
			IntPtr native_rsp = JNIEnv.NewArray (rsp);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (native_cmd);
				__args [1] = new JniArgumentValue (cmdlen);
				__args [2] = new JniArgumentValue (native_rsp);
				__args [3] = new JniArgumentValue (crc);
				__args [4] = new JniArgumentValue (speed);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (cmd != null) {
					JNIEnv.CopyArray (native_cmd, cmd);
					JNIEnv.DeleteLocalRef (native_cmd);
				}
				if (rsp != null) {
					JNIEnv.CopyArray (native_rsp, rsp);
					JNIEnv.DeleteLocalRef (native_rsp);
				}
				global::System.GC.KeepAlive (cmd);
				global::System.GC.KeepAlive (rsp);
			}
		}

		static Delegate cb_apduTransmit_IIarrayBIarrayB;
#pragma warning disable 0169
		static Delegate GetApduTransmit_IIarrayBIarrayBHandler ()
		{
			if (cb_apduTransmit_IIarrayBIarrayB == null)
				cb_apduTransmit_IIarrayBIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILIL_I) n_ApduTransmit_IIarrayBIarrayB);
			return cb_apduTransmit_IIarrayBIarrayB;
		}

		static int n_ApduTransmit_IIarrayBIarrayB (IntPtr jnienv, IntPtr native__this, int cmd, int num, IntPtr native_sent, int sentlen, IntPtr native_rsp)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var sent = (byte[]) JNIEnv.GetArray (native_sent, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var rsp = (byte[]) JNIEnv.GetArray (native_rsp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ApduTransmit (cmd, num, sent, sentlen, rsp);
			if (sent != null)
				JNIEnv.CopyArray (sent, native_sent);
			if (rsp != null)
				JNIEnv.CopyArray (rsp, native_rsp);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='apduTransmit' and count(parameter)=5 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='byte[]']]"
		[Register ("apduTransmit", "(II[BI[B)I", "GetApduTransmit_IIarrayBIarrayBHandler")]
		public virtual unsafe int ApduTransmit (int cmd, int num, byte[] sent, int sentlen, byte[] rsp)
		{
			const string __id = "apduTransmit.(II[BI[B)I";
			IntPtr native_sent = JNIEnv.NewArray (sent);
			IntPtr native_rsp = JNIEnv.NewArray (rsp);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (cmd);
				__args [1] = new JniArgumentValue (num);
				__args [2] = new JniArgumentValue (native_sent);
				__args [3] = new JniArgumentValue (sentlen);
				__args [4] = new JniArgumentValue (native_rsp);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (sent != null) {
					JNIEnv.CopyArray (native_sent, sent);
					JNIEnv.DeleteLocalRef (native_sent);
				}
				if (rsp != null) {
					JNIEnv.CopyArray (native_rsp, rsp);
					JNIEnv.DeleteLocalRef (native_rsp);
				}
				global::System.GC.KeepAlive (sent);
				global::System.GC.KeepAlive (rsp);
			}
		}

		static Delegate cb_apduTransmitFelica_arrayBIarrayB;
#pragma warning disable 0169
		static Delegate GetApduTransmitFelica_arrayBIarrayBHandler ()
		{
			if (cb_apduTransmitFelica_arrayBIarrayB == null)
				cb_apduTransmitFelica_arrayBIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIL_I) n_ApduTransmitFelica_arrayBIarrayB);
			return cb_apduTransmitFelica_arrayBIarrayB;
		}

		static int n_ApduTransmitFelica_arrayBIarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_send, int sendlen, IntPtr native_rsp)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var send = (byte[]) JNIEnv.GetArray (native_send, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var rsp = (byte[]) JNIEnv.GetArray (native_rsp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ApduTransmitFelica (send, sendlen, rsp);
			if (send != null)
				JNIEnv.CopyArray (send, native_send);
			if (rsp != null)
				JNIEnv.CopyArray (rsp, native_rsp);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='apduTransmitFelica' and count(parameter)=3 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("apduTransmitFelica", "([BI[B)I", "GetApduTransmitFelica_arrayBIarrayBHandler")]
		public virtual unsafe int ApduTransmitFelica (byte[] send, int sendlen, byte[] rsp)
		{
			const string __id = "apduTransmitFelica.([BI[B)I";
			IntPtr native_send = JNIEnv.NewArray (send);
			IntPtr native_rsp = JNIEnv.NewArray (rsp);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (native_send);
				__args [1] = new JniArgumentValue (sendlen);
				__args [2] = new JniArgumentValue (native_rsp);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (send != null) {
					JNIEnv.CopyArray (native_send, send);
					JNIEnv.DeleteLocalRef (native_send);
				}
				if (rsp != null) {
					JNIEnv.CopyArray (native_rsp, rsp);
					JNIEnv.DeleteLocalRef (native_rsp);
				}
				global::System.GC.KeepAlive (send);
				global::System.GC.KeepAlive (rsp);
			}
		}

		static Delegate cb_close;
#pragma warning disable 0169
		static Delegate GetCloseHandler ()
		{
			if (cb_close == null)
				cb_close = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Close);
			return cb_close;
		}

		static int n_Close (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Close ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='close' and count(parameter)=0]"
		[Register ("close", "()I", "GetCloseHandler")]
		public virtual unsafe int Close ()
		{
			const string __id = "close.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_deactivate_B;
#pragma warning disable 0169
		static Delegate GetDeactivate_BHandler ()
		{
			if (cb_deactivate_B == null)
				cb_deactivate_B = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPB_I) n_Deactivate_B);
			return cb_deactivate_B;
		}

		static int n_Deactivate_B (IntPtr jnienv, IntPtr native__this, sbyte mode)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Deactivate (mode);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='deactivate' and count(parameter)=1 and parameter[1][@type='byte']]"
		[Register ("deactivate", "(B)I", "GetDeactivate_BHandler")]
		public virtual unsafe int Deactivate (sbyte mode)
		{
			const string __id = "deactivate.(B)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (mode);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_enableRATS_B;
#pragma warning disable 0169
		static Delegate GetEnableRATS_BHandler ()
		{
			if (cb_enableRATS_B == null)
				cb_enableRATS_B = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPB_I) n_EnableRATS_B);
			return cb_enableRATS_B;
		}

		static int n_EnableRATS_B (IntPtr jnienv, IntPtr native__this, sbyte value)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.EnableRATS (value);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='enableRATS' and count(parameter)=1 and parameter[1][@type='byte']]"
		[Register ("enableRATS", "(B)I", "GetEnableRATS_BHandler")]
		public virtual unsafe int EnableRATS (sbyte value)
		{
			const string __id = "enableRATS.(B)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (value);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_idcard_apduTransmit_arrayBIarrayB;
#pragma warning disable 0169
		static Delegate GetIdcard_apduTransmit_arrayBIarrayBHandler ()
		{
			if (cb_idcard_apduTransmit_arrayBIarrayB == null)
				cb_idcard_apduTransmit_arrayBIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIL_I) n_Idcard_apduTransmit_arrayBIarrayB);
			return cb_idcard_apduTransmit_arrayBIarrayB;
		}

		static int n_Idcard_apduTransmit_arrayBIarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_sent, int sentlen, IntPtr native_rsp)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var sent = (byte[]) JNIEnv.GetArray (native_sent, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var rsp = (byte[]) JNIEnv.GetArray (native_rsp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Idcard_apduTransmit (sent, sentlen, rsp);
			if (sent != null)
				JNIEnv.CopyArray (sent, native_sent);
			if (rsp != null)
				JNIEnv.CopyArray (rsp, native_rsp);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='idcard_apduTransmit' and count(parameter)=3 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("idcard_apduTransmit", "([BI[B)I", "GetIdcard_apduTransmit_arrayBIarrayBHandler")]
		public virtual unsafe int Idcard_apduTransmit (byte[] sent, int sentlen, byte[] rsp)
		{
			const string __id = "idcard_apduTransmit.([BI[B)I";
			IntPtr native_sent = JNIEnv.NewArray (sent);
			IntPtr native_rsp = JNIEnv.NewArray (rsp);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (native_sent);
				__args [1] = new JniArgumentValue (sentlen);
				__args [2] = new JniArgumentValue (native_rsp);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (sent != null) {
					JNIEnv.CopyArray (native_sent, sent);
					JNIEnv.DeleteLocalRef (native_sent);
				}
				if (rsp != null) {
					JNIEnv.CopyArray (native_rsp, rsp);
					JNIEnv.DeleteLocalRef (native_rsp);
				}
				global::System.GC.KeepAlive (sent);
				global::System.GC.KeepAlive (rsp);
			}
		}

		static Delegate cb_idcard_init;
#pragma warning disable 0169
		static Delegate GetIdcard_initHandler ()
		{
			if (cb_idcard_init == null)
				cb_idcard_init = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Idcard_init);
			return cb_idcard_init;
		}

		static int n_Idcard_init (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Idcard_init ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='idcard_init' and count(parameter)=0]"
		[Register ("idcard_init", "()I", "GetIdcard_initHandler")]
		public virtual unsafe int Idcard_init ()
		{
			const string __id = "idcard_init.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_m1_amount_I;
#pragma warning disable 0169
		static Delegate GetM1_amount_IHandler ()
		{
			if (cb_m1_amount_I == null)
				cb_m1_amount_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_M1_amount_I);
			return cb_m1_amount_I;
		}

		static int n_M1_amount_I (IntPtr jnienv, IntPtr native__this, int blkNo)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.M1_amount (blkNo);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='m1_amount' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("m1_amount", "(I)I", "GetM1_amount_IHandler")]
		public virtual unsafe int M1_amount (int blkNo)
		{
			const string __id = "m1_amount.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (blkNo);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_m1_decrement_II;
#pragma warning disable 0169
		static Delegate GetM1_decrement_IIHandler ()
		{
			if (cb_m1_decrement_II == null)
				cb_m1_decrement_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_I) n_M1_decrement_II);
			return cb_m1_decrement_II;
		}

		static int n_M1_decrement_II (IntPtr jnienv, IntPtr native__this, int blkNO, int iMoney)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.M1_decrement (blkNO, iMoney);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='m1_decrement' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("m1_decrement", "(II)I", "GetM1_decrement_IIHandler")]
		public virtual unsafe int M1_decrement (int blkNO, int iMoney)
		{
			const string __id = "m1_decrement.(II)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (blkNO);
				__args [1] = new JniArgumentValue (iMoney);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_m1_increment_II;
#pragma warning disable 0169
		static Delegate GetM1_increment_IIHandler ()
		{
			if (cb_m1_increment_II == null)
				cb_m1_increment_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_I) n_M1_increment_II);
			return cb_m1_increment_II;
		}

		static int n_M1_increment_II (IntPtr jnienv, IntPtr native__this, int blkNo, int iMoney)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.M1_increment (blkNo, iMoney);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='m1_increment' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("m1_increment", "(II)I", "GetM1_increment_IIHandler")]
		public virtual unsafe int M1_increment (int blkNo, int iMoney)
		{
			const string __id = "m1_increment.(II)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (blkNo);
				__args [1] = new JniArgumentValue (iMoney);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_m1_init_II;
#pragma warning disable 0169
		static Delegate GetM1_init_IIHandler ()
		{
			if (cb_m1_init_II == null)
				cb_m1_init_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_I) n_M1_init_II);
			return cb_m1_init_II;
		}

		static int n_M1_init_II (IntPtr jnienv, IntPtr native__this, int blkNo, int value)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.M1_init (blkNo, value);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='m1_init' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("m1_init", "(II)I", "GetM1_init_IIHandler")]
		public virtual unsafe int M1_init (int blkNo, int value)
		{
			const string __id = "m1_init.(II)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (blkNo);
				__args [1] = new JniArgumentValue (value);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_m1_keyAuth_IIIarrayBIarrayB;
#pragma warning disable 0169
		static Delegate GetM1_keyAuth_IIIarrayBIarrayBHandler ()
		{
			if (cb_m1_keyAuth_IIIarrayBIarrayB == null)
				cb_m1_keyAuth_IIIarrayBIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILIL_I) n_M1_keyAuth_IIIarrayBIarrayB);
			return cb_m1_keyAuth_IIIarrayBIarrayB;
		}

		static int n_M1_keyAuth_IIIarrayBIarrayB (IntPtr jnienv, IntPtr native__this, int keyType, int blnNo, int keylen, IntPtr native_keyBuf, int iSeriNumlen, IntPtr native_seriNum)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var keyBuf = (byte[]) JNIEnv.GetArray (native_keyBuf, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var seriNum = (byte[]) JNIEnv.GetArray (native_seriNum, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.M1_keyAuth (keyType, blnNo, keylen, keyBuf, iSeriNumlen, seriNum);
			if (keyBuf != null)
				JNIEnv.CopyArray (keyBuf, native_keyBuf);
			if (seriNum != null)
				JNIEnv.CopyArray (seriNum, native_seriNum);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='m1_keyAuth' and count(parameter)=6 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='byte[]']]"
		[Register ("m1_keyAuth", "(III[BI[B)I", "GetM1_keyAuth_IIIarrayBIarrayBHandler")]
		public virtual unsafe int M1_keyAuth (int keyType, int blnNo, int keylen, byte[] keyBuf, int iSeriNumlen, byte[] seriNum)
		{
			const string __id = "m1_keyAuth.(III[BI[B)I";
			IntPtr native_keyBuf = JNIEnv.NewArray (keyBuf);
			IntPtr native_seriNum = JNIEnv.NewArray (seriNum);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [6];
				__args [0] = new JniArgumentValue (keyType);
				__args [1] = new JniArgumentValue (blnNo);
				__args [2] = new JniArgumentValue (keylen);
				__args [3] = new JniArgumentValue (native_keyBuf);
				__args [4] = new JniArgumentValue (iSeriNumlen);
				__args [5] = new JniArgumentValue (native_seriNum);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (keyBuf != null) {
					JNIEnv.CopyArray (native_keyBuf, keyBuf);
					JNIEnv.DeleteLocalRef (native_keyBuf);
				}
				if (seriNum != null) {
					JNIEnv.CopyArray (native_seriNum, seriNum);
					JNIEnv.DeleteLocalRef (native_seriNum);
				}
				global::System.GC.KeepAlive (keyBuf);
				global::System.GC.KeepAlive (seriNum);
			}
		}

		static Delegate cb_m1_readBlock_IarrayB;
#pragma warning disable 0169
		static Delegate GetM1_readBlock_IarrayBHandler ()
		{
			if (cb_m1_readBlock_IarrayB == null)
				cb_m1_readBlock_IarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIL_I) n_M1_readBlock_IarrayB);
			return cb_m1_readBlock_IarrayB;
		}

		static int n_M1_readBlock_IarrayB (IntPtr jnienv, IntPtr native__this, int blkNo, IntPtr native_pReadBuf)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pReadBuf = (byte[]) JNIEnv.GetArray (native_pReadBuf, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.M1_readBlock (blkNo, pReadBuf);
			if (pReadBuf != null)
				JNIEnv.CopyArray (pReadBuf, native_pReadBuf);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='m1_readBlock' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='byte[]']]"
		[Register ("m1_readBlock", "(I[B)I", "GetM1_readBlock_IarrayBHandler")]
		public virtual unsafe int M1_readBlock (int blkNo, byte[] pReadBuf)
		{
			const string __id = "m1_readBlock.(I[B)I";
			IntPtr native_pReadBuf = JNIEnv.NewArray (pReadBuf);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (blkNo);
				__args [1] = new JniArgumentValue (native_pReadBuf);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pReadBuf != null) {
					JNIEnv.CopyArray (native_pReadBuf, pReadBuf);
					JNIEnv.DeleteLocalRef (native_pReadBuf);
				}
				global::System.GC.KeepAlive (pReadBuf);
			}
		}

		static Delegate cb_m1_restore_I;
#pragma warning disable 0169
		static Delegate GetM1_restore_IHandler ()
		{
			if (cb_m1_restore_I == null)
				cb_m1_restore_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_M1_restore_I);
			return cb_m1_restore_I;
		}

		static int n_M1_restore_I (IntPtr jnienv, IntPtr native__this, int blkNo)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.M1_restore (blkNo);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='m1_restore' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("m1_restore", "(I)I", "GetM1_restore_IHandler")]
		public virtual unsafe int M1_restore (int blkNo)
		{
			const string __id = "m1_restore.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (blkNo);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_m1_transfer_I;
#pragma warning disable 0169
		static Delegate GetM1_transfer_IHandler ()
		{
			if (cb_m1_transfer_I == null)
				cb_m1_transfer_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_M1_transfer_I);
			return cb_m1_transfer_I;
		}

		static int n_M1_transfer_I (IntPtr jnienv, IntPtr native__this, int blkNo)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.M1_transfer (blkNo);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='m1_transfer' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("m1_transfer", "(I)I", "GetM1_transfer_IHandler")]
		public virtual unsafe int M1_transfer (int blkNo)
		{
			const string __id = "m1_transfer.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (blkNo);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_m1_writeBlock_IIarrayB;
#pragma warning disable 0169
		static Delegate GetM1_writeBlock_IIarrayBHandler ()
		{
			if (cb_m1_writeBlock_IIarrayB == null)
				cb_m1_writeBlock_IIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_I) n_M1_writeBlock_IIarrayB);
			return cb_m1_writeBlock_IIarrayB;
		}

		static int n_M1_writeBlock_IIarrayB (IntPtr jnienv, IntPtr native__this, int blkNo, int iLenWriteBuf, IntPtr native_pWriteBuf)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pWriteBuf = (byte[]) JNIEnv.GetArray (native_pWriteBuf, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.M1_writeBlock (blkNo, iLenWriteBuf, pWriteBuf);
			if (pWriteBuf != null)
				JNIEnv.CopyArray (pWriteBuf, native_pWriteBuf);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='m1_writeBlock' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("m1_writeBlock", "(II[B)I", "GetM1_writeBlock_IIarrayBHandler")]
		public virtual unsafe int M1_writeBlock (int blkNo, int iLenWriteBuf, byte[] pWriteBuf)
		{
			const string __id = "m1_writeBlock.(II[B)I";
			IntPtr native_pWriteBuf = JNIEnv.NewArray (pWriteBuf);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (blkNo);
				__args [1] = new JniArgumentValue (iLenWriteBuf);
				__args [2] = new JniArgumentValue (native_pWriteBuf);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pWriteBuf != null) {
					JNIEnv.CopyArray (native_pWriteBuf, pWriteBuf);
					JNIEnv.DeleteLocalRef (native_pWriteBuf);
				}
				global::System.GC.KeepAlive (pWriteBuf);
			}
		}

		static Delegate cb_mifareUlIncrCnt_BI;
#pragma warning disable 0169
		static Delegate GetMifareUlIncrCnt_BIHandler ()
		{
			if (cb_mifareUlIncrCnt_BI == null)
				cb_mifareUlIncrCnt_BI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPBI_I) n_MifareUlIncrCnt_BI);
			return cb_mifareUlIncrCnt_BI;
		}

		static int n_MifareUlIncrCnt_BI (IntPtr jnienv, IntPtr native__this, sbyte bCntNum, int iCntValue)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.MifareUlIncrCnt (bCntNum, iCntValue);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='mifareUlIncrCnt' and count(parameter)=2 and parameter[1][@type='byte'] and parameter[2][@type='int']]"
		[Register ("mifareUlIncrCnt", "(BI)I", "GetMifareUlIncrCnt_BIHandler")]
		public virtual unsafe int MifareUlIncrCnt (sbyte bCntNum, int iCntValue)
		{
			const string __id = "mifareUlIncrCnt.(BI)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (bCntNum);
				__args [1] = new JniArgumentValue (iCntValue);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_mifareUlPageRead_IarrayB;
#pragma warning disable 0169
		static Delegate GetMifareUlPageRead_IarrayBHandler ()
		{
			if (cb_mifareUlPageRead_IarrayB == null)
				cb_mifareUlPageRead_IarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIL_I) n_MifareUlPageRead_IarrayB);
			return cb_mifareUlPageRead_IarrayB;
		}

		static int n_MifareUlPageRead_IarrayB (IntPtr jnienv, IntPtr native__this, int sectorNum, IntPtr native_rsp)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var rsp = (byte[]) JNIEnv.GetArray (native_rsp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.MifareUlPageRead (sectorNum, rsp);
			if (rsp != null)
				JNIEnv.CopyArray (rsp, native_rsp);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='mifareUlPageRead' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='byte[]']]"
		[Register ("mifareUlPageRead", "(I[B)I", "GetMifareUlPageRead_IarrayBHandler")]
		public virtual unsafe int MifareUlPageRead (int sectorNum, byte[] rsp)
		{
			const string __id = "mifareUlPageRead.(I[B)I";
			IntPtr native_rsp = JNIEnv.NewArray (rsp);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (sectorNum);
				__args [1] = new JniArgumentValue (native_rsp);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (rsp != null) {
					JNIEnv.CopyArray (native_rsp, rsp);
					JNIEnv.DeleteLocalRef (native_rsp);
				}
				global::System.GC.KeepAlive (rsp);
			}
		}

		static Delegate cb_mifareUlPageWrite_IarrayB;
#pragma warning disable 0169
		static Delegate GetMifareUlPageWrite_IarrayBHandler ()
		{
			if (cb_mifareUlPageWrite_IarrayB == null)
				cb_mifareUlPageWrite_IarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIL_I) n_MifareUlPageWrite_IarrayB);
			return cb_mifareUlPageWrite_IarrayB;
		}

		static int n_MifareUlPageWrite_IarrayB (IntPtr jnienv, IntPtr native__this, int sectorNum, IntPtr native_sent)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var sent = (byte[]) JNIEnv.GetArray (native_sent, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.MifareUlPageWrite (sectorNum, sent);
			if (sent != null)
				JNIEnv.CopyArray (sent, native_sent);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='mifareUlPageWrite' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='byte[]']]"
		[Register ("mifareUlPageWrite", "(I[B)I", "GetMifareUlPageWrite_IarrayBHandler")]
		public virtual unsafe int MifareUlPageWrite (int sectorNum, byte[] sent)
		{
			const string __id = "mifareUlPageWrite.(I[B)I";
			IntPtr native_sent = JNIEnv.NewArray (sent);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (sectorNum);
				__args [1] = new JniArgumentValue (native_sent);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (sent != null) {
					JNIEnv.CopyArray (native_sent, sent);
					JNIEnv.DeleteLocalRef (native_sent);
				}
				global::System.GC.KeepAlive (sent);
			}
		}

		static Delegate cb_mifareUlReadCnt_BarrayI;
#pragma warning disable 0169
		static Delegate GetMifareUlReadCnt_BarrayIHandler ()
		{
			if (cb_mifareUlReadCnt_BarrayI == null)
				cb_mifareUlReadCnt_BarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPBL_I) n_MifareUlReadCnt_BarrayI);
			return cb_mifareUlReadCnt_BarrayI;
		}

		static int n_MifareUlReadCnt_BarrayI (IntPtr jnienv, IntPtr native__this, sbyte bCntNum, IntPtr native_pCntValue)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pCntValue = (int[]) JNIEnv.GetArray (native_pCntValue, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.MifareUlReadCnt (bCntNum, pCntValue);
			if (pCntValue != null)
				JNIEnv.CopyArray (pCntValue, native_pCntValue);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='mifareUlReadCnt' and count(parameter)=2 and parameter[1][@type='byte'] and parameter[2][@type='int[]']]"
		[Register ("mifareUlReadCnt", "(B[I)I", "GetMifareUlReadCnt_BarrayIHandler")]
		public virtual unsafe int MifareUlReadCnt (sbyte bCntNum, int[] pCntValue)
		{
			const string __id = "mifareUlReadCnt.(B[I)I";
			IntPtr native_pCntValue = JNIEnv.NewArray (pCntValue);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (bCntNum);
				__args [1] = new JniArgumentValue (native_pCntValue);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pCntValue != null) {
					JNIEnv.CopyArray (native_pCntValue, pCntValue);
					JNIEnv.DeleteLocalRef (native_pCntValue);
				}
				global::System.GC.KeepAlive (pCntValue);
			}
		}

		static Delegate cb_open;
#pragma warning disable 0169
		static Delegate GetOpenHandler ()
		{
			if (cb_open == null)
				cb_open = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Open);
			return cb_open;
		}

		static int n_Open (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Open ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='open' and count(parameter)=0]"
		[Register ("open", "()I", "GetOpenHandler")]
		public virtual unsafe int Open ()
		{
			const string __id = "open.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_primeCard_apduTransmit_arrayBIarrayB;
#pragma warning disable 0169
		static Delegate GetPrimeCard_apduTransmit_arrayBIarrayBHandler ()
		{
			if (cb_primeCard_apduTransmit_arrayBIarrayB == null)
				cb_primeCard_apduTransmit_arrayBIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIL_I) n_PrimeCard_apduTransmit_arrayBIarrayB);
			return cb_primeCard_apduTransmit_arrayBIarrayB;
		}

		static int n_PrimeCard_apduTransmit_arrayBIarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_sent, int sentlen, IntPtr native_rsp)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var sent = (byte[]) JNIEnv.GetArray (native_sent, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var rsp = (byte[]) JNIEnv.GetArray (native_rsp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.PrimeCard_apduTransmit (sent, sentlen, rsp);
			if (sent != null)
				JNIEnv.CopyArray (sent, native_sent);
			if (rsp != null)
				JNIEnv.CopyArray (rsp, native_rsp);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='primeCard_apduTransmit' and count(parameter)=3 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("primeCard_apduTransmit", "([BI[B)I", "GetPrimeCard_apduTransmit_arrayBIarrayBHandler")]
		public virtual unsafe int PrimeCard_apduTransmit (byte[] sent, int sentlen, byte[] rsp)
		{
			const string __id = "primeCard_apduTransmit.([BI[B)I";
			IntPtr native_sent = JNIEnv.NewArray (sent);
			IntPtr native_rsp = JNIEnv.NewArray (rsp);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (native_sent);
				__args [1] = new JniArgumentValue (sentlen);
				__args [2] = new JniArgumentValue (native_rsp);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (sent != null) {
					JNIEnv.CopyArray (native_sent, sent);
					JNIEnv.DeleteLocalRef (native_sent);
				}
				if (rsp != null) {
					JNIEnv.CopyArray (native_rsp, rsp);
					JNIEnv.DeleteLocalRef (native_rsp);
				}
				global::System.GC.KeepAlive (sent);
				global::System.GC.KeepAlive (rsp);
			}
		}

		static Delegate cb_primeCard_init;
#pragma warning disable 0169
		static Delegate GetPrimeCard_initHandler ()
		{
			if (cb_primeCard_init == null)
				cb_primeCard_init = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_PrimeCard_init);
			return cb_primeCard_init;
		}

		static int n_PrimeCard_init (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.PrimeCard_init ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='primeCard_init' and count(parameter)=0]"
		[Register ("primeCard_init", "()I", "GetPrimeCard_initHandler")]
		public virtual unsafe int PrimeCard_init ()
		{
			const string __id = "primeCard_init.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_request_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetRequest_arrayBarrayBHandler ()
		{
			if (cb_request_arrayBarrayB == null)
				cb_request_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_Request_arrayBarrayB);
			return cb_request_arrayBarrayB;
		}

		static int n_Request_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_mode, IntPtr native_atq)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var mode = (byte[]) JNIEnv.GetArray (native_mode, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var atq = (byte[]) JNIEnv.GetArray (native_atq, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Request (mode, atq);
			if (mode != null)
				JNIEnv.CopyArray (mode, native_mode);
			if (atq != null)
				JNIEnv.CopyArray (atq, native_atq);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='request' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("request", "([B[B)I", "GetRequest_arrayBarrayBHandler")]
		public virtual unsafe int Request (byte[] mode, byte[] atq)
		{
			const string __id = "request.([B[B)I";
			IntPtr native_mode = JNIEnv.NewArray (mode);
			IntPtr native_atq = JNIEnv.NewArray (atq);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_mode);
				__args [1] = new JniArgumentValue (native_atq);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (mode != null) {
					JNIEnv.CopyArray (native_mode, mode);
					JNIEnv.DeleteLocalRef (native_mode);
				}
				if (atq != null) {
					JNIEnv.CopyArray (native_atq, atq);
					JNIEnv.DeleteLocalRef (native_atq);
				}
				global::System.GC.KeepAlive (mode);
				global::System.GC.KeepAlive (atq);
			}
		}

		static Delegate cb_request_norats_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetRequest_norats_arrayBarrayBHandler ()
		{
			if (cb_request_norats_arrayBarrayB == null)
				cb_request_norats_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_Request_norats_arrayBarrayB);
			return cb_request_norats_arrayBarrayB;
		}

		static int n_Request_norats_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_mode, IntPtr native_atq)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var mode = (byte[]) JNIEnv.GetArray (native_mode, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var atq = (byte[]) JNIEnv.GetArray (native_atq, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Request_norats (mode, atq);
			if (mode != null)
				JNIEnv.CopyArray (mode, native_mode);
			if (atq != null)
				JNIEnv.CopyArray (atq, native_atq);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='request_norats' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("request_norats", "([B[B)I", "GetRequest_norats_arrayBarrayBHandler")]
		public virtual unsafe int Request_norats (byte[] mode, byte[] atq)
		{
			const string __id = "request_norats.([B[B)I";
			IntPtr native_mode = JNIEnv.NewArray (mode);
			IntPtr native_atq = JNIEnv.NewArray (atq);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_mode);
				__args [1] = new JniArgumentValue (native_atq);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (mode != null) {
					JNIEnv.CopyArray (native_mode, mode);
					JNIEnv.DeleteLocalRef (native_mode);
				}
				if (atq != null) {
					JNIEnv.CopyArray (native_atq, atq);
					JNIEnv.DeleteLocalRef (native_atq);
				}
				global::System.GC.KeepAlive (mode);
				global::System.GC.KeepAlive (atq);
			}
		}

		static Delegate cb_request_norats_v2_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetRequest_norats_v2_arrayBarrayBHandler ()
		{
			if (cb_request_norats_v2_arrayBarrayB == null)
				cb_request_norats_v2_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_Request_norats_v2_arrayBarrayB);
			return cb_request_norats_v2_arrayBarrayB;
		}

		static int n_Request_norats_v2_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_mode, IntPtr native_atq)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var mode = (byte[]) JNIEnv.GetArray (native_mode, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var atq = (byte[]) JNIEnv.GetArray (native_atq, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Request_norats_v2 (mode, atq);
			if (mode != null)
				JNIEnv.CopyArray (mode, native_mode);
			if (atq != null)
				JNIEnv.CopyArray (atq, native_atq);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='request_norats_v2' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("request_norats_v2", "([B[B)I", "GetRequest_norats_v2_arrayBarrayBHandler")]
		public virtual unsafe int Request_norats_v2 (byte[] mode, byte[] atq)
		{
			const string __id = "request_norats_v2.([B[B)I";
			IntPtr native_mode = JNIEnv.NewArray (mode);
			IntPtr native_atq = JNIEnv.NewArray (atq);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_mode);
				__args [1] = new JniArgumentValue (native_atq);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (mode != null) {
					JNIEnv.CopyArray (native_mode, mode);
					JNIEnv.DeleteLocalRef (native_mode);
				}
				if (atq != null) {
					JNIEnv.CopyArray (native_atq, atq);
					JNIEnv.DeleteLocalRef (native_atq);
				}
				global::System.GC.KeepAlive (mode);
				global::System.GC.KeepAlive (atq);
			}
		}

		static Delegate cb_request_type_BarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetRequest_type_BarrayBarrayBHandler ()
		{
			if (cb_request_type_BarrayBarrayB == null)
				cb_request_type_BarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPBLL_I) n_Request_type_BarrayBarrayB);
			return cb_request_type_BarrayBarrayB;
		}

		static int n_Request_type_BarrayBarrayB (IntPtr jnienv, IntPtr native__this, sbyte pollType, IntPtr native_mode, IntPtr native_atq)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var mode = (byte[]) JNIEnv.GetArray (native_mode, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var atq = (byte[]) JNIEnv.GetArray (native_atq, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Request_type (pollType, mode, atq);
			if (mode != null)
				JNIEnv.CopyArray (mode, native_mode);
			if (atq != null)
				JNIEnv.CopyArray (atq, native_atq);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='request_type' and count(parameter)=3 and parameter[1][@type='byte'] and parameter[2][@type='byte[]'] and parameter[3][@type='byte[]']]"
		[Register ("request_type", "(B[B[B)I", "GetRequest_type_BarrayBarrayBHandler")]
		public virtual unsafe int Request_type (sbyte pollType, byte[] mode, byte[] atq)
		{
			const string __id = "request_type.(B[B[B)I";
			IntPtr native_mode = JNIEnv.NewArray (mode);
			IntPtr native_atq = JNIEnv.NewArray (atq);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (pollType);
				__args [1] = new JniArgumentValue (native_mode);
				__args [2] = new JniArgumentValue (native_atq);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (mode != null) {
					JNIEnv.CopyArray (native_mode, mode);
					JNIEnv.DeleteLocalRef (native_mode);
				}
				if (atq != null) {
					JNIEnv.CopyArray (native_atq, atq);
					JNIEnv.DeleteLocalRef (native_atq);
				}
				global::System.GC.KeepAlive (mode);
				global::System.GC.KeepAlive (atq);
			}
		}

		static Delegate cb_request_type_v2_BarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetRequest_type_v2_BarrayBarrayBHandler ()
		{
			if (cb_request_type_v2_BarrayBarrayB == null)
				cb_request_type_v2_BarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPBLL_I) n_Request_type_v2_BarrayBarrayB);
			return cb_request_type_v2_BarrayBarrayB;
		}

		static int n_Request_type_v2_BarrayBarrayB (IntPtr jnienv, IntPtr native__this, sbyte pollType, IntPtr native_mode, IntPtr native_atq)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var mode = (byte[]) JNIEnv.GetArray (native_mode, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var atq = (byte[]) JNIEnv.GetArray (native_atq, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Request_type_v2 (pollType, mode, atq);
			if (mode != null)
				JNIEnv.CopyArray (mode, native_mode);
			if (atq != null)
				JNIEnv.CopyArray (atq, native_atq);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='request_type_v2' and count(parameter)=3 and parameter[1][@type='byte'] and parameter[2][@type='byte[]'] and parameter[3][@type='byte[]']]"
		[Register ("request_type_v2", "(B[B[B)I", "GetRequest_type_v2_BarrayBarrayBHandler")]
		public virtual unsafe int Request_type_v2 (sbyte pollType, byte[] mode, byte[] atq)
		{
			const string __id = "request_type_v2.(B[B[B)I";
			IntPtr native_mode = JNIEnv.NewArray (mode);
			IntPtr native_atq = JNIEnv.NewArray (atq);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (pollType);
				__args [1] = new JniArgumentValue (native_mode);
				__args [2] = new JniArgumentValue (native_atq);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (mode != null) {
					JNIEnv.CopyArray (native_mode, mode);
					JNIEnv.DeleteLocalRef (native_mode);
				}
				if (atq != null) {
					JNIEnv.CopyArray (native_atq, atq);
					JNIEnv.DeleteLocalRef (native_atq);
				}
				global::System.GC.KeepAlive (mode);
				global::System.GC.KeepAlive (atq);
			}
		}

		static Delegate cb_request_v2_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetRequest_v2_arrayBarrayBHandler ()
		{
			if (cb_request_v2_arrayBarrayB == null)
				cb_request_v2_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_Request_v2_arrayBarrayB);
			return cb_request_v2_arrayBarrayB;
		}

		static int n_Request_v2_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_mode, IntPtr native_atq)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var mode = (byte[]) JNIEnv.GetArray (native_mode, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var atq = (byte[]) JNIEnv.GetArray (native_atq, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Request_v2 (mode, atq);
			if (mode != null)
				JNIEnv.CopyArray (mode, native_mode);
			if (atq != null)
				JNIEnv.CopyArray (atq, native_atq);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='request_v2' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("request_v2", "([B[B)I", "GetRequest_v2_arrayBarrayBHandler")]
		public virtual unsafe int Request_v2 (byte[] mode, byte[] atq)
		{
			const string __id = "request_v2.([B[B)I";
			IntPtr native_mode = JNIEnv.NewArray (mode);
			IntPtr native_atq = JNIEnv.NewArray (atq);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_mode);
				__args [1] = new JniArgumentValue (native_atq);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (mode != null) {
					JNIEnv.CopyArray (native_mode, mode);
					JNIEnv.DeleteLocalRef (native_mode);
				}
				if (atq != null) {
					JNIEnv.CopyArray (native_atq, atq);
					JNIEnv.DeleteLocalRef (native_atq);
				}
				global::System.GC.KeepAlive (mode);
				global::System.GC.KeepAlive (atq);
			}
		}

		static Delegate cb_reset_v2_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetReset_v2_arrayBarrayBHandler ()
		{
			if (cb_reset_v2_arrayBarrayB == null)
				cb_reset_v2_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_Reset_v2_arrayBarrayB);
			return cb_reset_v2_arrayBarrayB;
		}

		static int n_Reset_v2_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_act, IntPtr native_act_len)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var act = (byte[]) JNIEnv.GetArray (native_act, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var act_len = (byte[]) JNIEnv.GetArray (native_act_len, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Reset_v2 (act, act_len);
			if (act != null)
				JNIEnv.CopyArray (act, native_act);
			if (act_len != null)
				JNIEnv.CopyArray (act_len, native_act_len);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='reset_v2' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("reset_v2", "([B[B)I", "GetReset_v2_arrayBarrayBHandler")]
		public virtual unsafe int Reset_v2 (byte[] act, byte[] act_len)
		{
			const string __id = "reset_v2.([B[B)I";
			IntPtr native_act = JNIEnv.NewArray (act);
			IntPtr native_act_len = JNIEnv.NewArray (act_len);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_act);
				__args [1] = new JniArgumentValue (native_act_len);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (act != null) {
					JNIEnv.CopyArray (native_act, act);
					JNIEnv.DeleteLocalRef (native_act);
				}
				if (act_len != null) {
					JNIEnv.CopyArray (native_act_len, act_len);
					JNIEnv.DeleteLocalRef (native_act_len);
				}
				global::System.GC.KeepAlive (act);
				global::System.GC.KeepAlive (act_len);
			}
		}

		static Delegate cb_transactionData_BarrayBIarrayBarrayI;
#pragma warning disable 0169
		static Delegate GetTransactionData_BarrayBIarrayBarrayIHandler ()
		{
			if (cb_transactionData_BarrayBIarrayBarrayI == null)
				cb_transactionData_BarrayBIarrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPBLILL_I) n_TransactionData_BarrayBIarrayBarrayI);
			return cb_transactionData_BarrayBIarrayBarrayI;
		}

		static int n_TransactionData_BarrayBIarrayBarrayI (IntPtr jnienv, IntPtr native__this, sbyte bProtocol, IntPtr native_pSendBuf, int bSendLen, IntPtr native_pRecvBuf, IntPtr native_pRecvLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PiccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pSendBuf = (byte[]) JNIEnv.GetArray (native_pSendBuf, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var pRecvBuf = (byte[]) JNIEnv.GetArray (native_pRecvBuf, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var pRecvLen = (int[]) JNIEnv.GetArray (native_pRecvLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.TransactionData (bProtocol, pSendBuf, bSendLen, pRecvBuf, pRecvLen);
			if (pSendBuf != null)
				JNIEnv.CopyArray (pSendBuf, native_pSendBuf);
			if (pRecvBuf != null)
				JNIEnv.CopyArray (pRecvBuf, native_pRecvBuf);
			if (pRecvLen != null)
				JNIEnv.CopyArray (pRecvLen, native_pRecvLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PiccManager']/method[@name='transactionData' and count(parameter)=5 and parameter[1][@type='byte'] and parameter[2][@type='byte[]'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int[]']]"
		[Register ("transactionData", "(B[BI[B[I)I", "GetTransactionData_BarrayBIarrayBarrayIHandler")]
		public virtual unsafe int TransactionData (sbyte bProtocol, byte[] pSendBuf, int bSendLen, byte[] pRecvBuf, int[] pRecvLen)
		{
			const string __id = "transactionData.(B[BI[B[I)I";
			IntPtr native_pSendBuf = JNIEnv.NewArray (pSendBuf);
			IntPtr native_pRecvBuf = JNIEnv.NewArray (pRecvBuf);
			IntPtr native_pRecvLen = JNIEnv.NewArray (pRecvLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (bProtocol);
				__args [1] = new JniArgumentValue (native_pSendBuf);
				__args [2] = new JniArgumentValue (bSendLen);
				__args [3] = new JniArgumentValue (native_pRecvBuf);
				__args [4] = new JniArgumentValue (native_pRecvLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pSendBuf != null) {
					JNIEnv.CopyArray (native_pSendBuf, pSendBuf);
					JNIEnv.DeleteLocalRef (native_pSendBuf);
				}
				if (pRecvBuf != null) {
					JNIEnv.CopyArray (native_pRecvBuf, pRecvBuf);
					JNIEnv.DeleteLocalRef (native_pRecvBuf);
				}
				if (pRecvLen != null) {
					JNIEnv.CopyArray (native_pRecvLen, pRecvLen);
					JNIEnv.DeleteLocalRef (native_pRecvLen);
				}
				global::System.GC.KeepAlive (pSendBuf);
				global::System.GC.KeepAlive (pRecvBuf);
				global::System.GC.KeepAlive (pRecvLen);
			}
		}

	}
}
