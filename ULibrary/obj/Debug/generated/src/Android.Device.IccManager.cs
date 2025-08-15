using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='IccManager']"
	[global::Android.Runtime.Register ("android/device/IccManager", DoNotGenerateAcw=true)]
	public partial class IccManager : global::Java.Lang.Object {
		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/IccManager", typeof (IccManager));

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

		protected IccManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='IccManager']/constructor[@name='IccManager' and count(parameter)=0]"
		[Register (".ctor", "()V", "")]
		public unsafe IccManager () : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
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

		static Delegate cb_CheckCard102;
#pragma warning disable 0169
		static Delegate GetCheckCard102Handler ()
		{
			if (cb_CheckCard102 == null)
				cb_CheckCard102 = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_CheckCard102);
			return cb_CheckCard102;
		}

		static bool n_CheckCard102 (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.CheckCard102 ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='CheckCard102' and count(parameter)=0]"
		[Register ("CheckCard102", "()Z", "GetCheckCard102Handler")]
		public virtual unsafe bool CheckCard102 ()
		{
			const string __id = "CheckCard102.()Z";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_CheckCard1608;
#pragma warning disable 0169
		static Delegate GetCheckCard1608Handler ()
		{
			if (cb_CheckCard1608 == null)
				cb_CheckCard1608 = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_CheckCard1608);
			return cb_CheckCard1608;
		}

		static bool n_CheckCard1608 (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.CheckCard1608 ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='CheckCard1608' and count(parameter)=0]"
		[Register ("CheckCard1608", "()Z", "GetCheckCard1608Handler")]
		public virtual unsafe bool CheckCard1608 ()
		{
			const string __id = "CheckCard1608.()Z";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_CheckCard24;
#pragma warning disable 0169
		static Delegate GetCheckCard24Handler ()
		{
			if (cb_CheckCard24 == null)
				cb_CheckCard24 = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_CheckCard24);
			return cb_CheckCard24;
		}

		static bool n_CheckCard24 (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.CheckCard24 ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='CheckCard24' and count(parameter)=0]"
		[Register ("CheckCard24", "()Z", "GetCheckCard24Handler")]
		public virtual unsafe bool CheckCard24 ()
		{
			const string __id = "CheckCard24.()Z";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_EarseEzData_III;
#pragma warning disable 0169
		static Delegate GetEarseEzData_IIIHandler ()
		{
			if (cb_EarseEzData_III == null)
				cb_EarseEzData_III = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIII_Z) n_EarseEzData_III);
			return cb_EarseEzData_III;
		}

		static bool n_EarseEzData_III (IntPtr jnienv, IntPtr native__this, int zone, int offset, int len)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.EarseEzData (zone, offset, len);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='EarseEzData' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int']]"
		[Register ("EarseEzData", "(III)Z", "GetEarseEzData_IIIHandler")]
		public virtual unsafe bool EarseEzData (int zone, int offset, int len)
		{
			const string __id = "EarseEzData.(III)Z";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (zone);
				__args [1] = new JniArgumentValue (offset);
				__args [2] = new JniArgumentValue (len);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_Get1608ConfigZoneData_IIarrayB;
#pragma warning disable 0169
		static Delegate GetGet1608ConfigZoneData_IIarrayBHandler ()
		{
			if (cb_Get1608ConfigZoneData_IIarrayB == null)
				cb_Get1608ConfigZoneData_IIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_Z) n_Get1608ConfigZoneData_IIarrayB);
			return cb_Get1608ConfigZoneData_IIarrayB;
		}

		static bool n_Get1608ConfigZoneData_IIarrayB (IntPtr jnienv, IntPtr native__this, int offset, int len, IntPtr native_data_buffer)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data_buffer = (byte[]) JNIEnv.GetArray (native_data_buffer, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.Get1608ConfigZoneData (offset, len, data_buffer);
			if (data_buffer != null)
				JNIEnv.CopyArray (data_buffer, native_data_buffer);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='Get1608ConfigZoneData' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("Get1608ConfigZoneData", "(II[B)Z", "GetGet1608ConfigZoneData_IIarrayBHandler")]
		public virtual unsafe bool Get1608ConfigZoneData (int offset, int len, byte[] data_buffer)
		{
			const string __id = "Get1608ConfigZoneData.(II[B)Z";
			IntPtr native_data_buffer = JNIEnv.NewArray (data_buffer);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (offset);
				__args [1] = new JniArgumentValue (len);
				__args [2] = new JniArgumentValue (native_data_buffer);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (data_buffer != null) {
					JNIEnv.CopyArray (native_data_buffer, data_buffer);
					JNIEnv.DeleteLocalRef (native_data_buffer);
				}
				global::System.GC.KeepAlive (data_buffer);
			}
		}

		static Delegate cb_IccAct_C;
#pragma warning disable 0169
		static Delegate GetIccAct_CHandler ()
		{
			if (cb_IccAct_C == null)
				cb_IccAct_C = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPC_L) n_IccAct_C);
			return cb_IccAct_C;
		}

		static IntPtr n_IccAct_C (IntPtr jnienv, IntPtr native__this, char vol)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewArray (__this.IccAct (vol));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='IccAct' and count(parameter)=1 and parameter[1][@type='char']]"
		[Register ("IccAct", "(C)[B", "GetIccAct_CHandler")]
		public virtual unsafe byte[] IccAct (char vol)
		{
			const string __id = "IccAct.(C)[B";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (vol);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return (byte[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (byte));
			} finally {
			}
		}

		static Delegate cb_IccAutoResponse_B;
#pragma warning disable 0169
		static Delegate GetIccAutoResponse_BHandler ()
		{
			if (cb_IccAutoResponse_B == null)
				cb_IccAutoResponse_B = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPB_I) n_IccAutoResponse_B);
			return cb_IccAutoResponse_B;
		}

		static int n_IccAutoResponse_B (IntPtr jnienv, IntPtr native__this, sbyte autoFlag)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.IccAutoResponse (autoFlag);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='IccAutoResponse' and count(parameter)=1 and parameter[1][@type='byte']]"
		[Register ("IccAutoResponse", "(B)I", "GetIccAutoResponse_BHandler")]
		public virtual unsafe int IccAutoResponse (sbyte autoFlag)
		{
			const string __id = "IccAutoResponse.(B)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (autoFlag);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_IccClose;
#pragma warning disable 0169
		static Delegate GetIccCloseHandler ()
		{
			if (cb_IccClose == null)
				cb_IccClose = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_IccClose);
			return cb_IccClose;
		}

		static bool n_IccClose (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.IccClose ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='IccClose' and count(parameter)=0]"
		[Register ("IccClose", "()Z", "GetIccCloseHandler")]
		public virtual unsafe bool IccClose ()
		{
			const string __id = "IccClose.()Z";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_IccExapdu_arrayBC;
#pragma warning disable 0169
		static Delegate GetIccExapdu_arrayBCHandler ()
		{
			if (cb_IccExapdu_arrayBC == null)
				cb_IccExapdu_arrayBC = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLC_L) n_IccExapdu_arrayBC);
			return cb_IccExapdu_arrayBC;
		}

		static IntPtr n_IccExapdu_arrayBC (IntPtr jnienv, IntPtr native__this, IntPtr native_apdu_utf, char apdu_count)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var apdu_utf = (byte[]) JNIEnv.GetArray (native_apdu_utf, JniHandleOwnership.DoNotTransfer, typeof (byte));
			IntPtr __ret = JNIEnv.NewArray (__this.IccExapdu (apdu_utf, apdu_count));
			if (apdu_utf != null)
				JNIEnv.CopyArray (apdu_utf, native_apdu_utf);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='IccExapdu' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='char']]"
		[Register ("IccExapdu", "([BC)[B", "GetIccExapdu_arrayBCHandler")]
		public virtual unsafe byte[] IccExapdu (byte[] apdu_utf, char apdu_count)
		{
			const string __id = "IccExapdu.([BC)[B";
			IntPtr native_apdu_utf = JNIEnv.NewArray (apdu_utf);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_apdu_utf);
				__args [1] = new JniArgumentValue (apdu_count);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return (byte[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (byte));
			} finally {
				if (apdu_utf != null) {
					JNIEnv.CopyArray (native_apdu_utf, apdu_utf);
					JNIEnv.DeleteLocalRef (native_apdu_utf);
				}
				global::System.GC.KeepAlive (apdu_utf);
			}
		}

		static Delegate cb_IccFound;
