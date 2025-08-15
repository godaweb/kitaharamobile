using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']"
	[global::Android.Runtime.Register ("android/device/MaxqManager", DoNotGenerateAcw=true)]
	public partial class MaxqManager : global::Java.Lang.Object {
		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ALGORITHM_CBC']"
		[Register ("ALGORITHM_CBC")]
		public const int AlgorithmCbc = (int) 2;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ALGORITHM_ECB']"
		[Register ("ALGORITHM_ECB")]
		public const int AlgorithmEcb = (int) 1;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ECRC16_DATA']"
		[Register ("ECRC16_DATA")]
		public const int Ecrc16Data = (int) 6;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EENCRYPTKEYS_NOTDOWLOAD']"
		[Register ("EENCRYPTKEYS_NOTDOWLOAD")]
		public const int EencryptkeysNotdowload = (int) 26;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EHEAD_CMD']"
		[Register ("EHEAD_CMD")]
		public const int EheadCmd = (int) 5;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EKEYSNO_NOTFOUND']"
		[Register ("EKEYSNO_NOTFOUND")]
		public const int EkeysnoNotfound = (int) 20;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EKEYSNO_OVERRANGE']"
		[Register ("EKEYSNO_OVERRANGE")]
		public const int EkeysnoOverrange = (int) 21;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EKEYS_DOWNLOAD']"
		[Register ("EKEYS_DOWNLOAD")]
		public const int EkeysDownload = (int) 22;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EKEYS_EXISTS']"
		[Register ("EKEYS_EXISTS")]
		public const int EkeysExists = (int) 25;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EKEYS_NOTDOWNLOAD']"
		[Register ("EKEYS_NOTDOWNLOAD")]
		public const int EkeysNotdownload = (int) 23;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EKEYS_OUTOFSPACE']"
		[Register ("EKEYS_OUTOFSPACE")]
		public const int EkeysOutofspace = (int) 24;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EKEYS_RDORINIT']"
		[Register ("EKEYS_RDORINIT")]
		public const int EkeysRdorinit = (int) 18;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ELENGTH_CMD']"
		[Register ("ELENGTH_CMD")]
		public const int ElengthCmd = (int) 2;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EMSG_FORMAT']"
		[Register ("EMSG_FORMAT")]
		public const int EmsgFormat = (int) 9;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EMSG_MAC']"
		[Register ("EMSG_MAC")]
		public const int EmsgMac = (int) 7;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ENOTSUP_ALGORITHM']"
		[Register ("ENOTSUP_ALGORITHM")]
		public const int EnotsupAlgorithm = (int) 12;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ENOTSUP_CMD']"
		[Register ("ENOTSUP_CMD")]
		public const int EnotsupCmd = (int) 1;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ENOTSUP_FORMAT']"
		[Register ("ENOTSUP_FORMAT")]
		public const int EnotsupFormat = (int) 13;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ENOTSUP_KEYSLENGTH']"
		[Register ("ENOTSUP_KEYSLENGTH")]
		public const int EnotsupKeyslength = (int) 28;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ENOTSUP_MODE']"
		[Register ("ENOTSUP_MODE")]
		public const int EnotsupMode = (int) 14;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ENOTSUP_PINBLOCK_FORMAT']"
		[Register ("ENOTSUP_PINBLOCK_FORMAT")]
		public const int EnotsupPinblockFormat = (int) 40;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ENOTSUP_SEPUSE']"
		[Register ("ENOTSUP_SEPUSE")]
		public const int EnotsupSepuse = (int) 27;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EPINBLOCK_CHAR']"
		[Register ("EPINBLOCK_CHAR")]
		public const int EpinblockChar = (int) 45;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ERESERVED_0X1D']"
		[Register ("ERESERVED_0X1D")]
		public const int Ereserved0x1d = (int) 29;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ESEPARATORLEN_CMD']"
		[Register ("ESEPARATORLEN_CMD")]
		public const int EseparatorlenCmd = (int) 4;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='ESEPARATOR_CMD']"
		[Register ("ESEPARATOR_CMD")]
		public const int EseparatorCmd = (int) 3;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EUSERNAME_LENGTH']"
		[Register ("EUSERNAME_LENGTH")]
		public const int EusernameLength = (int) 41;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EUSERNAME_VALUE']"
		[Register ("EUSERNAME_VALUE")]
		public const int EusernameValue = (int) 42;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EUSER_PINBLOCK_LENGTH']"
		[Register ("EUSER_PINBLOCK_LENGTH")]
		public const int EuserPinblockLength = (int) 43;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='EUSER_PINBLOCK_VALUE']"
		[Register ("EUSER_PINBLOCK_VALUE")]
		public const int EuserPinblockValue = (int) 44;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/field[@name='S_OK']"
		[Register ("S_OK")]
		public const int SOk = (int) 0;

		// Metadata.xml XPath interface reference: path="/api/package[@name='android.device']/interface[@name='MaxqManager.PedInputListener']"
		[Register ("android/device/MaxqManager$PedInputListener", "", "Android.Device.MaxqManager/IPedInputListenerInvoker")]
		public partial interface IPedInputListener : IJavaObject, IJavaPeerable {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/interface[@name='MaxqManager.PedInputListener']/method[@name='onChanged' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
			[Register ("onChanged", "(II[B)V", "GetOnChanged_IIarrayBHandler:Android.Device.MaxqManager/IPedInputListenerInvoker, ULibrary")]
			void OnChanged (int p0, int p1, byte[] p2);

		}

		[global::Android.Runtime.Register ("android/device/MaxqManager$PedInputListener", DoNotGenerateAcw=true)]
		internal partial class IPedInputListenerInvoker : global::Java.Lang.Object, IPedInputListener {
			static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/MaxqManager$PedInputListener", typeof (IPedInputListenerInvoker));

			static IntPtr java_class_ref {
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
				get { return class_ref; }
			}

			[global::System.Diagnostics.DebuggerBrowsable (global::System.Diagnostics.DebuggerBrowsableState.Never)]
			[global::System.ComponentModel.EditorBrowsable (global::System.ComponentModel.EditorBrowsableState.Never)]
			protected override global::System.Type ThresholdType {
				get { return _members.ManagedPeerType; }
			}

			IntPtr class_ref;

			public static IPedInputListener GetObject (IntPtr handle, JniHandleOwnership transfer)
			{
				return global::Java.Lang.Object.GetObject<IPedInputListener> (handle, transfer);
			}

			static IntPtr Validate (IntPtr handle)
			{
				if (!JNIEnv.IsInstanceOf (handle, java_class_ref))
					throw new InvalidCastException ($"Unable to convert instance of type '{JNIEnv.GetClassNameFromInstance (handle)}' to type 'android.device.MaxqManager.PedInputListener'.");
				return handle;
			}

			protected override void Dispose (bool disposing)
			{
				if (this.class_ref != IntPtr.Zero)
					JNIEnv.DeleteGlobalRef (this.class_ref);
				this.class_ref = IntPtr.Zero;
				base.Dispose (disposing);
			}

			public IPedInputListenerInvoker (IntPtr handle, JniHandleOwnership transfer) : base (Validate (handle), transfer)
			{
				IntPtr local_ref = JNIEnv.GetObjectClass (((global::Java.Lang.Object) this).Handle);
				this.class_ref = JNIEnv.NewGlobalRef (local_ref);
				JNIEnv.DeleteLocalRef (local_ref);
			}

			static Delegate cb_onChanged_IIarrayB;
#pragma warning disable 0169
			static Delegate GetOnChanged_IIarrayBHandler ()
			{
				if (cb_onChanged_IIarrayB == null)
					cb_onChanged_IIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_V) n_OnChanged_IIarrayB);
				return cb_onChanged_IIarrayB;
			}

			static void n_OnChanged_IIarrayB (IntPtr jnienv, IntPtr native__this, int p0, int p1, IntPtr native_p2)
			{
				var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager.IPedInputListener> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
				var p2 = (byte[]) JNIEnv.GetArray (native_p2, JniHandleOwnership.DoNotTransfer, typeof (byte));
				__this.OnChanged (p0, p1, p2);
				if (p2 != null)
					JNIEnv.CopyArray (p2, native_p2);
			}
