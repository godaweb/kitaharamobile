using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='UFSManager']"
	[global::Android.Runtime.Register ("android/device/UFSManager", DoNotGenerateAcw=true)]
	public partial class UFSManager : global::Java.Lang.Object {
		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/UFSManager", typeof (UFSManager));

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

		protected UFSManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='UFSManager']/constructor[@name='UFSManager' and count(parameter)=0]"
		[Register (".ctor", "()V", "")]
		public unsafe UFSManager () : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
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

		static Delegate cb_setBootanimation_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetBootanimation_Ljava_lang_String_Handler ()
		{
			if (cb_setBootanimation_Ljava_lang_String_ == null)
				cb_setBootanimation_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_SetBootanimation_Ljava_lang_String_);
			return cb_setBootanimation_Ljava_lang_String_;
		}

		static int n_SetBootanimation_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_Path)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.UFSManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var Path = JNIEnv.GetString (native_Path, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.SetBootanimation (Path);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='UFSManager']/method[@name='setBootanimation' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("setBootanimation", "(Ljava/lang/String;)I", "GetSetBootanimation_Ljava_lang_String_Handler")]
		public virtual unsafe int SetBootanimation (string Path)
		{
			const string __id = "setBootanimation.(Ljava/lang/String;)I";
			IntPtr native_Path = JNIEnv.NewString (Path);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_Path);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_Path);
			}
		}

		static Delegate cb_setBootanimationstate_I;
#pragma warning disable 0169
		static Delegate GetSetBootanimationstate_IHandler ()
		{
			if (cb_setBootanimationstate_I == null)
				cb_setBootanimationstate_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_SetBootanimationstate_I);
			return cb_setBootanimationstate_I;
		}

		static int n_SetBootanimationstate_I (IntPtr jnienv, IntPtr native__this, int state)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.UFSManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.SetBootanimationstate (state);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='UFSManager']/method[@name='setBootanimationstate' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("setBootanimationstate", "(I)I", "GetSetBootanimationstate_IHandler")]
		public virtual unsafe int SetBootanimationstate (int state)
		{
			const string __id = "setBootanimationstate.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (state);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_setCustomizeApp_Ljava_lang_String_arrayLjava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetCustomizeApp_Ljava_lang_String_arrayLjava_lang_String_Handler ()
		{
			if (cb_setCustomizeApp_Ljava_lang_String_arrayLjava_lang_String_ == null)
				cb_setCustomizeApp_Ljava_lang_String_arrayLjava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_SetCustomizeApp_Ljava_lang_String_arrayLjava_lang_String_);
			return cb_setCustomizeApp_Ljava_lang_String_arrayLjava_lang_String_;
		}

		static int n_SetCustomizeApp_Ljava_lang_String_arrayLjava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_dirPath, IntPtr native_fileName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.UFSManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var dirPath = JNIEnv.GetString (native_dirPath, JniHandleOwnership.DoNotTransfer);
			var fileName = (string[]) JNIEnv.GetArray (native_fileName, JniHandleOwnership.DoNotTransfer, typeof (string));
			int __ret = __this.SetCustomizeApp (dirPath, fileName);
			if (fileName != null)
				JNIEnv.CopyArray (fileName, native_fileName);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='UFSManager']/method[@name='setCustomizeApp' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='java.lang.String[]']]"
		[Register ("setCustomizeApp", "(Ljava/lang/String;[Ljava/lang/String;)I", "GetSetCustomizeApp_Ljava_lang_String_arrayLjava_lang_String_Handler")]
		public virtual unsafe int SetCustomizeApp (string dirPath, string[] fileName)
		{
			const string __id = "setCustomizeApp.(Ljava/lang/String;[Ljava/lang/String;)I";
			IntPtr native_dirPath = JNIEnv.NewString (dirPath);
			IntPtr native_fileName = JNIEnv.NewArray (fileName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_dirPath);
				__args [1] = new JniArgumentValue (native_fileName);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_dirPath);
				if (fileName != null) {
					JNIEnv.CopyArray (native_fileName, fileName);
					JNIEnv.DeleteLocalRef (native_fileName);
				}
				global::System.GC.KeepAlive (fileName);
			}
		}

		static Delegate cb_setSettingsXml_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetSettingsXml_Ljava_lang_String_Handler ()
		{
			if (cb_setSettingsXml_Ljava_lang_String_ == null)
				cb_setSettingsXml_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_SetSettingsXml_Ljava_lang_String_);
			return cb_setSettingsXml_Ljava_lang_String_;
		}

		static int n_SetSettingsXml_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_Path)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.UFSManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var Path = JNIEnv.GetString (native_Path, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.SetSettingsXml (Path);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='UFSManager']/method[@name='setSettingsXml' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("setSettingsXml", "(Ljava/lang/String;)I", "GetSetSettingsXml_Ljava_lang_String_Handler")]
		public virtual unsafe int SetSettingsXml (string Path)
		{
			const string __id = "setSettingsXml.(Ljava/lang/String;)I";
			IntPtr native_Path = JNIEnv.NewString (Path);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_Path);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_Path);
			}
		}

		static Delegate cb_setSplash_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetSplash_Ljava_lang_String_Handler ()
		{
			if (cb_setSplash_Ljava_lang_String_ == null)
				cb_setSplash_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_SetSplash_Ljava_lang_String_);
			return cb_setSplash_Ljava_lang_String_;
		}

		static int n_SetSplash_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_Path)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.UFSManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var Path = JNIEnv.GetString (native_Path, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.SetSplash (Path);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='UFSManager']/method[@name='setSplash' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("setSplash", "(Ljava/lang/String;)I", "GetSetSplash_Ljava_lang_String_Handler")]
		public virtual unsafe int SetSplash (string Path)
		{
			const string __id = "setSplash.(Ljava/lang/String;)I";
			IntPtr native_Path = JNIEnv.NewString (Path);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_Path);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_Path);
			}
		}

	}
}