#pragma warning disable 0169
		static Delegate GetIccFoundHandler ()
		{
			if (cb_IccFound == null)
				cb_IccFound = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_IccFound);
			return cb_IccFound;
		}

		static IntPtr n_IccFound (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewArray (__this.IccFound ());
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='IccFound' and count(parameter)=0]"
		[Register ("IccFound", "()[B", "GetIccFoundHandler")]
		public virtual unsafe byte[] IccFound ()
		{
			const string __id = "IccFound.()[B";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
				return (byte[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (byte));
			} finally {
			}
		}

		static Delegate cb_IccOpen;
#pragma warning disable 0169
		static Delegate GetIccOpenHandler ()
		{
			if (cb_IccOpen == null)
				cb_IccOpen = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_IccOpen);
			return cb_IccOpen;
		}

		static bool n_IccOpen (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.IccOpen ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='IccOpen' and count(parameter)=0]"
		[Register ("IccOpen", "()Z", "GetIccOpenHandler")]
		public virtual unsafe bool IccOpen ()
		{
			const string __id = "IccOpen.()Z";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_IccSelect_C;
#pragma warning disable 0169
		static Delegate GetIccSelect_CHandler ()
		{
			if (cb_IccSelect_C == null)
				cb_IccSelect_C = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPC_I) n_IccSelect_C);
			return cb_IccSelect_C;
		}

		static int n_IccSelect_C (IntPtr jnienv, IntPtr native__this, char solt)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.IccSelect (solt);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='IccSelect' and count(parameter)=1 and parameter[1][@type='char']]"
		[Register ("IccSelect", "(C)I", "GetIccSelect_CHandler")]
		public virtual unsafe int IccSelect (char solt)
		{
			const string __id = "IccSelect.(C)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (solt);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_IccSetBaudrate_II;
#pragma warning disable 0169
		static Delegate GetIccSetBaudrate_IIHandler ()
		{
			if (cb_IccSetBaudrate_II == null)
				cb_IccSetBaudrate_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_Z) n_IccSetBaudrate_II);
			return cb_IccSetBaudrate_II;
		}

		static bool n_IccSetBaudrate_II (IntPtr jnienv, IntPtr native__this, int FI, int DI)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.IccSetBaudrate (FI, DI);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='IccSetBaudrate' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("IccSetBaudrate", "(II)Z", "GetIccSetBaudrate_IIHandler")]
		public virtual unsafe bool IccSetBaudrate (int FI, int DI)
		{
			const string __id = "IccSetBaudrate.(II)Z";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (FI);
				__args [1] = new JniArgumentValue (DI);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_ReadDataOf102Card_IIIarrayB;
#pragma warning disable 0169
		static Delegate GetReadDataOf102Card_IIIarrayBHandler ()
		{
			if (cb_ReadDataOf102Card_IIIarrayB == null)
				cb_ReadDataOf102Card_IIIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIL_Z) n_ReadDataOf102Card_IIIarrayB);
			return cb_ReadDataOf102Card_IIIarrayB;
		}

		static bool n_ReadDataOf102Card_IIIarrayB (IntPtr jnienv, IntPtr native__this, int zone, int offset, int len, IntPtr native_bData)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bData = (byte[]) JNIEnv.GetArray (native_bData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.ReadDataOf102Card (zone, offset, len, bData);
			if (bData != null)
				JNIEnv.CopyArray (bData, native_bData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='ReadDataOf102Card' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]']]"
		[Register ("ReadDataOf102Card", "(III[B)Z", "GetReadDataOf102Card_IIIarrayBHandler")]
		public virtual unsafe bool ReadDataOf102Card (int zone, int offset, int len, byte[] bData)
		{
			const string __id = "ReadDataOf102Card.(III[B)Z";
			IntPtr native_bData = JNIEnv.NewArray (bData);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (zone);
				__args [1] = new JniArgumentValue (offset);
				__args [2] = new JniArgumentValue (len);
				__args [3] = new JniArgumentValue (native_bData);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bData != null) {
					JNIEnv.CopyArray (native_bData, bData);
					JNIEnv.DeleteLocalRef (native_bData);
				}
				global::System.GC.KeepAlive (bData);
			}
		}

		static Delegate cb_ReadDataOf1608Card_IIIarrayB;
#pragma warning disable 0169
		static Delegate GetReadDataOf1608Card_IIIarrayBHandler ()
		{
			if (cb_ReadDataOf1608Card_IIIarrayB == null)
				cb_ReadDataOf1608Card_IIIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIL_Z) n_ReadDataOf1608Card_IIIarrayB);
			return cb_ReadDataOf1608Card_IIIarrayB;
		}

		static bool n_ReadDataOf1608Card_IIIarrayB (IntPtr jnienv, IntPtr native__this, int zone, int offset, int len, IntPtr native_bData)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bData = (byte[]) JNIEnv.GetArray (native_bData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.ReadDataOf1608Card (zone, offset, len, bData);
			if (bData != null)
				JNIEnv.CopyArray (bData, native_bData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='ReadDataOf1608Card' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]']]"
		[Register ("ReadDataOf1608Card", "(III[B)Z", "GetReadDataOf1608Card_IIIarrayBHandler")]
		public virtual unsafe bool ReadDataOf1608Card (int zone, int offset, int len, byte[] bData)
		{
			const string __id = "ReadDataOf1608Card.(III[B)Z";
			IntPtr native_bData = JNIEnv.NewArray (bData);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (zone);
				__args [1] = new JniArgumentValue (offset);
				__args [2] = new JniArgumentValue (len);
				__args [3] = new JniArgumentValue (native_bData);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bData != null) {
					JNIEnv.CopyArray (native_bData, bData);
					JNIEnv.DeleteLocalRef (native_bData);
				}
				global::System.GC.KeepAlive (bData);
			}
		}

		static Delegate cb_ReadDataOf24Card_IIarrayB;
#pragma warning disable 0169
		static Delegate GetReadDataOf24Card_IIarrayBHandler ()
		{
			if (cb_ReadDataOf24Card_IIarrayB == null)
				cb_ReadDataOf24Card_IIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_Z) n_ReadDataOf24Card_IIarrayB);
			return cb_ReadDataOf24Card_IIarrayB;
		}

		static bool n_ReadDataOf24Card_IIarrayB (IntPtr jnienv, IntPtr native__this, int offset, int len, IntPtr native_bData)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bData = (byte[]) JNIEnv.GetArray (native_bData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.ReadDataOf24Card (offset, len, bData);
			if (bData != null)
				JNIEnv.CopyArray (bData, native_bData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='ReadDataOf24Card' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("ReadDataOf24Card", "(II[B)Z", "GetReadDataOf24Card_IIarrayBHandler")]
		public virtual unsafe bool ReadDataOf24Card (int offset, int len, byte[] bData)
		{
			const string __id = "ReadDataOf24Card.(II[B)Z";
			IntPtr native_bData = JNIEnv.NewArray (bData);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (offset);
				__args [1] = new JniArgumentValue (len);
				__args [2] = new JniArgumentValue (native_bData);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bData != null) {
					JNIEnv.CopyArray (native_bData, bData);
					JNIEnv.DeleteLocalRef (native_bData);
				}
				global::System.GC.KeepAlive (bData);
			}
		}

		static Delegate cb_Update102UserKey_IarrayB;
#pragma warning disable 0169
		static Delegate GetUpdate102UserKey_IarrayBHandler ()
		{
			if (cb_Update102UserKey_IarrayB == null)
				cb_Update102UserKey_IarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIL_Z) n_Update102UserKey_IarrayB);
			return cb_Update102UserKey_IarrayB;
		}

		static bool n_Update102UserKey_IarrayB (IntPtr jnienv, IntPtr native__this, int len, IntPtr native_bKey)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bKey = (byte[]) JNIEnv.GetArray (native_bKey, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.Update102UserKey (len, bKey);
			if (bKey != null)
				JNIEnv.CopyArray (bKey, native_bKey);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='Update102UserKey' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='byte[]']]"
		[Register ("Update102UserKey", "(I[B)Z", "GetUpdate102UserKey_IarrayBHandler")]
		public virtual unsafe bool Update102UserKey (int len, byte[] bKey)
		{
			const string __id = "Update102UserKey.(I[B)Z";
			IntPtr native_bKey = JNIEnv.NewArray (bKey);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (len);
				__args [1] = new JniArgumentValue (native_bKey);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bKey != null) {
					JNIEnv.CopyArray (native_bKey, bKey);
					JNIEnv.DeleteLocalRef (native_bKey);
				}
				global::System.GC.KeepAlive (bKey);
			}
		}

		static Delegate cb_Verify102EzKey_IIarrayB;
