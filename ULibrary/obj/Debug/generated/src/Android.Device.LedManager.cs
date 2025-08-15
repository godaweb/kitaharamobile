using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='LedManager']"
	[global::Android.Runtime.Register ("android/device/LedManager", DoNotGenerateAcw=true)]
	public partial class LedManager : global::Java.Lang.Object {
		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/LedManager", typeof (LedManager));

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

		protected LedManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='LedManager']/constructor[@name='LedManager' and count(parameter)=0]"
		[Register (".ctor", "()V", "")]
		public unsafe LedManager () : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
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

		static Delegate cb_enableLedIndicator_Landroid_device_Led_Z;
#pragma warning disable 0169
		static Delegate GetEnableLedIndicator_Landroid_device_Led_ZHandler ()
		{
			if (cb_enableLedIndicator_Landroid_device_Led_Z == null)
				cb_enableLedIndicator_Landroid_device_Led_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLZ_V) n_EnableLedIndicator_Landroid_device_Led_Z);
			return cb_enableLedIndicator_Landroid_device_Led_Z;
		}

		static void n_EnableLedIndicator_Landroid_device_Led_Z (IntPtr jnienv, IntPtr native__this, IntPtr native_id, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.LedManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var id = global::Java.Lang.Object.GetObject<global::Android.Device.Led> (native_id, JniHandleOwnership.DoNotTransfer);
			__this.EnableLedIndicator (id, enable);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='LedManager']/method[@name='enableLedIndicator' and count(parameter)=2 and parameter[1][@type='android.device.Led'] and parameter[2][@type='boolean']]"
		[Register ("enableLedIndicator", "(Landroid/device/Led;Z)V", "GetEnableLedIndicator_Landroid_device_Led_ZHandler")]
		public virtual unsafe void EnableLedIndicator (global::Android.Device.Led id, bool enable)
		{
			const string __id = "enableLedIndicator.(Landroid/device/Led;Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue ((id == null) ? IntPtr.Zero : ((global::Java.Lang.Object) id).Handle);
				__args [1] = new JniArgumentValue (enable);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				global::System.GC.KeepAlive (id);
			}
		}

	}
}
