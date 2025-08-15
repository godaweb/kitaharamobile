using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='MagManager']"
	[global::Android.Runtime.Register ("android/device/MagManager", DoNotGenerateAcw=true)]
	public partial class MagManager : global::Java.Lang.Object {
		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/MagManager", typeof (MagManager));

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

		protected MagManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='MagManager']/constructor[@name='MagManager' and count(parameter)=0]"
		[Register (".ctor", "()V", "")]
		public unsafe MagManager () : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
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

		static Delegate cb_checkCard;
#pragma warning disable 0169
		static Delegate GetCheckCardHandler ()
		{
			if (cb_checkCard == null)
				cb_checkCard = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_CheckCard);
			return cb_checkCard;
		}

		static int n_CheckCard (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MagManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.CheckCard ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MagManager']/method[@name='checkCard' and count(parameter)=0]"
		[Register ("checkCard", "()I", "GetCheckCardHandler")]
		public virtual unsafe int CheckCard ()
		{
			const string __id = "checkCard.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MagManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Close ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MagManager']/method[@name='close' and count(parameter)=0]"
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

		static Delegate cb_getAllStripInfo_arrayB;
#pragma warning disable 0169
		static Delegate GetGetAllStripInfo_arrayBHandler ()
		{
			if (cb_getAllStripInfo_arrayB == null)
				cb_getAllStripInfo_arrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_GetAllStripInfo_arrayB);
			return cb_getAllStripInfo_arrayB;
		}

		static int n_GetAllStripInfo_arrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_info)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MagManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var info = (byte[]) JNIEnv.GetArray (native_info, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.GetAllStripInfo (info);
			if (info != null)
				JNIEnv.CopyArray (info, native_info);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MagManager']/method[@name='getAllStripInfo' and count(parameter)=1 and parameter[1][@type='byte[]']]"
		[Register ("getAllStripInfo", "([B)I", "GetGetAllStripInfo_arrayBHandler")]
		public virtual unsafe int GetAllStripInfo (byte[] info)
		{
			const string __id = "getAllStripInfo.([B)I";
			IntPtr native_info = JNIEnv.NewArray (info);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_info);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (info != null) {
					JNIEnv.CopyArray (native_info, info);
					JNIEnv.DeleteLocalRef (native_info);
				}
				global::System.GC.KeepAlive (info);
			}
		}

		static Delegate cb_getEncryptStripInfo_IIarrayBarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetGetEncryptStripInfo_IIarrayBarrayBarrayBHandler ()
		{
			if (cb_getEncryptStripInfo_IIarrayBarrayBarrayB == null)
				cb_getEncryptStripInfo_IIarrayBarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILLL_I) n_GetEncryptStripInfo_IIarrayBarrayBarrayB);
			return cb_getEncryptStripInfo_IIarrayBarrayBarrayB;
		}

		static int n_GetEncryptStripInfo_IIarrayBarrayBarrayB (IntPtr jnienv, IntPtr native__this, int AlgMode, int keyIndex, IntPtr native_info, IntPtr native_cardNo, IntPtr native_KSN)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MagManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var info = (byte[]) JNIEnv.GetArray (native_info, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var cardNo = (byte[]) JNIEnv.GetArray (native_cardNo, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var KSN = (byte[]) JNIEnv.GetArray (native_KSN, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.GetEncryptStripInfo (AlgMode, keyIndex, info, cardNo, KSN);
			if (info != null)
				JNIEnv.CopyArray (info, native_info);
			if (cardNo != null)
				JNIEnv.CopyArray (cardNo, native_cardNo);
			if (KSN != null)
				JNIEnv.CopyArray (KSN, native_KSN);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MagManager']/method[@name='getEncryptStripInfo' and count(parameter)=5 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='byte[]'] and parameter[5][@type='byte[]']]"
		[Register ("getEncryptStripInfo", "(II[B[B[B)I", "GetGetEncryptStripInfo_IIarrayBarrayBarrayBHandler")]
		public virtual unsafe int GetEncryptStripInfo (int AlgMode, int keyIndex, byte[] info, byte[] cardNo, byte[] KSN)
		{
			const string __id = "getEncryptStripInfo.(II[B[B[B)I";
			IntPtr native_info = JNIEnv.NewArray (info);
			IntPtr native_cardNo = JNIEnv.NewArray (cardNo);
			IntPtr native_KSN = JNIEnv.NewArray (KSN);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (AlgMode);
				__args [1] = new JniArgumentValue (keyIndex);
				__args [2] = new JniArgumentValue (native_info);
				__args [3] = new JniArgumentValue (native_cardNo);
				__args [4] = new JniArgumentValue (native_KSN);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (info != null) {
					JNIEnv.CopyArray (native_info, info);
					JNIEnv.DeleteLocalRef (native_info);
				}
				if (cardNo != null) {
					JNIEnv.CopyArray (native_cardNo, cardNo);
					JNIEnv.DeleteLocalRef (native_cardNo);
				}
				if (KSN != null) {
					JNIEnv.CopyArray (native_KSN, KSN);
					JNIEnv.DeleteLocalRef (native_KSN);
				}
				global::System.GC.KeepAlive (info);
				global::System.GC.KeepAlive (cardNo);
				global::System.GC.KeepAlive (KSN);
			}
		}

		static Delegate cb_getEncryptStripInfo_IIIarrayBarrayBarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetGetEncryptStripInfo_IIIarrayBarrayBarrayBarrayBHandler ()
		{
			if (cb_getEncryptStripInfo_IIIarrayBarrayBarrayBarrayB == null)
				cb_getEncryptStripInfo_IIIarrayBarrayBarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILLLL_I) n_GetEncryptStripInfo_IIIarrayBarrayBarrayBarrayB);
			return cb_getEncryptStripInfo_IIIarrayBarrayBarrayBarrayB;
		}

		static int n_GetEncryptStripInfo_IIIarrayBarrayBarrayBarrayB (IntPtr jnienv, IntPtr native__this, int AlgMode, int keyIndex, int mode, IntPtr native_info, IntPtr native_cardNo, IntPtr native_KSN, IntPtr native_chipTag)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MagManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var info = (byte[]) JNIEnv.GetArray (native_info, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var cardNo = (byte[]) JNIEnv.GetArray (native_cardNo, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var KSN = (byte[]) JNIEnv.GetArray (native_KSN, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var chipTag = (byte[]) JNIEnv.GetArray (native_chipTag, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.GetEncryptStripInfo (AlgMode, keyIndex, mode, info, cardNo, KSN, chipTag);
			if (info != null)
				JNIEnv.CopyArray (info, native_info);
			if (cardNo != null)
				JNIEnv.CopyArray (cardNo, native_cardNo);
			if (KSN != null)
				JNIEnv.CopyArray (KSN, native_KSN);
			if (chipTag != null)
				JNIEnv.CopyArray (chipTag, native_chipTag);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MagManager']/method[@name='getEncryptStripInfo' and count(parameter)=7 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='byte[]'] and parameter[6][@type='byte[]'] and parameter[7][@type='byte[]']]"
		[Register ("getEncryptStripInfo", "(III[B[B[B[B)I", "GetGetEncryptStripInfo_IIIarrayBarrayBarrayBarrayBHandler")]
		public virtual unsafe int GetEncryptStripInfo (int AlgMode, int keyIndex, int mode, byte[] info, byte[] cardNo, byte[] KSN, byte[] chipTag)
		{
			const string __id = "getEncryptStripInfo.(III[B[B[B[B)I";
			IntPtr native_info = JNIEnv.NewArray (info);
			IntPtr native_cardNo = JNIEnv.NewArray (cardNo);
			IntPtr native_KSN = JNIEnv.NewArray (KSN);
			IntPtr native_chipTag = JNIEnv.NewArray (chipTag);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [7];
				__args [0] = new JniArgumentValue (AlgMode);
				__args [1] = new JniArgumentValue (keyIndex);
				__args [2] = new JniArgumentValue (mode);
				__args [3] = new JniArgumentValue (native_info);
				__args [4] = new JniArgumentValue (native_cardNo);
				__args [5] = new JniArgumentValue (native_KSN);
				__args [6] = new JniArgumentValue (native_chipTag);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (info != null) {
					JNIEnv.CopyArray (native_info, info);
					JNIEnv.DeleteLocalRef (native_info);
				}
				if (cardNo != null) {
					JNIEnv.CopyArray (native_cardNo, cardNo);
					JNIEnv.DeleteLocalRef (native_cardNo);
				}
				if (KSN != null) {
					JNIEnv.CopyArray (native_KSN, KSN);
					JNIEnv.DeleteLocalRef (native_KSN);
				}
				if (chipTag != null) {
					JNIEnv.CopyArray (native_chipTag, chipTag);
					JNIEnv.DeleteLocalRef (native_chipTag);
				}
				global::System.GC.KeepAlive (info);
				global::System.GC.KeepAlive (cardNo);
				global::System.GC.KeepAlive (KSN);
				global::System.GC.KeepAlive (chipTag);
			}
		}

		static Delegate cb_getSingleStripInfo_IarrayB;
#pragma warning disable 0169
		static Delegate GetGetSingleStripInfo_IarrayBHandler ()
		{
			if (cb_getSingleStripInfo_IarrayB == null)
				cb_getSingleStripInfo_IarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIL_I) n_GetSingleStripInfo_IarrayB);
			return cb_getSingleStripInfo_IarrayB;
		}

		static int n_GetSingleStripInfo_IarrayB (IntPtr jnienv, IntPtr native__this, int strip, IntPtr native_info)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MagManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var info = (byte[]) JNIEnv.GetArray (native_info, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.GetSingleStripInfo (strip, info);
			if (info != null)
				JNIEnv.CopyArray (info, native_info);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MagManager']/method[@name='getSingleStripInfo' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='byte[]']]"
		[Register ("getSingleStripInfo", "(I[B)I", "GetGetSingleStripInfo_IarrayBHandler")]
		public virtual unsafe int GetSingleStripInfo (int strip, byte[] info)
		{
			const string __id = "getSingleStripInfo.(I[B)I";
			IntPtr native_info = JNIEnv.NewArray (info);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (strip);
				__args [1] = new JniArgumentValue (native_info);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (info != null) {
					JNIEnv.CopyArray (native_info, info);
					JNIEnv.DeleteLocalRef (native_info);
				}
				global::System.GC.KeepAlive (info);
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MagManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Open ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MagManager']/method[@name='open' and count(parameter)=0]"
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

		static Delegate cb_open_I;
#pragma warning disable 0169
		static Delegate GetOpen_IHandler ()
		{
			if (cb_open_I == null)
				cb_open_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_L) n_Open_I);
			return cb_open_I;
		}

		static IntPtr n_Open_I (IntPtr jnienv, IntPtr native__this, int onoff)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MagManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.ToLocalJniHandle (__this.Open (onoff));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MagManager']/method[@name='open' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("open", "(I)Ljava/io/FileDescriptor;", "GetOpen_IHandler")]
		public virtual unsafe global::Java.IO.FileDescriptor Open (int onoff)
		{
			const string __id = "open.(I)Ljava/io/FileDescriptor;";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (onoff);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return global::Java.Lang.Object.GetObject<global::Java.IO.FileDescriptor> (__rm.Handle, JniHandleOwnership.TransferLocalRef);
			} finally {
			}
		}

	}
}