#pragma warning disable 0169
		static Delegate GetVerify102EzKey_IIarrayBHandler ()
		{
			if (cb_Verify102EzKey_IIarrayB == null)
				cb_Verify102EzKey_IIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_Z) n_Verify102EzKey_IIarrayB);
			return cb_Verify102EzKey_IIarrayB;
		}

		static bool n_Verify102EzKey_IIarrayB (IntPtr jnienv, IntPtr native__this, int zone, int len, IntPtr native_bKey)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bKey = (byte[]) JNIEnv.GetArray (native_bKey, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.Verify102EzKey (zone, len, bKey);
			if (bKey != null)
				JNIEnv.CopyArray (bKey, native_bKey);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='Verify102EzKey' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("Verify102EzKey", "(II[B)Z", "GetVerify102EzKey_IIarrayBHandler")]
		public virtual unsafe bool Verify102EzKey (int zone, int len, byte[] bKey)
		{
			const string __id = "Verify102EzKey.(II[B)Z";
			IntPtr native_bKey = JNIEnv.NewArray (bKey);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (zone);
				__args [1] = new JniArgumentValue (len);
				__args [2] = new JniArgumentValue (native_bKey);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bKey != null) {
					JNIEnv.CopyArray (native_bKey, bKey);
					JNIEnv.DeleteLocalRef (native_bKey);
				}
				global::System.GC.KeepAlive (bKey);
			}
		}

		static Delegate cb_Verify102UserKey_IarrayB;
#pragma warning disable 0169
		static Delegate GetVerify102UserKey_IarrayBHandler ()
		{
			if (cb_Verify102UserKey_IarrayB == null)
				cb_Verify102UserKey_IarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIL_Z) n_Verify102UserKey_IarrayB);
			return cb_Verify102UserKey_IarrayB;
		}

		static bool n_Verify102UserKey_IarrayB (IntPtr jnienv, IntPtr native__this, int len, IntPtr native_bKey)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bKey = (byte[]) JNIEnv.GetArray (native_bKey, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.Verify102UserKey (len, bKey);
			if (bKey != null)
				JNIEnv.CopyArray (bKey, native_bKey);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='Verify102UserKey' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='byte[]']]"
		[Register ("Verify102UserKey", "(I[B)Z", "GetVerify102UserKey_IarrayBHandler")]
		public virtual unsafe bool Verify102UserKey (int len, byte[] bKey)
		{
			const string __id = "Verify102UserKey.(I[B)Z";
			IntPtr native_bKey = JNIEnv.NewArray (bKey);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (len);
				__args [1] = new JniArgumentValue (native_bKey);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bKey != null) {
					JNIEnv.CopyArray (native_bKey, bKey);
					JNIEnv.DeleteLocalRef (native_bKey);
				}
				global::System.GC.KeepAlive (bKey);
			}
		}

		static Delegate cb_Verify1608ReadKey_IIarrayB;
#pragma warning disable 0169
		static Delegate GetVerify1608ReadKey_IIarrayBHandler ()
		{
			if (cb_Verify1608ReadKey_IIarrayB == null)
				cb_Verify1608ReadKey_IIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_Z) n_Verify1608ReadKey_IIarrayB);
			return cb_Verify1608ReadKey_IIarrayB;
		}

		static bool n_Verify1608ReadKey_IIarrayB (IntPtr jnienv, IntPtr native__this, int zone, int len, IntPtr native_bKey)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bKey = (byte[]) JNIEnv.GetArray (native_bKey, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.Verify1608ReadKey (zone, len, bKey);
			if (bKey != null)
				JNIEnv.CopyArray (bKey, native_bKey);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='Verify1608ReadKey' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("Verify1608ReadKey", "(II[B)Z", "GetVerify1608ReadKey_IIarrayBHandler")]
		public virtual unsafe bool Verify1608ReadKey (int zone, int len, byte[] bKey)
		{
			const string __id = "Verify1608ReadKey.(II[B)Z";
			IntPtr native_bKey = JNIEnv.NewArray (bKey);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (zone);
				__args [1] = new JniArgumentValue (len);
				__args [2] = new JniArgumentValue (native_bKey);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bKey != null) {
					JNIEnv.CopyArray (native_bKey, bKey);
					JNIEnv.DeleteLocalRef (native_bKey);
				}
				global::System.GC.KeepAlive (bKey);
			}
		}

		static Delegate cb_Verify1608WriteKey_IIarrayB;
#pragma warning disable 0169
		static Delegate GetVerify1608WriteKey_IIarrayBHandler ()
		{
			if (cb_Verify1608WriteKey_IIarrayB == null)
				cb_Verify1608WriteKey_IIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_Z) n_Verify1608WriteKey_IIarrayB);
			return cb_Verify1608WriteKey_IIarrayB;
		}

		static bool n_Verify1608WriteKey_IIarrayB (IntPtr jnienv, IntPtr native__this, int zone, int len, IntPtr native_bKey)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bKey = (byte[]) JNIEnv.GetArray (native_bKey, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.Verify1608WriteKey (zone, len, bKey);
			if (bKey != null)
				JNIEnv.CopyArray (bKey, native_bKey);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='Verify1608WriteKey' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("Verify1608WriteKey", "(II[B)Z", "GetVerify1608WriteKey_IIarrayBHandler")]
		public virtual unsafe bool Verify1608WriteKey (int zone, int len, byte[] bKey)
		{
			const string __id = "Verify1608WriteKey.(II[B)Z";
			IntPtr native_bKey = JNIEnv.NewArray (bKey);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (zone);
				__args [1] = new JniArgumentValue (len);
				__args [2] = new JniArgumentValue (native_bKey);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bKey != null) {
					JNIEnv.CopyArray (native_bKey, bKey);
					JNIEnv.DeleteLocalRef (native_bKey);
				}
				global::System.GC.KeepAlive (bKey);
			}
		}

		static Delegate cb_WriteDataOf102Card_IIIarrayB;
#pragma warning disable 0169
		static Delegate GetWriteDataOf102Card_IIIarrayBHandler ()
		{
			if (cb_WriteDataOf102Card_IIIarrayB == null)
				cb_WriteDataOf102Card_IIIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIL_Z) n_WriteDataOf102Card_IIIarrayB);
			return cb_WriteDataOf102Card_IIIarrayB;
		}

		static bool n_WriteDataOf102Card_IIIarrayB (IntPtr jnienv, IntPtr native__this, int zone, int offset, int len, IntPtr native_bData)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bData = (byte[]) JNIEnv.GetArray (native_bData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.WriteDataOf102Card (zone, offset, len, bData);
			if (bData != null)
				JNIEnv.CopyArray (bData, native_bData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='WriteDataOf102Card' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]']]"
		[Register ("WriteDataOf102Card", "(III[B)Z", "GetWriteDataOf102Card_IIIarrayBHandler")]
		public virtual unsafe bool WriteDataOf102Card (int zone, int offset, int len, byte[] bData)
		{
			const string __id = "WriteDataOf102Card.(III[B)Z";
			IntPtr native_bData = JNIEnv.NewArray (bData);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (zone);
				__args [1] = new JniArgumentValue (offset);
				__args [2] = new JniArgumentValue (len);
				__args [3] = new JniArgumentValue (native_bData);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bData != null) {
					JNIEnv.CopyArray (native_bData, bData);
					JNIEnv.DeleteLocalRef (native_bData);
				}
				global::System.GC.KeepAlive (bData);
			}
		}

		static Delegate cb_WriteDataOf1608Card_IIIarrayB;