#pragma warning restore 0169

			IntPtr id_onChanged_IIarrayB;
			public unsafe void OnChanged (int p0, int p1, byte[] p2)
			{
				if (id_onChanged_IIarrayB == IntPtr.Zero)
					id_onChanged_IIarrayB = JNIEnv.GetMethodID (class_ref, "onChanged", "(II[B)V");
				IntPtr native_p2 = JNIEnv.NewArray (p2);
				JValue* __args = stackalloc JValue [3];
				__args [0] = new JValue (p0);
				__args [1] = new JValue (p1);
				__args [2] = new JValue (native_p2);
				JNIEnv.CallVoidMethod (((global::Java.Lang.Object) this).Handle, id_onChanged_IIarrayB, __args);
				if (p2 != null) {
					JNIEnv.CopyArray (native_p2, p2);
					JNIEnv.DeleteLocalRef (native_p2);
				}
			}

		}

		// event args for android.device.MaxqManager.PedInputListener.onChanged
		public partial class PedInputEventArgs : global::System.EventArgs {
			public PedInputEventArgs (int p0, int p1, byte[] p2)
			{
				this.p0 = p0;
				this.p1 = p1;
				this.p2 = p2;
			}

			int p0;

			public int P0 {
				get { return p0; }
			}

			int p1;

			public int P1 {
				get { return p1; }
			}

			byte[] p2;

			public byte[] P2 {
				get { return p2; }
			}

		}

		[global::Android.Runtime.Register ("mono/android/device/MaxqManager_PedInputListenerImplementor")]
		internal sealed partial class IPedInputListenerImplementor : global::Java.Lang.Object, IPedInputListener {

			object sender;

			public IPedInputListenerImplementor (object sender) : base (global::Android.Runtime.JNIEnv.StartCreateInstance ("mono/android/device/MaxqManager_PedInputListenerImplementor", "()V"), JniHandleOwnership.TransferLocalRef)
			{
				global::Android.Runtime.JNIEnv.FinishCreateInstance (((global::Java.Lang.Object) this).Handle, "()V");
				this.sender = sender;
			}

			#pragma warning disable 0649
			public EventHandler<PedInputEventArgs> Handler;
			#pragma warning restore 0649

			public void OnChanged (int p0, int p1, byte[] p2)
			{
				var __h = Handler;
				if (__h != null)
					__h (sender, new PedInputEventArgs (p0, p1, p2));
			}

			internal static bool __IsEmpty (IPedInputListenerImplementor value)
			{
				return value.Handler == null;
			}

		}

		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/MaxqManager", typeof (MaxqManager));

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

		protected MaxqManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/constructor[@name='MaxqManager' and count(parameter)=0]"
		[Register (".ctor", "()V", "")]
		public unsafe MaxqManager () : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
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

		static Delegate cb_addPedInputListener_Landroid_device_MaxqManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetAddPedInputListener_Landroid_device_MaxqManager_PedInputListener_Handler ()
		{
			if (cb_addPedInputListener_Landroid_device_MaxqManager_PedInputListener_ == null)
				cb_addPedInputListener_Landroid_device_MaxqManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_AddPedInputListener_Landroid_device_MaxqManager_PedInputListener_);
			return cb_addPedInputListener_Landroid_device_MaxqManager_PedInputListener_;
		}

		static void n_AddPedInputListener_Landroid_device_MaxqManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.MaxqManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			__this.AddPedInputListener (listener);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='addPedInputListener' and count(parameter)=1 and parameter[1][@type='android.device.MaxqManager.PedInputListener']]"
		[Register ("addPedInputListener", "(Landroid/device/MaxqManager$PedInputListener;)V", "GetAddPedInputListener_Landroid_device_MaxqManager_PedInputListener_Handler")]
		public virtual unsafe void AddPedInputListener (global::Android.Device.MaxqManager.IPedInputListener listener)
		{
			const string __id = "addPedInputListener.(Landroid/device/MaxqManager$PedInputListener;)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue ((listener == null) ? IntPtr.Zero : ((global::Java.Lang.Object) listener).Handle);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				global::System.GC.KeepAlive (listener);
			}
		}

		static Delegate cb_calculateMAC_IIarrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetCalculateMAC_IIarrayBIarrayBarrayBHandler ()
		{
			if (cb_calculateMAC_IIarrayBIarrayBarrayB == null)
				cb_calculateMAC_IIarrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILILL_I) n_CalculateMAC_IIarrayBIarrayBarrayB);
			return cb_calculateMAC_IIarrayBIarrayBarrayB;
		}

		static int n_CalculateMAC_IIarrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, IntPtr native_EncryptData, int EncryptDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var EncryptData = (byte[]) JNIEnv.GetArray (native_EncryptData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.CalculateMAC (KeyUsage, KeyNo, EncryptData, EncryptDataLen, ResponseData, ResLen);
			if (EncryptData != null)
				JNIEnv.CopyArray (EncryptData, native_EncryptData);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='calculateMAC' and count(parameter)=6 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='byte[]'] and parameter[6][@type='byte[]']]"
		[Register ("calculateMAC", "(II[BI[B[B)I", "GetCalculateMAC_IIarrayBIarrayBarrayBHandler")]
		public virtual unsafe int CalculateMAC (int KeyUsage, int KeyNo, byte[] EncryptData, int EncryptDataLen, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "calculateMAC.(II[BI[B[B)I";
			IntPtr native_EncryptData = JNIEnv.NewArray (EncryptData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [6];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (KeyNo);
				__args [2] = new JniArgumentValue (native_EncryptData);
				__args [3] = new JniArgumentValue (EncryptDataLen);
				__args [4] = new JniArgumentValue (native_ResponseData);
				__args [5] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (EncryptData != null) {
					JNIEnv.CopyArray (native_EncryptData, EncryptData);
					JNIEnv.DeleteLocalRef (native_EncryptData);
				}
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (EncryptData);
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_clearKey_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetClearKey_arrayBarrayBHandler ()
		{
			if (cb_clearKey_arrayBarrayB == null)
				cb_clearKey_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_ClearKey_arrayBarrayB);
			return cb_clearKey_arrayBarrayB;
		}

		static int n_ClearKey_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ClearKey (ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='clearKey' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("clearKey", "([B[B)I", "GetClearKey_arrayBarrayBHandler")]
		public virtual unsafe int ClearKey (byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "clearKey.([B[B)I";
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_ResponseData);
				__args [1] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Close ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='close' and count(parameter)=0]"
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

		static Delegate cb_decryptData_IIIarrayBIIarrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetDecryptData_IIIarrayBIIarrayBIarrayBarrayBHandler ()
		{
			if (cb_decryptData_IIIarrayBIIarrayBIarrayBarrayB == null)
				cb_decryptData_IIIarrayBIIarrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILIILILL_I) n_DecryptData_IIIarrayBIIarrayBIarrayBarrayB);
			return cb_decryptData_IIIarrayBIIarrayBIarrayBarrayB;
		}

		static int n_DecryptData_IIIarrayBIIarrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, int Algorithm, IntPtr native_StartValue, int StartValueLen, int PaddingChar, IntPtr native_DecryptData, int DecryptDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var StartValue = (byte[]) JNIEnv.GetArray (native_StartValue, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var DecryptData = (byte[]) JNIEnv.GetArray (native_DecryptData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.DecryptData (KeyUsage, KeyNo, Algorithm, StartValue, StartValueLen, PaddingChar, DecryptData, DecryptDataLen, ResponseData, ResLen);
			if (StartValue != null)
				JNIEnv.CopyArray (StartValue, native_StartValue);
			if (DecryptData != null)
				JNIEnv.CopyArray (DecryptData, native_DecryptData);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='decryptData' and count(parameter)=10 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='int'] and parameter[7][@type='byte[]'] and parameter[8][@type='int'] and parameter[9][@type='byte[]'] and parameter[10][@type='byte[]']]"
		[Register ("decryptData", "(III[BII[BI[B[B)I", "GetDecryptData_IIIarrayBIIarrayBIarrayBarrayBHandler")]
		public virtual unsafe int DecryptData (int KeyUsage, int KeyNo, int Algorithm, byte[] StartValue, int StartValueLen, int PaddingChar, byte[] DecryptData, int DecryptDataLen, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "decryptData.(III[BII[BI[B[B)I";
			IntPtr native_StartValue = JNIEnv.NewArray (StartValue);
			IntPtr native_DecryptData = JNIEnv.NewArray (DecryptData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [10];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (KeyNo);
				__args [2] = new JniArgumentValue (Algorithm);
				__args [3] = new JniArgumentValue (native_StartValue);
				__args [4] = new JniArgumentValue (StartValueLen);
				__args [5] = new JniArgumentValue (PaddingChar);
				__args [6] = new JniArgumentValue (native_DecryptData);
				__args [7] = new JniArgumentValue (DecryptDataLen);
				__args [8] = new JniArgumentValue (native_ResponseData);
				__args [9] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (StartValue != null) {
					JNIEnv.CopyArray (native_StartValue, StartValue);
					JNIEnv.DeleteLocalRef (native_StartValue);
				}
				if (DecryptData != null) {
					JNIEnv.CopyArray (native_DecryptData, DecryptData);
					JNIEnv.DeleteLocalRef (native_DecryptData);
				}
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (StartValue);
				global::System.GC.KeepAlive (DecryptData);
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_deleteKey_IIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetDeleteKey_IIarrayBarrayBHandler ()
		{
			if (cb_deleteKey_IIarrayBarrayB == null)
				cb_deleteKey_IIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILL_I) n_DeleteKey_IIarrayBarrayB);
			return cb_deleteKey_IIarrayBarrayB;
		}

		static int n_DeleteKey_IIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.DeleteKey (KeyUsage, KeyNo, ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='deleteKey' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='byte[]']]"
		[Register ("deleteKey", "(II[B[B)I", "GetDeleteKey_IIarrayBarrayBHandler")]
		public virtual unsafe int DeleteKey (int KeyUsage, int KeyNo, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "deleteKey.(II[B[B)I";
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (KeyNo);
				__args [2] = new JniArgumentValue (native_ResponseData);
				__args [3] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_downloadKey_IIIarrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetDownloadKey_IIIarrayBIarrayBarrayBHandler ()
		{
			if (cb_downloadKey_IIIarrayBIarrayBarrayB == null)
				cb_downloadKey_IIIarrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILILL_I) n_DownloadKey_IIIarrayBIarrayBarrayB);
			return cb_downloadKey_IIIarrayBIarrayBarrayB;
		}

		static int n_DownloadKey_IIIarrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, int ParentKeyNo, IntPtr native_KeyData, int KeyDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var KeyData = (byte[]) JNIEnv.GetArray (native_KeyData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.DownloadKey (KeyUsage, KeyNo, ParentKeyNo, KeyData, KeyDataLen, ResponseData, ResLen);
			if (KeyData != null)
				JNIEnv.CopyArray (KeyData, native_KeyData);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='downloadKey' and count(parameter)=7 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='byte[]'] and parameter[7][@type='byte[]']]"
		[Register ("downloadKey", "(III[BI[B[B)I", "GetDownloadKey_IIIarrayBIarrayBarrayBHandler")]
		public virtual unsafe int DownloadKey (int KeyUsage, int KeyNo, int ParentKeyNo, byte[] KeyData, int KeyDataLen, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "downloadKey.(III[BI[B[B)I";
			IntPtr native_KeyData = JNIEnv.NewArray (KeyData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [7];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (KeyNo);
				__args [2] = new JniArgumentValue (ParentKeyNo);
				__args [3] = new JniArgumentValue (native_KeyData);
				__args [4] = new JniArgumentValue (KeyDataLen);
				__args [5] = new JniArgumentValue (native_ResponseData);
				__args [6] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (KeyData != null) {
					JNIEnv.CopyArray (native_KeyData, KeyData);
					JNIEnv.DeleteLocalRef (native_KeyData);
				}
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (KeyData);
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_enableSuspend_IarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetEnableSuspend_IarrayBarrayBHandler ()
		{
			if (cb_enableSuspend_IarrayBarrayB == null)
				cb_enableSuspend_IarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILL_I) n_EnableSuspend_IarrayBarrayB);
			return cb_enableSuspend_IarrayBarrayB;
		}

		static int n_EnableSuspend_IarrayBarrayB (IntPtr jnienv, IntPtr native__this, int enable, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.EnableSuspend (enable, ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='enableSuspend' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='byte[]']]"
		[Register ("enableSuspend", "(I[B[B)I", "GetEnableSuspend_IarrayBarrayBHandler")]
		public virtual unsafe int EnableSuspend (int enable, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "enableSuspend.(I[B[B)I";
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (enable);
				__args [1] = new JniArgumentValue (native_ResponseData);
				__args [2] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_encryptData_IIIarrayBIIarrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetEncryptData_IIIarrayBIIarrayBIarrayBarrayBHandler ()
		{
			if (cb_encryptData_IIIarrayBIIarrayBIarrayBarrayB == null)
				cb_encryptData_IIIarrayBIIarrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILIILILL_I) n_EncryptData_IIIarrayBIIarrayBIarrayBarrayB);
			return cb_encryptData_IIIarrayBIIarrayBIarrayBarrayB;
		}

		static int n_EncryptData_IIIarrayBIIarrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, int Algorithm, IntPtr native_StartValue, int StartValueLen, int PaddingChar, IntPtr native_EncryptData, int EncryptDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var StartValue = (byte[]) JNIEnv.GetArray (native_StartValue, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var EncryptData = (byte[]) JNIEnv.GetArray (native_EncryptData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.EncryptData (KeyUsage, KeyNo, Algorithm, StartValue, StartValueLen, PaddingChar, EncryptData, EncryptDataLen, ResponseData, ResLen);
			if (StartValue != null)
				JNIEnv.CopyArray (StartValue, native_StartValue);
			if (EncryptData != null)
				JNIEnv.CopyArray (EncryptData, native_EncryptData);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='encryptData' and count(parameter)=10 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='int'] and parameter[7][@type='byte[]'] and parameter[8][@type='int'] and parameter[9][@type='byte[]'] and parameter[10][@type='byte[]']]"
		[Register ("encryptData", "(III[BII[BI[B[B)I", "GetEncryptData_IIIarrayBIIarrayBIarrayBarrayBHandler")]
		public virtual unsafe int EncryptData (int KeyUsage, int KeyNo, int Algorithm, byte[] StartValue, int StartValueLen, int PaddingChar, byte[] EncryptData, int EncryptDataLen, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "encryptData.(III[BII[BI[B[B)I";
			IntPtr native_StartValue = JNIEnv.NewArray (StartValue);
			IntPtr native_EncryptData = JNIEnv.NewArray (EncryptData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [10];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (KeyNo);
				__args [2] = new JniArgumentValue (Algorithm);
				__args [3] = new JniArgumentValue (native_StartValue);
				__args [4] = new JniArgumentValue (StartValueLen);
				__args [5] = new JniArgumentValue (PaddingChar);
				__args [6] = new JniArgumentValue (native_EncryptData);
				__args [7] = new JniArgumentValue (EncryptDataLen);
				__args [8] = new JniArgumentValue (native_ResponseData);
				__args [9] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (StartValue != null) {
					JNIEnv.CopyArray (native_StartValue, StartValue);
					JNIEnv.DeleteLocalRef (native_StartValue);
				}
				if (EncryptData != null) {
					JNIEnv.CopyArray (native_EncryptData, EncryptData);
					JNIEnv.DeleteLocalRef (native_EncryptData);
				}
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (StartValue);
				global::System.GC.KeepAlive (EncryptData);
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_encryptMagData_IIarrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetEncryptMagData_IIarrayBIarrayBarrayBHandler ()
		{
			if (cb_encryptMagData_IIarrayBIarrayBarrayB == null)
				cb_encryptMagData_IIarrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILILL_I) n_EncryptMagData_IIarrayBIarrayBarrayB);
			return cb_encryptMagData_IIarrayBIarrayBarrayB;
		}

		static int n_EncryptMagData_IIarrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int TDKeyNo, IntPtr native_EncryptData, int EncryptDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var EncryptData = (byte[]) JNIEnv.GetArray (native_EncryptData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.EncryptMagData (KeyUsage, TDKeyNo, EncryptData, EncryptDataLen, ResponseData, ResLen);
			if (EncryptData != null)
				JNIEnv.CopyArray (EncryptData, native_EncryptData);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='encryptMagData' and count(parameter)=6 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='byte[]'] and parameter[6][@type='byte[]']]"
		[Register ("encryptMagData", "(II[BI[B[B)I", "GetEncryptMagData_IIarrayBIarrayBarrayBHandler")]
		public virtual unsafe int EncryptMagData (int KeyUsage, int TDKeyNo, byte[] EncryptData, int EncryptDataLen, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "encryptMagData.(II[BI[B[B)I";
			IntPtr native_EncryptData = JNIEnv.NewArray (EncryptData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [6];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (TDKeyNo);
				__args [2] = new JniArgumentValue (native_EncryptData);
				__args [3] = new JniArgumentValue (EncryptDataLen);
				__args [4] = new JniArgumentValue (native_ResponseData);
				__args [5] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (EncryptData != null) {
					JNIEnv.CopyArray (native_EncryptData, EncryptData);
					JNIEnv.DeleteLocalRef (native_EncryptData);
				}
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (EncryptData);
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_endPinInputEvent_I;
#pragma warning disable 0169
		static Delegate GetEndPinInputEvent_IHandler ()
		{
			if (cb_endPinInputEvent_I == null)
				cb_endPinInputEvent_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_EndPinInputEvent_I);
			return cb_endPinInputEvent_I;
		}

		static void n_EndPinInputEvent_I (IntPtr jnienv, IntPtr native__this, int e)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.EndPinInputEvent (e);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='endPinInputEvent' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("endPinInputEvent", "(I)V", "GetEndPinInputEvent_IHandler")]
		public virtual unsafe void EndPinInputEvent (int e)
		{
			const string __id = "endPinInputEvent.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (e);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_generateRandomData_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetGenerateRandomData_arrayBarrayBHandler ()
		{
			if (cb_generateRandomData_arrayBarrayB == null)
				cb_generateRandomData_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_GenerateRandomData_arrayBarrayB);
			return cb_generateRandomData_arrayBarrayB;
		}

		static int n_GenerateRandomData_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.GenerateRandomData (ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='generateRandomData' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("generateRandomData", "([B[B)I", "GetGenerateRandomData_arrayBarrayBHandler")]
		public virtual unsafe int GenerateRandomData (byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "generateRandomData.([B[B)I";
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_ResponseData);
				__args [1] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_getFirmwareVersion_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetGetFirmwareVersion_arrayBarrayBHandler ()
		{
			if (cb_getFirmwareVersion_arrayBarrayB == null)
				cb_getFirmwareVersion_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_GetFirmwareVersion_arrayBarrayB);
			return cb_getFirmwareVersion_arrayBarrayB;
		}

		static int n_GetFirmwareVersion_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.GetFirmwareVersion (ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='getFirmwareVersion' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("getFirmwareVersion", "([B[B)I", "GetGetFirmwareVersion_arrayBarrayBHandler")]
		public virtual unsafe int GetFirmwareVersion (byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "getFirmwareVersion.([B[B)I";
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_ResponseData);
				__args [1] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_getPinBlock_IIarrayBILjava_lang_String_JLandroid_device_MaxqManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetGetPinBlock_IIarrayBILjava_lang_String_JLandroid_device_MaxqManager_PedInputListener_Handler ()
		{
			if (cb_getPinBlock_IIarrayBILjava_lang_String_JLandroid_device_MaxqManager_PedInputListener_ == null)
				cb_getPinBlock_IIarrayBILjava_lang_String_JLandroid_device_MaxqManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILILJL_I) n_GetPinBlock_IIarrayBILjava_lang_String_JLandroid_device_MaxqManager_PedInputListener_);
			return cb_getPinBlock_IIarrayBILjava_lang_String_JLandroid_device_MaxqManager_PedInputListener_;
		}

		static int n_GetPinBlock_IIarrayBILjava_lang_String_JLandroid_device_MaxqManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, int KeyUsage, int PINKeyNo, IntPtr native_CustomerData, int CustomerDataLen, IntPtr native_message, long timeOut, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var CustomerData = (byte[]) JNIEnv.GetArray (native_CustomerData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var message = JNIEnv.GetString (native_message, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.MaxqManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.GetPinBlock (KeyUsage, PINKeyNo, CustomerData, CustomerDataLen, message, timeOut, listener);
			if (CustomerData != null)
				JNIEnv.CopyArray (CustomerData, native_CustomerData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='getPinBlock' and count(parameter)=7 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='java.lang.String'] and parameter[6][@type='long'] and parameter[7][@type='android.device.MaxqManager.PedInputListener']]"
		[Register ("getPinBlock", "(II[BILjava/lang/String;JLandroid/device/MaxqManager$PedInputListener;)I", "GetGetPinBlock_IIarrayBILjava_lang_String_JLandroid_device_MaxqManager_PedInputListener_Handler")]
		public virtual unsafe int GetPinBlock (int KeyUsage, int PINKeyNo, byte[] CustomerData, int CustomerDataLen, string message, long timeOut, global::Android.Device.MaxqManager.IPedInputListener listener)
		{
			const string __id = "getPinBlock.(II[BILjava/lang/String;JLandroid/device/MaxqManager$PedInputListener;)I";
			IntPtr native_CustomerData = JNIEnv.NewArray (CustomerData);
			IntPtr native_message = JNIEnv.NewString (message);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [7];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (PINKeyNo);
				__args [2] = new JniArgumentValue (native_CustomerData);
				__args [3] = new JniArgumentValue (CustomerDataLen);
				__args [4] = new JniArgumentValue (native_message);
				__args [5] = new JniArgumentValue (timeOut);
				__args [6] = new JniArgumentValue ((listener == null) ? IntPtr.Zero : ((global::Java.Lang.Object) listener).Handle);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (CustomerData != null) {
					JNIEnv.CopyArray (native_CustomerData, CustomerData);
					JNIEnv.DeleteLocalRef (native_CustomerData);
				}
				JNIEnv.DeleteLocalRef (native_message);
				global::System.GC.KeepAlive (CustomerData);
				global::System.GC.KeepAlive (listener);
			}
		}

		static Delegate cb_getPinBlockEx_Landroid_os_Bundle_Landroid_device_MaxqManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetGetPinBlockEx_Landroid_os_Bundle_Landroid_device_MaxqManager_PedInputListener_Handler ()
		{
			if (cb_getPinBlockEx_Landroid_os_Bundle_Landroid_device_MaxqManager_PedInputListener_ == null)
				cb_getPinBlockEx_Landroid_os_Bundle_Landroid_device_MaxqManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_GetPinBlockEx_Landroid_os_Bundle_Landroid_device_MaxqManager_PedInputListener_);
			return cb_getPinBlockEx_Landroid_os_Bundle_Landroid_device_MaxqManager_PedInputListener_;
		}

		static int n_GetPinBlockEx_Landroid_os_Bundle_Landroid_device_MaxqManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, IntPtr native_bundle, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bundle = global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (native_bundle, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.MaxqManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.GetPinBlockEx (bundle, listener);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='getPinBlockEx' and count(parameter)=2 and parameter[1][@type='android.os.Bundle'] and parameter[2][@type='android.device.MaxqManager.PedInputListener']]"
		[Register ("getPinBlockEx", "(Landroid/os/Bundle;Landroid/device/MaxqManager$PedInputListener;)I", "GetGetPinBlockEx_Landroid_os_Bundle_Landroid_device_MaxqManager_PedInputListener_Handler")]
		public virtual unsafe int GetPinBlockEx (global::Android.OS.Bundle bundle, global::Android.Device.MaxqManager.IPedInputListener listener)
		{
			const string __id = "getPinBlockEx.(Landroid/os/Bundle;Landroid/device/MaxqManager$PedInputListener;)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue ((bundle == null) ? IntPtr.Zero : ((global::Java.Lang.Object) bundle).Handle);
				__args [1] = new JniArgumentValue ((listener == null) ? IntPtr.Zero : ((global::Java.Lang.Object) listener).Handle);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				global::System.GC.KeepAlive (bundle);
				global::System.GC.KeepAlive (listener);
			}
		}

		static Delegate cb_getPinBlockEx_Landroid_os_Bundle_Landroid_os_IInputActionListener_;
