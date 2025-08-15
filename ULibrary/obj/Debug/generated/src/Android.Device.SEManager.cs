using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='SEManager']"
	[global::Android.Runtime.Register ("android/device/SEManager", DoNotGenerateAcw=true)]
	public partial class SEManager : global::Java.Lang.Object {
		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ALGORITHM_CBC']"
		[Register ("ALGORITHM_CBC")]
		public const int AlgorithmCbc = (int) 2;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ALGORITHM_ECB']"
		[Register ("ALGORITHM_ECB")]
		public const int AlgorithmEcb = (int) 1;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ECRC16_DATA']"
		[Register ("ECRC16_DATA")]
		public const int Ecrc16Data = (int) 6;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EENCRYPTKEYS_NOTDOWLOAD']"
		[Register ("EENCRYPTKEYS_NOTDOWLOAD")]
		public const int EencryptkeysNotdowload = (int) 26;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EHEAD_CMD']"
		[Register ("EHEAD_CMD")]
		public const int EheadCmd = (int) 5;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EKEYSNO_NOTFOUND']"
		[Register ("EKEYSNO_NOTFOUND")]
		public const int EkeysnoNotfound = (int) 20;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EKEYSNO_OVERRANGE']"
		[Register ("EKEYSNO_OVERRANGE")]
		public const int EkeysnoOverrange = (int) 21;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EKEYS_DOWNLOAD']"
		[Register ("EKEYS_DOWNLOAD")]
		public const int EkeysDownload = (int) 22;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EKEYS_EXISTS']"
		[Register ("EKEYS_EXISTS")]
		public const int EkeysExists = (int) 25;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EKEYS_NOTDOWNLOAD']"
		[Register ("EKEYS_NOTDOWNLOAD")]
		public const int EkeysNotdownload = (int) 23;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EKEYS_OUTOFSPACE']"
		[Register ("EKEYS_OUTOFSPACE")]
		public const int EkeysOutofspace = (int) 24;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EKEYS_RDORINIT']"
		[Register ("EKEYS_RDORINIT")]
		public const int EkeysRdorinit = (int) 18;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ELENGTH_CMD']"
		[Register ("ELENGTH_CMD")]
		public const int ElengthCmd = (int) 2;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EMSG_FORMAT']"
		[Register ("EMSG_FORMAT")]
		public const int EmsgFormat = (int) 9;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EMSG_MAC']"
		[Register ("EMSG_MAC")]
		public const int EmsgMac = (int) 7;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ENOTSUP_ALGORITHM']"
		[Register ("ENOTSUP_ALGORITHM")]
		public const int EnotsupAlgorithm = (int) 12;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ENOTSUP_CMD']"
		[Register ("ENOTSUP_CMD")]
		public const int EnotsupCmd = (int) 1;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ENOTSUP_FORMAT']"
		[Register ("ENOTSUP_FORMAT")]
		public const int EnotsupFormat = (int) 13;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ENOTSUP_KEYSLENGTH']"
		[Register ("ENOTSUP_KEYSLENGTH")]
		public const int EnotsupKeyslength = (int) 28;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ENOTSUP_MODE']"
		[Register ("ENOTSUP_MODE")]
		public const int EnotsupMode = (int) 14;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ENOTSUP_PINBLOCK_FORMAT']"
		[Register ("ENOTSUP_PINBLOCK_FORMAT")]
		public const int EnotsupPinblockFormat = (int) 40;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ENOTSUP_SEPUSE']"
		[Register ("ENOTSUP_SEPUSE")]
		public const int EnotsupSepuse = (int) 27;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EPINBLOCK_CHAR']"
		[Register ("EPINBLOCK_CHAR")]
		public const int EpinblockChar = (int) 45;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ERESERVED_0X1D']"
		[Register ("ERESERVED_0X1D")]
		public const int Ereserved0x1d = (int) 29;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ESEPARATORLEN_CMD']"
		[Register ("ESEPARATORLEN_CMD")]
		public const int EseparatorlenCmd = (int) 4;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='ESEPARATOR_CMD']"
		[Register ("ESEPARATOR_CMD")]
		public const int EseparatorCmd = (int) 3;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EUSERNAME_LENGTH']"
		[Register ("EUSERNAME_LENGTH")]
		public const int EusernameLength = (int) 41;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EUSERNAME_VALUE']"
		[Register ("EUSERNAME_VALUE")]
		public const int EusernameValue = (int) 42;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EUSER_PINBLOCK_LENGTH']"
		[Register ("EUSER_PINBLOCK_LENGTH")]
		public const int EuserPinblockLength = (int) 43;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='EUSER_PINBLOCK_VALUE']"
		[Register ("EUSER_PINBLOCK_VALUE")]
		public const int EuserPinblockValue = (int) 44;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='SEManager']/field[@name='S_OK']"
		[Register ("S_OK")]
		public const int SOk = (int) 0;

		// Metadata.xml XPath interface reference: path="/api/package[@name='android.device']/interface[@name='SEManager.OperationPedInputListener']"
		[Register ("android/device/SEManager$OperationPedInputListener", "", "Android.Device.SEManager/IOperationPedInputListenerInvoker")]
		public partial interface IOperationPedInputListener : global::Android.Device.SEManager.IPedInputListener {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/interface[@name='SEManager.OperationPedInputListener']/method[@name='handleResult' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='android.os.Bundle']]"
			[Register ("handleResult", "(IILandroid/os/Bundle;)V", "GetHandleResult_IILandroid_os_Bundle_Handler:Android.Device.SEManager/IOperationPedInputListenerInvoker, ULibrary")]
			void HandleResult (int p0, int p1, global::Android.OS.Bundle p2);

		}

		[global::Android.Runtime.Register ("android/device/SEManager$OperationPedInputListener", DoNotGenerateAcw=true)]
		internal partial class IOperationPedInputListenerInvoker : global::Java.Lang.Object, IOperationPedInputListener {
			static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/SEManager$OperationPedInputListener", typeof (IOperationPedInputListenerInvoker));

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

			public static IOperationPedInputListener GetObject (IntPtr handle, JniHandleOwnership transfer)
			{
				return global::Java.Lang.Object.GetObject<IOperationPedInputListener> (handle, transfer);
			}

			static IntPtr Validate (IntPtr handle)
			{
				if (!JNIEnv.IsInstanceOf (handle, java_class_ref))
					throw new InvalidCastException ($"Unable to convert instance of type '{JNIEnv.GetClassNameFromInstance (handle)}' to type 'android.device.SEManager.OperationPedInputListener'.");
				return handle;
			}

			protected override void Dispose (bool disposing)
			{
				if (this.class_ref != IntPtr.Zero)
					JNIEnv.DeleteGlobalRef (this.class_ref);
				this.class_ref = IntPtr.Zero;
				base.Dispose (disposing);
			}

			public IOperationPedInputListenerInvoker (IntPtr handle, JniHandleOwnership transfer) : base (Validate (handle), transfer)
			{
				IntPtr local_ref = JNIEnv.GetObjectClass (((global::Java.Lang.Object) this).Handle);
				this.class_ref = JNIEnv.NewGlobalRef (local_ref);
				JNIEnv.DeleteLocalRef (local_ref);
			}

			static Delegate cb_handleResult_IILandroid_os_Bundle_;
#pragma warning disable 0169
			static Delegate GetHandleResult_IILandroid_os_Bundle_Handler ()
			{
				if (cb_handleResult_IILandroid_os_Bundle_ == null)
					cb_handleResult_IILandroid_os_Bundle_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIL_V) n_HandleResult_IILandroid_os_Bundle_);
				return cb_handleResult_IILandroid_os_Bundle_;
			}

			static void n_HandleResult_IILandroid_os_Bundle_ (IntPtr jnienv, IntPtr native__this, int p0, int p1, IntPtr native_p2)
			{
				var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager.IOperationPedInputListener> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
				var p2 = global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (native_p2, JniHandleOwnership.DoNotTransfer);
				__this.HandleResult (p0, p1, p2);
			}