#pragma warning disable 0169
		static Delegate GetWriteDataOf1608Card_IIIarrayBHandler ()
		{
			if (cb_WriteDataOf1608Card_IIIarrayB == null)
				cb_WriteDataOf1608Card_IIIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIL_Z) n_WriteDataOf1608Card_IIIarrayB);
			return cb_WriteDataOf1608Card_IIIarrayB;
		}

		static bool n_WriteDataOf1608Card_IIIarrayB (IntPtr jnienv, IntPtr native__this, int zone, int offset, int len, IntPtr native_bData)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bData = (byte[]) JNIEnv.GetArray (native_bData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.WriteDataOf1608Card (zone, offset, len, bData);
			if (bData != null)
				JNIEnv.CopyArray (bData, native_bData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='WriteDataOf1608Card' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]']]"
		[Register ("WriteDataOf1608Card", "(III[B)Z", "GetWriteDataOf1608Card_IIIarrayBHandler")]
		public virtual unsafe bool WriteDataOf1608Card (int zone, int offset, int len, byte[] bData)
		{
			const string __id = "WriteDataOf1608Card.(III[B)Z";
			IntPtr native_bData = JNIEnv.NewArray (bData);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (zone);
				__args [1] = new JniArgumentValue (offset);
				__args [2] = new JniArgumentValue (len);
				__args [3] = new JniArgumentValue (native_bData);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bData != null) {
					JNIEnv.CopyArray (native_bData, bData);
					JNIEnv.DeleteLocalRef (native_bData);
				}
				global::System.GC.KeepAlive (bData);
			}
		}

		static Delegate cb_WriteDataOf24Card_IIarrayB;
#pragma warning disable 0169
		static Delegate GetWriteDataOf24Card_IIarrayBHandler ()
		{
			if (cb_WriteDataOf24Card_IIarrayB == null)
				cb_WriteDataOf24Card_IIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_Z) n_WriteDataOf24Card_IIarrayB);
			return cb_WriteDataOf24Card_IIarrayB;
		}

		static bool n_WriteDataOf24Card_IIarrayB (IntPtr jnienv, IntPtr native__this, int offset, int len, IntPtr native_bData)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bData = (byte[]) JNIEnv.GetArray (native_bData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.WriteDataOf24Card (offset, len, bData);
			if (bData != null)
				JNIEnv.CopyArray (bData, native_bData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='WriteDataOf24Card' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("WriteDataOf24Card", "(II[B)Z", "GetWriteDataOf24Card_IIarrayBHandler")]
		public virtual unsafe bool WriteDataOf24Card (int offset, int len, byte[] bData)
		{
			const string __id = "WriteDataOf24Card.(II[B)Z";
			IntPtr native_bData = JNIEnv.NewArray (bData);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (offset);
				__args [1] = new JniArgumentValue (len);
				__args [2] = new JniArgumentValue (native_bData);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bData != null) {
					JNIEnv.CopyArray (native_bData, bData);
					JNIEnv.DeleteLocalRef (native_bData);
				}
				global::System.GC.KeepAlive (bData);
			}
		}

		static Delegate cb_activate_arrayB;
#pragma warning disable 0169
		static Delegate GetActivate_arrayBHandler ()
		{
			if (cb_activate_arrayB == null)
				cb_activate_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Activate_arrayB);
			return cb_activate_arrayB;
		}

		static int n_Activate_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_pAtr)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pAtr = (byte[]) JNIEnv.GetArray (native_pAtr, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Activate (pAtr);
			if (pAtr != null)
				JNIEnv.CopyArray (pAtr, native_pAtr);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='activate' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("activate", "([B)I", "GetActivate_arrayBHandler")]
		public virtual unsafe int Activate (byte[] pAtr)
		{
			const string __id = "activate.([B)I";
			IntPtr native_pAtr = JNIEnv.NewArray (pAtr);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_pAtr);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pAtr != null) {
					JNIEnv.CopyArray (native_pAtr, pAtr);
					JNIEnv.DeleteLocalRef (native_pAtr);
				}
				global::System.GC.KeepAlive (pAtr);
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

		static int n_ApduTransmit_arrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_apdu, int apduLen, IntPtr native_rsp, IntPtr native_sw)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var apdu = (byte[]) JNIEnv.GetArray (native_apdu, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var rsp = (byte[]) JNIEnv.GetArray (native_rsp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var sw = (byte[]) JNIEnv.GetArray (native_sw, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ApduTransmit (apdu, apduLen, rsp, sw);
			if (apdu != null)
				JNIEnv.CopyArray (apdu, native_apdu);
			if (rsp != null)
				JNIEnv.CopyArray (rsp, native_rsp);
			if (sw != null)
				JNIEnv.CopyArray (sw, native_sw);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='apduTransmit' and count(parameter)=4 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='byte[]']]"
		[Register ("apduTransmit", "([BI[B[B)I", "GetApduTransmit_arrayBIarrayBarrayBHandler")]
		public virtual unsafe int ApduTransmit (byte[] apdu, int apduLen, byte[] rsp, byte[] sw)
		{
			const string __id = "apduTransmit.([BI[B[B)I";
			IntPtr native_apdu = JNIEnv.NewArray (apdu);
			IntPtr native_rsp = JNIEnv.NewArray (rsp);
			IntPtr native_sw = JNIEnv.NewArray (sw);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (native_apdu);
				__args [1] = new JniArgumentValue (apduLen);
				__args [2] = new JniArgumentValue (native_rsp);
				__args [3] = new JniArgumentValue (native_sw);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (apdu != null) {
					JNIEnv.CopyArray (native_apdu, apdu);
					JNIEnv.DeleteLocalRef (native_apdu);
				}
				if (rsp != null) {
					JNIEnv.CopyArray (native_rsp, rsp);
					JNIEnv.DeleteLocalRef (native_rsp);
				}
				if (sw != null) {
					JNIEnv.CopyArray (native_sw, sw);
					JNIEnv.DeleteLocalRef (native_sw);
				}
				global::System.GC.KeepAlive (apdu);
				global::System.GC.KeepAlive (rsp);
				global::System.GC.KeepAlive (sw);
			}
		}

		static Delegate cb_at88sc102_VerifyPassword_IarrayBI;
#pragma warning disable 0169
		static Delegate GetAt88sc102_VerifyPassword_IarrayBIHandler ()
		{
			if (cb_at88sc102_VerifyPassword_IarrayBI == null)
				cb_at88sc102_VerifyPassword_IarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILI_I) n_At88sc102_VerifyPassword_IarrayBI);
			return cb_at88sc102_VerifyPassword_IarrayBI;
		}

		static int n_At88sc102_VerifyPassword_IarrayBI (IntPtr jnienv, IntPtr native__this, int type, IntPtr native_data, int length)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = (byte[]) JNIEnv.GetArray (native_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.At88sc102_VerifyPassword (type, data, length);
			if (data != null)
				JNIEnv.CopyArray (data, native_data);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='at88sc102_VerifyPassword' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='int']]"
		[Register ("at88sc102_VerifyPassword", "(I[BI)I", "GetAt88sc102_VerifyPassword_IarrayBIHandler")]
		public virtual unsafe int At88sc102_VerifyPassword (int type, byte[] data, int length)
		{
			const string __id = "at88sc102_VerifyPassword.(I[BI)I";
			IntPtr native_data = JNIEnv.NewArray (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (type);
				__args [1] = new JniArgumentValue (native_data);
				__args [2] = new JniArgumentValue (length);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (data != null) {
					JNIEnv.CopyArray (native_data, data);
					JNIEnv.DeleteLocalRef (native_data);
				}
				global::System.GC.KeepAlive (data);
			}
		}

		static Delegate cb_at88sc102_read_II;
#pragma warning disable 0169
		static Delegate GetAt88sc102_read_IIHandler ()
		{
			if (cb_at88sc102_read_II == null)
				cb_at88sc102_read_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_L) n_At88sc102_read_II);
			return cb_at88sc102_read_II;
		}

		static IntPtr n_At88sc102_read_II (IntPtr jnienv, IntPtr native__this, int addr, int length)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewArray (__this.At88sc102_read (addr, length));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='at88sc102_read' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("at88sc102_read", "(II)[B", "GetAt88sc102_read_IIHandler")]
		public virtual unsafe byte[] At88sc102_read (int addr, int length)
		{
			const string __id = "at88sc102_read.(II)[B";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (addr);
				__args [1] = new JniArgumentValue (length);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return (byte[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (byte));
			} finally {
			}
		}

		static Delegate cb_at88sc102_write_IarrayBI;