#pragma warning disable 0169
		static Delegate GetGetPinBlockEx_Landroid_os_Bundle_Landroid_os_IInputActionListener_Handler ()
		{
			if (cb_getPinBlockEx_Landroid_os_Bundle_Landroid_os_IInputActionListener_ == null)
				cb_getPinBlockEx_Landroid_os_Bundle_Landroid_os_IInputActionListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_GetPinBlockEx_Landroid_os_Bundle_Landroid_os_IInputActionListener_);
			return cb_getPinBlockEx_Landroid_os_Bundle_Landroid_os_IInputActionListener_;
		}

		static int n_GetPinBlockEx_Landroid_os_Bundle_Landroid_os_IInputActionListener_ (IntPtr jnienv, IntPtr native__this, IntPtr native_bundle, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bundle = global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (native_bundle, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.OS.IInputActionListener)global::Java.Lang.Object.GetObject<global::Android.OS.IInputActionListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.GetPinBlockEx (bundle, listener);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='getPinBlockEx' and count(parameter)=2 and parameter[1][@type='android.os.Bundle'] and parameter[2][@type='android.os.IInputActionListener']]"
		[Register ("getPinBlockEx", "(Landroid/os/Bundle;Landroid/os/IInputActionListener;)I", "GetGetPinBlockEx_Landroid_os_Bundle_Landroid_os_IInputActionListener_Handler")]
		public virtual unsafe int GetPinBlockEx (global::Android.OS.Bundle bundle, global::Android.OS.IInputActionListener listener)
		{
			const string __id = "getPinBlockEx.(Landroid/os/Bundle;Landroid/os/IInputActionListener;)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue ((bundle == null) ? IntPtr.Zero : ((global::Java.Lang.Object) bundle).Handle);
				__args [1] = new JniArgumentValue ((listener == null) ? IntPtr.Zero : ((global::Java.Lang.Object) listener).Handle);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				global::System.GC.KeepAlive (bundle);
				global::System.GC.KeepAlive (listener);
			}
		}

		static Delegate cb_getPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_MaxqManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetGetPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_MaxqManager_PedInputListener_Handler ()
		{
			if (cb_getPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_MaxqManager_PedInputListener_ == null)
				cb_getPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_MaxqManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILILJLL_I) n_GetPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_MaxqManager_PedInputListener_);
			return cb_getPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_MaxqManager_PedInputListener_;
		}

		static int n_GetPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_MaxqManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, int KeyUsage, int PINKeyNo, IntPtr native_CustomerData, int CustomerDataLen, IntPtr native_message, long timeOut, IntPtr native_supportPinLen, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var CustomerData = (byte[]) JNIEnv.GetArray (native_CustomerData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var message = JNIEnv.GetString (native_message, JniHandleOwnership.DoNotTransfer);
			var supportPinLen = JNIEnv.GetString (native_supportPinLen, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.MaxqManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.GetPinBlockEx (KeyUsage, PINKeyNo, CustomerData, CustomerDataLen, message, timeOut, supportPinLen, listener);
			if (CustomerData != null)
				JNIEnv.CopyArray (CustomerData, native_CustomerData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='getPinBlockEx' and count(parameter)=8 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='java.lang.String'] and parameter[6][@type='long'] and parameter[7][@type='java.lang.String'] and parameter[8][@type='android.device.MaxqManager.PedInputListener']]"
		[Register ("getPinBlockEx", "(II[BILjava/lang/String;JLjava/lang/String;Landroid/device/MaxqManager$PedInputListener;)I", "GetGetPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_MaxqManager_PedInputListener_Handler")]
		public virtual unsafe int GetPinBlockEx (int KeyUsage, int PINKeyNo, byte[] CustomerData, int CustomerDataLen, string message, long timeOut, string supportPinLen, global::Android.Device.MaxqManager.IPedInputListener listener)
		{
			const string __id = "getPinBlockEx.(II[BILjava/lang/String;JLjava/lang/String;Landroid/device/MaxqManager$PedInputListener;)I";
			IntPtr native_CustomerData = JNIEnv.NewArray (CustomerData);
			IntPtr native_message = JNIEnv.NewString (message);
			IntPtr native_supportPinLen = JNIEnv.NewString (supportPinLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [8];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (PINKeyNo);
				__args [2] = new JniArgumentValue (native_CustomerData);
				__args [3] = new JniArgumentValue (CustomerDataLen);
				__args [4] = new JniArgumentValue (native_message);
				__args [5] = new JniArgumentValue (timeOut);
				__args [6] = new JniArgumentValue (native_supportPinLen);
				__args [7] = new JniArgumentValue ((listener == null) ? IntPtr.Zero : ((global::Java.Lang.Object) listener).Handle);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (CustomerData != null) {
					JNIEnv.CopyArray (native_CustomerData, CustomerData);
					JNIEnv.DeleteLocalRef (native_CustomerData);
				}
				JNIEnv.DeleteLocalRef (native_message);
				JNIEnv.DeleteLocalRef (native_supportPinLen);
				global::System.GC.KeepAlive (CustomerData);
				global::System.GC.KeepAlive (listener);
			}
		}

		static Delegate cb_getRTC_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetGetRTC_arrayBarrayBHandler ()
		{
			if (cb_getRTC_arrayBarrayB == null)
				cb_getRTC_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_GetRTC_arrayBarrayB);
			return cb_getRTC_arrayBarrayB;
		}

		static int n_GetRTC_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.GetRTC (ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='getRTC' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("getRTC", "([B[B)I", "GetGetRTC_arrayBarrayBHandler")]
		public virtual unsafe int GetRTC (byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "getRTC.([B[B)I";
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_ResponseData);
				__args [1] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_getStatus_arrayBarrayB;