#pragma warning restore 0169

			IntPtr id_handleResult_IILandroid_os_Bundle_;
			public unsafe void HandleResult (int p0, int p1, global::Android.OS.Bundle p2)
			{
				if (id_handleResult_IILandroid_os_Bundle_ == IntPtr.Zero)
					id_handleResult_IILandroid_os_Bundle_ = JNIEnv.GetMethodID (class_ref, "handleResult", "(IILandroid/os/Bundle;)V");
				JValue* __args = stackalloc JValue [3];
				__args [0] = new JValue (p0);
				__args [1] = new JValue (p1);
				__args [2] = new JValue ((p2 == null) ? IntPtr.Zero : ((global::Java.Lang.Object) p2).Handle);
				JNIEnv.CallVoidMethod (((global::Java.Lang.Object) this).Handle, id_handleResult_IILandroid_os_Bundle_, __args);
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
				var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager.IOperationPedInputListener> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath interface reference: path="/api/package[@name='android.device']/interface[@name='SEManager.PedInputListener']"
		[Register ("android/device/SEManager$PedInputListener", "", "Android.Device.SEManager/IPedInputListenerInvoker")]
		public partial interface IPedInputListener : IJavaObject, IJavaPeerable {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/interface[@name='SEManager.PedInputListener']/method[@name='onChanged' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]']]"
			[Register ("onChanged", "(II[B)V", "GetOnChanged_IIarrayBHandler:Android.Device.SEManager/IPedInputListenerInvoker, ULibrary")]
			void OnChanged (int p0, int p1, byte[] p2);

		}

		[global::Android.Runtime.Register ("android/device/SEManager$PedInputListener", DoNotGenerateAcw=true)]
		internal partial class IPedInputListenerInvoker : global::Java.Lang.Object, IPedInputListener {
			static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/SEManager$PedInputListener", typeof (IPedInputListenerInvoker));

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
					throw new InvalidCastException ($"Unable to convert instance of type '{JNIEnv.GetClassNameFromInstance (handle)}' to type 'android.device.SEManager.PedInputListener'.");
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
				var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager.IPedInputListener> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// event args for android.device.SEManager.PedInputListener.onChanged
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

		[global::Android.Runtime.Register ("mono/android/device/SEManager_PedInputListenerImplementor")]
		internal sealed partial class IPedInputListenerImplementor : global::Java.Lang.Object, IPedInputListener {

			object sender;

			public IPedInputListenerImplementor (object sender) : base (global::Android.Runtime.JNIEnv.StartCreateInstance ("mono/android/device/SEManager_PedInputListenerImplementor", "()V"), JniHandleOwnership.TransferLocalRef)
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

		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/SEManager", typeof (SEManager));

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

		protected SEManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='SEManager']/constructor[@name='SEManager' and count(parameter)=0]"
		[Register (".ctor", "()V", "")]
		public unsafe SEManager () : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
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

		static Delegate cb_DukptEncryptDataIV_IIIarrayBIarrayBIarrayBarrayIarrayBarrayI;
#pragma warning disable 0169
		static Delegate GetDukptEncryptDataIV_IIIarrayBIarrayBIarrayBarrayIarrayBarrayIHandler ()
		{
			if (cb_DukptEncryptDataIV_IIIarrayBIarrayBIarrayBarrayIarrayBarrayI == null)
				cb_DukptEncryptDataIV_IIIarrayBIarrayBIarrayBarrayIarrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILILILLLL_I) n_DukptEncryptDataIV_IIIarrayBIarrayBIarrayBarrayIarrayBarrayI);
			return cb_DukptEncryptDataIV_IIIarrayBIarrayBIarrayBarrayIarrayBarrayI;
		}

		static int n_DukptEncryptDataIV_IIIarrayBIarrayBIarrayBarrayIarrayBarrayI (IntPtr jnienv, IntPtr native__this, int keyType, int keySetNum, int encMode, IntPtr native_iv, int ivLen, IntPtr native_dataIn, int inLen, IntPtr native_dataOut, IntPtr native_outLen, IntPtr native_outKsn, IntPtr native_KsnLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var iv = (byte[]) JNIEnv.GetArray (native_iv, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var dataIn = (byte[]) JNIEnv.GetArray (native_dataIn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var dataOut = (byte[]) JNIEnv.GetArray (native_dataOut, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var outLen = (int[]) JNIEnv.GetArray (native_outLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			var outKsn = (byte[]) JNIEnv.GetArray (native_outKsn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var KsnLen = (int[]) JNIEnv.GetArray (native_KsnLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.DukptEncryptDataIV (keyType, keySetNum, encMode, iv, ivLen, dataIn, inLen, dataOut, outLen, outKsn, KsnLen);
			if (iv != null)
				JNIEnv.CopyArray (iv, native_iv);
			if (dataIn != null)
				JNIEnv.CopyArray (dataIn, native_dataIn);
			if (dataOut != null)
				JNIEnv.CopyArray (dataOut, native_dataOut);
			if (outLen != null)
				JNIEnv.CopyArray (outLen, native_outLen);
			if (outKsn != null)
				JNIEnv.CopyArray (outKsn, native_outKsn);
			if (KsnLen != null)
				JNIEnv.CopyArray (KsnLen, native_KsnLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='DukptEncryptDataIV' and count(parameter)=11 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='byte[]'] and parameter[7][@type='int'] and parameter[8][@type='byte[]'] and parameter[9][@type='int[]'] and parameter[10][@type='byte[]'] and parameter[11][@type='int[]']]"
		[Register ("DukptEncryptDataIV", "(III[BI[BI[B[I[B[I)I", "GetDukptEncryptDataIV_IIIarrayBIarrayBIarrayBarrayIarrayBarrayIHandler")]
		public virtual unsafe int DukptEncryptDataIV (int keyType, int keySetNum, int encMode, byte[] iv, int ivLen, byte[] dataIn, int inLen, byte[] dataOut, int[] outLen, byte[] outKsn, int[] KsnLen)
		{
			const string __id = "DukptEncryptDataIV.(III[BI[BI[B[I[B[I)I";
			IntPtr native_iv = JNIEnv.NewArray (iv);
			IntPtr native_dataIn = JNIEnv.NewArray (dataIn);
			IntPtr native_dataOut = JNIEnv.NewArray (dataOut);
			IntPtr native_outLen = JNIEnv.NewArray (outLen);
			IntPtr native_outKsn = JNIEnv.NewArray (outKsn);
			IntPtr native_KsnLen = JNIEnv.NewArray (KsnLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [11];
				__args [0] = new JniArgumentValue (keyType);
				__args [1] = new JniArgumentValue (keySetNum);
				__args [2] = new JniArgumentValue (encMode);
				__args [3] = new JniArgumentValue (native_iv);
				__args [4] = new JniArgumentValue (ivLen);
				__args [5] = new JniArgumentValue (native_dataIn);
				__args [6] = new JniArgumentValue (inLen);
				__args [7] = new JniArgumentValue (native_dataOut);
				__args [8] = new JniArgumentValue (native_outLen);
				__args [9] = new JniArgumentValue (native_outKsn);
				__args [10] = new JniArgumentValue (native_KsnLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (iv != null) {
					JNIEnv.CopyArray (native_iv, iv);
					JNIEnv.DeleteLocalRef (native_iv);
				}
				if (dataIn != null) {
					JNIEnv.CopyArray (native_dataIn, dataIn);
					JNIEnv.DeleteLocalRef (native_dataIn);
				}
				if (dataOut != null) {
					JNIEnv.CopyArray (native_dataOut, dataOut);
					JNIEnv.DeleteLocalRef (native_dataOut);
				}
				if (outLen != null) {
					JNIEnv.CopyArray (native_outLen, outLen);
					JNIEnv.DeleteLocalRef (native_outLen);
				}
				if (outKsn != null) {
					JNIEnv.CopyArray (native_outKsn, outKsn);
					JNIEnv.DeleteLocalRef (native_outKsn);
				}
				if (KsnLen != null) {
					JNIEnv.CopyArray (native_KsnLen, KsnLen);
					JNIEnv.DeleteLocalRef (native_KsnLen);
				}
				global::System.GC.KeepAlive (iv);
				global::System.GC.KeepAlive (dataIn);
				global::System.GC.KeepAlive (dataOut);
				global::System.GC.KeepAlive (outLen);
				global::System.GC.KeepAlive (outKsn);
				global::System.GC.KeepAlive (KsnLen);
			}
		}

		static Delegate cb_GetDukptPinBlock_BBBBarrayBILandroid_os_IInputActionListener_;
#pragma warning disable 0169
		static Delegate GetGetDukptPinBlock_BBBBarrayBILandroid_os_IInputActionListener_Handler ()
		{
			if (cb_GetDukptPinBlock_BBBBarrayBILandroid_os_IInputActionListener_ == null)
				cb_GetDukptPinBlock_BBBBarrayBILandroid_os_IInputActionListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPBBBBLIL_V) n_GetDukptPinBlock_BBBBarrayBILandroid_os_IInputActionListener_);
			return cb_GetDukptPinBlock_BBBBarrayBILandroid_os_IInputActionListener_;
		}

		static void n_GetDukptPinBlock_BBBBarrayBILandroid_os_IInputActionListener_ (IntPtr jnienv, IntPtr native__this, sbyte keyIndex, sbyte min_len, sbyte max_len, sbyte cardlen, IntPtr native_card_no, int waitTimeoutMs, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var card_no = (byte[]) JNIEnv.GetArray (native_card_no, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var listener = (global::Android.OS.IInputActionListener)global::Java.Lang.Object.GetObject<global::Android.OS.IInputActionListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			__this.GetDukptPinBlock (keyIndex, min_len, max_len, cardlen, card_no, waitTimeoutMs, listener);
			if (card_no != null)
				JNIEnv.CopyArray (card_no, native_card_no);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='GetDukptPinBlock' and count(parameter)=7 and parameter[1][@type='byte'] and parameter[2][@type='byte'] and parameter[3][@type='byte'] and parameter[4][@type='byte'] and parameter[5][@type='byte[]'] and parameter[6][@type='int'] and parameter[7][@type='android.os.IInputActionListener']]"
		[Register ("GetDukptPinBlock", "(BBBB[BILandroid/os/IInputActionListener;)V", "GetGetDukptPinBlock_BBBBarrayBILandroid_os_IInputActionListener_Handler")]
		public virtual unsafe void GetDukptPinBlock (sbyte keyIndex, sbyte min_len, sbyte max_len, sbyte cardlen, byte[] card_no, int waitTimeoutMs, global::Android.OS.IInputActionListener listener)
		{
			const string __id = "GetDukptPinBlock.(BBBB[BILandroid/os/IInputActionListener;)V";
			IntPtr native_card_no = JNIEnv.NewArray (card_no);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [7];
				__args [0] = new JniArgumentValue (keyIndex);
				__args [1] = new JniArgumentValue (min_len);
				__args [2] = new JniArgumentValue (max_len);
				__args [3] = new JniArgumentValue (cardlen);
				__args [4] = new JniArgumentValue (native_card_no);
				__args [5] = new JniArgumentValue (waitTimeoutMs);
				__args [6] = new JniArgumentValue ((listener == null) ? IntPtr.Zero : ((global::Java.Lang.Object) listener).Handle);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				if (card_no != null) {
					JNIEnv.CopyArray (native_card_no, card_no);
					JNIEnv.DeleteLocalRef (native_card_no);
				}
				global::System.GC.KeepAlive (card_no);
				global::System.GC.KeepAlive (listener);
			}
		}

		static Delegate cb_addPedInputListener_Landroid_device_SEManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetAddPedInputListener_Landroid_device_SEManager_PedInputListener_Handler ()
		{
			if (cb_addPedInputListener_Landroid_device_SEManager_PedInputListener_ == null)
				cb_addPedInputListener_Landroid_device_SEManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_AddPedInputListener_Landroid_device_SEManager_PedInputListener_);
			return cb_addPedInputListener_Landroid_device_SEManager_PedInputListener_;
		}

		static void n_AddPedInputListener_Landroid_device_SEManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.SEManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.SEManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			__this.AddPedInputListener (listener);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='addPedInputListener' and count(parameter)=1 and parameter[1][@type='android.device.SEManager.PedInputListener']]"
		[Register ("addPedInputListener", "(Landroid/device/SEManager$PedInputListener;)V", "GetAddPedInputListener_Landroid_device_SEManager_PedInputListener_Handler")]
		public virtual unsafe void AddPedInputListener (global::Android.Device.SEManager.IPedInputListener listener)
		{
			const string __id = "addPedInputListener.(Landroid/device/SEManager$PedInputListener;)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue ((listener == null) ? IntPtr.Zero : ((global::Java.Lang.Object) listener).Handle);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				global::System.GC.KeepAlive (listener);
			}
		}

		static Delegate cb_calculateMAC_IIIIarrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetCalculateMAC_IIIIarrayBIarrayBarrayBHandler ()
		{
			if (cb_calculateMAC_IIIIarrayBIarrayBarrayB == null)
				cb_calculateMAC_IIIIarrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIILILL_I) n_CalculateMAC_IIIIarrayBIarrayBarrayB);
			return cb_calculateMAC_IIIIarrayBIarrayBarrayB;
		}

		static int n_CalculateMAC_IIIIarrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, int MacAlgorithmType, int DesAlgorithmType, IntPtr native_EncryptData, int EncryptDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var EncryptData = (byte[]) JNIEnv.GetArray (native_EncryptData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.CalculateMAC (KeyUsage, KeyNo, MacAlgorithmType, DesAlgorithmType, EncryptData, EncryptDataLen, ResponseData, ResLen);
			if (EncryptData != null)
				JNIEnv.CopyArray (EncryptData, native_EncryptData);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='calculateMAC' and count(parameter)=8 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='byte[]'] and parameter[6][@type='int'] and parameter[7][@type='byte[]'] and parameter[8][@type='byte[]']]"
		[Register ("calculateMAC", "(IIII[BI[B[B)I", "GetCalculateMAC_IIIIarrayBIarrayBarrayBHandler")]
		public virtual unsafe int CalculateMAC (int KeyUsage, int KeyNo, int MacAlgorithmType, int DesAlgorithmType, byte[] EncryptData, int EncryptDataLen, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "calculateMAC.(IIII[BI[B[B)I";
			IntPtr native_EncryptData = JNIEnv.NewArray (EncryptData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [8];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (KeyNo);
				__args [2] = new JniArgumentValue (MacAlgorithmType);
				__args [3] = new JniArgumentValue (DesAlgorithmType);
				__args [4] = new JniArgumentValue (native_EncryptData);
				__args [5] = new JniArgumentValue (EncryptDataLen);
				__args [6] = new JniArgumentValue (native_ResponseData);
				__args [7] = new JniArgumentValue (native_ResLen);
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

		static Delegate cb_calculateMAC2_IIIIIarrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetCalculateMAC2_IIIIIarrayBIarrayBarrayBHandler ()
		{
			if (cb_calculateMAC2_IIIIIarrayBIarrayBarrayB == null)
				cb_calculateMAC2_IIIIIarrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIIILILL_I) n_CalculateMAC2_IIIIIarrayBIarrayBarrayB);
			return cb_calculateMAC2_IIIIIarrayBIarrayBarrayB;
		}

		static int n_CalculateMAC2_IIIIIarrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, int PadMode, int AlgorMode, int CalcMod, IntPtr native_EncryptData, int EncryptDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var EncryptData = (byte[]) JNIEnv.GetArray (native_EncryptData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.CalculateMAC2 (KeyUsage, KeyNo, PadMode, AlgorMode, CalcMod, EncryptData, EncryptDataLen, ResponseData, ResLen);
			if (EncryptData != null)
				JNIEnv.CopyArray (EncryptData, native_EncryptData);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='calculateMAC2' and count(parameter)=9 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='int'] and parameter[6][@type='byte[]'] and parameter[7][@type='int'] and parameter[8][@type='byte[]'] and parameter[9][@type='byte[]']]"
		[Register ("calculateMAC2", "(IIIII[BI[B[B)I", "GetCalculateMAC2_IIIIIarrayBIarrayBarrayBHandler")]
		public virtual unsafe int CalculateMAC2 (int KeyUsage, int KeyNo, int PadMode, int AlgorMode, int CalcMod, byte[] EncryptData, int EncryptDataLen, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "calculateMAC2.(IIIII[BI[B[B)I";
			IntPtr native_EncryptData = JNIEnv.NewArray (EncryptData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [9];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (KeyNo);
				__args [2] = new JniArgumentValue (PadMode);
				__args [3] = new JniArgumentValue (AlgorMode);
				__args [4] = new JniArgumentValue (CalcMod);
				__args [5] = new JniArgumentValue (native_EncryptData);
				__args [6] = new JniArgumentValue (EncryptDataLen);
				__args [7] = new JniArgumentValue (native_ResponseData);
				__args [8] = new JniArgumentValue (native_ResLen);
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

		static Delegate cb_calculateMACEx_BBIarrayBarrayBarrayI;
#pragma warning disable 0169
		static Delegate GetCalculateMACEx_BBIarrayBarrayBarrayIHandler ()
		{
			if (cb_calculateMACEx_BBIarrayBarrayBarrayI == null)
				cb_calculateMACEx_BBIarrayBarrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPBBILLL_I) n_CalculateMACEx_BBIarrayBarrayBarrayI);
			return cb_calculateMACEx_BBIarrayBarrayBarrayI;
		}

		static int n_CalculateMACEx_BBIarrayBarrayBarrayI (IntPtr jnienv, IntPtr native__this, sbyte Mode, sbyte MacKeyNo, int DataLen, IntPtr native_Data, IntPtr native_MacOut, IntPtr native_MacOutLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var Data = (byte[]) JNIEnv.GetArray (native_Data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var MacOut = (byte[]) JNIEnv.GetArray (native_MacOut, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var MacOutLen = (int[]) JNIEnv.GetArray (native_MacOutLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.CalculateMACEx (Mode, MacKeyNo, DataLen, Data, MacOut, MacOutLen);
			if (Data != null)
				JNIEnv.CopyArray (Data, native_Data);
			if (MacOut != null)
				JNIEnv.CopyArray (MacOut, native_MacOut);
			if (MacOutLen != null)
				JNIEnv.CopyArray (MacOutLen, native_MacOutLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='calculateMACEx' and count(parameter)=6 and parameter[1][@type='byte'] and parameter[2][@type='byte'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='byte[]'] and parameter[6][@type='int[]']]"
		[Register ("calculateMACEx", "(BBI[B[B[I)I", "GetCalculateMACEx_BBIarrayBarrayBarrayIHandler")]
		public virtual unsafe int CalculateMACEx (sbyte Mode, sbyte MacKeyNo, int DataLen, byte[] Data, byte[] MacOut, int[] MacOutLen)
		{
			const string __id = "calculateMACEx.(BBI[B[B[I)I";
			IntPtr native_Data = JNIEnv.NewArray (Data);
			IntPtr native_MacOut = JNIEnv.NewArray (MacOut);
			IntPtr native_MacOutLen = JNIEnv.NewArray (MacOutLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [6];
				__args [0] = new JniArgumentValue (Mode);
				__args [1] = new JniArgumentValue (MacKeyNo);
				__args [2] = new JniArgumentValue (DataLen);
				__args [3] = new JniArgumentValue (native_Data);
				__args [4] = new JniArgumentValue (native_MacOut);
				__args [5] = new JniArgumentValue (native_MacOutLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (Data != null) {
					JNIEnv.CopyArray (native_Data, Data);
					JNIEnv.DeleteLocalRef (native_Data);
				}
				if (MacOut != null) {
					JNIEnv.CopyArray (native_MacOut, MacOut);
					JNIEnv.DeleteLocalRef (native_MacOut);
				}
				if (MacOutLen != null) {
					JNIEnv.CopyArray (native_MacOutLen, MacOutLen);
					JNIEnv.DeleteLocalRef (native_MacOutLen);
				}
				global::System.GC.KeepAlive (Data);
				global::System.GC.KeepAlive (MacOut);
				global::System.GC.KeepAlive (MacOutLen);
			}
		}

		static Delegate cb_calculateMACOfDUKPT_arrayBIarrayBarrayIarrayBarrayI;
#pragma warning disable 0169
		static Delegate GetCalculateMACOfDUKPT_arrayBIarrayBarrayIarrayBarrayIHandler ()
		{
			if (cb_calculateMACOfDUKPT_arrayBIarrayBarrayIarrayBarrayI == null)
				cb_calculateMACOfDUKPT_arrayBIarrayBarrayIarrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLILLLL_I) n_CalculateMACOfDUKPT_arrayBIarrayBarrayIarrayBarrayI);
			return cb_calculateMACOfDUKPT_arrayBIarrayBarrayIarrayBarrayI;
		}

		static int n_CalculateMACOfDUKPT_arrayBIarrayBarrayIarrayBarrayI (IntPtr jnienv, IntPtr native__this, IntPtr native_rawData, int rawDataLen, IntPtr native_outData, IntPtr native_outDataLen, IntPtr native_outKsn, IntPtr native_KsnLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var rawData = (byte[]) JNIEnv.GetArray (native_rawData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var outData = (byte[]) JNIEnv.GetArray (native_outData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var outDataLen = (int[]) JNIEnv.GetArray (native_outDataLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			var outKsn = (byte[]) JNIEnv.GetArray (native_outKsn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var KsnLen = (int[]) JNIEnv.GetArray (native_KsnLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.CalculateMACOfDUKPT (rawData, rawDataLen, outData, outDataLen, outKsn, KsnLen);
			if (rawData != null)
				JNIEnv.CopyArray (rawData, native_rawData);
			if (outData != null)
				JNIEnv.CopyArray (outData, native_outData);
			if (outDataLen != null)
				JNIEnv.CopyArray (outDataLen, native_outDataLen);
			if (outKsn != null)
				JNIEnv.CopyArray (outKsn, native_outKsn);
			if (KsnLen != null)
				JNIEnv.CopyArray (KsnLen, native_KsnLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='calculateMACOfDUKPT' and count(parameter)=6 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int[]'] and parameter[5][@type='byte[]'] and parameter[6][@type='int[]']]"
		[Register ("calculateMACOfDUKPT", "([BI[B[I[B[I)I", "GetCalculateMACOfDUKPT_arrayBIarrayBarrayIarrayBarrayIHandler")]
		public virtual unsafe int CalculateMACOfDUKPT (byte[] rawData, int rawDataLen, byte[] outData, int[] outDataLen, byte[] outKsn, int[] KsnLen)
		{
			const string __id = "calculateMACOfDUKPT.([BI[B[I[B[I)I";
			IntPtr native_rawData = JNIEnv.NewArray (rawData);
			IntPtr native_outData = JNIEnv.NewArray (outData);
			IntPtr native_outDataLen = JNIEnv.NewArray (outDataLen);
			IntPtr native_outKsn = JNIEnv.NewArray (outKsn);
			IntPtr native_KsnLen = JNIEnv.NewArray (KsnLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [6];
				__args [0] = new JniArgumentValue (native_rawData);
				__args [1] = new JniArgumentValue (rawDataLen);
				__args [2] = new JniArgumentValue (native_outData);
				__args [3] = new JniArgumentValue (native_outDataLen);
				__args [4] = new JniArgumentValue (native_outKsn);
				__args [5] = new JniArgumentValue (native_KsnLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (rawData != null) {
					JNIEnv.CopyArray (native_rawData, rawData);
					JNIEnv.DeleteLocalRef (native_rawData);
				}
				if (outData != null) {
					JNIEnv.CopyArray (native_outData, outData);
					JNIEnv.DeleteLocalRef (native_outData);
				}
				if (outDataLen != null) {
					JNIEnv.CopyArray (native_outDataLen, outDataLen);
					JNIEnv.DeleteLocalRef (native_outDataLen);
				}
				if (outKsn != null) {
					JNIEnv.CopyArray (native_outKsn, outKsn);
					JNIEnv.DeleteLocalRef (native_outKsn);
				}
				if (KsnLen != null) {
					JNIEnv.CopyArray (native_KsnLen, KsnLen);
					JNIEnv.DeleteLocalRef (native_KsnLen);
				}
				global::System.GC.KeepAlive (rawData);
				global::System.GC.KeepAlive (outData);
				global::System.GC.KeepAlive (outDataLen);
				global::System.GC.KeepAlive (outKsn);
				global::System.GC.KeepAlive (KsnLen);
			}
		}

		static Delegate cb_calculateMACOfDUKPTExtend_IarrayBIarrayBarrayIarrayBarrayI;
#pragma warning disable 0169
		static Delegate GetCalculateMACOfDUKPTExtend_IarrayBIarrayBarrayIarrayBarrayIHandler ()
		{
			if (cb_calculateMACOfDUKPTExtend_IarrayBIarrayBarrayIarrayBarrayI == null)
				cb_calculateMACOfDUKPTExtend_IarrayBIarrayBarrayIarrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILILLLL_I) n_CalculateMACOfDUKPTExtend_IarrayBIarrayBarrayIarrayBarrayI);
			return cb_calculateMACOfDUKPTExtend_IarrayBIarrayBarrayIarrayBarrayI;
		}

		static int n_CalculateMACOfDUKPTExtend_IarrayBIarrayBarrayIarrayBarrayI (IntPtr jnienv, IntPtr native__this, int keySetNum, IntPtr native_rawData, int rawDataLen, IntPtr native_outData, IntPtr native_outDataLen, IntPtr native_outKsn, IntPtr native_KsnLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var rawData = (byte[]) JNIEnv.GetArray (native_rawData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var outData = (byte[]) JNIEnv.GetArray (native_outData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var outDataLen = (int[]) JNIEnv.GetArray (native_outDataLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			var outKsn = (byte[]) JNIEnv.GetArray (native_outKsn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var KsnLen = (int[]) JNIEnv.GetArray (native_KsnLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.CalculateMACOfDUKPTExtend (keySetNum, rawData, rawDataLen, outData, outDataLen, outKsn, KsnLen);
			if (rawData != null)
				JNIEnv.CopyArray (rawData, native_rawData);
			if (outData != null)
				JNIEnv.CopyArray (outData, native_outData);
			if (outDataLen != null)
				JNIEnv.CopyArray (outDataLen, native_outDataLen);
			if (outKsn != null)
				JNIEnv.CopyArray (outKsn, native_outKsn);
			if (KsnLen != null)
				JNIEnv.CopyArray (KsnLen, native_KsnLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='calculateMACOfDUKPTExtend' and count(parameter)=7 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int[]'] and parameter[6][@type='byte[]'] and parameter[7][@type='int[]']]"
		[Register ("calculateMACOfDUKPTExtend", "(I[BI[B[I[B[I)I", "GetCalculateMACOfDUKPTExtend_IarrayBIarrayBarrayIarrayBarrayIHandler")]
		public virtual unsafe int CalculateMACOfDUKPTExtend (int keySetNum, byte[] rawData, int rawDataLen, byte[] outData, int[] outDataLen, byte[] outKsn, int[] KsnLen)
		{
			const string __id = "calculateMACOfDUKPTExtend.(I[BI[B[I[B[I)I";
			IntPtr native_rawData = JNIEnv.NewArray (rawData);
			IntPtr native_outData = JNIEnv.NewArray (outData);
			IntPtr native_outDataLen = JNIEnv.NewArray (outDataLen);
			IntPtr native_outKsn = JNIEnv.NewArray (outKsn);
			IntPtr native_KsnLen = JNIEnv.NewArray (KsnLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [7];
				__args [0] = new JniArgumentValue (keySetNum);
				__args [1] = new JniArgumentValue (native_rawData);
				__args [2] = new JniArgumentValue (rawDataLen);
				__args [3] = new JniArgumentValue (native_outData);
				__args [4] = new JniArgumentValue (native_outDataLen);
				__args [5] = new JniArgumentValue (native_outKsn);
				__args [6] = new JniArgumentValue (native_KsnLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (rawData != null) {
					JNIEnv.CopyArray (native_rawData, rawData);
					JNIEnv.DeleteLocalRef (native_rawData);
				}
				if (outData != null) {
					JNIEnv.CopyArray (native_outData, outData);
					JNIEnv.DeleteLocalRef (native_outData);
				}
				if (outDataLen != null) {
					JNIEnv.CopyArray (native_outDataLen, outDataLen);
					JNIEnv.DeleteLocalRef (native_outDataLen);
				}
				if (outKsn != null) {
					JNIEnv.CopyArray (native_outKsn, outKsn);
					JNIEnv.DeleteLocalRef (native_outKsn);
				}
				if (KsnLen != null) {
					JNIEnv.CopyArray (native_KsnLen, KsnLen);
					JNIEnv.DeleteLocalRef (native_KsnLen);
				}
				global::System.GC.KeepAlive (rawData);
				global::System.GC.KeepAlive (outData);
				global::System.GC.KeepAlive (outDataLen);
				global::System.GC.KeepAlive (outKsn);
				global::System.GC.KeepAlive (KsnLen);
			}
		}

		static Delegate cb_calculateMACOfDUKPTWithType_IIarrayBIarrayBarrayIarrayBarrayI;
#pragma warning disable 0169
		static Delegate GetCalculateMACOfDUKPTWithType_IIarrayBIarrayBarrayIarrayBarrayIHandler ()
		{
			if (cb_calculateMACOfDUKPTWithType_IIarrayBIarrayBarrayIarrayBarrayI == null)
				cb_calculateMACOfDUKPTWithType_IIarrayBIarrayBarrayIarrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILILLLL_I) n_CalculateMACOfDUKPTWithType_IIarrayBIarrayBarrayIarrayBarrayI);
			return cb_calculateMACOfDUKPTWithType_IIarrayBIarrayBarrayIarrayBarrayI;
		}

		static int n_CalculateMACOfDUKPTWithType_IIarrayBIarrayBarrayIarrayBarrayI (IntPtr jnienv, IntPtr native__this, int keyType, int keySetNum, IntPtr native_rawData, int rawDataLen, IntPtr native_outData, IntPtr native_outDataLen, IntPtr native_outKsn, IntPtr native_KsnLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var rawData = (byte[]) JNIEnv.GetArray (native_rawData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var outData = (byte[]) JNIEnv.GetArray (native_outData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var outDataLen = (int[]) JNIEnv.GetArray (native_outDataLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			var outKsn = (byte[]) JNIEnv.GetArray (native_outKsn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var KsnLen = (int[]) JNIEnv.GetArray (native_KsnLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.CalculateMACOfDUKPTWithType (keyType, keySetNum, rawData, rawDataLen, outData, outDataLen, outKsn, KsnLen);
			if (rawData != null)
				JNIEnv.CopyArray (rawData, native_rawData);
			if (outData != null)
				JNIEnv.CopyArray (outData, native_outData);
			if (outDataLen != null)
				JNIEnv.CopyArray (outDataLen, native_outDataLen);
			if (outKsn != null)
				JNIEnv.CopyArray (outKsn, native_outKsn);
			if (KsnLen != null)
				JNIEnv.CopyArray (KsnLen, native_KsnLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='calculateMACOfDUKPTWithType' and count(parameter)=8 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='byte[]'] and parameter[6][@type='int[]'] and parameter[7][@type='byte[]'] and parameter[8][@type='int[]']]"
		[Register ("calculateMACOfDUKPTWithType", "(II[BI[B[I[B[I)I", "GetCalculateMACOfDUKPTWithType_IIarrayBIarrayBarrayIarrayBarrayIHandler")]
		public virtual unsafe int CalculateMACOfDUKPTWithType (int keyType, int keySetNum, byte[] rawData, int rawDataLen, byte[] outData, int[] outDataLen, byte[] outKsn, int[] KsnLen)
		{
			const string __id = "calculateMACOfDUKPTWithType.(II[BI[B[I[B[I)I";
			IntPtr native_rawData = JNIEnv.NewArray (rawData);
			IntPtr native_outData = JNIEnv.NewArray (outData);
			IntPtr native_outDataLen = JNIEnv.NewArray (outDataLen);
			IntPtr native_outKsn = JNIEnv.NewArray (outKsn);
			IntPtr native_KsnLen = JNIEnv.NewArray (KsnLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [8];
				__args [0] = new JniArgumentValue (keyType);
				__args [1] = new JniArgumentValue (keySetNum);
				__args [2] = new JniArgumentValue (native_rawData);
				__args [3] = new JniArgumentValue (rawDataLen);
				__args [4] = new JniArgumentValue (native_outData);
				__args [5] = new JniArgumentValue (native_outDataLen);
				__args [6] = new JniArgumentValue (native_outKsn);
				__args [7] = new JniArgumentValue (native_KsnLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (rawData != null) {
					JNIEnv.CopyArray (native_rawData, rawData);
					JNIEnv.DeleteLocalRef (native_rawData);
				}
				if (outData != null) {
					JNIEnv.CopyArray (native_outData, outData);
					JNIEnv.DeleteLocalRef (native_outData);
				}
				if (outDataLen != null) {
					JNIEnv.CopyArray (native_outDataLen, outDataLen);
					JNIEnv.DeleteLocalRef (native_outDataLen);
				}
				if (outKsn != null) {
					JNIEnv.CopyArray (native_outKsn, outKsn);
					JNIEnv.DeleteLocalRef (native_outKsn);
				}
				if (KsnLen != null) {
					JNIEnv.CopyArray (native_KsnLen, KsnLen);
					JNIEnv.DeleteLocalRef (native_KsnLen);
				}
				global::System.GC.KeepAlive (rawData);
				global::System.GC.KeepAlive (outData);
				global::System.GC.KeepAlive (outDataLen);
				global::System.GC.KeepAlive (outKsn);
				global::System.GC.KeepAlive (KsnLen);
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='clearKey' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Close ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='close' and count(parameter)=0]"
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='decryptData' and count(parameter)=10 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='int'] and parameter[7][@type='byte[]'] and parameter[8][@type='int'] and parameter[9][@type='byte[]'] and parameter[10][@type='byte[]']]"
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='deleteKey' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='byte[]']]"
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='downloadKey' and count(parameter)=7 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='byte[]'] and parameter[7][@type='byte[]']]"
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

		static Delegate cb_downloadKeyDuk_arrayBIarrayBI;
#pragma warning disable 0169
		static Delegate GetDownloadKeyDuk_arrayBIarrayBIHandler ()
		{
			if (cb_downloadKeyDuk_arrayBIarrayBI == null)
				cb_downloadKeyDuk_arrayBIarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLILI_I) n_DownloadKeyDuk_arrayBIarrayBI);
			return cb_downloadKeyDuk_arrayBIarrayBI;
		}

		static int n_DownloadKeyDuk_arrayBIarrayBI (IntPtr jnienv, IntPtr native__this, IntPtr native_Bdk, int BdkLen, IntPtr native_Ksn, int KsnLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var Bdk = (byte[]) JNIEnv.GetArray (native_Bdk, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var Ksn = (byte[]) JNIEnv.GetArray (native_Ksn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.DownloadKeyDuk (Bdk, BdkLen, Ksn, KsnLen);
			if (Bdk != null)
				JNIEnv.CopyArray (Bdk, native_Bdk);
			if (Ksn != null)
				JNIEnv.CopyArray (Ksn, native_Ksn);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='downloadKeyDuk' and count(parameter)=4 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int']]"
		[Register ("downloadKeyDuk", "([BI[BI)I", "GetDownloadKeyDuk_arrayBIarrayBIHandler")]
		public virtual unsafe int DownloadKeyDuk (byte[] Bdk, int BdkLen, byte[] Ksn, int KsnLen)
		{
			const string __id = "downloadKeyDuk.([BI[BI)I";
			IntPtr native_Bdk = JNIEnv.NewArray (Bdk);
			IntPtr native_Ksn = JNIEnv.NewArray (Ksn);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (native_Bdk);
				__args [1] = new JniArgumentValue (BdkLen);
				__args [2] = new JniArgumentValue (native_Ksn);
				__args [3] = new JniArgumentValue (KsnLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (Bdk != null) {
					JNIEnv.CopyArray (native_Bdk, Bdk);
					JNIEnv.DeleteLocalRef (native_Bdk);
				}
				if (Ksn != null) {
					JNIEnv.CopyArray (native_Ksn, Ksn);
					JNIEnv.DeleteLocalRef (native_Ksn);
				}
				global::System.GC.KeepAlive (Bdk);
				global::System.GC.KeepAlive (Ksn);
			}
		}

		static Delegate cb_downloadKeyDukpt_IarrayBIarrayBIarrayBI;
#pragma warning disable 0169
		static Delegate GetDownloadKeyDukpt_IarrayBIarrayBIarrayBIHandler ()
		{
			if (cb_downloadKeyDukpt_IarrayBIarrayBIarrayBI == null)
				cb_downloadKeyDukpt_IarrayBIarrayBIarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPILILILI_I) n_DownloadKeyDukpt_IarrayBIarrayBIarrayBI);
			return cb_downloadKeyDukpt_IarrayBIarrayBIarrayBI;
		}

		static int n_DownloadKeyDukpt_IarrayBIarrayBIarrayBI (IntPtr jnienv, IntPtr native__this, int keyType, IntPtr native_Bdk, int BdkLen, IntPtr native_Ksn, int KsnLen, IntPtr native_bsIpek, int bsIpeklength)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var Bdk = (byte[]) JNIEnv.GetArray (native_Bdk, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var Ksn = (byte[]) JNIEnv.GetArray (native_Ksn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var bsIpek = (byte[]) JNIEnv.GetArray (native_bsIpek, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.DownloadKeyDukpt (keyType, Bdk, BdkLen, Ksn, KsnLen, bsIpek, bsIpeklength);
			if (Bdk != null)
				JNIEnv.CopyArray (Bdk, native_Bdk);
			if (Ksn != null)
				JNIEnv.CopyArray (Ksn, native_Ksn);
			if (bsIpek != null)
				JNIEnv.CopyArray (bsIpek, native_bsIpek);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='downloadKeyDukpt' and count(parameter)=7 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='byte[]'] and parameter[7][@type='int']]"
		[Register ("downloadKeyDukpt", "(I[BI[BI[BI)I", "GetDownloadKeyDukpt_IarrayBIarrayBIarrayBIHandler")]
		public virtual unsafe int DownloadKeyDukpt (int keyType, byte[] Bdk, int BdkLen, byte[] Ksn, int KsnLen, byte[] bsIpek, int bsIpeklength)
		{
			const string __id = "downloadKeyDukpt.(I[BI[BI[BI)I";
			IntPtr native_Bdk = JNIEnv.NewArray (Bdk);
			IntPtr native_Ksn = JNIEnv.NewArray (Ksn);
			IntPtr native_bsIpek = JNIEnv.NewArray (bsIpek);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [7];
				__args [0] = new JniArgumentValue (keyType);
				__args [1] = new JniArgumentValue (native_Bdk);
				__args [2] = new JniArgumentValue (BdkLen);
				__args [3] = new JniArgumentValue (native_Ksn);
				__args [4] = new JniArgumentValue (KsnLen);
				__args [5] = new JniArgumentValue (native_bsIpek);
				__args [6] = new JniArgumentValue (bsIpeklength);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (Bdk != null) {
					JNIEnv.CopyArray (native_Bdk, Bdk);
					JNIEnv.DeleteLocalRef (native_Bdk);
				}
				if (Ksn != null) {
					JNIEnv.CopyArray (native_Ksn, Ksn);
					JNIEnv.DeleteLocalRef (native_Ksn);
				}
				if (bsIpek != null) {
					JNIEnv.CopyArray (native_bsIpek, bsIpek);
					JNIEnv.DeleteLocalRef (native_bsIpek);
				}
				global::System.GC.KeepAlive (Bdk);
				global::System.GC.KeepAlive (Ksn);
				global::System.GC.KeepAlive (bsIpek);
			}
		}

		static Delegate cb_downloadKeyEx_IIIIIarrayBIIarrayBIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetDownloadKeyEx_IIIIIarrayBIIarrayBIarrayBarrayBHandler ()
		{
			if (cb_downloadKeyEx_IIIIIarrayBIIarrayBIarrayBarrayB == null)
				cb_downloadKeyEx_IIIIIarrayBIIarrayBIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIIILIILILL_I) n_DownloadKeyEx_IIIIIarrayBIIarrayBIarrayBarrayB);
			return cb_downloadKeyEx_IIIIIarrayBIIarrayBIarrayBarrayB;
		}

		static int n_DownloadKeyEx_IIIIIarrayBIIarrayBIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, int ParentKeyType, int ParentKeyNo, int Algorithm, IntPtr native_KeyData, int KeyDataLen, int CheckMode, IntPtr native_CheckData, int CheckDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var KeyData = (byte[]) JNIEnv.GetArray (native_KeyData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var CheckData = (byte[]) JNIEnv.GetArray (native_CheckData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.DownloadKeyEx (KeyUsage, KeyNo, ParentKeyType, ParentKeyNo, Algorithm, KeyData, KeyDataLen, CheckMode, CheckData, CheckDataLen, ResponseData, ResLen);
			if (KeyData != null)
				JNIEnv.CopyArray (KeyData, native_KeyData);
			if (CheckData != null)
				JNIEnv.CopyArray (CheckData, native_CheckData);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='downloadKeyEx' and count(parameter)=12 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='int'] and parameter[6][@type='byte[]'] and parameter[7][@type='int'] and parameter[8][@type='int'] and parameter[9][@type='byte[]'] and parameter[10][@type='int'] and parameter[11][@type='byte[]'] and parameter[12][@type='byte[]']]"
		[Register ("downloadKeyEx", "(IIIII[BII[BI[B[B)I", "GetDownloadKeyEx_IIIIIarrayBIIarrayBIarrayBarrayBHandler")]
		public virtual unsafe int DownloadKeyEx (int KeyUsage, int KeyNo, int ParentKeyType, int ParentKeyNo, int Algorithm, byte[] KeyData, int KeyDataLen, int CheckMode, byte[] CheckData, int CheckDataLen, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "downloadKeyEx.(IIIII[BII[BI[B[B)I";
			IntPtr native_KeyData = JNIEnv.NewArray (KeyData);
			IntPtr native_CheckData = JNIEnv.NewArray (CheckData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [12];
				__args [0] = new JniArgumentValue (KeyUsage);
				__args [1] = new JniArgumentValue (KeyNo);
				__args [2] = new JniArgumentValue (ParentKeyType);
				__args [3] = new JniArgumentValue (ParentKeyNo);
				__args [4] = new JniArgumentValue (Algorithm);
				__args [5] = new JniArgumentValue (native_KeyData);
				__args [6] = new JniArgumentValue (KeyDataLen);
				__args [7] = new JniArgumentValue (CheckMode);
				__args [8] = new JniArgumentValue (native_CheckData);
				__args [9] = new JniArgumentValue (CheckDataLen);
				__args [10] = new JniArgumentValue (native_ResponseData);
				__args [11] = new JniArgumentValue (native_ResLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (KeyData != null) {
					JNIEnv.CopyArray (native_KeyData, KeyData);
					JNIEnv.DeleteLocalRef (native_KeyData);
				}
				if (CheckData != null) {
					JNIEnv.CopyArray (native_CheckData, CheckData);
					JNIEnv.DeleteLocalRef (native_CheckData);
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
				global::System.GC.KeepAlive (CheckData);
				global::System.GC.KeepAlive (ResponseData);
				global::System.GC.KeepAlive (ResLen);
			}
		}

		static Delegate cb_downloadKeyOfPINBdk_arrayBIarrayBIarrayBI;
#pragma warning disable 0169
		static Delegate GetDownloadKeyOfPINBdk_arrayBIarrayBIarrayBIHandler ()
		{
			if (cb_downloadKeyOfPINBdk_arrayBIarrayBIarrayBI == null)
				cb_downloadKeyOfPINBdk_arrayBIarrayBIarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLILILI_I) n_DownloadKeyOfPINBdk_arrayBIarrayBIarrayBI);
			return cb_downloadKeyOfPINBdk_arrayBIarrayBIarrayBI;
		}

		static int n_DownloadKeyOfPINBdk_arrayBIarrayBIarrayBI (IntPtr jnienv, IntPtr native__this, IntPtr native_Bdk, int BdkLen, IntPtr native_Ksn, int KsnLen, IntPtr native_bsIpek, int bsIpeklength)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var Bdk = (byte[]) JNIEnv.GetArray (native_Bdk, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var Ksn = (byte[]) JNIEnv.GetArray (native_Ksn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var bsIpek = (byte[]) JNIEnv.GetArray (native_bsIpek, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.DownloadKeyOfPINBdk (Bdk, BdkLen, Ksn, KsnLen, bsIpek, bsIpeklength);
			if (Bdk != null)
				JNIEnv.CopyArray (Bdk, native_Bdk);
			if (Ksn != null)
				JNIEnv.CopyArray (Ksn, native_Ksn);
			if (bsIpek != null)
				JNIEnv.CopyArray (bsIpek, native_bsIpek);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='downloadKeyOfPINBdk' and count(parameter)=6 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='byte[]'] and parameter[6][@type='int']]"
		[Register ("downloadKeyOfPINBdk", "([BI[BI[BI)I", "GetDownloadKeyOfPINBdk_arrayBIarrayBIarrayBIHandler")]
		public virtual unsafe int DownloadKeyOfPINBdk (byte[] Bdk, int BdkLen, byte[] Ksn, int KsnLen, byte[] bsIpek, int bsIpeklength)
		{
			const string __id = "downloadKeyOfPINBdk.([BI[BI[BI)I";
			IntPtr native_Bdk = JNIEnv.NewArray (Bdk);
			IntPtr native_Ksn = JNIEnv.NewArray (Ksn);
			IntPtr native_bsIpek = JNIEnv.NewArray (bsIpek);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [6];
				__args [0] = new JniArgumentValue (native_Bdk);
				__args [1] = new JniArgumentValue (BdkLen);
				__args [2] = new JniArgumentValue (native_Ksn);
				__args [3] = new JniArgumentValue (KsnLen);
				__args [4] = new JniArgumentValue (native_bsIpek);
				__args [5] = new JniArgumentValue (bsIpeklength);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (Bdk != null) {
					JNIEnv.CopyArray (native_Bdk, Bdk);
					JNIEnv.DeleteLocalRef (native_Bdk);
				}
				if (Ksn != null) {
					JNIEnv.CopyArray (native_Ksn, Ksn);
					JNIEnv.DeleteLocalRef (native_Ksn);
				}
				if (bsIpek != null) {
					JNIEnv.CopyArray (native_bsIpek, bsIpek);
					JNIEnv.DeleteLocalRef (native_bsIpek);
				}
				global::System.GC.KeepAlive (Bdk);
				global::System.GC.KeepAlive (Ksn);
				global::System.GC.KeepAlive (bsIpek);
			}
		}

		static Delegate cb_downloadKeyOfTDKBdk_arrayBIarrayBIarrayBI;
#pragma warning disable 0169
		static Delegate GetDownloadKeyOfTDKBdk_arrayBIarrayBIarrayBIHandler ()
		{
			if (cb_downloadKeyOfTDKBdk_arrayBIarrayBIarrayBI == null)
				cb_downloadKeyOfTDKBdk_arrayBIarrayBIarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLILILI_I) n_DownloadKeyOfTDKBdk_arrayBIarrayBIarrayBI);
			return cb_downloadKeyOfTDKBdk_arrayBIarrayBIarrayBI;
		}

		static int n_DownloadKeyOfTDKBdk_arrayBIarrayBIarrayBI (IntPtr jnienv, IntPtr native__this, IntPtr native_Bdk, int BdkLen, IntPtr native_Ksn, int KsnLen, IntPtr native_bsIpek, int bsIpeklength)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var Bdk = (byte[]) JNIEnv.GetArray (native_Bdk, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var Ksn = (byte[]) JNIEnv.GetArray (native_Ksn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var bsIpek = (byte[]) JNIEnv.GetArray (native_bsIpek, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.DownloadKeyOfTDKBdk (Bdk, BdkLen, Ksn, KsnLen, bsIpek, bsIpeklength);
			if (Bdk != null)
				JNIEnv.CopyArray (Bdk, native_Bdk);
			if (Ksn != null)
				JNIEnv.CopyArray (Ksn, native_Ksn);
			if (bsIpek != null)
				JNIEnv.CopyArray (bsIpek, native_bsIpek);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='downloadKeyOfTDKBdk' and count(parameter)=6 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='byte[]'] and parameter[6][@type='int']]"
		[Register ("downloadKeyOfTDKBdk", "([BI[BI[BI)I", "GetDownloadKeyOfTDKBdk_arrayBIarrayBIarrayBIHandler")]
		public virtual unsafe int DownloadKeyOfTDKBdk (byte[] Bdk, int BdkLen, byte[] Ksn, int KsnLen, byte[] bsIpek, int bsIpeklength)
		{
			const string __id = "downloadKeyOfTDKBdk.([BI[BI[BI)I";
			IntPtr native_Bdk = JNIEnv.NewArray (Bdk);
			IntPtr native_Ksn = JNIEnv.NewArray (Ksn);
			IntPtr native_bsIpek = JNIEnv.NewArray (bsIpek);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [6];
				__args [0] = new JniArgumentValue (native_Bdk);
				__args [1] = new JniArgumentValue (BdkLen);
				__args [2] = new JniArgumentValue (native_Ksn);
				__args [3] = new JniArgumentValue (KsnLen);
				__args [4] = new JniArgumentValue (native_bsIpek);
				__args [5] = new JniArgumentValue (bsIpeklength);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (Bdk != null) {
					JNIEnv.CopyArray (native_Bdk, Bdk);
					JNIEnv.DeleteLocalRef (native_Bdk);
				}
				if (Ksn != null) {
					JNIEnv.CopyArray (native_Ksn, Ksn);
					JNIEnv.DeleteLocalRef (native_Ksn);
				}
				if (bsIpek != null) {
					JNIEnv.CopyArray (native_bsIpek, bsIpek);
					JNIEnv.DeleteLocalRef (native_bsIpek);
				}
				global::System.GC.KeepAlive (Bdk);
				global::System.GC.KeepAlive (Ksn);
				global::System.GC.KeepAlive (bsIpek);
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='enableSuspend' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='byte[]']]"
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='encryptData' and count(parameter)=10 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int'] and parameter[6][@type='int'] and parameter[7][@type='byte[]'] and parameter[8][@type='int'] and parameter[9][@type='byte[]'] and parameter[10][@type='byte[]']]"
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

		static Delegate cb_encryptDataDuk_IIarrayBIarrayBarrayBarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetEncryptDataDuk_IIarrayBIarrayBarrayBarrayBarrayBHandler ()
		{
			if (cb_encryptDataDuk_IIarrayBIarrayBarrayBarrayBarrayB == null)
				cb_encryptDataDuk_IIarrayBIarrayBarrayBarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILILLLL_I) n_EncryptDataDuk_IIarrayBIarrayBarrayBarrayBarrayB);
			return cb_encryptDataDuk_IIarrayBIarrayBarrayBarrayBarrayB;
		}

		static int n_EncryptDataDuk_IIarrayBIarrayBarrayBarrayBarrayB (IntPtr jnienv, IntPtr native__this, int Algorithm, int Mode, IntPtr native_EncryptData, int EncryptDataLen, IntPtr native_EncryptedData, IntPtr native_EncryptedDataLen, IntPtr native_OutKsn, IntPtr native_OutKsnLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var EncryptData = (byte[]) JNIEnv.GetArray (native_EncryptData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var EncryptedData = (byte[]) JNIEnv.GetArray (native_EncryptedData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var EncryptedDataLen = (byte[]) JNIEnv.GetArray (native_EncryptedDataLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var OutKsn = (byte[]) JNIEnv.GetArray (native_OutKsn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var OutKsnLen = (byte[]) JNIEnv.GetArray (native_OutKsnLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.EncryptDataDuk (Algorithm, Mode, EncryptData, EncryptDataLen, EncryptedData, EncryptedDataLen, OutKsn, OutKsnLen);
			if (EncryptData != null)
				JNIEnv.CopyArray (EncryptData, native_EncryptData);
			if (EncryptedData != null)
				JNIEnv.CopyArray (EncryptedData, native_EncryptedData);
			if (EncryptedDataLen != null)
				JNIEnv.CopyArray (EncryptedDataLen, native_EncryptedDataLen);
			if (OutKsn != null)
				JNIEnv.CopyArray (OutKsn, native_OutKsn);
			if (OutKsnLen != null)
				JNIEnv.CopyArray (OutKsnLen, native_OutKsnLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='encryptDataDuk' and count(parameter)=8 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='byte[]'] and parameter[6][@type='byte[]'] and parameter[7][@type='byte[]'] and parameter[8][@type='byte[]']]"
		[Register ("encryptDataDuk", "(II[BI[B[B[B[B)I", "GetEncryptDataDuk_IIarrayBIarrayBarrayBarrayBarrayBHandler")]
		public virtual unsafe int EncryptDataDuk (int Algorithm, int Mode, byte[] EncryptData, int EncryptDataLen, byte[] EncryptedData, byte[] EncryptedDataLen, byte[] OutKsn, byte[] OutKsnLen)
		{
			const string __id = "encryptDataDuk.(II[BI[B[B[B[B)I";
			IntPtr native_EncryptData = JNIEnv.NewArray (EncryptData);
			IntPtr native_EncryptedData = JNIEnv.NewArray (EncryptedData);
			IntPtr native_EncryptedDataLen = JNIEnv.NewArray (EncryptedDataLen);
			IntPtr native_OutKsn = JNIEnv.NewArray (OutKsn);
			IntPtr native_OutKsnLen = JNIEnv.NewArray (OutKsnLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [8];
				__args [0] = new JniArgumentValue (Algorithm);
				__args [1] = new JniArgumentValue (Mode);
				__args [2] = new JniArgumentValue (native_EncryptData);
				__args [3] = new JniArgumentValue (EncryptDataLen);
				__args [4] = new JniArgumentValue (native_EncryptedData);
				__args [5] = new JniArgumentValue (native_EncryptedDataLen);
				__args [6] = new JniArgumentValue (native_OutKsn);
				__args [7] = new JniArgumentValue (native_OutKsnLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (EncryptData != null) {
					JNIEnv.CopyArray (native_EncryptData, EncryptData);
					JNIEnv.DeleteLocalRef (native_EncryptData);
				}
				if (EncryptedData != null) {
					JNIEnv.CopyArray (native_EncryptedData, EncryptedData);
					JNIEnv.DeleteLocalRef (native_EncryptedData);
				}
				if (EncryptedDataLen != null) {
					JNIEnv.CopyArray (native_EncryptedDataLen, EncryptedDataLen);
					JNIEnv.DeleteLocalRef (native_EncryptedDataLen);
				}
				if (OutKsn != null) {
					JNIEnv.CopyArray (native_OutKsn, OutKsn);
					JNIEnv.DeleteLocalRef (native_OutKsn);
				}
				if (OutKsnLen != null) {
					JNIEnv.CopyArray (native_OutKsnLen, OutKsnLen);
					JNIEnv.DeleteLocalRef (native_OutKsnLen);
				}
				global::System.GC.KeepAlive (EncryptData);
				global::System.GC.KeepAlive (EncryptedData);
				global::System.GC.KeepAlive (EncryptedDataLen);
				global::System.GC.KeepAlive (OutKsn);
				global::System.GC.KeepAlive (OutKsnLen);
			}
		}

		static Delegate cb_encryptDataTDK_IIarrayBIIarrayBIarrayBarrayI;
#pragma warning disable 0169
		static Delegate GetEncryptDataTDK_IIarrayBIIarrayBIarrayBarrayIHandler ()
		{
			if (cb_encryptDataTDK_IIarrayBIIarrayBIarrayBarrayI == null)
				cb_encryptDataTDK_IIarrayBIIarrayBIarrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILIILILL_I) n_EncryptDataTDK_IIarrayBIIarrayBIarrayBarrayI);
			return cb_encryptDataTDK_IIarrayBIIarrayBIarrayBarrayI;
		}

		static int n_EncryptDataTDK_IIarrayBIIarrayBIarrayBarrayI (IntPtr jnienv, IntPtr native__this, int KeyNo, int Algorithm, IntPtr native_StartValue, int StartValueLen, int PadChar, IntPtr native_EncryptData, int EncryptDataLen, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var StartValue = (byte[]) JNIEnv.GetArray (native_StartValue, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var EncryptData = (byte[]) JNIEnv.GetArray (native_EncryptData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (int[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.EncryptDataTDK (KeyNo, Algorithm, StartValue, StartValueLen, PadChar, EncryptData, EncryptDataLen, ResponseData, ResLen);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='encryptDataTDK' and count(parameter)=9 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='int'] and parameter[6][@type='byte[]'] and parameter[7][@type='int'] and parameter[8][@type='byte[]'] and parameter[9][@type='int[]']]"
		[Register ("encryptDataTDK", "(II[BII[BI[B[I)I", "GetEncryptDataTDK_IIarrayBIIarrayBIarrayBarrayIHandler")]
		public virtual unsafe int EncryptDataTDK (int KeyNo, int Algorithm, byte[] StartValue, int StartValueLen, int PadChar, byte[] EncryptData, int EncryptDataLen, byte[] ResponseData, int[] ResLen)
		{
			const string __id = "encryptDataTDK.(II[BII[BI[B[I)I";
			IntPtr native_StartValue = JNIEnv.NewArray (StartValue);
			IntPtr native_EncryptData = JNIEnv.NewArray (EncryptData);
			IntPtr native_ResponseData = JNIEnv.NewArray (ResponseData);
			IntPtr native_ResLen = JNIEnv.NewArray (ResLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [9];
				__args [0] = new JniArgumentValue (KeyNo);
				__args [1] = new JniArgumentValue (Algorithm);
				__args [2] = new JniArgumentValue (native_StartValue);
				__args [3] = new JniArgumentValue (StartValueLen);
				__args [4] = new JniArgumentValue (PadChar);
				__args [5] = new JniArgumentValue (native_EncryptData);
				__args [6] = new JniArgumentValue (EncryptDataLen);
				__args [7] = new JniArgumentValue (native_ResponseData);
				__args [8] = new JniArgumentValue (native_ResLen);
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

		static Delegate cb_encryptWithPEK_IIarrayBIarrayBarrayIarrayBarrayI;
#pragma warning disable 0169
		static Delegate GetEncryptWithPEK_IIarrayBIarrayBarrayIarrayBarrayIHandler ()
		{
			if (cb_encryptWithPEK_IIarrayBIarrayBarrayIarrayBarrayI == null)
				cb_encryptWithPEK_IIarrayBIarrayBarrayIarrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILILLLL_I) n_EncryptWithPEK_IIarrayBIarrayBarrayIarrayBarrayI);
			return cb_encryptWithPEK_IIarrayBIarrayBarrayIarrayBarrayI;
		}

		static int n_EncryptWithPEK_IIarrayBIarrayBarrayIarrayBarrayI (IntPtr jnienv, IntPtr native__this, int keyType, int keySetNum, IntPtr native_rawData, int rawDataLen, IntPtr native_outData, IntPtr native_outDataLen, IntPtr native_outKsn, IntPtr native_KsnLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var rawData = (byte[]) JNIEnv.GetArray (native_rawData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var outData = (byte[]) JNIEnv.GetArray (native_outData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var outDataLen = (int[]) JNIEnv.GetArray (native_outDataLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			var outKsn = (byte[]) JNIEnv.GetArray (native_outKsn, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var KsnLen = (int[]) JNIEnv.GetArray (native_KsnLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.EncryptWithPEK (keyType, keySetNum, rawData, rawDataLen, outData, outDataLen, outKsn, KsnLen);
			if (rawData != null)
				JNIEnv.CopyArray (rawData, native_rawData);
			if (outData != null)
				JNIEnv.CopyArray (outData, native_outData);
			if (outDataLen != null)
				JNIEnv.CopyArray (outDataLen, native_outDataLen);
			if (outKsn != null)
				JNIEnv.CopyArray (outKsn, native_outKsn);
			if (KsnLen != null)
				JNIEnv.CopyArray (KsnLen, native_KsnLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='encryptWithPEK' and count(parameter)=8 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='byte[]'] and parameter[6][@type='int[]'] and parameter[7][@type='byte[]'] and parameter[8][@type='int[]']]"
		[Register ("encryptWithPEK", "(II[BI[B[I[B[I)I", "GetEncryptWithPEK_IIarrayBIarrayBarrayIarrayBarrayIHandler")]
		public virtual unsafe int EncryptWithPEK (int keyType, int keySetNum, byte[] rawData, int rawDataLen, byte[] outData, int[] outDataLen, byte[] outKsn, int[] KsnLen)
		{
			const string __id = "encryptWithPEK.(II[BI[B[I[B[I)I";
			IntPtr native_rawData = JNIEnv.NewArray (rawData);
			IntPtr native_outData = JNIEnv.NewArray (outData);
			IntPtr native_outDataLen = JNIEnv.NewArray (outDataLen);
			IntPtr native_outKsn = JNIEnv.NewArray (outKsn);
			IntPtr native_KsnLen = JNIEnv.NewArray (KsnLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [8];
				__args [0] = new JniArgumentValue (keyType);
				__args [1] = new JniArgumentValue (keySetNum);
				__args [2] = new JniArgumentValue (native_rawData);
				__args [3] = new JniArgumentValue (rawDataLen);
				__args [4] = new JniArgumentValue (native_outData);
				__args [5] = new JniArgumentValue (native_outDataLen);
				__args [6] = new JniArgumentValue (native_outKsn);
				__args [7] = new JniArgumentValue (native_KsnLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (rawData != null) {
					JNIEnv.CopyArray (native_rawData, rawData);
					JNIEnv.DeleteLocalRef (native_rawData);
				}
				if (outData != null) {
					JNIEnv.CopyArray (native_outData, outData);
					JNIEnv.DeleteLocalRef (native_outData);
				}
				if (outDataLen != null) {
					JNIEnv.CopyArray (native_outDataLen, outDataLen);
					JNIEnv.DeleteLocalRef (native_outDataLen);
				}
				if (outKsn != null) {
					JNIEnv.CopyArray (native_outKsn, outKsn);
					JNIEnv.DeleteLocalRef (native_outKsn);
				}
				if (KsnLen != null) {
					JNIEnv.CopyArray (native_KsnLen, KsnLen);
					JNIEnv.DeleteLocalRef (native_KsnLen);
				}
				global::System.GC.KeepAlive (rawData);
				global::System.GC.KeepAlive (outData);
				global::System.GC.KeepAlive (outDataLen);
				global::System.GC.KeepAlive (outKsn);
				global::System.GC.KeepAlive (KsnLen);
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.EndPinInputEvent (e);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='endPinInputEvent' and count(parameter)=1 and parameter[1][@type='int']]"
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='generateRandomData' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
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

		static Delegate cb_getCAStatus_arrayBarrayI;
#pragma warning disable 0169
		static Delegate GetGetCAStatus_arrayBarrayIHandler ()
		{
			if (cb_getCAStatus_arrayBarrayI == null)
				cb_getCAStatus_arrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_GetCAStatus_arrayBarrayI);
			return cb_getCAStatus_arrayBarrayI;
		}

		static int n_GetCAStatus_arrayBarrayI (IntPtr jnienv, IntPtr native__this, IntPtr native_st, IntPtr native_stLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var st = (byte[]) JNIEnv.GetArray (native_st, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var stLen = (int[]) JNIEnv.GetArray (native_stLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.GetCAStatus (st, stLen);
			if (st != null)
				JNIEnv.CopyArray (st, native_st);
			if (stLen != null)
				JNIEnv.CopyArray (stLen, native_stLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='getCAStatus' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='int[]']]"
		[Register ("getCAStatus", "([B[I)I", "GetGetCAStatus_arrayBarrayIHandler")]
		public virtual unsafe int GetCAStatus (byte[] st, int[] stLen)
		{
			const string __id = "getCAStatus.([B[I)I";
			IntPtr native_st = JNIEnv.NewArray (st);
			IntPtr native_stLen = JNIEnv.NewArray (stLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_st);
				__args [1] = new JniArgumentValue (native_stLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (st != null) {
					JNIEnv.CopyArray (native_st, st);
					JNIEnv.DeleteLocalRef (native_st);
				}
				if (stLen != null) {
					JNIEnv.CopyArray (native_stLen, stLen);
					JNIEnv.DeleteLocalRef (native_stLen);
				}
				global::System.GC.KeepAlive (st);
				global::System.GC.KeepAlive (stLen);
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='getFirmwareVersion' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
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

		static Delegate cb_getPinBlock_IIarrayBILjava_lang_String_JLandroid_device_SEManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetGetPinBlock_IIarrayBILjava_lang_String_JLandroid_device_SEManager_PedInputListener_Handler ()
		{
			if (cb_getPinBlock_IIarrayBILjava_lang_String_JLandroid_device_SEManager_PedInputListener_ == null)
				cb_getPinBlock_IIarrayBILjava_lang_String_JLandroid_device_SEManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILILJL_I) n_GetPinBlock_IIarrayBILjava_lang_String_JLandroid_device_SEManager_PedInputListener_);
			return cb_getPinBlock_IIarrayBILjava_lang_String_JLandroid_device_SEManager_PedInputListener_;
		}

		static int n_GetPinBlock_IIarrayBILjava_lang_String_JLandroid_device_SEManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, int KeyUsage, int PINKeyNo, IntPtr native_CustomerData, int CustomerDataLen, IntPtr native_message, long timeOut, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var CustomerData = (byte[]) JNIEnv.GetArray (native_CustomerData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var message = JNIEnv.GetString (native_message, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.SEManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.SEManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.GetPinBlock (KeyUsage, PINKeyNo, CustomerData, CustomerDataLen, message, timeOut, listener);
			if (CustomerData != null)
				JNIEnv.CopyArray (CustomerData, native_CustomerData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='getPinBlock' and count(parameter)=7 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='java.lang.String'] and parameter[6][@type='long'] and parameter[7][@type='android.device.SEManager.PedInputListener']]"
		[Register ("getPinBlock", "(II[BILjava/lang/String;JLandroid/device/SEManager$PedInputListener;)I", "GetGetPinBlock_IIarrayBILjava_lang_String_JLandroid_device_SEManager_PedInputListener_Handler")]
		public virtual unsafe int GetPinBlock (int KeyUsage, int PINKeyNo, byte[] CustomerData, int CustomerDataLen, string message, long timeOut, global::Android.Device.SEManager.IPedInputListener listener)
		{
			const string __id = "getPinBlock.(II[BILjava/lang/String;JLandroid/device/SEManager$PedInputListener;)I";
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

		static Delegate cb_getPinBlockEx_Landroid_os_Bundle_Landroid_device_SEManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetGetPinBlockEx_Landroid_os_Bundle_Landroid_device_SEManager_PedInputListener_Handler ()
		{
			if (cb_getPinBlockEx_Landroid_os_Bundle_Landroid_device_SEManager_PedInputListener_ == null)
				cb_getPinBlockEx_Landroid_os_Bundle_Landroid_device_SEManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_GetPinBlockEx_Landroid_os_Bundle_Landroid_device_SEManager_PedInputListener_);
			return cb_getPinBlockEx_Landroid_os_Bundle_Landroid_device_SEManager_PedInputListener_;
		}

		static int n_GetPinBlockEx_Landroid_os_Bundle_Landroid_device_SEManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, IntPtr native_bundle, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bundle = global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (native_bundle, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.SEManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.SEManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.GetPinBlockEx (bundle, listener);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='getPinBlockEx' and count(parameter)=2 and parameter[1][@type='android.os.Bundle'] and parameter[2][@type='android.device.SEManager.PedInputListener']]"
		[Register ("getPinBlockEx", "(Landroid/os/Bundle;Landroid/device/SEManager$PedInputListener;)I", "GetGetPinBlockEx_Landroid_os_Bundle_Landroid_device_SEManager_PedInputListener_Handler")]
		public virtual unsafe int GetPinBlockEx (global::Android.OS.Bundle bundle, global::Android.Device.SEManager.IPedInputListener listener)
		{
			const string __id = "getPinBlockEx.(Landroid/os/Bundle;Landroid/device/SEManager$PedInputListener;)I";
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bundle = global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (native_bundle, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.OS.IInputActionListener)global::Java.Lang.Object.GetObject<global::Android.OS.IInputActionListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.GetPinBlockEx (bundle, listener);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='getPinBlockEx' and count(parameter)=2 and parameter[1][@type='android.os.Bundle'] and parameter[2][@type='android.os.IInputActionListener']]"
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

		static Delegate cb_getPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_SEManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetGetPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_SEManager_PedInputListener_Handler ()
		{
			if (cb_getPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_SEManager_PedInputListener_ == null)
				cb_getPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_SEManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILILJLL_I) n_GetPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_SEManager_PedInputListener_);
			return cb_getPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_SEManager_PedInputListener_;
		}

		static int n_GetPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_SEManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, int KeyUsage, int PINKeyNo, IntPtr native_CustomerData, int CustomerDataLen, IntPtr native_message, long timeOut, IntPtr native_supportPinLen, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var CustomerData = (byte[]) JNIEnv.GetArray (native_CustomerData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var message = JNIEnv.GetString (native_message, JniHandleOwnership.DoNotTransfer);
			var supportPinLen = JNIEnv.GetString (native_supportPinLen, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.SEManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.SEManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.GetPinBlockEx (KeyUsage, PINKeyNo, CustomerData, CustomerDataLen, message, timeOut, supportPinLen, listener);
			if (CustomerData != null)
				JNIEnv.CopyArray (CustomerData, native_CustomerData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='getPinBlockEx' and count(parameter)=8 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int'] and parameter[5][@type='java.lang.String'] and parameter[6][@type='long'] and parameter[7][@type='java.lang.String'] and parameter[8][@type='android.device.SEManager.PedInputListener']]"
		[Register ("getPinBlockEx", "(II[BILjava/lang/String;JLjava/lang/String;Landroid/device/SEManager$PedInputListener;)I", "GetGetPinBlockEx_IIarrayBILjava_lang_String_JLjava_lang_String_Landroid_device_SEManager_PedInputListener_Handler")]
		public virtual unsafe int GetPinBlockEx (int KeyUsage, int PINKeyNo, byte[] CustomerData, int CustomerDataLen, string message, long timeOut, string supportPinLen, global::Android.Device.SEManager.IPedInputListener listener)
		{
			const string __id = "getPinBlockEx.(II[BILjava/lang/String;JLjava/lang/String;Landroid/device/SEManager$PedInputListener;)I";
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='getRTC' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='getStatus' and count(parameter)=2 and parameter[1][@type='byte[]'] and parameter[2][@type='byte[]']]"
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

		static Delegate cb_initPinPad_I;
#pragma warning disable 0169
		static Delegate GetInitPinPad_IHandler ()
		{
			if (cb_initPinPad_I == null)
				cb_initPinPad_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_InitPinPad_I);
			return cb_initPinPad_I;
		}

		static int n_InitPinPad_I (IntPtr jnienv, IntPtr native__this, int type)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.InitPinPad (type);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='initPinPad' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("initPinPad", "(I)I", "GetInitPinPad_IHandler")]
		public virtual unsafe int InitPinPad (int type)
		{
			const string __id = "initPinPad.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (type);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Open ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='open' and count(parameter)=0]"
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

		static Delegate cb_pciGetMac_BIarrayBarrayBB;
#pragma warning disable 0169
		static Delegate GetPciGetMac_BIarrayBarrayBBHandler ()
		{
			if (cb_pciGetMac_BIarrayBarrayBB == null)
				cb_pciGetMac_BIarrayBarrayBB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPBILLB_I) n_PciGetMac_BIarrayBarrayBB);
			return cb_pciGetMac_BIarrayBarrayBB;
		}

		static int n_PciGetMac_BIarrayBarrayBB (IntPtr jnienv, IntPtr native__this, sbyte mackey_n, int inlen, IntPtr native_indata, IntPtr native_macout, sbyte mode)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var indata = (byte[]) JNIEnv.GetArray (native_indata, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var macout = (byte[]) JNIEnv.GetArray (native_macout, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.PciGetMac (mackey_n, inlen, indata, macout, mode);
			if (indata != null)
				JNIEnv.CopyArray (indata, native_indata);
			if (macout != null)
				JNIEnv.CopyArray (macout, native_macout);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='pciGetMac' and count(parameter)=5 and parameter[1][@type='byte'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='byte[]'] and parameter[5][@type='byte']]"
		[Register ("pciGetMac", "(BI[B[BB)I", "GetPciGetMac_BIarrayBarrayBBHandler")]
		public virtual unsafe int PciGetMac (sbyte mackey_n, int inlen, byte[] indata, byte[] macout, sbyte mode)
		{
			const string __id = "pciGetMac.(BI[B[BB)I";
			IntPtr native_indata = JNIEnv.NewArray (indata);
			IntPtr native_macout = JNIEnv.NewArray (macout);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (mackey_n);
				__args [1] = new JniArgumentValue (inlen);
				__args [2] = new JniArgumentValue (native_indata);
				__args [3] = new JniArgumentValue (native_macout);
				__args [4] = new JniArgumentValue (mode);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (indata != null) {
					JNIEnv.CopyArray (native_indata, indata);
					JNIEnv.DeleteLocalRef (native_indata);
				}
				if (macout != null) {
					JNIEnv.CopyArray (native_macout, macout);
					JNIEnv.DeleteLocalRef (native_macout);
				}
				global::System.GC.KeepAlive (indata);
				global::System.GC.KeepAlive (macout);
			}
		}

		static Delegate cb_pciWriteMKeyse_IBBBBarrayBarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetPciWriteMKeyse_IBBBBarrayBarrayBarrayBHandler ()
		{
			if (cb_pciWriteMKeyse_IBBBBarrayBarrayBarrayB == null)
				cb_pciWriteMKeyse_IBBBBarrayBarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIBBBBLLL_I) n_PciWriteMKeyse_IBBBBarrayBarrayBarrayB);
			return cb_pciWriteMKeyse_IBBBBarrayBarrayBarrayB;
		}

		static int n_PciWriteMKeyse_IBBBBarrayBarrayBarrayB (IntPtr jnienv, IntPtr native__this, int isPtk, sbyte app_no, sbyte key_type, sbyte key_no, sbyte key_len, IntPtr native_key_data, IntPtr native_appname, IntPtr native_mac)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var key_data = (byte[]) JNIEnv.GetArray (native_key_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var appname = (byte[]) JNIEnv.GetArray (native_appname, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var mac = (byte[]) JNIEnv.GetArray (native_mac, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.PciWriteMKeyse (isPtk, app_no, key_type, key_no, key_len, key_data, appname, mac);
			if (key_data != null)
				JNIEnv.CopyArray (key_data, native_key_data);
			if (appname != null)
				JNIEnv.CopyArray (appname, native_appname);
			if (mac != null)
				JNIEnv.CopyArray (mac, native_mac);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='pciWriteMKeyse' and count(parameter)=8 and parameter[1][@type='int'] and parameter[2][@type='byte'] and parameter[3][@type='byte'] and parameter[4][@type='byte'] and parameter[5][@type='byte'] and parameter[6][@type='byte[]'] and parameter[7][@type='byte[]'] and parameter[8][@type='byte[]']]"
		[Register ("pciWriteMKeyse", "(IBBBB[B[B[B)I", "GetPciWriteMKeyse_IBBBBarrayBarrayBarrayBHandler")]
		public virtual unsafe int PciWriteMKeyse (int isPtk, sbyte app_no, sbyte key_type, sbyte key_no, sbyte key_len, byte[] key_data, byte[] appname, byte[] mac)
		{
			const string __id = "pciWriteMKeyse.(IBBBB[B[B[B)I";
			IntPtr native_key_data = JNIEnv.NewArray (key_data);
			IntPtr native_appname = JNIEnv.NewArray (appname);
			IntPtr native_mac = JNIEnv.NewArray (mac);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [8];
				__args [0] = new JniArgumentValue (isPtk);
				__args [1] = new JniArgumentValue (app_no);
				__args [2] = new JniArgumentValue (key_type);
				__args [3] = new JniArgumentValue (key_no);
				__args [4] = new JniArgumentValue (key_len);
				__args [5] = new JniArgumentValue (native_key_data);
				__args [6] = new JniArgumentValue (native_appname);
				__args [7] = new JniArgumentValue (native_mac);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (key_data != null) {
					JNIEnv.CopyArray (native_key_data, key_data);
					JNIEnv.DeleteLocalRef (native_key_data);
				}
				if (appname != null) {
					JNIEnv.CopyArray (native_appname, appname);
					JNIEnv.DeleteLocalRef (native_appname);
				}
				if (mac != null) {
					JNIEnv.CopyArray (native_mac, mac);
					JNIEnv.DeleteLocalRef (native_mac);
				}
				global::System.GC.KeepAlive (key_data);
				global::System.GC.KeepAlive (appname);
				global::System.GC.KeepAlive (mac);
			}
		}

		static Delegate cb_pciWriteSKeyse_IBBBarrayBarrayBBB;
#pragma warning disable 0169
		static Delegate GetPciWriteSKeyse_IBBBarrayBarrayBBBHandler ()
		{
			if (cb_pciWriteSKeyse_IBBBarrayBarrayBBB == null)
				cb_pciWriteSKeyse_IBBBarrayBarrayBBB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIBBBLLBB_I) n_PciWriteSKeyse_IBBBarrayBarrayBBB);
			return cb_pciWriteSKeyse_IBBBarrayBarrayBBB;
		}

		static int n_PciWriteSKeyse_IBBBarrayBarrayBBB (IntPtr jnienv, IntPtr native__this, int isPtk, sbyte key_type, sbyte key_no, sbyte key_len, IntPtr native_key_data, IntPtr native_key_crc, sbyte mode, sbyte mkey_no)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var key_data = (byte[]) JNIEnv.GetArray (native_key_data, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var key_crc = (byte[]) JNIEnv.GetArray (native_key_crc, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.PciWriteSKeyse (isPtk, key_type, key_no, key_len, key_data, key_crc, mode, mkey_no);
			if (key_data != null)
				JNIEnv.CopyArray (key_data, native_key_data);
			if (key_crc != null)
				JNIEnv.CopyArray (key_crc, native_key_crc);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='pciWriteSKeyse' and count(parameter)=8 and parameter[1][@type='int'] and parameter[2][@type='byte'] and parameter[3][@type='byte'] and parameter[4][@type='byte'] and parameter[5][@type='byte[]'] and parameter[6][@type='byte[]'] and parameter[7][@type='byte'] and parameter[8][@type='byte']]"
		[Register ("pciWriteSKeyse", "(IBBB[B[BBB)I", "GetPciWriteSKeyse_IBBBarrayBarrayBBBHandler")]
		public virtual unsafe int PciWriteSKeyse (int isPtk, sbyte key_type, sbyte key_no, sbyte key_len, byte[] key_data, byte[] key_crc, sbyte mode, sbyte mkey_no)
		{
			const string __id = "pciWriteSKeyse.(IBBB[B[BBB)I";
			IntPtr native_key_data = JNIEnv.NewArray (key_data);
			IntPtr native_key_crc = JNIEnv.NewArray (key_crc);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [8];
				__args [0] = new JniArgumentValue (isPtk);
				__args [1] = new JniArgumentValue (key_type);
				__args [2] = new JniArgumentValue (key_no);
				__args [3] = new JniArgumentValue (key_len);
				__args [4] = new JniArgumentValue (native_key_data);
				__args [5] = new JniArgumentValue (native_key_crc);
				__args [6] = new JniArgumentValue (mode);
				__args [7] = new JniArgumentValue (mkey_no);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (key_data != null) {
					JNIEnv.CopyArray (native_key_data, key_data);
					JNIEnv.DeleteLocalRef (native_key_data);
				}
				if (key_crc != null) {
					JNIEnv.CopyArray (native_key_crc, key_crc);
					JNIEnv.DeleteLocalRef (native_key_crc);
				}
				global::System.GC.KeepAlive (key_data);
				global::System.GC.KeepAlive (key_crc);
			}
		}

		static Delegate cb_readCA_IIIarrayBarrayI;
#pragma warning disable 0169
		static Delegate GetReadCA_IIIarrayBarrayIHandler ()
		{
			if (cb_readCA_IIIarrayBarrayI == null)
				cb_readCA_IIIarrayBarrayI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILL_I) n_ReadCA_IIIarrayBarrayI);
			return cb_readCA_IIIarrayBarrayI;
		}

		static int n_ReadCA_IIIarrayBarrayI (IntPtr jnienv, IntPtr native__this, int format, int type, int index, IntPtr native_responseData, IntPtr native_resLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var responseData = (byte[]) JNIEnv.GetArray (native_responseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var resLen = (int[]) JNIEnv.GetArray (native_resLen, JniHandleOwnership.DoNotTransfer, typeof (int));
			int __ret = __this.ReadCA (format, type, index, responseData, resLen);
			if (responseData != null)
				JNIEnv.CopyArray (responseData, native_responseData);
			if (resLen != null)
				JNIEnv.CopyArray (resLen, native_resLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='readCA' and count(parameter)=5 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int[]']]"
		[Register ("readCA", "(III[B[I)I", "GetReadCA_IIIarrayBarrayIHandler")]
		public virtual unsafe int ReadCA (int format, int type, int index, byte[] responseData, int[] resLen)
		{
			const string __id = "readCA.(III[B[I)I";
			IntPtr native_responseData = JNIEnv.NewArray (responseData);
			IntPtr native_resLen = JNIEnv.NewArray (resLen);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (format);
				__args [1] = new JniArgumentValue (type);
				__args [2] = new JniArgumentValue (index);
				__args [3] = new JniArgumentValue (native_responseData);
				__args [4] = new JniArgumentValue (native_resLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (responseData != null) {
					JNIEnv.CopyArray (native_responseData, responseData);
					JNIEnv.DeleteLocalRef (native_responseData);
				}
				if (resLen != null) {
					JNIEnv.CopyArray (native_resLen, resLen);
					JNIEnv.DeleteLocalRef (native_resLen);
				}
				global::System.GC.KeepAlive (responseData);
				global::System.GC.KeepAlive (resLen);
			}
		}

		static Delegate cb_readCert_IIIarrayB;
#pragma warning disable 0169
		static Delegate GetReadCert_IIIarrayBHandler ()
		{
			if (cb_readCert_IIIarrayB == null)
				cb_readCert_IIIarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIL_I) n_ReadCert_IIIarrayB);
			return cb_readCert_IIIarrayB;
		}

		static int n_ReadCert_IIIarrayB (IntPtr jnienv, IntPtr native__this, int type, int index, int coding, IntPtr native_key)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var key = (byte[]) JNIEnv.GetArray (native_key, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ReadCert (type, index, coding, key);
			if (key != null)
				JNIEnv.CopyArray (key, native_key);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='readCert' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]']]"
		[Register ("readCert", "(III[B)I", "GetReadCert_IIIarrayBHandler")]
		public virtual unsafe int ReadCert (int type, int index, int coding, byte[] key)
		{
			const string __id = "readCert.(III[B)I";
			IntPtr native_key = JNIEnv.NewArray (key);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (type);
				__args [1] = new JniArgumentValue (index);
				__args [2] = new JniArgumentValue (coding);
				__args [3] = new JniArgumentValue (native_key);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (key != null) {
					JNIEnv.CopyArray (native_key, key);
					JNIEnv.DeleteLocalRef (native_key);
				}
				global::System.GC.KeepAlive (key);
			}
		}

		static Delegate cb_readKey_IIarrayBarrayB;
#pragma warning disable 0169
		static Delegate GetReadKey_IIarrayBarrayBHandler ()
		{
			if (cb_readKey_IIarrayBarrayB == null)
				cb_readKey_IIarrayBarrayB = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIILL_I) n_ReadKey_IIarrayBarrayB);
			return cb_readKey_IIarrayBarrayB;
		}

		static int n_ReadKey_IIarrayBarrayB (IntPtr jnienv, IntPtr native__this, int KeyUsage, int KeyNo, IntPtr native_ResponseData, IntPtr native_ResLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ResponseData = (byte[]) JNIEnv.GetArray (native_ResponseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var ResLen = (byte[]) JNIEnv.GetArray (native_ResLen, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.ReadKey (KeyUsage, KeyNo, ResponseData, ResLen);
			if (ResponseData != null)
				JNIEnv.CopyArray (ResponseData, native_ResponseData);
			if (ResLen != null)
				JNIEnv.CopyArray (ResLen, native_ResLen);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='readKey' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='byte[]']]"
		[Register ("readKey", "(II[B[B)I", "GetReadKey_IIarrayBarrayBHandler")]
		public virtual unsafe int ReadKey (int KeyUsage, int KeyNo, byte[] ResponseData, byte[] ResLen)
		{
			const string __id = "readKey.(II[B[B)I";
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

		static Delegate cb_removePedInputListener_Landroid_device_SEManager_PedInputListener_;
#pragma warning disable 0169
		static Delegate GetRemovePedInputListener_Landroid_device_SEManager_PedInputListener_Handler ()
		{
			if (cb_removePedInputListener_Landroid_device_SEManager_PedInputListener_ == null)
				cb_removePedInputListener_Landroid_device_SEManager_PedInputListener_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_RemovePedInputListener_Landroid_device_SEManager_PedInputListener_);
			return cb_removePedInputListener_Landroid_device_SEManager_PedInputListener_;
		}

		static void n_RemovePedInputListener_Landroid_device_SEManager_PedInputListener_ (IntPtr jnienv, IntPtr native__this, IntPtr native_listener)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var listener = (global::Android.Device.SEManager.IPedInputListener)global::Java.Lang.Object.GetObject<global::Android.Device.SEManager.IPedInputListener> (native_listener, JniHandleOwnership.DoNotTransfer);
			__this.RemovePedInputListener (listener);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='removePedInputListener' and count(parameter)=1 and parameter[1][@type='android.device.SEManager.PedInputListener']]"
		[Register ("removePedInputListener", "(Landroid/device/SEManager$PedInputListener;)V", "GetRemovePedInputListener_Landroid_device_SEManager_PedInputListener_Handler")]
		public virtual unsafe void RemovePedInputListener (global::Android.Device.SEManager.IPedInputListener listener)
		{
			const string __id = "removePedInputListener.(Landroid/device/SEManager$PedInputListener;)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue ((listener == null) ? IntPtr.Zero : ((global::Java.Lang.Object) listener).Handle);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				global::System.GC.KeepAlive (listener);
			}
		}

		static Delegate cb_setBeeper_III;
#pragma warning disable 0169
		static Delegate GetSetBeeper_IIIHandler ()
		{
			if (cb_setBeeper_III == null)
				cb_setBeeper_III = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIII_I) n_SetBeeper_III);
			return cb_setBeeper_III;
		}

		static int n_SetBeeper_III (IntPtr jnienv, IntPtr native__this, int cnts, int freq, int time)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.SetBeeper (cnts, freq, time);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='setBeeper' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int']]"
		[Register ("setBeeper", "(III)I", "GetSetBeeper_IIIHandler")]
		public virtual unsafe int SetBeeper (int cnts, int freq, int time)
		{
			const string __id = "setBeeper.(III)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (cnts);
				__args [1] = new JniArgumentValue (freq);
				__args [2] = new JniArgumentValue (time);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.SetIndicatorLED (id, onoff);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='setIndicatorLED' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='setRTC' and count(parameter)=4 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='byte[]']]"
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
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

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='setSuspendTimeout' and count(parameter)=3 and parameter[1][@type='int'] and parameter[2][@type='byte[]'] and parameter[3][@type='byte[]']]"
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

		static Delegate cb_verifyCertSign_arrayBIarrayBI;
#pragma warning disable 0169
		static Delegate GetVerifyCertSign_arrayBIarrayBIHandler ()
		{
			if (cb_verifyCertSign_arrayBIarrayBI == null)
				cb_verifyCertSign_arrayBIarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLILI_I) n_VerifyCertSign_arrayBIarrayBI);
			return cb_verifyCertSign_arrayBIarrayBI;
		}

		static int n_VerifyCertSign_arrayBIarrayBI (IntPtr jnienv, IntPtr native__this, IntPtr native_msgDigest, int msglen, IntPtr native_sign, int signlen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var msgDigest = (byte[]) JNIEnv.GetArray (native_msgDigest, JniHandleOwnership.DoNotTransfer, typeof (byte));
			var sign = (byte[]) JNIEnv.GetArray (native_sign, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.VerifyCertSign (msgDigest, msglen, sign, signlen);
			if (msgDigest != null)
				JNIEnv.CopyArray (msgDigest, native_msgDigest);
			if (sign != null)
				JNIEnv.CopyArray (sign, native_sign);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='verifyCertSign' and count(parameter)=4 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='byte[]'] and parameter[4][@type='int']]"
		[Register ("verifyCertSign", "([BI[BI)I", "GetVerifyCertSign_arrayBIarrayBIHandler")]
		public virtual unsafe int VerifyCertSign (byte[] msgDigest, int msglen, byte[] sign, int signlen)
		{
			const string __id = "verifyCertSign.([BI[BI)I";
			IntPtr native_msgDigest = JNIEnv.NewArray (msgDigest);
			IntPtr native_sign = JNIEnv.NewArray (sign);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [4];
				__args [0] = new JniArgumentValue (native_msgDigest);
				__args [1] = new JniArgumentValue (msglen);
				__args [2] = new JniArgumentValue (native_sign);
				__args [3] = new JniArgumentValue (signlen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (msgDigest != null) {
					JNIEnv.CopyArray (native_msgDigest, msgDigest);
					JNIEnv.DeleteLocalRef (native_msgDigest);
				}
				if (sign != null) {
					JNIEnv.CopyArray (native_sign, sign);
					JNIEnv.DeleteLocalRef (native_sign);
				}
				global::System.GC.KeepAlive (msgDigest);
				global::System.GC.KeepAlive (sign);
			}
		}

		static Delegate cb_writeCA_IIIarrayBI;
#pragma warning disable 0169
		static Delegate GetWriteCA_IIIarrayBIHandler ()
		{
			if (cb_writeCA_IIIarrayBI == null)
				cb_writeCA_IIIarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILI_I) n_WriteCA_IIIarrayBI);
			return cb_writeCA_IIIarrayBI;
		}

		static int n_WriteCA_IIIarrayBI (IntPtr jnienv, IntPtr native__this, int format, int type, int index, IntPtr native_responseData, int resLen)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var responseData = (byte[]) JNIEnv.GetArray (native_responseData, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.WriteCA (format, type, index, responseData, resLen);
			if (responseData != null)
				JNIEnv.CopyArray (responseData, native_responseData);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='writeCA' and count(parameter)=5 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int']]"
		[Register ("writeCA", "(III[BI)I", "GetWriteCA_IIIarrayBIHandler")]
		public virtual unsafe int WriteCA (int format, int type, int index, byte[] responseData, int resLen)
		{
			const string __id = "writeCA.(III[BI)I";
			IntPtr native_responseData = JNIEnv.NewArray (responseData);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (format);
				__args [1] = new JniArgumentValue (type);
				__args [2] = new JniArgumentValue (index);
				__args [3] = new JniArgumentValue (native_responseData);
				__args [4] = new JniArgumentValue (resLen);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (responseData != null) {
					JNIEnv.CopyArray (native_responseData, responseData);
					JNIEnv.DeleteLocalRef (native_responseData);
				}
				global::System.GC.KeepAlive (responseData);
			}
		}

		static Delegate cb_writeCert_IIIarrayBI;
#pragma warning disable 0169
		static Delegate GetWriteCert_IIIarrayBIHandler ()
		{
			if (cb_writeCert_IIIarrayBI == null)
				cb_writeCert_IIIarrayBI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIILI_I) n_WriteCert_IIIarrayBI);
			return cb_writeCert_IIIarrayBI;
		}

		static int n_WriteCert_IIIarrayBI (IntPtr jnienv, IntPtr native__this, int type, int index, int coding, IntPtr native_key, int len)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.SEManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var key = (byte[]) JNIEnv.GetArray (native_key, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.WriteCert (type, index, coding, key, len);
			if (key != null)
				JNIEnv.CopyArray (key, native_key);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='SEManager']/method[@name='writeCert' and count(parameter)=5 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='byte[]'] and parameter[5][@type='int']]"
		[Register ("writeCert", "(III[BI)I", "GetWriteCert_IIIarrayBIHandler")]
		public virtual unsafe int WriteCert (int type, int index, int coding, byte[] key, int len)
		{
			const string __id = "writeCert.(III[BI)I";
			IntPtr native_key = JNIEnv.NewArray (key);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (type);
				__args [1] = new JniArgumentValue (index);
				__args [2] = new JniArgumentValue (coding);
				__args [3] = new JniArgumentValue (native_key);
				__args [4] = new JniArgumentValue (len);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (key != null) {
					JNIEnv.CopyArray (native_key, key);
					JNIEnv.DeleteLocalRef (native_key);
				}
				global::System.GC.KeepAlive (key);
			}
		}

		#region "Event implementation for Android.Device.SEManager.IPedInputListener"

		public event EventHandler<global::Android.Device.SEManager.PedInputEventArgs> PedInput {
			add {
				global::Java.Interop.EventHelper.AddEventHandler<global::Android.Device.SEManager.IPedInputListener, global::Android.Device.SEManager.IPedInputListenerImplementor>(
				ref weak_implementor_AddPedInputListener,
				__CreateIPedInputListenerImplementor,
				AddPedInputListener,
				__h => __h.Handler += value);
			}
			remove {
				global::Java.Interop.EventHelper.RemoveEventHandler<global::Android.Device.SEManager.IPedInputListener, global::Android.Device.SEManager.IPedInputListenerImplementor>(
				ref weak_implementor_AddPedInputListener,
				global::Android.Device.SEManager.IPedInputListenerImplementor.__IsEmpty,
				__v => RemovePedInputListener (__v),
				__h => __h.Handler -= value);
			}
		}

		WeakReference weak_implementor_AddPedInputListener;

		global::Android.Device.SEManager.IPedInputListenerImplementor __CreateIPedInputListenerImplementor ()
		{
			return new global::Android.Device.SEManager.IPedInputListenerImplementor (this);
		}

		#endregion

	}
}