#pragma warning disable 0169
		static Delegate GetAt88sc102_write_IarrayBIHandler ()
		{
			if (cb_at88sc102_write_IarrayBI == null)
				cb_at88sc102_write_IarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILI_I) n_At88sc102_write_IarrayBI);
			return cb_at88sc102_write_IarrayBI;
		}

		static int n_At88sc102_write_IarrayBI (IntPtr jnienv, IntPtr native__this, int addr, IntPtr native_data, int dataLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = (byte[]) JNIEnv.GetArray (native_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.At88sc102_write (addr, data, dataLen);
			if (data != null)
				JNIEnv.CopyArray (data, native_data);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='at88sc102_write' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='int']]"
		[Register ("at88sc102_write", "(I[BI)I", "GetAt88sc102_write_IarrayBIHandler")]
		public virtual unsafe int At88sc102_write (int addr, byte[] data, int dataLen)
		{
			const string __id = "at88sc102_write.(I[BI)I";
			IntPtr native_data = JNIEnv.NewArray (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (addr);
				__args [1] = new JniArgumentValue (native_data);
				__args [2] = new JniArgumentValue (dataLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (data != null) {
					JNIEnv.CopyArray (native_data, data);
					JNIEnv.DeleteLocalRef (native_data);
				}
				global::System.GC.KeepAlive (data);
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Close ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='close' and count(parameter)=0]"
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

		static Delegate cb_deactivate;
#pragma warning disable 0169
		static Delegate GetDeactivateHandler ()
		{
			if (cb_deactivate == null)
				cb_deactivate = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Deactivate);
			return cb_deactivate;
		}

		static int n_Deactivate (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Deactivate ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='deactivate' and count(parameter)=0]"
		[Register ("deactivate", "()I", "GetDeactivateHandler")]
		public virtual unsafe int Deactivate ()
		{
			const string __id = "deactivate.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_detect;
#pragma warning disable 0169
		static Delegate GetDetectHandler ()
		{
			if (cb_detect == null)
				cb_detect = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Detect);
			return cb_detect;
		}

		static int n_Detect (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Detect ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='detect' and count(parameter)=0]"
		[Register ("detect", "()I", "GetDetectHandler")]
		public virtual unsafe int Detect ()
		{
			const string __id = "detect.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_getEzKey_IIarrayB;
#pragma warning disable 0169
		static Delegate GetGetEzKey_IIarrayBHandler ()
		{
			if (cb_getEzKey_IIarrayB == null)
				cb_getEzKey_IIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_Z) n_GetEzKey_IIarrayB);
			return cb_getEzKey_IIarrayB;
		}

		static bool n_GetEzKey_IIarrayB (IntPtr jnienv, IntPtr native__this, int zone, int len, IntPtr native_bKey)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bKey = (byte[]) JNIEnv.GetArray (native_bKey, JniHandleOwnership.DoNotTransfer, typeof (byte));
			bool __ret = __this.GetEzKey (zone, len, bKey);
			if (bKey != null)
				JNIEnv.CopyArray (bKey, native_bKey);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='getEzKey' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
		[Register ("getEzKey", "(II[B)Z", "GetGetEzKey_IIarrayBHandler")]
		public virtual unsafe bool GetEzKey (int zone, int len, byte[] bKey)
		{
			const string __id = "getEzKey.(II[B)Z";
			IntPtr native_bKey = JNIEnv.NewArray (bKey);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (zone);
				__args [1] = new JniArgumentValue (len);
				__args [2] = new JniArgumentValue (native_bKey);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				if (bKey != null) {
					JNIEnv.CopyArray (native_bKey, bKey);
					JNIEnv.DeleteLocalRef (native_bKey);
				}
				global::System.GC.KeepAlive (bKey);
			}
		}

		static Delegate cb_getResponseEnable_B;
#pragma warning disable 0169
		static Delegate GetGetResponseEnable_BHandler ()
		{
			if (cb_getResponseEnable_B == null)
				cb_getResponseEnable_B = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPB_I) n_GetResponseEnable_B);
			return cb_getResponseEnable_B;
		}

		static int n_GetResponseEnable_B (IntPtr jnienv, IntPtr native__this, sbyte autoFlag)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.GetResponseEnable (autoFlag);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='getResponseEnable' and count(parameter)=1 and parameter[1][@type='byte']]"
		[Register ("getResponseEnable", "(B)I", "GetGetResponseEnable_BHandler")]
		public virtual unsafe int GetResponseEnable (sbyte autoFlag)
		{
			const string __id = "getResponseEnable.(B)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (autoFlag);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_open_BBB;
#pragma warning disable 0169
		static Delegate GetOpen_BBBHandler ()
		{
			if (cb_open_BBB == null)
				cb_open_BBB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPBBB_I) n_Open_BBB);
			return cb_open_BBB;
		}

		static int n_Open_BBB (IntPtr jnienv, IntPtr native__this, sbyte slot, sbyte CardType, sbyte Volt)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Open (slot, CardType, Volt);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='open' and count(parameter)=3 and parameter[1][@type='byte'] and parameter[2][@type='byte'] and parameter[3][@type='byte']]"
		[Register ("open", "(BBB)I", "GetOpen_BBBHandler")]
		public virtual unsafe int Open (sbyte slot, sbyte CardType, sbyte Volt)
		{
			const string __id = "open.(BBB)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (slot);
				__args [1] = new JniArgumentValue (CardType);
				__args [2] = new JniArgumentValue (Volt);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_request_Type_arrayB;
#pragma warning disable 0169
		static Delegate GetRequest_Type_arrayBHandler ()
		{
			if (cb_request_Type_arrayB == null)
				cb_request_Type_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Request_Type_arrayB);
			return cb_request_Type_arrayB;
		}

		static int n_Request_Type_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_type)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var type = (byte[]) JNIEnv.GetArray (native_type, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Request_Type (type);
			if (type != null)
				JNIEnv.CopyArray (type, native_type);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='request_Type' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("request_Type", "([B)I", "GetRequest_Type_arrayBHandler")]
		public virtual unsafe int Request_Type (byte[] type)
		{
			const string __id = "request_Type.([B)I";
			IntPtr native_type = JNIEnv.NewArray (type);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_type);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (type != null) {
					JNIEnv.CopyArray (native_type, type);
					JNIEnv.DeleteLocalRef (native_type);
				}
				global::System.GC.KeepAlive (type);
			}
		}

		static Delegate cb_setETU_I;
#pragma warning disable 0169
		static Delegate GetSetETU_IHandler ()
		{
			if (cb_setETU_I == null)
				cb_setETU_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_SetETU_I);
			return cb_setETU_I;
		}

		static int n_SetETU_I (IntPtr jnienv, IntPtr native__this, int etuTime)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.SetETU (etuTime);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='setETU' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("setETU", "(I)I", "GetSetETU_IHandler")]
		public virtual unsafe int SetETU (int etuTime)
		{
			const string __id = "setETU.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (etuTime);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_sle4428_password_IarrayB;
#pragma warning disable 0169
		static Delegate GetSle4428_password_IarrayBHandler ()
		{
			if (cb_sle4428_password_IarrayB == null)
				cb_sle4428_password_IarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIL_I) n_Sle4428_password_IarrayB);
			return cb_sle4428_password_IarrayB;
		}

		static int n_Sle4428_password_IarrayB (IntPtr jnienv, IntPtr native__this, int mode, IntPtr native_data)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = (byte[]) JNIEnv.GetArray (native_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4428_password (mode, data);
			if (data != null)
				JNIEnv.CopyArray (data, native_data);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4428_password' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='byte[]']]"
		[Register ("sle4428_password", "(I[B)I", "GetSle4428_password_IarrayBHandler")]
		public virtual unsafe int Sle4428_password (int mode, byte[] data)
		{
			const string __id = "sle4428_password.(I[B)I";
			IntPtr native_data = JNIEnv.NewArray (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (mode);
				__args [1] = new JniArgumentValue (native_data);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (data != null) {
					JNIEnv.CopyArray (native_data, data);
					JNIEnv.DeleteLocalRef (native_data);
				}
				global::System.GC.KeepAlive (data);
			}
		}

		static Delegate cb_sle4428_readMemory_II;
#pragma warning disable 0169
		static Delegate GetSle4428_readMemory_IIHandler ()
		{
			if (cb_sle4428_readMemory_II == null)
				cb_sle4428_readMemory_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_L) n_Sle4428_readMemory_II);
			return cb_sle4428_readMemory_II;
		}

		static IntPtr n_Sle4428_readMemory_II (IntPtr jnienv, IntPtr native__this, int addr, int length)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewArray (__this.Sle4428_readMemory (addr, length));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4428_readMemory' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("sle4428_readMemory", "(II)[B", "GetSle4428_readMemory_IIHandler")]
		public virtual unsafe byte[] Sle4428_readMemory (int addr, int length)
		{
			const string __id = "sle4428_readMemory.(II)[B";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (addr);
				__args [1] = new JniArgumentValue (length);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return (byte[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (byte));
			} finally {
			}
		}

		static Delegate cb_sle4428_reset_arrayB;