#pragma warning disable 0169
		static Delegate GetGetStatus_arrayBarrayBHandler ()
		{
			if (cb_getStatus_arrayBarrayB == null)
				cb_getStatus_arrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_GetStatus_arrayBarrayB);
			return cb_getStatus_arrayBarrayB;
		}

		static int n_GetStatus_arrayBarrayB (IntPtr jnienv, IntPtr native__this, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.GetStatus (ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='getStatus' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
		[Register ("getStatus", "([B[B)I", "GetGetStatus_arrayBarrayBHandler")]
		public virtual unsafe int GetStatus (byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "getStatus.([B[B)I";
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_ResponseData);
				__args [1] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_loadKey_IIIarrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetLoadKey_IIIarrayBIarrayBarrayBHandler ()
		{
			if (cb_loadKey_IIIarrayBIarrayBarrayB == null)
				cb_loadKey_IIIarrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILILL_I) n_LoadKey_IIIarrayBIarrayBarrayB);
			return cb_loadKey_IIIarrayBIarrayBarrayB;
		}

		static int n_LoadKey_IIIarrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, int ParentKeyNo, IntPtr native_KeyData, int KeyDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var KeyData = (byte[]) JNIEnv.GetArray (native_KeyData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.LoadKey (KeyUsage, KeyNo, ParentKeyNo, KeyData, KeyDataLen, ResponseData, ResLen);
			if (KeyData != null)
				JNIEnv.CopyArray (KeyData, native_KeyData);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='loadKey' and count(parameter)=7 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='byte[]'] and parameter[7][@type='byte[]']]"
		[Register ("loadKey", "(III[BI[B[B)I", "GetLoadKey_IIIarrayBIarrayBarrayBHandler")]
		public virtual unsafe int LoadKey (int KeyUsage, int KeyNo, int ParentKeyNo, byte[] KeyData, int KeyDataLen, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "loadKey.(III[BI[B[B)I";
			IntPtr native_KeyData = JNIEnv.NewArray (KeyData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [7];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (KeyNo);
				__args [2] = new JniArgumentValue (ParentKeyNo);
				__args [3] = new JniArgumentValue (native_KeyData);
				__args [4] = new JniArgumentValue (KeyDataLen);
				__args [5] = new JniArgumentValue (native_ResponseData);
				__args [6] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (KeyData != null) {
					JNIEnv.CopyArray (native_KeyData, KeyData);
					JNIEnv.DeleteLocalRef (native_KeyData);
				}
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (KeyData);
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Open ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='open' and count(parameter)=0]"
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

		static Delegate cb_removePedInputListener_Landroid_device_MaxqManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetRemovePedInputListener_Landroid_device_MaxqManager_PedInputListener_Handler ()
		{
			if (cb_removePedInputListener_Landroid_device_MaxqManager_PedInputListener_ == null)
				cb_removePedInputListener_Landroid_device_MaxqManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_RemovePedInputListener_Landroid_device_MaxqManager_PedInputListener_);
			return cb_removePedInputListener_Landroid_device_MaxqManager_PedInputListener_;
		}

		static void n_RemovePedInputListener_Landroid_device_MaxqManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.MaxqManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			__this.RemovePedInputListener (listener);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='removePedInputListener' and count(parameter)=1 and parameter[1][@type='android.device.MaxqManager.PedInputListener']]"
		[Register ("removePedInputListener", "(Landroid/device/MaxqManager$PedInputListener;)V", "GetRemovePedInputListener_Landroid_device_MaxqManager_PedInputListener_Handler")]
		public virtual unsafe void RemovePedInputListener (global::Android.Device.MaxqManager.IPedInputListener listener)
		{
			const string __id = "removePedInputListener.(Landroid/device/MaxqManager$PedInputListener;)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue ((listener == null) ? IntPtr.Zero : ((global::Java.Lang.Object) listener).Handle);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				global::System.GC.KeepAlive (listener);
			}
		}

		static Delegate cb_setIndicatorLED_II;