#pragma warning disable 0169
		static Delegate GetSle4428_reset_arrayBHandler ()
		{
			if (cb_sle4428_reset_arrayB == null)
				cb_sle4428_reset_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Sle4428_reset_arrayB);
			return cb_sle4428_reset_arrayB;
		}

		static int n_Sle4428_reset_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_pAtr)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pAtr = (byte[]) JNIEnv.GetArray (native_pAtr, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4428_reset (pAtr);
			if (pAtr != null)
				JNIEnv.CopyArray (pAtr, native_pAtr);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4428_reset' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("sle4428_reset", "([B)I", "GetSle4428_reset_arrayBHandler")]
		public virtual unsafe int Sle4428_reset (byte[] pAtr)
		{
			const string __id = "sle4428_reset.([B)I";
			IntPtr native_pAtr = JNIEnv.NewArray (pAtr);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_pAtr);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pAtr != null) {
					JNIEnv.CopyArray (native_pAtr, pAtr);
					JNIEnv.DeleteLocalRef (native_pAtr);
				}
				global::System.GC.KeepAlive (pAtr);
			}
		}

		static Delegate cb_sle4428_writeMemory_IarrayBI;
#pragma warning disable 0169
		static Delegate GetSle4428_writeMemory_IarrayBIHandler ()
		{
			if (cb_sle4428_writeMemory_IarrayBI == null)
				cb_sle4428_writeMemory_IarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILI_I) n_Sle4428_writeMemory_IarrayBI);
			return cb_sle4428_writeMemory_IarrayBI;
		}

		static int n_Sle4428_writeMemory_IarrayBI (IntPtr jnienv, IntPtr native__this, int addr, IntPtr native_data, int dataLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = (byte[]) JNIEnv.GetArray (native_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4428_writeMemory (addr, data, dataLen);
			if (data != null)
				JNIEnv.CopyArray (data, native_data);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4428_writeMemory' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='int']]"
		[Register ("sle4428_writeMemory", "(I[BI)I", "GetSle4428_writeMemory_IarrayBIHandler")]
		public virtual unsafe int Sle4428_writeMemory (int addr, byte[] data, int dataLen)
		{
			const string __id = "sle4428_writeMemory.(I[BI)I";
			IntPtr native_data = JNIEnv.NewArray (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (addr);
				__args [1] = new JniArgumentValue (native_data);
				__args [2] = new JniArgumentValue (dataLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (data != null) {
					JNIEnv.CopyArray (native_data, data);
					JNIEnv.DeleteLocalRef (native_data);
				}
				global::System.GC.KeepAlive (data);
			}
		}

		static Delegate cb_sle4436_authenticate_IarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetSle4436_authenticate_IarrayBarrayBHandler ()
		{
			if (cb_sle4436_authenticate_IarrayBarrayB == null)
				cb_sle4436_authenticate_IarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILL_L) n_Sle4436_authenticate_IarrayBarrayB);
			return cb_sle4436_authenticate_IarrayBarrayB;
		}

		static IntPtr n_Sle4436_authenticate_IarrayBarrayB (IntPtr jnienv, IntPtr native__this, int key, IntPtr native_clkCnt, IntPtr native_challengeData)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var clkCnt = (byte[]) JNIEnv.GetArray (native_clkCnt, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var challengeData = (byte[]) JNIEnv.GetArray (native_challengeData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			IntPtr __ret = JNIEnv.NewArray (__this.Sle4436_authenticate (key, clkCnt, challengeData));
			if (clkCnt != null)
				JNIEnv.CopyArray (clkCnt, native_clkCnt);
			if (challengeData != null)
				JNIEnv.CopyArray (challengeData, native_challengeData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_authenticate' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='byte[]']]"
		[Register ("sle4436_authenticate", "(I[B[B)[B", "GetSle4436_authenticate_IarrayBarrayBHandler")]
		public virtual unsafe byte[] Sle4436_authenticate (int key, byte[] clkCnt, byte[] challengeData)
		{
			const string __id = "sle4436_authenticate.(I[B[B)[B";
			IntPtr native_clkCnt = JNIEnv.NewArray (clkCnt);
			IntPtr native_challengeData = JNIEnv.NewArray (challengeData);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (key);
				__args [1] = new JniArgumentValue (native_clkCnt);
				__args [2] = new JniArgumentValue (native_challengeData);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return (byte[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (byte));
			} finally {
				if (clkCnt != null) {
					JNIEnv.CopyArray (native_clkCnt, clkCnt);
					JNIEnv.DeleteLocalRef (native_clkCnt);
				}
				if (challengeData != null) {
					JNIEnv.CopyArray (native_challengeData, challengeData);
					JNIEnv.DeleteLocalRef (native_challengeData);
				}
				global::System.GC.KeepAlive (clkCnt);
				global::System.GC.KeepAlive (challengeData);
			}
		}

		static Delegate cb_sle4436_decValue_I;
#pragma warning disable 0169
		static Delegate GetSle4436_decValue_IHandler ()
		{
			if (cb_sle4436_decValue_I == null)
				cb_sle4436_decValue_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_Sle4436_decValue_I);
			return cb_sle4436_decValue_I;
		}

		static int n_Sle4436_decValue_I (IntPtr jnienv, IntPtr native__this, int pValue)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Sle4436_decValue (pValue);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_decValue' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("sle4436_decValue", "(I)I", "GetSle4436_decValue_IHandler")]
		public virtual unsafe int Sle4436_decValue (int pValue)
		{
			const string __id = "sle4436_decValue.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (pValue);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_sle4436_readBit_arrayB;
#pragma warning disable 0169
		static Delegate GetSle4436_readBit_arrayBHandler ()
		{
			if (cb_sle4436_readBit_arrayB == null)
				cb_sle4436_readBit_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Sle4436_readBit_arrayB);
			return cb_sle4436_readBit_arrayB;
		}

		static int n_Sle4436_readBit_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_pData)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pData = (byte[]) JNIEnv.GetArray (native_pData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4436_readBit (pData);
			if (pData != null)
				JNIEnv.CopyArray (pData, native_pData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_readBit' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("sle4436_readBit", "([B)I", "GetSle4436_readBit_arrayBHandler")]
		public virtual unsafe int Sle4436_readBit (byte[] pData)
		{
			const string __id = "sle4436_readBit.([B)I";
			IntPtr native_pData = JNIEnv.NewArray (pData);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_pData);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pData != null) {
					JNIEnv.CopyArray (native_pData, pData);
					JNIEnv.DeleteLocalRef (native_pData);
				}
				global::System.GC.KeepAlive (pData);
			}
		}

		static Delegate cb_sle4436_readMemory_II;
#pragma warning disable 0169
		static Delegate GetSle4436_readMemory_IIHandler ()
		{
			if (cb_sle4436_readMemory_II == null)
				cb_sle4436_readMemory_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_L) n_Sle4436_readMemory_II);
			return cb_sle4436_readMemory_II;
		}

		static IntPtr n_Sle4436_readMemory_II (IntPtr jnienv, IntPtr native__this, int addr, int length)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewArray (__this.Sle4436_readMemory (addr, length));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_readMemory' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("sle4436_readMemory", "(II)[B", "GetSle4436_readMemory_IIHandler")]
		public virtual unsafe byte[] Sle4436_readMemory (int addr, int length)
		{
			const string __id = "sle4436_readMemory.(II)[B";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (addr);
				__args [1] = new JniArgumentValue (length);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return (byte[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (byte));
			} finally {
			}
		}

		static Delegate cb_sle4436_regIncrease_I;
#pragma warning disable 0169
		static Delegate GetSle4436_regIncrease_IHandler ()
		{
			if (cb_sle4436_regIncrease_I == null)
				cb_sle4436_regIncrease_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_Sle4436_regIncrease_I);
			return cb_sle4436_regIncrease_I;
		}

		static int n_Sle4436_regIncrease_I (IntPtr jnienv, IntPtr native__this, int shiftBits)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Sle4436_regIncrease (shiftBits);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_regIncrease' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("sle4436_regIncrease", "(I)I", "GetSle4436_regIncrease_IHandler")]
		public virtual unsafe int Sle4436_regIncrease (int shiftBits)
		{
			const string __id = "sle4436_regIncrease.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (shiftBits);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_sle4436_reloadByte;
#pragma warning disable 0169
		static Delegate GetSle4436_reloadByteHandler ()
		{
			if (cb_sle4436_reloadByte == null)
				cb_sle4436_reloadByte = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Sle4436_reloadByte);
			return cb_sle4436_reloadByte;
		}

		static int n_Sle4436_reloadByte (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Sle4436_reloadByte ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_reloadByte' and count(parameter)=0]"
		[Register ("sle4436_reloadByte", "()I", "GetSle4436_reloadByteHandler")]
		public virtual unsafe int Sle4436_reloadByte ()
		{
			const string __id = "sle4436_reloadByte.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_sle4436_reset_arrayB;
#pragma warning disable 0169
		static Delegate GetSle4436_reset_arrayBHandler ()
		{
			if (cb_sle4436_reset_arrayB == null)
				cb_sle4436_reset_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Sle4436_reset_arrayB);
			return cb_sle4436_reset_arrayB;
		}

		static int n_Sle4436_reset_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_pAtr)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pAtr = (byte[]) JNIEnv.GetArray (native_pAtr, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4436_reset (pAtr);
			if (pAtr != null)
				JNIEnv.CopyArray (pAtr, native_pAtr);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_reset' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("sle4436_reset", "([B)I", "GetSle4436_reset_arrayBHandler")]
		public virtual unsafe int Sle4436_reset (byte[] pAtr)
		{
			const string __id = "sle4436_reset.([B)I";
			IntPtr native_pAtr = JNIEnv.NewArray (pAtr);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_pAtr);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pAtr != null) {
					JNIEnv.CopyArray (native_pAtr, pAtr);
					JNIEnv.DeleteLocalRef (native_pAtr);
				}
				global::System.GC.KeepAlive (pAtr);
			}
		}

		static Delegate cb_sle4436_verifyPassword_arrayB;
#pragma warning disable 0169
		static Delegate GetSle4436_verifyPassword_arrayBHandler ()
		{
			if (cb_sle4436_verifyPassword_arrayB == null)
				cb_sle4436_verifyPassword_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Sle4436_verifyPassword_arrayB);
			return cb_sle4436_verifyPassword_arrayB;
		}

		static int n_Sle4436_verifyPassword_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_passwd)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var passwd = (byte[]) JNIEnv.GetArray (native_passwd, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4436_verifyPassword (passwd);
			if (passwd != null)
				JNIEnv.CopyArray (passwd, native_passwd);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_verifyPassword' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("sle4436_verifyPassword", "([B)I", "GetSle4436_verifyPassword_arrayBHandler")]
		public virtual unsafe int Sle4436_verifyPassword (byte[] passwd)
		{
			const string __id = "sle4436_verifyPassword.([B)I";
			IntPtr native_passwd = JNIEnv.NewArray (passwd);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_passwd);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (passwd != null) {
					JNIEnv.CopyArray (native_passwd, passwd);
					JNIEnv.DeleteLocalRef (native_passwd);
				}
				global::System.GC.KeepAlive (passwd);
			}
		}

		static Delegate cb_sle4436_writeBit;
#pragma warning disable 0169
		static Delegate GetSle4436_writeBitHandler ()
		{
			if (cb_sle4436_writeBit == null)
				cb_sle4436_writeBit = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Sle4436_writeBit);
			return cb_sle4436_writeBit;
		}

		static int n_Sle4436_writeBit (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Sle4436_writeBit ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_writeBit' and count(parameter)=0]"
		[Register ("sle4436_writeBit", "()I", "GetSle4436_writeBitHandler")]
		public virtual unsafe int Sle4436_writeBit ()
		{
			const string __id = "sle4436_writeBit.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_sle4436_writeCarry_IIarrayBI;
#pragma warning disable 0169
		static Delegate GetSle4436_writeCarry_IIarrayBIHandler ()
		{
			if (cb_sle4436_writeCarry_IIarrayBI == null)
				cb_sle4436_writeCarry_IIarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILI_I) n_Sle4436_writeCarry_IIarrayBI);
			return cb_sle4436_writeCarry_IIarrayBI;
		}

		static int n_Sle4436_writeCarry_IIarrayBI (IntPtr jnienv, IntPtr native__this, int mode, int addr, IntPtr native_data, int dataLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = (byte[]) JNIEnv.GetArray (native_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4436_writeCarry (mode, addr, data, dataLen);
			if (data != null)
				JNIEnv.CopyArray (data, native_data);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_writeCarry' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int']]"
		[Register ("sle4436_writeCarry", "(II[BI)I", "GetSle4436_writeCarry_IIarrayBIHandler")]
		public virtual unsafe int Sle4436_writeCarry (int mode, int addr, byte[] data, int dataLen)
		{
			const string __id = "sle4436_writeCarry.(II[BI)I";
			IntPtr native_data = JNIEnv.NewArray (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (mode);
				__args [1] = new JniArgumentValue (addr);
				__args [2] = new JniArgumentValue (native_data);
				__args [3] = new JniArgumentValue (dataLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (data != null) {
					JNIEnv.CopyArray (native_data, data);
					JNIEnv.DeleteLocalRef (native_data);
				}
				global::System.GC.KeepAlive (data);
			}
		}

		static Delegate cb_sle4436_writeMemory_IarrayBI;
#pragma warning disable 0169
		static Delegate GetSle4436_writeMemory_IarrayBIHandler ()
		{
			if (cb_sle4436_writeMemory_IarrayBI == null)
				cb_sle4436_writeMemory_IarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILI_I) n_Sle4436_writeMemory_IarrayBI);
			return cb_sle4436_writeMemory_IarrayBI;
		}

		static int n_Sle4436_writeMemory_IarrayBI (IntPtr jnienv, IntPtr native__this, int addr, IntPtr native_data, int dataLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = (byte[]) JNIEnv.GetArray (native_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4436_writeMemory (addr, data, dataLen);
			if (data != null)
				JNIEnv.CopyArray (data, native_data);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4436_writeMemory' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='int']]"
		[Register ("sle4436_writeMemory", "(I[BI)I", "GetSle4436_writeMemory_IarrayBIHandler")]
		public virtual unsafe int Sle4436_writeMemory (int addr, byte[] data, int dataLen)
		{
			const string __id = "sle4436_writeMemory.(I[BI)I";
			IntPtr native_data = JNIEnv.NewArray (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (addr);
				__args [1] = new JniArgumentValue (native_data);
				__args [2] = new JniArgumentValue (dataLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (data != null) {
					JNIEnv.CopyArray (native_data, data);
					JNIEnv.DeleteLocalRef (native_data);
				}
				global::System.GC.KeepAlive (data);
			}
		}

		static Delegate cb_sle4442_changePassword_arrayB;
#pragma warning disable 0169
		static Delegate GetSle4442_changePassword_arrayBHandler ()
		{
			if (cb_sle4442_changePassword_arrayB == null)
				cb_sle4442_changePassword_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Sle4442_changePassword_arrayB);
			return cb_sle4442_changePassword_arrayB;
		}

		static int n_Sle4442_changePassword_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_passwd)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var passwd = (byte[]) JNIEnv.GetArray (native_passwd, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4442_changePassword (passwd);
			if (passwd != null)
				JNIEnv.CopyArray (passwd, native_passwd);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4442_changePassword' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("sle4442_changePassword", "([B)I", "GetSle4442_changePassword_arrayBHandler")]
		public virtual unsafe int Sle4442_changePassword (byte[] passwd)
		{
			const string __id = "sle4442_changePassword.([B)I";
			IntPtr native_passwd = JNIEnv.NewArray (passwd);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_passwd);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (passwd != null) {
					JNIEnv.CopyArray (native_passwd, passwd);
					JNIEnv.DeleteLocalRef (native_passwd);
				}
				global::System.GC.KeepAlive (passwd);
			}
		}

		static Delegate cb_sle4442_readErrorCounter_arrayB;