#pragma warning disable 0169
		static Delegate GetSetIndicatorLED_IIHandler ()
		{
			if (cb_setIndicatorLED_II == null)
				cb_setIndicatorLED_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_I) n_SetIndicatorLED_II);
			return cb_setIndicatorLED_II;
		}

		static int n_SetIndicatorLED_II (IntPtr jnienv, IntPtr native__this, int id, int onoff)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.SetIndicatorLED (id, onoff);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='setIndicatorLED' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("setIndicatorLED", "(II)I", "GetSetIndicatorLED_IIHandler")]
		public virtual unsafe int SetIndicatorLED (int id, int onoff)
		{
			const string __id = "setIndicatorLED.(II)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (id);
				__args [1] = new JniArgumentValue (onoff);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_setRTC_IIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetSetRTC_IIarrayBarrayBHandler ()
		{
			if (cb_setRTC_IIarrayBarrayB == null)
				cb_setRTC_IIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILL_I) n_SetRTC_IIarrayBarrayB);
			return cb_setRTC_IIarrayBarrayB;
		}

		static int n_SetRTC_IIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int id, int onoff, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.SetRTC (id, onoff, ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='setRTC' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='byte[]']]"
		[Register ("setRTC", "(II[B[B)I", "GetSetRTC_IIarrayBarrayBHandler")]
		public virtual unsafe int SetRTC (int id, int onoff, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "setRTC.(II[B[B)I";
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (id);
				__args [1] = new JniArgumentValue (onoff);
				__args [2] = new JniArgumentValue (native_ResponseData);
				__args [3] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_setSuspendTimeout_IarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetSetSuspendTimeout_IarrayBarrayBHandler ()
		{
			if (cb_setSuspendTimeout_IarrayBarrayB == null)
				cb_setSuspendTimeout_IarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILL_I) n_SetSuspendTimeout_IarrayBarrayB);
			return cb_setSuspendTimeout_IarrayBarrayB;
		}

		static int n_SetSuspendTimeout_IarrayBarrayB (IntPtr jnienv, IntPtr native__this, int timeout, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.MaxqManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.SetSuspendTimeout (timeout, ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='MaxqManager']/method[@name='setSuspendTimeout' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='byte[]']]"
		[Register ("setSuspendTimeout", "(I[B[B)I", "GetSetSuspendTimeout_IarrayBarrayBHandler")]
		public virtual unsafe int SetSuspendTimeout (int timeout, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "setSuspendTimeout.(I[B[B)I";
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (timeout);
				__args [1] = new JniArgumentValue (native_ResponseData);
				__args [2] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (ResponseData != null) {
					JNIEnv.CopyArray (native_ResponseData, ResponseData);
					JNIEnv.DeleteLocalRef (native_ResponseData);
				}
				if (ResLen != null) {
					JNIEnv.CopyArray (native_ResLen, ResLen);
					JNIEnv.DeleteLocalRef (native_ResLen);
				}
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		#region "Event implementation for Android.Device.MaxqManager.IPedInputListener"

		public event EventHandler<global::Android.Device.MaxqManager.PedInputEventArgs> PedInput {
			add {
				global::Java.Interop.EventHelper.AddEventHandler<global::Android.Device.MaxqManager.IPedInputListener, global::Android.Device.MaxqManager.IPedInputListenerImplementor>(
				ref weak_implementor_AddPedInputListener,
				__CreateIPedInputListenerImplementor,
				AddPedInputListener,
				__h => __h.Handler += value);
			}
			remove {
				global::Java.Interop.EventHelper.RemoveEventHandler<global::Android.Device.MaxqManager.IPedInputListener, global::Android.Device.MaxqManager.IPedInputListenerImplementor>(
				ref weak_implementor_AddPedInputListener,
				global::Android.Device.MaxqManager.IPedInputListenerImplementor.__IsEmpty,
				__v => RemovePedInputListener (__v),
				__h => __h.Handler -= value);
			}
		}

		WeakReference weak_implementor_AddPedInputListener;

		global::Android.Device.MaxqManager.IPedInputListenerImplementor __CreateIPedInputListenerImplementor ()
		{
			return new global::Android.Device.MaxqManager.IPedInputListenerImplementor (this);
		}

		#endregion

	}
}