#pragma warning disable 0169
		static Delegate GetSle4442_readErrorCounter_arrayBHandler ()
		{
			if (cb_sle4442_readErrorCounter_arrayB == null)
				cb_sle4442_readErrorCounter_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Sle4442_readErrorCounter_arrayB);
			return cb_sle4442_readErrorCounter_arrayB;
		}

		static int n_Sle4442_readErrorCounter_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_errorCount)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var errorCount = (byte[]) JNIEnv.GetArray (native_errorCount, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4442_readErrorCounter (errorCount);
			if (errorCount != null)
				JNIEnv.CopyArray (errorCount, native_errorCount);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4442_readErrorCounter' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("sle4442_readErrorCounter", "([B)I", "GetSle4442_readErrorCounter_arrayBHandler")]
		public virtual unsafe int Sle4442_readErrorCounter (byte[] errorCount)
		{
			const string __id = "sle4442_readErrorCounter.([B)I";
			IntPtr native_errorCount = JNIEnv.NewArray (errorCount);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_errorCount);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (errorCount != null) {
					JNIEnv.CopyArray (native_errorCount, errorCount);
					JNIEnv.DeleteLocalRef (native_errorCount);
				}
				global::System.GC.KeepAlive (errorCount);
			}
		}

		static Delegate cb_sle4442_readMainMemory_II;
#pragma warning disable 0169
		static Delegate GetSle4442_readMainMemory_IIHandler ()
		{
			if (cb_sle4442_readMainMemory_II == null)
				cb_sle4442_readMainMemory_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_L) n_Sle4442_readMainMemory_II);
			return cb_sle4442_readMainMemory_II;
		}

		static IntPtr n_Sle4442_readMainMemory_II (IntPtr jnienv, IntPtr native__this, int addr, int length)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewArray (__this.Sle4442_readMainMemory (addr, length));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4442_readMainMemory' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("sle4442_readMainMemory", "(II)[B", "GetSle4442_readMainMemory_IIHandler")]
		public virtual unsafe byte[] Sle4442_readMainMemory (int addr, int length)
		{
			const string __id = "sle4442_readMainMemory.(II)[B";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (addr);
				__args [1] = new JniArgumentValue (length);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return (byte[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (byte));
			} finally {
			}
		}

		static Delegate cb_sle4442_readProtectionMemory_II;
#pragma warning disable 0169
		static Delegate GetSle4442_readProtectionMemory_IIHandler ()
		{
			if (cb_sle4442_readProtectionMemory_II == null)
				cb_sle4442_readProtectionMemory_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_L) n_Sle4442_readProtectionMemory_II);
			return cb_sle4442_readProtectionMemory_II;
		}

		static IntPtr n_Sle4442_readProtectionMemory_II (IntPtr jnienv, IntPtr native__this, int address, int len)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewArray (__this.Sle4442_readProtectionMemory (address, len));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4442_readProtectionMemory' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("sle4442_readProtectionMemory", "(II)[B", "GetSle4442_readProtectionMemory_IIHandler")]
		public virtual unsafe byte[] Sle4442_readProtectionMemory (int address, int len)
		{
			const string __id = "sle4442_readProtectionMemory.(II)[B";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (address);
				__args [1] = new JniArgumentValue (len);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return (byte[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (byte));
			} finally {
			}
		}

		static Delegate cb_sle4442_reset_arrayB;
#pragma warning disable 0169
		static Delegate GetSle4442_reset_arrayBHandler ()
		{
			if (cb_sle4442_reset_arrayB == null)
				cb_sle4442_reset_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Sle4442_reset_arrayB);
			return cb_sle4442_reset_arrayB;
		}

		static int n_Sle4442_reset_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_pAtr)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pAtr = (byte[]) JNIEnv.GetArray (native_pAtr, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4442_reset (pAtr);
			if (pAtr != null)
				JNIEnv.CopyArray (pAtr, native_pAtr);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4442_reset' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("sle4442_reset", "([B)I", "GetSle4442_reset_arrayBHandler")]
		public virtual unsafe int Sle4442_reset (byte[] pAtr)
		{
			const string __id = "sle4442_reset.([B)I";
			IntPtr native_pAtr = JNIEnv.NewArray (pAtr);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_pAtr);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pAtr != null) {
					JNIEnv.CopyArray (native_pAtr, pAtr);
					JNIEnv.DeleteLocalRef (native_pAtr);
				}
				global::System.GC.KeepAlive (pAtr);
			}
		}

		static Delegate cb_sle4442_verifyPassword_arrayB;
#pragma warning disable 0169
		static Delegate GetSle4442_verifyPassword_arrayBHandler ()
		{
			if (cb_sle4442_verifyPassword_arrayB == null)
				cb_sle4442_verifyPassword_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_Sle4442_verifyPassword_arrayB);
			return cb_sle4442_verifyPassword_arrayB;
		}

		static int n_Sle4442_verifyPassword_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_passwd)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var passwd = (byte[]) JNIEnv.GetArray (native_passwd, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4442_verifyPassword (passwd);
			if (passwd != null)
				JNIEnv.CopyArray (passwd, native_passwd);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4442_verifyPassword' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("sle4442_verifyPassword", "([B)I", "GetSle4442_verifyPassword_arrayBHandler")]
		public virtual unsafe int Sle4442_verifyPassword (byte[] passwd)
		{
			const string __id = "sle4442_verifyPassword.([B)I";
			IntPtr native_passwd = JNIEnv.NewArray (passwd);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_passwd);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (passwd != null) {
					JNIEnv.CopyArray (native_passwd, passwd);
					JNIEnv.DeleteLocalRef (native_passwd);
				}
				global::System.GC.KeepAlive (passwd);
			}
		}

		static Delegate cb_sle4442_writeMainMemory_IarrayBI;
#pragma warning disable 0169
		static Delegate GetSle4442_writeMainMemory_IarrayBIHandler ()
		{
			if (cb_sle4442_writeMainMemory_IarrayBI == null)
				cb_sle4442_writeMainMemory_IarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILI_I) n_Sle4442_writeMainMemory_IarrayBI);
			return cb_sle4442_writeMainMemory_IarrayBI;
		}

		static int n_Sle4442_writeMainMemory_IarrayBI (IntPtr jnienv, IntPtr native__this, int addr, IntPtr native_data, int dataLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = (byte[]) JNIEnv.GetArray (native_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4442_writeMainMemory (addr, data, dataLen);
			if (data != null)
				JNIEnv.CopyArray (data, native_data);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4442_writeMainMemory' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='int']]"
		[Register ("sle4442_writeMainMemory", "(I[BI)I", "GetSle4442_writeMainMemory_IarrayBIHandler")]
		public virtual unsafe int Sle4442_writeMainMemory (int addr, byte[] data, int dataLen)
		{
			const string __id = "sle4442_writeMainMemory.(I[BI)I";
			IntPtr native_data = JNIEnv.NewArray (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (addr);
				__args [1] = new JniArgumentValue (native_data);
				__args [2] = new JniArgumentValue (dataLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (data != null) {
					JNIEnv.CopyArray (native_data, data);
					JNIEnv.DeleteLocalRef (native_data);
				}
				global::System.GC.KeepAlive (data);
			}
		}

		static Delegate cb_sle4442_writeProtectionMemory_IarrayBI;
#pragma warning disable 0169
		static Delegate GetSle4442_writeProtectionMemory_IarrayBIHandler ()
		{
			if (cb_sle4442_writeProtectionMemory_IarrayBI == null)
				cb_sle4442_writeProtectionMemory_IarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILI_I) n_Sle4442_writeProtectionMemory_IarrayBI);
			return cb_sle4442_writeProtectionMemory_IarrayBI;
		}

		static int n_Sle4442_writeProtectionMemory_IarrayBI (IntPtr jnienv, IntPtr native__this, int addr, IntPtr native_data, int dataLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.IccManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = (byte[]) JNIEnv.GetArray (native_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.Sle4442_writeProtectionMemory (addr, data, dataLen);
			if (data != null)
				JNIEnv.CopyArray (data, native_data);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='IccManager']/method[@name='sle4442_writeProtectionMemory' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='int']]"
		[Register ("sle4442_writeProtectionMemory", "(I[BI)I", "GetSle4442_writeProtectionMemory_IarrayBIHandler")]
		public virtual unsafe int Sle4442_writeProtectionMemory (int addr, byte[] data, int dataLen)
		{
			const string __id = "sle4442_writeProtectionMemory.(I[BI)I";
			IntPtr native_data = JNIEnv.NewArray (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (addr);
				__args [1] = new JniArgumentValue (native_data);
				__args [2] = new JniArgumentValue (dataLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (data != null) {
					JNIEnv.CopyArray (native_data, data);
					JNIEnv.DeleteLocalRef (native_data);
				}
				global::System.GC.KeepAlive (data);
			}
		}

	}
}
