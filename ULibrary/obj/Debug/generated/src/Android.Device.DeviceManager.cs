using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']"
	[global::Android.Runtime.Register ("android/device/DeviceManager", DoNotGenerateAcw=true)]
	public partial class DeviceManager : global::Java.Lang.Object {
		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/DeviceManager", typeof (DeviceManager));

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

		protected DeviceManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/constructor[@name='DeviceManager' and count(parameter)=0]"
		[Register (".ctor", "()V", "")]
		public unsafe DeviceManager () : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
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

		static Delegate cb_getAdbStatus;
#pragma warning disable 0169
		static Delegate GetGetAdbStatusHandler ()
		{
			if (cb_getAdbStatus == null)
				cb_getAdbStatus = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetAdbStatus);
			return cb_getAdbStatus;
		}

		static int n_GetAdbStatus (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.AdbStatus;
		}
#pragma warning restore 0169

		public virtual unsafe int AdbStatus {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAdbStatus' and count(parameter)=0]"
			[Register ("getAdbStatus", "()I", "GetGetAdbStatusHandler")]
			get {
				const string __id = "getAdbStatus.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getAllAppsMemUsage;
#pragma warning disable 0169
		static Delegate GetGetAllAppsMemUsageHandler ()
		{
			if (cb_getAllAppsMemUsage == null)
				cb_getAllAppsMemUsage = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_J) n_GetAllAppsMemUsage);
			return cb_getAllAppsMemUsage;
		}

		static long n_GetAllAppsMemUsage (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.AllAppsMemUsage;
		}
#pragma warning restore 0169

		public virtual unsafe long AllAppsMemUsage {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAllAppsMemUsage' and count(parameter)=0]"
			[Register ("getAllAppsMemUsage", "()J", "GetGetAllAppsMemUsageHandler")]
			get {
				const string __id = "getAllAppsMemUsage.()J";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt64Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getAllAppsPowerUsage;
#pragma warning disable 0169
		static Delegate GetGetAllAppsPowerUsageHandler ()
		{
			if (cb_getAllAppsPowerUsage == null)
				cb_getAllAppsPowerUsage = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_D) n_GetAllAppsPowerUsage);
			return cb_getAllAppsPowerUsage;
		}

		static double n_GetAllAppsPowerUsage (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.AllAppsPowerUsage;
		}
#pragma warning restore 0169

		public virtual unsafe double AllAppsPowerUsage {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAllAppsPowerUsage' and count(parameter)=0]"
			[Register ("getAllAppsPowerUsage", "()D", "GetGetAllAppsPowerUsageHandler")]
			get {
				const string __id = "getAllAppsPowerUsage.()D";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualDoubleMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getAppsUseTimes;
#pragma warning disable 0169
		static Delegate GetGetAppsUseTimesHandler ()
		{
			if (cb_getAppsUseTimes == null)
				cb_getAppsUseTimes = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetAppsUseTimes);
			return cb_getAppsUseTimes;
		}

		static IntPtr n_GetAppsUseTimes (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.ToLocalJniHandle (__this.AppsUseTimes);
		}
#pragma warning restore 0169

		public virtual unsafe global::Android.OS.Bundle AppsUseTimes {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAppsUseTimes' and count(parameter)=0]"
			[Register ("getAppsUseTimes", "()Landroid/os/Bundle;", "GetGetAppsUseTimesHandler")]
			get {
				const string __id = "getAppsUseTimes.()Landroid/os/Bundle;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getAutoCallRecordPath;
#pragma warning disable 0169
		static Delegate GetGetAutoCallRecordPathHandler ()
		{
			if (cb_getAutoCallRecordPath == null)
				cb_getAutoCallRecordPath = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetAutoCallRecordPath);
			return cb_getAutoCallRecordPath;
		}

		static IntPtr n_GetAutoCallRecordPath (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.AutoCallRecordPath);
		}
#pragma warning restore 0169

		static Delegate cb_setAutoCallRecordPath_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetAutoCallRecordPath_Ljava_lang_String_Handler ()
		{
			if (cb_setAutoCallRecordPath_Ljava_lang_String_ == null)
				cb_setAutoCallRecordPath_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_SetAutoCallRecordPath_Ljava_lang_String_);
			return cb_setAutoCallRecordPath_Ljava_lang_String_;
		}

		static void n_SetAutoCallRecordPath_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_path)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var path = JNIEnv.GetString (native_path, JniHandleOwnership.DoNotTransfer);
			__this.AutoCallRecordPath = path;
		}
#pragma warning restore 0169

		public virtual unsafe string AutoCallRecordPath {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAutoCallRecordPath' and count(parameter)=0]"
			[Register ("getAutoCallRecordPath", "()Ljava/lang/String;", "GetGetAutoCallRecordPathHandler")]
			get {
				const string __id = "getAutoCallRecordPath.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setAutoCallRecordPath' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
			[Register ("setAutoCallRecordPath", "(Ljava/lang/String;)V", "GetSetAutoCallRecordPath_Ljava_lang_String_Handler")]
			set {
				const string __id = "setAutoCallRecordPath.(Ljava/lang/String;)V";
				IntPtr native_value = JNIEnv.NewString (value);
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (native_value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
					JNIEnv.DeleteLocalRef (native_value);
				}
			}
		}

		static Delegate cb_getAutoPopInputMethod;
#pragma warning disable 0169
		static Delegate GetGetAutoPopInputMethodHandler ()
		{
			if (cb_getAutoPopInputMethod == null)
				cb_getAutoPopInputMethod = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetAutoPopInputMethod);
			return cb_getAutoPopInputMethod;
		}

		static bool n_GetAutoPopInputMethod (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.AutoPopInputMethod;
		}
#pragma warning restore 0169

		static Delegate cb_setAutoPopInputMethod_Z;
#pragma warning disable 0169
		static Delegate GetSetAutoPopInputMethod_ZHandler ()
		{
			if (cb_setAutoPopInputMethod_Z == null)
				cb_setAutoPopInputMethod_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetAutoPopInputMethod_Z);
			return cb_setAutoPopInputMethod_Z;
		}

		static void n_SetAutoPopInputMethod_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.AutoPopInputMethod = enabled;
		}
#pragma warning restore 0169

		public virtual unsafe bool AutoPopInputMethod {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAutoPopInputMethod' and count(parameter)=0]"
			[Register ("getAutoPopInputMethod", "()Z", "GetGetAutoPopInputMethodHandler")]
			get {
				const string __id = "getAutoPopInputMethod.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setAutoPopInputMethod' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setAutoPopInputMethod", "(Z)V", "GetSetAutoPopInputMethod_ZHandler")]
			set {
				const string __id = "setAutoPopInputMethod.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getAutoRunningApp;
#pragma warning disable 0169
		static Delegate GetGetAutoRunningAppHandler ()
		{
			if (cb_getAutoRunningApp == null)
				cb_getAutoRunningApp = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetAutoRunningApp);
			return cb_getAutoRunningApp;
		}

		static IntPtr n_GetAutoRunningApp (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return global::Android.Runtime.JavaList<string>.ToLocalJniHandle (__this.AutoRunningApp);
		}
#pragma warning restore 0169

		public virtual unsafe global::System.Collections.Generic.IList<string> AutoRunningApp {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAutoRunningApp' and count(parameter)=0]"
			[Register ("getAutoRunningApp", "()Ljava/util/List;", "GetGetAutoRunningAppHandler")]
			get {
				const string __id = "getAutoRunningApp.()Ljava/util/List;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Android.Runtime.JavaList<string>.FromJniHandle (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getBTStatus;
#pragma warning disable 0169
		static Delegate GetGetBTStatusHandler ()
		{
			if (cb_getBTStatus == null)
				cb_getBTStatus = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetBTStatus);
			return cb_getBTStatus;
		}

		static int n_GetBTStatus (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.BTStatus;
		}
#pragma warning restore 0169

		public virtual unsafe int BTStatus {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getBTStatus' and count(parameter)=0]"
			[Register ("getBTStatus", "()I", "GetGetBTStatusHandler")]
			get {
				const string __id = "getBTStatus.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getBatteryInfo;
#pragma warning disable 0169
		static Delegate GetGetBatteryInfoHandler ()
		{
			if (cb_getBatteryInfo == null)
				cb_getBatteryInfo = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetBatteryInfo);
			return cb_getBatteryInfo;
		}

		static IntPtr n_GetBatteryInfo (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.ToLocalJniHandle (__this.BatteryInfo);
		}
#pragma warning restore 0169

		public virtual unsafe global::Android.OS.Bundle BatteryInfo {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getBatteryInfo' and count(parameter)=0]"
			[Register ("getBatteryInfo", "()Landroid/os/Bundle;", "GetGetBatteryInfoHandler")]
			get {
				const string __id = "getBatteryInfo.()Landroid/os/Bundle;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getCCZCBTWhiteList;
#pragma warning disable 0169
		static Delegate GetGetCCZCBTWhiteListHandler ()
		{
			if (cb_getCCZCBTWhiteList == null)
				cb_getCCZCBTWhiteList = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetCCZCBTWhiteList);
			return cb_getCCZCBTWhiteList;
		}

		static IntPtr n_GetCCZCBTWhiteList (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return global::Android.Runtime.JavaList<string>.ToLocalJniHandle (__this.CCZCBTWhiteList);
		}
#pragma warning restore 0169

		public virtual unsafe global::System.Collections.Generic.IList<string> CCZCBTWhiteList {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getCCZCBTWhiteList' and count(parameter)=0]"
			[Register ("getCCZCBTWhiteList", "()Ljava/util/List;", "GetGetCCZCBTWhiteListHandler")]
			get {
				const string __id = "getCCZCBTWhiteList.()Ljava/util/List;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Android.Runtime.JavaList<string>.FromJniHandle (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getCCZCPkgWhiteList;
#pragma warning disable 0169
		static Delegate GetGetCCZCPkgWhiteListHandler ()
		{
			if (cb_getCCZCPkgWhiteList == null)
				cb_getCCZCPkgWhiteList = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetCCZCPkgWhiteList);
			return cb_getCCZCPkgWhiteList;
		}

		static IntPtr n_GetCCZCPkgWhiteList (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return global::Android.Runtime.JavaList<string>.ToLocalJniHandle (__this.CCZCPkgWhiteList);
		}
#pragma warning restore 0169

		public virtual unsafe global::System.Collections.Generic.IList<string> CCZCPkgWhiteList {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getCCZCPkgWhiteList' and count(parameter)=0]"
			[Register ("getCCZCPkgWhiteList", "()Ljava/util/List;", "GetGetCCZCPkgWhiteListHandler")]
			get {
				const string __id = "getCCZCPkgWhiteList.()Ljava/util/List;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Android.Runtime.JavaList<string>.FromJniHandle (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getDeviceId;
#pragma warning disable 0169
		static Delegate GetGetDeviceIdHandler ()
		{
			if (cb_getDeviceId == null)
				cb_getDeviceId = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetDeviceId);
			return cb_getDeviceId;
		}

		static IntPtr n_GetDeviceId (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.DeviceId);
		}
#pragma warning restore 0169

		public virtual unsafe string DeviceId {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getDeviceId' and count(parameter)=0]"
			[Register ("getDeviceId", "()Ljava/lang/String;", "GetGetDeviceIdHandler")]
			get {
				const string __id = "getDeviceId.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getDeviceOwner;
#pragma warning disable 0169
		static Delegate GetGetDeviceOwnerHandler ()
		{
			if (cb_getDeviceOwner == null)
				cb_getDeviceOwner = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetDeviceOwner);
			return cb_getDeviceOwner;
		}

		static IntPtr n_GetDeviceOwner (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.DeviceOwner);
		}
#pragma warning restore 0169

		public virtual unsafe string DeviceOwner {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getDeviceOwner' and count(parameter)=0]"
			[Register ("getDeviceOwner", "()Ljava/lang/String;", "GetGetDeviceOwnerHandler")]
			get {
				const string __id = "getDeviceOwner.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getDockerState;
#pragma warning disable 0169
		static Delegate GetGetDockerStateHandler ()
		{
			if (cb_getDockerState == null)
				cb_getDockerState = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetDockerState);
			return cb_getDockerState;
		}

		static bool n_GetDockerState (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.DockerState;
		}
#pragma warning restore 0169

		public virtual unsafe bool DockerState {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getDockerState' and count(parameter)=0]"
			[Register ("getDockerState", "()Z", "GetGetDockerStateHandler")]
			get {
				const string __id = "getDockerState.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getEnableAutoCallRecord;
#pragma warning disable 0169
		static Delegate GetGetEnableAutoCallRecordHandler ()
		{
			if (cb_getEnableAutoCallRecord == null)
				cb_getEnableAutoCallRecord = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetEnableAutoCallRecord);
			return cb_getEnableAutoCallRecord;
		}

		static bool n_GetEnableAutoCallRecord (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.EnableAutoCallRecord;
		}
#pragma warning restore 0169

		static Delegate cb_setEnableAutoCallRecord_Z;
#pragma warning disable 0169
		static Delegate GetSetEnableAutoCallRecord_ZHandler ()
		{
			if (cb_setEnableAutoCallRecord_Z == null)
				cb_setEnableAutoCallRecord_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetEnableAutoCallRecord_Z);
			return cb_setEnableAutoCallRecord_Z;
		}

		static void n_SetEnableAutoCallRecord_Z (IntPtr jnienv, IntPtr native__this, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.EnableAutoCallRecord = enable;
		}
#pragma warning restore 0169

		public virtual unsafe bool EnableAutoCallRecord {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getEnableAutoCallRecord' and count(parameter)=0]"
			[Register ("getEnableAutoCallRecord", "()Z", "GetGetEnableAutoCallRecordHandler")]
			get {
				const string __id = "getEnableAutoCallRecord.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setEnableAutoCallRecord' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setEnableAutoCallRecord", "(Z)V", "GetSetEnableAutoCallRecord_ZHandler")]
			set {
				const string __id = "setEnableAutoCallRecord.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getFlashId;
#pragma warning disable 0169
		static Delegate GetGetFlashIdHandler ()
		{
			if (cb_getFlashId == null)
				cb_getFlashId = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetFlashId);
			return cb_getFlashId;
		}

		static IntPtr n_GetFlashId (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.FlashId);
		}
#pragma warning restore 0169

		public virtual unsafe string FlashId {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getFlashId' and count(parameter)=0]"
			[Register ("getFlashId", "()Ljava/lang/String;", "GetGetFlashIdHandler")]
			get {
				const string __id = "getFlashId.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getGPSStatus;
#pragma warning disable 0169
		static Delegate GetGetGPSStatusHandler ()
		{
			if (cb_getGPSStatus == null)
				cb_getGPSStatus = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetGPSStatus);
			return cb_getGPSStatus;
		}

		static int n_GetGPSStatus (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.GPSStatus;
		}
#pragma warning restore 0169

		public virtual unsafe int GPSStatus {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getGPSStatus' and count(parameter)=0]"
			[Register ("getGPSStatus", "()I", "GetGetGPSStatusHandler")]
			get {
				const string __id = "getGPSStatus.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getHideApplicationIcon;
#pragma warning disable 0169
		static Delegate GetGetHideApplicationIconHandler ()
		{
			if (cb_getHideApplicationIcon == null)
				cb_getHideApplicationIcon = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetHideApplicationIcon);
			return cb_getHideApplicationIcon;
		}

		static IntPtr n_GetHideApplicationIcon (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return global::Android.Runtime.JavaList<string>.ToLocalJniHandle (__this.HideApplicationIcon);
		}
#pragma warning restore 0169

		public virtual unsafe global::System.Collections.Generic.IList<string> HideApplicationIcon {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getHideApplicationIcon' and count(parameter)=0]"
			[Register ("getHideApplicationIcon", "()Ljava/util/List;", "GetGetHideApplicationIconHandler")]
			get {
				const string __id = "getHideApplicationIcon.()Ljava/util/List;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Android.Runtime.JavaList<string>.FromJniHandle (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getHideCallNumber;
#pragma warning disable 0169
		static Delegate GetGetHideCallNumberHandler ()
		{
			if (cb_getHideCallNumber == null)
				cb_getHideCallNumber = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetHideCallNumber);
			return cb_getHideCallNumber;
		}

		static bool n_GetHideCallNumber (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.HideCallNumber;
		}
#pragma warning restore 0169

		static Delegate cb_setHideCallNumber_Z;
#pragma warning disable 0169
		static Delegate GetSetHideCallNumber_ZHandler ()
		{
			if (cb_setHideCallNumber_Z == null)
				cb_setHideCallNumber_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetHideCallNumber_Z);
			return cb_setHideCallNumber_Z;
		}

		static void n_SetHideCallNumber_Z (IntPtr jnienv, IntPtr native__this, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.HideCallNumber = enable;
		}
#pragma warning restore 0169

		public virtual unsafe bool HideCallNumber {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getHideCallNumber' and count(parameter)=0]"
			[Register ("getHideCallNumber", "()Z", "GetGetHideCallNumberHandler")]
			get {
				const string __id = "getHideCallNumber.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setHideCallNumber' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setHideCallNumber", "(Z)V", "GetSetHideCallNumber_ZHandler")]
			set {
				const string __id = "setHideCallNumber.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getHomeKeyEnabled;
#pragma warning disable 0169
		static Delegate GetGetHomeKeyEnabledHandler ()
		{
			if (cb_getHomeKeyEnabled == null)
				cb_getHomeKeyEnabled = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetHomeKeyEnabled);
			return cb_getHomeKeyEnabled;
		}

		static bool n_GetHomeKeyEnabled (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.HomeKeyEnabled;
		}
#pragma warning restore 0169

		static Delegate cb_setHomeKeyEnabled_Z;
#pragma warning disable 0169
		static Delegate GetSetHomeKeyEnabled_ZHandler ()
		{
			if (cb_setHomeKeyEnabled_Z == null)
				cb_setHomeKeyEnabled_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetHomeKeyEnabled_Z);
			return cb_setHomeKeyEnabled_Z;
		}

		static void n_SetHomeKeyEnabled_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.HomeKeyEnabled = enabled;
		}
#pragma warning restore 0169

		public virtual unsafe bool HomeKeyEnabled {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getHomeKeyEnabled' and count(parameter)=0]"
			[Register ("getHomeKeyEnabled", "()Z", "GetGetHomeKeyEnabledHandler")]
			get {
				const string __id = "getHomeKeyEnabled.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setHomeKeyEnabled' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setHomeKeyEnabled", "(Z)V", "GetSetHomeKeyEnabled_ZHandler")]
			set {
				const string __id = "setHomeKeyEnabled.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getHotpotStatus;
#pragma warning disable 0169
		static Delegate GetGetHotpotStatusHandler ()
		{
			if (cb_getHotpotStatus == null)
				cb_getHotpotStatus = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetHotpotStatus);
			return cb_getHotpotStatus;
		}

		static int n_GetHotpotStatus (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.HotpotStatus;
		}
#pragma warning restore 0169

		public virtual unsafe int HotpotStatus {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getHotpotStatus' and count(parameter)=0]"
			[Register ("getHotpotStatus", "()I", "GetGetHotpotStatusHandler")]
			get {
				const string __id = "getHotpotStatus.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getKeyguardKeyEnabled;
#pragma warning disable 0169
		static Delegate GetGetKeyguardKeyEnabledHandler ()
		{
			if (cb_getKeyguardKeyEnabled == null)
				cb_getKeyguardKeyEnabled = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetKeyguardKeyEnabled);
			return cb_getKeyguardKeyEnabled;
		}

		static bool n_GetKeyguardKeyEnabled (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.KeyguardKeyEnabled;
		}
#pragma warning restore 0169

		static Delegate cb_setKeyguardKeyEnabled_Z;
#pragma warning disable 0169
		static Delegate GetSetKeyguardKeyEnabled_ZHandler ()
		{
			if (cb_setKeyguardKeyEnabled_Z == null)
				cb_setKeyguardKeyEnabled_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetKeyguardKeyEnabled_Z);
			return cb_setKeyguardKeyEnabled_Z;
		}

		static void n_SetKeyguardKeyEnabled_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.KeyguardKeyEnabled = enabled;
		}
#pragma warning restore 0169

		public virtual unsafe bool KeyguardKeyEnabled {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getKeyguardKeyEnabled' and count(parameter)=0]"
			[Register ("getKeyguardKeyEnabled", "()Z", "GetGetKeyguardKeyEnabledHandler")]
			get {
				const string __id = "getKeyguardKeyEnabled.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setKeyguardKeyEnabled' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setKeyguardKeyEnabled", "(Z)V", "GetSetKeyguardKeyEnabled_ZHandler")]
			set {
				const string __id = "setKeyguardKeyEnabled.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getLeftKeyEnabled;
#pragma warning disable 0169
		static Delegate GetGetLeftKeyEnabledHandler ()
		{
			if (cb_getLeftKeyEnabled == null)
				cb_getLeftKeyEnabled = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetLeftKeyEnabled);
			return cb_getLeftKeyEnabled;
		}

		static bool n_GetLeftKeyEnabled (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.LeftKeyEnabled;
		}
#pragma warning restore 0169

		static Delegate cb_setLeftKeyEnabled_Z;
#pragma warning disable 0169
		static Delegate GetSetLeftKeyEnabled_ZHandler ()
		{
			if (cb_setLeftKeyEnabled_Z == null)
				cb_setLeftKeyEnabled_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetLeftKeyEnabled_Z);
			return cb_setLeftKeyEnabled_Z;
		}

		static void n_SetLeftKeyEnabled_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.LeftKeyEnabled = enabled;
		}
#pragma warning restore 0169

		public virtual unsafe bool LeftKeyEnabled {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getLeftKeyEnabled' and count(parameter)=0]"
			[Register ("getLeftKeyEnabled", "()Z", "GetGetLeftKeyEnabledHandler")]
			get {
				const string __id = "getLeftKeyEnabled.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setLeftKeyEnabled' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setLeftKeyEnabled", "(Z)V", "GetSetLeftKeyEnabled_ZHandler")]
			set {
				const string __id = "setLeftKeyEnabled.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getLeftKeyguardEnabled;
#pragma warning disable 0169
		static Delegate GetGetLeftKeyguardEnabledHandler ()
		{
			if (cb_getLeftKeyguardEnabled == null)
				cb_getLeftKeyguardEnabled = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetLeftKeyguardEnabled);
			return cb_getLeftKeyguardEnabled;
		}

		static bool n_GetLeftKeyguardEnabled (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.LeftKeyguardEnabled;
		}
#pragma warning restore 0169

		static Delegate cb_setLeftKeyguardEnabled_Z;
#pragma warning disable 0169
		static Delegate GetSetLeftKeyguardEnabled_ZHandler ()
		{
			if (cb_setLeftKeyguardEnabled_Z == null)
				cb_setLeftKeyguardEnabled_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetLeftKeyguardEnabled_Z);
			return cb_setLeftKeyguardEnabled_Z;
		}

		static void n_SetLeftKeyguardEnabled_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.LeftKeyguardEnabled = enabled;
		}
#pragma warning restore 0169

		public virtual unsafe bool LeftKeyguardEnabled {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getLeftKeyguardEnabled' and count(parameter)=0]"
			[Register ("getLeftKeyguardEnabled", "()Z", "GetGetLeftKeyguardEnabledHandler")]
			get {
				const string __id = "getLeftKeyguardEnabled.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setLeftKeyguardEnabled' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setLeftKeyguardEnabled", "(Z)V", "GetSetLeftKeyguardEnabled_ZHandler")]
			set {
				const string __id = "setLeftKeyguardEnabled.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getMemInfo;
#pragma warning disable 0169
		static Delegate GetGetMemInfoHandler ()
		{
			if (cb_getMemInfo == null)
				cb_getMemInfo = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetMemInfo);
			return cb_getMemInfo;
		}

		static IntPtr n_GetMemInfo (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.ToLocalJniHandle (__this.MemInfo);
		}
#pragma warning restore 0169

		public virtual unsafe global::Android.OS.Bundle MemInfo {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getMemInfo' and count(parameter)=0]"
			[Register ("getMemInfo", "()Landroid/os/Bundle;", "GetGetMemInfoHandler")]
			get {
				const string __id = "getMemInfo.()Landroid/os/Bundle;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getMobileDataStatus;
#pragma warning disable 0169
		static Delegate GetGetMobileDataStatusHandler ()
		{
			if (cb_getMobileDataStatus == null)
				cb_getMobileDataStatus = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetMobileDataStatus);
			return cb_getMobileDataStatus;
		}

		static int n_GetMobileDataStatus (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.MobileDataStatus;
		}
#pragma warning restore 0169

		public virtual unsafe int MobileDataStatus {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getMobileDataStatus' and count(parameter)=0]"
			[Register ("getMobileDataStatus", "()I", "GetGetMobileDataStatusHandler")]
			get {
				const string __id = "getMobileDataStatus.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getPTTDownAction;
#pragma warning disable 0169
		static Delegate GetGetPTTDownActionHandler ()
		{
			if (cb_getPTTDownAction == null)
				cb_getPTTDownAction = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetPTTDownAction);
			return cb_getPTTDownAction;
		}

		static IntPtr n_GetPTTDownAction (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.PTTDownAction);
		}
#pragma warning restore 0169

		static Delegate cb_setPTTDownAction_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetPTTDownAction_Ljava_lang_String_Handler ()
		{
			if (cb_setPTTDownAction_Ljava_lang_String_ == null)
				cb_setPTTDownAction_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_SetPTTDownAction_Ljava_lang_String_);
			return cb_setPTTDownAction_Ljava_lang_String_;
		}

		static void n_SetPTTDownAction_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_action)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var action = JNIEnv.GetString (native_action, JniHandleOwnership.DoNotTransfer);
			__this.PTTDownAction = action;
		}
#pragma warning restore 0169

		public virtual unsafe string PTTDownAction {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getPTTDownAction' and count(parameter)=0]"
			[Register ("getPTTDownAction", "()Ljava/lang/String;", "GetGetPTTDownActionHandler")]
			get {
				const string __id = "getPTTDownAction.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setPTTDownAction' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
			[Register ("setPTTDownAction", "(Ljava/lang/String;)V", "GetSetPTTDownAction_Ljava_lang_String_Handler")]
			set {
				const string __id = "setPTTDownAction.(Ljava/lang/String;)V";
				IntPtr native_value = JNIEnv.NewString (value);
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (native_value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
					JNIEnv.DeleteLocalRef (native_value);
				}
			}
		}

		static Delegate cb_getPTTUpAction;
#pragma warning disable 0169
		static Delegate GetGetPTTUpActionHandler ()
		{
			if (cb_getPTTUpAction == null)
				cb_getPTTUpAction = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetPTTUpAction);
			return cb_getPTTUpAction;
		}

		static IntPtr n_GetPTTUpAction (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.PTTUpAction);
		}
#pragma warning restore 0169

		static Delegate cb_setPTTUpAction_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetPTTUpAction_Ljava_lang_String_Handler ()
		{
			if (cb_setPTTUpAction_Ljava_lang_String_ == null)
				cb_setPTTUpAction_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_SetPTTUpAction_Ljava_lang_String_);
			return cb_setPTTUpAction_Ljava_lang_String_;
		}

		static void n_SetPTTUpAction_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_action)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var action = JNIEnv.GetString (native_action, JniHandleOwnership.DoNotTransfer);
			__this.PTTUpAction = action;
		}
#pragma warning restore 0169

		public virtual unsafe string PTTUpAction {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getPTTUpAction' and count(parameter)=0]"
			[Register ("getPTTUpAction", "()Ljava/lang/String;", "GetGetPTTUpActionHandler")]
			get {
				const string __id = "getPTTUpAction.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setPTTUpAction' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
			[Register ("setPTTUpAction", "(Ljava/lang/String;)V", "GetSetPTTUpAction_Ljava_lang_String_Handler")]
			set {
				const string __id = "setPTTUpAction.(Ljava/lang/String;)V";
				IntPtr native_value = JNIEnv.NewString (value);
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (native_value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
					JNIEnv.DeleteLocalRef (native_value);
				}
			}
		}

		static Delegate cb_getPackageInstaller;
#pragma warning disable 0169
		static Delegate GetGetPackageInstallerHandler ()
		{
			if (cb_getPackageInstaller == null)
				cb_getPackageInstaller = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetPackageInstaller);
			return cb_getPackageInstaller;
		}

		static IntPtr n_GetPackageInstaller (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return global::Android.Runtime.JavaList<string>.ToLocalJniHandle (__this.PackageInstaller);
		}
#pragma warning restore 0169

		public virtual unsafe global::System.Collections.Generic.IList<string> PackageInstaller {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getPackageInstaller' and count(parameter)=0]"
			[Register ("getPackageInstaller", "()Ljava/util/List;", "GetGetPackageInstallerHandler")]
			get {
				const string __id = "getPackageInstaller.()Ljava/util/List;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Android.Runtime.JavaList<string>.FromJniHandle (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getPowerUsage;
#pragma warning disable 0169
		static Delegate GetGetPowerUsageHandler ()
		{
			if (cb_getPowerUsage == null)
				cb_getPowerUsage = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetPowerUsage);
			return cb_getPowerUsage;
		}

		static IntPtr n_GetPowerUsage (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.ToLocalJniHandle (__this.PowerUsage);
		}
#pragma warning restore 0169

		public virtual unsafe global::Android.OS.Bundle PowerUsage {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getPowerUsage' and count(parameter)=0]"
			[Register ("getPowerUsage", "()Landroid/os/Bundle;", "GetGetPowerUsageHandler")]
			get {
				const string __id = "getPowerUsage.()Landroid/os/Bundle;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getRamId;
#pragma warning disable 0169
		static Delegate GetGetRamIdHandler ()
		{
			if (cb_getRamId == null)
				cb_getRamId = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetRamId);
			return cb_getRamId;
		}

		static IntPtr n_GetRamId (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.RamId);
		}
#pragma warning restore 0169

		public virtual unsafe string RamId {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getRamId' and count(parameter)=0]"
			[Register ("getRamId", "()Ljava/lang/String;", "GetGetRamIdHandler")]
			get {
				const string __id = "getRamId.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getRightKeyEnabled;
#pragma warning disable 0169
		static Delegate GetGetRightKeyEnabledHandler ()
		{
			if (cb_getRightKeyEnabled == null)
				cb_getRightKeyEnabled = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetRightKeyEnabled);
			return cb_getRightKeyEnabled;
		}

		static bool n_GetRightKeyEnabled (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.RightKeyEnabled;
		}
#pragma warning restore 0169

		static Delegate cb_setRightKeyEnabled_Z;
#pragma warning disable 0169
		static Delegate GetSetRightKeyEnabled_ZHandler ()
		{
			if (cb_setRightKeyEnabled_Z == null)
				cb_setRightKeyEnabled_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetRightKeyEnabled_Z);
			return cb_setRightKeyEnabled_Z;
		}

		static void n_SetRightKeyEnabled_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.RightKeyEnabled = enabled;
		}
#pragma warning restore 0169

		public virtual unsafe bool RightKeyEnabled {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getRightKeyEnabled' and count(parameter)=0]"
			[Register ("getRightKeyEnabled", "()Z", "GetGetRightKeyEnabledHandler")]
			get {
				const string __id = "getRightKeyEnabled.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setRightKeyEnabled' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setRightKeyEnabled", "(Z)V", "GetSetRightKeyEnabled_ZHandler")]
			set {
				const string __id = "setRightKeyEnabled.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getRightKeyguardEnabled;
#pragma warning disable 0169
		static Delegate GetGetRightKeyguardEnabledHandler ()
		{
			if (cb_getRightKeyguardEnabled == null)
				cb_getRightKeyguardEnabled = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetRightKeyguardEnabled);
			return cb_getRightKeyguardEnabled;
		}

		static bool n_GetRightKeyguardEnabled (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.RightKeyguardEnabled;
		}
#pragma warning restore 0169

		static Delegate cb_setRightKeyguardEnabled_Z;
#pragma warning disable 0169
		static Delegate GetSetRightKeyguardEnabled_ZHandler ()
		{
			if (cb_setRightKeyguardEnabled_Z == null)
				cb_setRightKeyguardEnabled_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetRightKeyguardEnabled_Z);
			return cb_setRightKeyguardEnabled_Z;
		}

		static void n_SetRightKeyguardEnabled_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.RightKeyguardEnabled = enabled;
		}
#pragma warning restore 0169

		public virtual unsafe bool RightKeyguardEnabled {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getRightKeyguardEnabled' and count(parameter)=0]"
			[Register ("getRightKeyguardEnabled", "()Z", "GetGetRightKeyguardEnabledHandler")]
			get {
				const string __id = "getRightKeyguardEnabled.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setRightKeyguardEnabled' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setRightKeyguardEnabled", "(Z)V", "GetSetRightKeyguardEnabled_ZHandler")]
			set {
				const string __id = "setRightKeyguardEnabled.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getRomId;
#pragma warning disable 0169
		static Delegate GetGetRomIdHandler ()
		{
			if (cb_getRomId == null)
				cb_getRomId = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetRomId);
			return cb_getRomId;
		}

		static IntPtr n_GetRomId (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.RomId);
		}
#pragma warning restore 0169

		public virtual unsafe string RomId {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getRomId' and count(parameter)=0]"
			[Register ("getRomId", "()Ljava/lang/String;", "GetGetRomIdHandler")]
			get {
				const string __id = "getRomId.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getRunningAppProcesses;
#pragma warning disable 0169
		static Delegate GetGetRunningAppProcessesHandler ()
		{
			if (cb_getRunningAppProcesses == null)
				cb_getRunningAppProcesses = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetRunningAppProcesses);
			return cb_getRunningAppProcesses;
		}

		static IntPtr n_GetRunningAppProcesses (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return global::Android.Runtime.JavaList<string>.ToLocalJniHandle (__this.RunningAppProcesses);
		}
#pragma warning restore 0169

		public virtual unsafe global::System.Collections.Generic.IList<string> RunningAppProcesses {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getRunningAppProcesses' and count(parameter)=0]"
			[Register ("getRunningAppProcesses", "()Ljava/util/List;", "GetGetRunningAppProcessesHandler")]
			get {
				const string __id = "getRunningAppProcesses.()Ljava/util/List;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Android.Runtime.JavaList<string>.FromJniHandle (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getScanKeyPass;
#pragma warning disable 0169
		static Delegate GetGetScanKeyPassHandler ()
		{
			if (cb_getScanKeyPass == null)
				cb_getScanKeyPass = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetScanKeyPass);
			return cb_getScanKeyPass;
		}

		static bool n_GetScanKeyPass (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.ScanKeyPass;
		}
#pragma warning restore 0169

		static Delegate cb_setScanKeyPass_Z;
#pragma warning disable 0169
		static Delegate GetSetScanKeyPass_ZHandler ()
		{
			if (cb_setScanKeyPass_Z == null)
				cb_setScanKeyPass_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetScanKeyPass_Z);
			return cb_setScanKeyPass_Z;
		}

		static void n_SetScanKeyPass_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ScanKeyPass = enabled;
		}
#pragma warning restore 0169

		public virtual unsafe bool ScanKeyPass {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getScanKeyPass' and count(parameter)=0]"
			[Register ("getScanKeyPass", "()Z", "GetGetScanKeyPassHandler")]
			get {
				const string __id = "getScanKeyPass.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setScanKeyPass' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setScanKeyPass", "(Z)V", "GetSetScanKeyPass_ZHandler")]
			set {
				const string __id = "setScanKeyPass.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getScannerStatus;
#pragma warning disable 0169
		static Delegate GetGetScannerStatusHandler ()
		{
			if (cb_getScannerStatus == null)
				cb_getScannerStatus = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetScannerStatus);
			return cb_getScannerStatus;
		}

		static int n_GetScannerStatus (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.ScannerStatus;
		}
#pragma warning restore 0169

		public virtual unsafe int ScannerStatus {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getScannerStatus' and count(parameter)=0]"
			[Register ("getScannerStatus", "()I", "GetGetScannerStatusHandler")]
			get {
				const string __id = "getScannerStatus.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getShowScanButton;
#pragma warning disable 0169
		static Delegate GetGetShowScanButtonHandler ()
		{
			if (cb_getShowScanButton == null)
				cb_getShowScanButton = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetShowScanButton);
			return cb_getShowScanButton;
		}

		static bool n_GetShowScanButton (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.ShowScanButton;
		}
#pragma warning restore 0169

		static Delegate cb_setShowScanButton_Z;
#pragma warning disable 0169
		static Delegate GetSetShowScanButton_ZHandler ()
		{
			if (cb_setShowScanButton_Z == null)
				cb_setShowScanButton_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetShowScanButton_Z);
			return cb_setShowScanButton_Z;
		}

		static void n_SetShowScanButton_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ShowScanButton = enabled;
		}
#pragma warning restore 0169

		public virtual unsafe bool ShowScanButton {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getShowScanButton' and count(parameter)=0]"
			[Register ("getShowScanButton", "()Z", "GetGetShowScanButtonHandler")]
			get {
				const string __id = "getShowScanButton.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setShowScanButton' and count(parameter)=1 and parameter[1][@type='boolean']]"
			[Register ("setShowScanButton", "(Z)V", "GetSetShowScanButton_ZHandler")]
			set {
				const string __id = "setShowScanButton.(Z)V";
				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue (value);
					_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
				} finally {
				}
			}
		}

		static Delegate cb_getTIDSN;
#pragma warning disable 0169
		static Delegate GetGetTIDSNHandler ()
		{
			if (cb_getTIDSN == null)
				cb_getTIDSN = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetTIDSN);
			return cb_getTIDSN;
		}

		static IntPtr n_GetTIDSN (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.TIDSN);
		}
#pragma warning restore 0169

		public virtual unsafe string TIDSN {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getTIDSN' and count(parameter)=0]"
			[Register ("getTIDSN", "()Ljava/lang/String;", "GetGetTIDSNHandler")]
			get {
				const string __id = "getTIDSN.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getTopPackageName;
#pragma warning disable 0169
		static Delegate GetGetTopPackageNameHandler ()
		{
			if (cb_getTopPackageName == null)
				cb_getTopPackageName = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetTopPackageName);
			return cb_getTopPackageName;
		}

		static IntPtr n_GetTopPackageName (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.TopPackageName);
		}
#pragma warning restore 0169

		public virtual unsafe string TopPackageName {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getTopPackageName' and count(parameter)=0]"
			[Register ("getTopPackageName", "()Ljava/lang/String;", "GetGetTopPackageNameHandler")]
			get {
				const string __id = "getTopPackageName.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getUSBState;
#pragma warning disable 0169
		static Delegate GetGetUSBStateHandler ()
		{
			if (cb_getUSBState == null)
				cb_getUSBState = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_GetUSBState);
			return cb_getUSBState;
		}

		static bool n_GetUSBState (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.USBState;
		}
#pragma warning restore 0169

		public virtual unsafe bool USBState {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getUSBState' and count(parameter)=0]"
			[Register ("getUSBState", "()Z", "GetGetUSBStateHandler")]
			get {
				const string __id = "getUSBState.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getVersionCode;
#pragma warning disable 0169
		static Delegate GetGetVersionCodeHandler ()
		{
			if (cb_getVersionCode == null)
				cb_getVersionCode = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetVersionCode);
			return cb_getVersionCode;
		}

		static int n_GetVersionCode (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.VersionCode;
		}
#pragma warning restore 0169

		public virtual unsafe int VersionCode {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getVersionCode' and count(parameter)=0]"
			[Register ("getVersionCode", "()I", "GetGetVersionCodeHandler")]
			get {
				const string __id = "getVersionCode.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getVpnState;
#pragma warning disable 0169
		static Delegate GetGetVpnStateHandler ()
		{
			if (cb_getVpnState == null)
				cb_getVpnState = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetVpnState);
			return cb_getVpnState;
		}

		static int n_GetVpnState (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.VpnState;
		}
#pragma warning restore 0169

		public virtual unsafe int VpnState {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getVpnState' and count(parameter)=0]"
			[Register ("getVpnState", "()I", "GetGetVpnStateHandler")]
			get {
				const string __id = "getVpnState.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getWIFIStatus;
#pragma warning disable 0169
		static Delegate GetGetWIFIStatusHandler ()
		{
			if (cb_getWIFIStatus == null)
				cb_getWIFIStatus = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetWIFIStatus);
			return cb_getWIFIStatus;
		}

		static int n_GetWIFIStatus (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.WIFIStatus;
		}
#pragma warning restore 0169

		public virtual unsafe int WIFIStatus {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getWIFIStatus' and count(parameter)=0]"
			[Register ("getWIFIStatus", "()I", "GetGetWIFIStatusHandler")]
			get {
				const string __id = "getWIFIStatus.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getWhiteList;
#pragma warning disable 0169
		static Delegate GetGetWhiteListHandler ()
		{
			if (cb_getWhiteList == null)
				cb_getWhiteList = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetWhiteList);
			return cb_getWhiteList;
		}

		static IntPtr n_GetWhiteList (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.WhiteList);
		}
#pragma warning restore 0169

		public virtual unsafe string WhiteList {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getWhiteList' and count(parameter)=0]"
			[Register ("getWhiteList", "()Ljava/lang/String;", "GetGetWhiteListHandler")]
			get {
				const string __id = "getWhiteList.()Ljava/lang/String;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_getWifiWhiteList;
#pragma warning disable 0169
		static Delegate GetGetWifiWhiteListHandler ()
		{
			if (cb_getWifiWhiteList == null)
				cb_getWifiWhiteList = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetWifiWhiteList);
			return cb_getWifiWhiteList;
		}

		static IntPtr n_GetWifiWhiteList (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return global::Android.Runtime.JavaList<string>.ToLocalJniHandle (__this.WifiWhiteList);
		}
#pragma warning restore 0169

		public virtual unsafe global::System.Collections.Generic.IList<string> WifiWhiteList {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getWifiWhiteList' and count(parameter)=0]"
			[Register ("getWifiWhiteList", "()Ljava/util/List;", "GetGetWifiWhiteListHandler")]
			get {
				const string __id = "getWifiWhiteList.()Ljava/util/List;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Android.Runtime.JavaList<string>.FromJniHandle (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_cleanDeviceOwner_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetCleanDeviceOwner_Ljava_lang_String_Handler ()
		{
			if (cb_cleanDeviceOwner_Ljava_lang_String_ == null)
				cb_cleanDeviceOwner_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_CleanDeviceOwner_Ljava_lang_String_);
			return cb_cleanDeviceOwner_Ljava_lang_String_;
		}

		static void n_CleanDeviceOwner_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_name)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var name = JNIEnv.GetString (native_name, JniHandleOwnership.DoNotTransfer);
			__this.CleanDeviceOwner (name);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='cleanDeviceOwner' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("cleanDeviceOwner", "(Ljava/lang/String;)V", "GetCleanDeviceOwner_Ljava_lang_String_Handler")]
		public virtual unsafe void CleanDeviceOwner (string name)
		{
			const string __id = "cleanDeviceOwner.(Ljava/lang/String;)V";
			IntPtr native_name = JNIEnv.NewString (name);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_name);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_name);
			}
		}

		static Delegate cb_clearLock;
#pragma warning disable 0169
		static Delegate GetClearLockHandler ()
		{
			if (cb_clearLock == null)
				cb_clearLock = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_V) n_ClearLock);
			return cb_clearLock;
		}

		static void n_ClearLock (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ClearLock ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='clearLock' and count(parameter)=0]"
		[Register ("clearLock", "()V", "GetClearLockHandler")]
		public virtual unsafe void ClearLock ()
		{
			const string __id = "clearLock.()V";
			try {
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, null);
			} finally {
			}
		}

		static Delegate cb_connectVPN_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ZLjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetConnectVPN_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ZLjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Handler ()
		{
			if (cb_connectVPN_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ZLjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ == null)
				cb_connectVPN_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ZLjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLILLLLLLZLLLLLL_V) n_ConnectVPN_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ZLjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_);
			return cb_connectVPN_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ZLjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_;
		}

		static void n_ConnectVPN_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ZLjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_name, int type, IntPtr native_server, IntPtr native_username, IntPtr native_password, IntPtr native_dnsServers, IntPtr native_searchDomains, IntPtr native_routes, bool mppe, IntPtr native_l2tpSecret, IntPtr native_ipsecIdentifier, IntPtr native_ipsecSecret, IntPtr native_ipsecUserCert, IntPtr native_ipsecCaCert, IntPtr native_ipsecServerCert)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var name = JNIEnv.GetString (native_name, JniHandleOwnership.DoNotTransfer);
			var server = JNIEnv.GetString (native_server, JniHandleOwnership.DoNotTransfer);
			var username = JNIEnv.GetString (native_username, JniHandleOwnership.DoNotTransfer);
			var password = JNIEnv.GetString (native_password, JniHandleOwnership.DoNotTransfer);
			var dnsServers = JNIEnv.GetString (native_dnsServers, JniHandleOwnership.DoNotTransfer);
			var searchDomains = JNIEnv.GetString (native_searchDomains, JniHandleOwnership.DoNotTransfer);
			var routes = JNIEnv.GetString (native_routes, JniHandleOwnership.DoNotTransfer);
			var l2tpSecret = JNIEnv.GetString (native_l2tpSecret, JniHandleOwnership.DoNotTransfer);
			var ipsecIdentifier = JNIEnv.GetString (native_ipsecIdentifier, JniHandleOwnership.DoNotTransfer);
			var ipsecSecret = JNIEnv.GetString (native_ipsecSecret, JniHandleOwnership.DoNotTransfer);
			var ipsecUserCert = JNIEnv.GetString (native_ipsecUserCert, JniHandleOwnership.DoNotTransfer);
			var ipsecCaCert = JNIEnv.GetString (native_ipsecCaCert, JniHandleOwnership.DoNotTransfer);
			var ipsecServerCert = JNIEnv.GetString (native_ipsecServerCert, JniHandleOwnership.DoNotTransfer);
			__this.ConnectVPN (name, type, server, username, password, dnsServers, searchDomains, routes, mppe, l2tpSecret, ipsecIdentifier, ipsecSecret, ipsecUserCert, ipsecCaCert, ipsecServerCert);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='connectVPN' and count(parameter)=15 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int'] and parameter[3][@type='java.lang.String'] and parameter[4][@type='java.lang.String'] and parameter[5][@type='java.lang.String'] and parameter[6][@type='java.lang.String'] and parameter[7][@type='java.lang.String'] and parameter[8][@type='java.lang.String'] and parameter[9][@type='boolean'] and parameter[10][@type='java.lang.String'] and parameter[11][@type='java.lang.String'] and parameter[12][@type='java.lang.String'] and parameter[13][@type='java.lang.String'] and parameter[14][@type='java.lang.String'] and parameter[15][@type='java.lang.String']]"
		[Register ("connectVPN", "(Ljava/lang/String;ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V", "GetConnectVPN_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ZLjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Handler")]
		public virtual unsafe void ConnectVPN (string name, int type, string server, string username, string password, string dnsServers, string searchDomains, string routes, bool mppe, string l2tpSecret, string ipsecIdentifier, string ipsecSecret, string ipsecUserCert, string ipsecCaCert, string ipsecServerCert)
		{
			const string __id = "connectVPN.(Ljava/lang/String;ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V";
			IntPtr native_name = JNIEnv.NewString (name);
			IntPtr native_server = JNIEnv.NewString (server);
			IntPtr native_username = JNIEnv.NewString (username);
			IntPtr native_password = JNIEnv.NewString (password);
			IntPtr native_dnsServers = JNIEnv.NewString (dnsServers);
			IntPtr native_searchDomains = JNIEnv.NewString (searchDomains);
			IntPtr native_routes = JNIEnv.NewString (routes);
			IntPtr native_l2tpSecret = JNIEnv.NewString (l2tpSecret);
			IntPtr native_ipsecIdentifier = JNIEnv.NewString (ipsecIdentifier);
			IntPtr native_ipsecSecret = JNIEnv.NewString (ipsecSecret);
			IntPtr native_ipsecUserCert = JNIEnv.NewString (ipsecUserCert);
			IntPtr native_ipsecCaCert = JNIEnv.NewString (ipsecCaCert);
			IntPtr native_ipsecServerCert = JNIEnv.NewString (ipsecServerCert);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [15];
				__args [0] = new JniArgumentValue (native_name);
				__args [1] = new JniArgumentValue (type);
				__args [2] = new JniArgumentValue (native_server);
				__args [3] = new JniArgumentValue (native_username);
				__args [4] = new JniArgumentValue (native_password);
				__args [5] = new JniArgumentValue (native_dnsServers);
				__args [6] = new JniArgumentValue (native_searchDomains);
				__args [7] = new JniArgumentValue (native_routes);
				__args [8] = new JniArgumentValue (mppe);
				__args [9] = new JniArgumentValue (native_l2tpSecret);
				__args [10] = new JniArgumentValue (native_ipsecIdentifier);
				__args [11] = new JniArgumentValue (native_ipsecSecret);
				__args [12] = new JniArgumentValue (native_ipsecUserCert);
				__args [13] = new JniArgumentValue (native_ipsecCaCert);
				__args [14] = new JniArgumentValue (native_ipsecServerCert);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_name);
				JNIEnv.DeleteLocalRef (native_server);
				JNIEnv.DeleteLocalRef (native_username);
				JNIEnv.DeleteLocalRef (native_password);
				JNIEnv.DeleteLocalRef (native_dnsServers);
				JNIEnv.DeleteLocalRef (native_searchDomains);
				JNIEnv.DeleteLocalRef (native_routes);
				JNIEnv.DeleteLocalRef (native_l2tpSecret);
				JNIEnv.DeleteLocalRef (native_ipsecIdentifier);
				JNIEnv.DeleteLocalRef (native_ipsecSecret);
				JNIEnv.DeleteLocalRef (native_ipsecUserCert);
				JNIEnv.DeleteLocalRef (native_ipsecCaCert);
				JNIEnv.DeleteLocalRef (native_ipsecServerCert);
			}
		}

		static Delegate cb_controlAdb_Z;
#pragma warning disable 0169
		static Delegate GetControlAdb_ZHandler ()
		{
			if (cb_controlAdb_Z == null)
				cb_controlAdb_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_ControlAdb_Z);
			return cb_controlAdb_Z;
		}

		static void n_ControlAdb_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlAdb (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlAdb' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("controlAdb", "(Z)V", "GetControlAdb_ZHandler")]
		public virtual unsafe void ControlAdb (bool status)
		{
			const string __id = "controlAdb.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_controlBT_Z;
#pragma warning disable 0169
		static Delegate GetControlBT_ZHandler ()
		{
			if (cb_controlBT_Z == null)
				cb_controlBT_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_ControlBT_Z);
			return cb_controlBT_Z;
		}

		static void n_ControlBT_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlBT (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlBT' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("controlBT", "(Z)V", "GetControlBT_ZHandler")]
		public virtual unsafe void ControlBT (bool status)
		{
			const string __id = "controlBT.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_controlGPS_Z;
#pragma warning disable 0169
		static Delegate GetControlGPS_ZHandler ()
		{
			if (cb_controlGPS_Z == null)
				cb_controlGPS_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_ControlGPS_Z);
			return cb_controlGPS_Z;
		}

		static void n_ControlGPS_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlGPS (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlGPS' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("controlGPS", "(Z)V", "GetControlGPS_ZHandler")]
		public virtual unsafe void ControlGPS (bool status)
		{
			const string __id = "controlGPS.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_controlHotpot_Z;
#pragma warning disable 0169
		static Delegate GetControlHotpot_ZHandler ()
		{
			if (cb_controlHotpot_Z == null)
				cb_controlHotpot_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_ControlHotpot_Z);
			return cb_controlHotpot_Z;
		}

		static void n_ControlHotpot_Z (IntPtr jnienv, IntPtr native__this, bool action)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlHotpot (action);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlHotpot' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("controlHotpot", "(Z)V", "GetControlHotpot_ZHandler")]
		public virtual unsafe void ControlHotpot (bool action)
		{
			const string __id = "controlHotpot.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (action);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_controlMobileDate_Z;
#pragma warning disable 0169
		static Delegate GetControlMobileDate_ZHandler ()
		{
			if (cb_controlMobileDate_Z == null)
				cb_controlMobileDate_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_ControlMobileDate_Z);
			return cb_controlMobileDate_Z;
		}

		static void n_ControlMobileDate_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlMobileDate (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlMobileDate' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("controlMobileDate", "(Z)V", "GetControlMobileDate_ZHandler")]
		public virtual unsafe void ControlMobileDate (bool status)
		{
			const string __id = "controlMobileDate.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_controlRecoverySystem_Z;
#pragma warning disable 0169
		static Delegate GetControlRecoverySystem_ZHandler ()
		{
			if (cb_controlRecoverySystem_Z == null)
				cb_controlRecoverySystem_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_ControlRecoverySystem_Z);
			return cb_controlRecoverySystem_Z;
		}

		static void n_ControlRecoverySystem_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlRecoverySystem (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlRecoverySystem' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("controlRecoverySystem", "(Z)V", "GetControlRecoverySystem_ZHandler")]
		public virtual unsafe void ControlRecoverySystem (bool status)
		{
			const string __id = "controlRecoverySystem.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_controlScaner_I;
#pragma warning disable 0169
		static Delegate GetControlScaner_IHandler ()
		{
			if (cb_controlScaner_I == null)
				cb_controlScaner_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_ControlScaner_I);
			return cb_controlScaner_I;
		}

		static void n_ControlScaner_I (IntPtr jnienv, IntPtr native__this, int status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlScaner (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlScaner' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("controlScaner", "(I)V", "GetControlScaner_IHandler")]
		public virtual unsafe void ControlScaner (int status)
		{
			const string __id = "controlScaner.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_controlUSB_Z;
#pragma warning disable 0169
		static Delegate GetControlUSB_ZHandler ()
		{
			if (cb_controlUSB_Z == null)
				cb_controlUSB_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_ControlUSB_Z);
			return cb_controlUSB_Z;
		}

		static void n_ControlUSB_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlUSB (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlUSB' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("controlUSB", "(Z)V", "GetControlUSB_ZHandler")]
		public virtual unsafe void ControlUSB (bool status)
		{
			const string __id = "controlUSB.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_controlWifi_Z;
#pragma warning disable 0169
		static Delegate GetControlWifi_ZHandler ()
		{
			if (cb_controlWifi_Z == null)
				cb_controlWifi_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_ControlWifi_Z);
			return cb_controlWifi_Z;
		}

		static void n_ControlWifi_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlWifi (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlWifi' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("controlWifi", "(Z)V", "GetControlWifi_ZHandler")]
		public virtual unsafe void ControlWifi (bool status)
		{
			const string __id = "controlWifi.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_controlWifiAP_Z;
#pragma warning disable 0169
		static Delegate GetControlWifiAP_ZHandler ()
		{
			if (cb_controlWifiAP_Z == null)
				cb_controlWifiAP_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_ControlWifiAP_Z);
			return cb_controlWifiAP_Z;
		}

		static void n_ControlWifiAP_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ControlWifiAP (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='controlWifiAP' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("controlWifiAP", "(Z)V", "GetControlWifiAP_ZHandler")]
		public virtual unsafe void ControlWifiAP (bool status)
		{
			const string __id = "controlWifiAP.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_deleteAPN_Ljava_lang_String_arrayLjava_lang_String_;
#pragma warning disable 0169
		static Delegate GetDeleteAPN_Ljava_lang_String_arrayLjava_lang_String_Handler ()
		{
			if (cb_deleteAPN_Ljava_lang_String_arrayLjava_lang_String_ == null)
				cb_deleteAPN_Ljava_lang_String_arrayLjava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_I) n_DeleteAPN_Ljava_lang_String_arrayLjava_lang_String_);
			return cb_deleteAPN_Ljava_lang_String_arrayLjava_lang_String_;
		}

		static int n_DeleteAPN_Ljava_lang_String_arrayLjava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native__where, IntPtr native_whereArgs)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var @where = JNIEnv.GetString (native__where, JniHandleOwnership.DoNotTransfer);
			var whereArgs = (string[]) JNIEnv.GetArray (native_whereArgs, JniHandleOwnership.DoNotTransfer, typeof (string));
			int __ret = __this.DeleteAPN (@where, whereArgs);
			if (whereArgs != null)
				JNIEnv.CopyArray (whereArgs, native_whereArgs);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='deleteAPN' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='java.lang.String[]']]"
		[Register ("deleteAPN", "(Ljava/lang/String;[Ljava/lang/String;)I", "GetDeleteAPN_Ljava_lang_String_arrayLjava_lang_String_Handler")]
		public virtual unsafe int DeleteAPN (string @where, string[] whereArgs)
		{
			const string __id = "deleteAPN.(Ljava/lang/String;[Ljava/lang/String;)I";
			IntPtr native__where = JNIEnv.NewString (@where);
			IntPtr native_whereArgs = JNIEnv.NewArray (whereArgs);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native__where);
				__args [1] = new JniArgumentValue (native_whereArgs);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native__where);
				if (whereArgs != null) {
					JNIEnv.CopyArray (native_whereArgs, whereArgs);
					JNIEnv.DeleteLocalRef (native_whereArgs);
				}
				global::System.GC.KeepAlive (whereArgs);
			}
		}

		static Delegate cb_disconnectVpn;
#pragma warning disable 0169
		static Delegate GetDisconnectVpnHandler ()
		{
			if (cb_disconnectVpn == null)
				cb_disconnectVpn = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_V) n_DisconnectVpn);
			return cb_disconnectVpn;
		}

		static void n_DisconnectVpn (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.DisconnectVpn ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='disconnectVpn' and count(parameter)=0]"
		[Register ("disconnectVpn", "()V", "GetDisconnectVpnHandler")]
		public virtual unsafe void DisconnectVpn ()
		{
			const string __id = "disconnectVpn.()V";
			try {
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, null);
			} finally {
			}
		}

		static Delegate cb_enableAdb_Z;
#pragma warning disable 0169
		static Delegate GetEnableAdb_ZHandler ()
		{
			if (cb_enableAdb_Z == null)
				cb_enableAdb_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_EnableAdb_Z);
			return cb_enableAdb_Z;
		}

		static void n_EnableAdb_Z (IntPtr jnienv, IntPtr native__this, bool action)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.EnableAdb (action);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='enableAdb' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("enableAdb", "(Z)V", "GetEnableAdb_ZHandler")]
		public virtual unsafe void EnableAdb (bool action)
		{
			const string __id = "enableAdb.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (action);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_enableGPS_Z;
#pragma warning disable 0169
		static Delegate GetEnableGPS_ZHandler ()
		{
			if (cb_enableGPS_Z == null)
				cb_enableGPS_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_EnableGPS_Z);
			return cb_enableGPS_Z;
		}

		static void n_EnableGPS_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.EnableGPS (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='enableGPS' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("enableGPS", "(Z)V", "GetEnableGPS_ZHandler")]
		public virtual unsafe void EnableGPS (bool status)
		{
			const string __id = "enableGPS.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_enableHomeKey_Z;
#pragma warning disable 0169
		static Delegate GetEnableHomeKey_ZHandler ()
		{
			if (cb_enableHomeKey_Z == null)
				cb_enableHomeKey_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_EnableHomeKey_Z);
			return cb_enableHomeKey_Z;
		}

		static void n_EnableHomeKey_Z (IntPtr jnienv, IntPtr native__this, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.EnableHomeKey (enable);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='enableHomeKey' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("enableHomeKey", "(Z)V", "GetEnableHomeKey_ZHandler")]
		public virtual unsafe void EnableHomeKey (bool enable)
		{
			const string __id = "enableHomeKey.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (enable);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_enableMTP_Z;
#pragma warning disable 0169
		static Delegate GetEnableMTP_ZHandler ()
		{
			if (cb_enableMTP_Z == null)
				cb_enableMTP_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_EnableMTP_Z);
			return cb_enableMTP_Z;
		}

		static void n_EnableMTP_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.EnableMTP (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='enableMTP' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("enableMTP", "(Z)V", "GetEnableMTP_ZHandler")]
		public virtual unsafe void EnableMTP (bool status)
		{
			const string __id = "enableMTP.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_enableMobileDate_Z;
#pragma warning disable 0169
		static Delegate GetEnableMobileDate_ZHandler ()
		{
			if (cb_enableMobileDate_Z == null)
				cb_enableMobileDate_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_EnableMobileDate_Z);
			return cb_enableMobileDate_Z;
		}

		static void n_EnableMobileDate_Z (IntPtr jnienv, IntPtr native__this, bool status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.EnableMobileDate (status);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='enableMobileDate' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("enableMobileDate", "(Z)V", "GetEnableMobileDate_ZHandler")]
		public virtual unsafe void EnableMobileDate (bool status)
		{
			const string __id = "enableMobileDate.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (status);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_enableStatusBar_Z;
#pragma warning disable 0169
		static Delegate GetEnableStatusBar_ZHandler ()
		{
			if (cb_enableStatusBar_Z == null)
				cb_enableStatusBar_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_EnableStatusBar_Z);
			return cb_enableStatusBar_Z;
		}

		static void n_EnableStatusBar_Z (IntPtr jnienv, IntPtr native__this, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.EnableStatusBar (enable);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='enableStatusBar' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("enableStatusBar", "(Z)V", "GetEnableStatusBar_ZHandler")]
		public virtual unsafe void EnableStatusBar (bool enable)
		{
			const string __id = "enableStatusBar.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (enable);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_executeShellInput_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetExecuteShellInput_Ljava_lang_String_Handler ()
		{
			if (cb_executeShellInput_Ljava_lang_String_ == null)
				cb_executeShellInput_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_ExecuteShellInput_Ljava_lang_String_);
			return cb_executeShellInput_Ljava_lang_String_;
		}

		static void n_ExecuteShellInput_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_command)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var command = JNIEnv.GetString (native_command, JniHandleOwnership.DoNotTransfer);
			__this.ExecuteShellInput (command);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='executeShellInput' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("executeShellInput", "(Ljava/lang/String;)V", "GetExecuteShellInput_Ljava_lang_String_Handler")]
		public virtual unsafe void ExecuteShellInput (string command)
		{
			const string __id = "executeShellInput.(Ljava/lang/String;)V";
			IntPtr native_command = JNIEnv.NewString (command);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_command);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_command);
			}
		}

		static Delegate cb_executeShellToSetIptables_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetExecuteShellToSetIptables_Ljava_lang_String_Handler ()
		{
			if (cb_executeShellToSetIptables_Ljava_lang_String_ == null)
				cb_executeShellToSetIptables_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_L) n_ExecuteShellToSetIptables_Ljava_lang_String_);
			return cb_executeShellToSetIptables_Ljava_lang_String_;
		}

		static IntPtr n_ExecuteShellToSetIptables_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_shellCommand)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var shellCommand = JNIEnv.GetString (native_shellCommand, JniHandleOwnership.DoNotTransfer);
			IntPtr __ret = JNIEnv.NewString (__this.ExecuteShellToSetIptables (shellCommand));
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='executeShellToSetIptables' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("executeShellToSetIptables", "(Ljava/lang/String;)Ljava/lang/String;", "GetExecuteShellToSetIptables_Ljava_lang_String_Handler")]
		public virtual unsafe string ExecuteShellToSetIptables (string shellCommand)
		{
			const string __id = "executeShellToSetIptables.(Ljava/lang/String;)Ljava/lang/String;";
			IntPtr native_shellCommand = JNIEnv.NewString (shellCommand);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_shellCommand);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
			} finally {
				JNIEnv.DeleteLocalRef (native_shellCommand);
			}
		}

		static Delegate cb_getAllowInstallApps_I;
#pragma warning disable 0169
		static Delegate GetGetAllowInstallApps_IHandler ()
		{
			if (cb_getAllowInstallApps_I == null)
				cb_getAllowInstallApps_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_L) n_GetAllowInstallApps_I);
			return cb_getAllowInstallApps_I;
		}

		static IntPtr n_GetAllowInstallApps_I (IntPtr jnienv, IntPtr native__this, int mode)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return global::Android.Runtime.JavaList<string>.ToLocalJniHandle (__this.GetAllowInstallApps (mode));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAllowInstallApps' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getAllowInstallApps", "(I)Ljava/util/List;", "GetGetAllowInstallApps_IHandler")]
		public virtual unsafe global::System.Collections.Generic.IList<string> GetAllowInstallApps (int mode)
		{
			const string __id = "getAllowInstallApps.(I)Ljava/util/List;";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (mode);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return global::Android.Runtime.JavaList<string>.FromJniHandle (__rm.Handle, JniHandleOwnership.TransferLocalRef);
			} finally {
			}
		}

		static Delegate cb_getAppMemUsage_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetGetAppMemUsage_Ljava_lang_String_Handler ()
		{
			if (cb_getAppMemUsage_Ljava_lang_String_ == null)
				cb_getAppMemUsage_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_J) n_GetAppMemUsage_Ljava_lang_String_);
			return cb_getAppMemUsage_Ljava_lang_String_;
		}

		static long n_GetAppMemUsage_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packagename)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packagename = JNIEnv.GetString (native_packagename, JniHandleOwnership.DoNotTransfer);
			long __ret = __this.GetAppMemUsage (packagename);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAppMemUsage' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("getAppMemUsage", "(Ljava/lang/String;)J", "GetGetAppMemUsage_Ljava_lang_String_Handler")]
		public virtual unsafe long GetAppMemUsage (string packagename)
		{
			const string __id = "getAppMemUsage.(Ljava/lang/String;)J";
			IntPtr native_packagename = JNIEnv.NewString (packagename);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packagename);
				var __rm = _members.InstanceMethods.InvokeVirtualInt64Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packagename);
			}
		}

		static Delegate cb_getAppPowerUsage_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetGetAppPowerUsage_Ljava_lang_String_Handler ()
		{
			if (cb_getAppPowerUsage_Ljava_lang_String_ == null)
				cb_getAppPowerUsage_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_D) n_GetAppPowerUsage_Ljava_lang_String_);
			return cb_getAppPowerUsage_Ljava_lang_String_;
		}

		static double n_GetAppPowerUsage_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packagename)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packagename = JNIEnv.GetString (native_packagename, JniHandleOwnership.DoNotTransfer);
			double __ret = __this.GetAppPowerUsage (packagename);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAppPowerUsage' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("getAppPowerUsage", "(Ljava/lang/String;)D", "GetGetAppPowerUsage_Ljava_lang_String_Handler")]
		public virtual unsafe double GetAppPowerUsage (string packagename)
		{
			const string __id = "getAppPowerUsage.(Ljava/lang/String;)D";
			IntPtr native_packagename = JNIEnv.NewString (packagename);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packagename);
				var __rm = _members.InstanceMethods.InvokeVirtualDoubleMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packagename);
			}
		}

		static Delegate cb_getAppTrafficInfo_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetGetAppTrafficInfo_Ljava_lang_String_Handler ()
		{
			if (cb_getAppTrafficInfo_Ljava_lang_String_ == null)
				cb_getAppTrafficInfo_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_J) n_GetAppTrafficInfo_Ljava_lang_String_);
			return cb_getAppTrafficInfo_Ljava_lang_String_;
		}

		static long n_GetAppTrafficInfo_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packagename)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packagename = JNIEnv.GetString (native_packagename, JniHandleOwnership.DoNotTransfer);
			long __ret = __this.GetAppTrafficInfo (packagename);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getAppTrafficInfo' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("getAppTrafficInfo", "(Ljava/lang/String;)J", "GetGetAppTrafficInfo_Ljava_lang_String_Handler")]
		public virtual unsafe long GetAppTrafficInfo (string packagename)
		{
			const string __id = "getAppTrafficInfo.(Ljava/lang/String;)J";
			IntPtr native_packagename = JNIEnv.NewString (packagename);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packagename);
				var __rm = _members.InstanceMethods.InvokeVirtualInt64Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packagename);
			}
		}

		static Delegate cb_getApplicationEnabledSetting_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetGetApplicationEnabledSetting_Ljava_lang_String_Handler ()
		{
			if (cb_getApplicationEnabledSetting_Ljava_lang_String_ == null)
				cb_getApplicationEnabledSetting_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_GetApplicationEnabledSetting_Ljava_lang_String_);
			return cb_getApplicationEnabledSetting_Ljava_lang_String_;
		}

		static bool n_GetApplicationEnabledSetting_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.GetApplicationEnabledSetting (packageName);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getApplicationEnabledSetting' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("getApplicationEnabledSetting", "(Ljava/lang/String;)Z", "GetGetApplicationEnabledSetting_Ljava_lang_String_Handler")]
		public virtual unsafe bool GetApplicationEnabledSetting (string packageName)
		{
			const string __id = "getApplicationEnabledSetting.(Ljava/lang/String;)Z";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packageName);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_getImei_I;
#pragma warning disable 0169
		static Delegate GetGetImei_IHandler ()
		{
			if (cb_getImei_I == null)
				cb_getImei_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_L) n_GetImei_I);
			return cb_getImei_I;
		}

		static IntPtr n_GetImei_I (IntPtr jnienv, IntPtr native__this, int slotId)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.GetImei (slotId));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getImei' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getImei", "(I)Ljava/lang/String;", "GetGetImei_IHandler")]
		public virtual unsafe string GetImei (int slotId)
		{
			const string __id = "getImei.(I)Ljava/lang/String;";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (slotId);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
			} finally {
			}
		}

		static Delegate cb_getRestrictionPolicy_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetGetRestrictionPolicy_Ljava_lang_String_Handler ()
		{
			if (cb_getRestrictionPolicy_Ljava_lang_String_ == null)
				cb_getRestrictionPolicy_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_GetRestrictionPolicy_Ljava_lang_String_);
			return cb_getRestrictionPolicy_Ljava_lang_String_;
		}

		static int n_GetRestrictionPolicy_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_faction)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var faction = JNIEnv.GetString (native_faction, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.GetRestrictionPolicy (faction);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getRestrictionPolicy' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("getRestrictionPolicy", "(Ljava/lang/String;)I", "GetGetRestrictionPolicy_Ljava_lang_String_Handler")]
		public virtual unsafe int GetRestrictionPolicy (string faction)
		{
			const string __id = "getRestrictionPolicy.(Ljava/lang/String;)I";
			IntPtr native_faction = JNIEnv.NewString (faction);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_faction);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_faction);
			}
		}

		static Delegate cb_getSettingProperty_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetGetSettingProperty_Ljava_lang_String_Handler ()
		{
			if (cb_getSettingProperty_Ljava_lang_String_ == null)
				cb_getSettingProperty_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_L) n_GetSettingProperty_Ljava_lang_String_);
			return cb_getSettingProperty_Ljava_lang_String_;
		}

		static IntPtr n_GetSettingProperty_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_keyName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var keyName = JNIEnv.GetString (native_keyName, JniHandleOwnership.DoNotTransfer);
			IntPtr __ret = JNIEnv.NewString (__this.GetSettingProperty (keyName));
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getSettingProperty' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("getSettingProperty", "(Ljava/lang/String;)Ljava/lang/String;", "GetGetSettingProperty_Ljava_lang_String_Handler")]
		public virtual unsafe string GetSettingProperty (string keyName)
		{
			const string __id = "getSettingProperty.(Ljava/lang/String;)Ljava/lang/String;";
			IntPtr native_keyName = JNIEnv.NewString (keyName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_keyName);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
			} finally {
				JNIEnv.DeleteLocalRef (native_keyName);
			}
		}

		static Delegate cb_getSingleAppUseTimes_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetGetSingleAppUseTimes_Ljava_lang_String_Handler ()
		{
			if (cb_getSingleAppUseTimes_Ljava_lang_String_ == null)
				cb_getSingleAppUseTimes_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_L) n_GetSingleAppUseTimes_Ljava_lang_String_);
			return cb_getSingleAppUseTimes_Ljava_lang_String_;
		}

		static IntPtr n_GetSingleAppUseTimes_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			IntPtr __ret = JNIEnv.ToLocalJniHandle (__this.GetSingleAppUseTimes (packageName));
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getSingleAppUseTimes' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("getSingleAppUseTimes", "(Ljava/lang/String;)Landroid/os/Bundle;", "GetGetSingleAppUseTimes_Ljava_lang_String_Handler")]
		public virtual unsafe global::Android.OS.Bundle GetSingleAppUseTimes (string packageName)
		{
			const string __id = "getSingleAppUseTimes.(Ljava/lang/String;)Landroid/os/Bundle;";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packageName);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return global::Java.Lang.Object.GetObject<global::Android.OS.Bundle> (__rm.Handle, JniHandleOwnership.TransferLocalRef);
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_getTrafficInfo_JJI;
#pragma warning disable 0169
		static Delegate GetGetTrafficInfo_JJIHandler ()
		{
			if (cb_getTrafficInfo_JJI == null)
				cb_getTrafficInfo_JJI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPJJI_J) n_GetTrafficInfo_JJI);
			return cb_getTrafficInfo_JJI;
		}

		static long n_GetTrafficInfo_JJI (IntPtr jnienv, IntPtr native__this, long startTime, long endTime, int type)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.GetTrafficInfo (startTime, endTime, type);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='getTrafficInfo' and count(parameter)=3 and parameter[1][@type='long'] and parameter[2][@type='long'] and parameter[3][@type='int']]"
		[Register ("getTrafficInfo", "(JJI)J", "GetGetTrafficInfo_JJIHandler")]
		public virtual unsafe long GetTrafficInfo (long startTime, long endTime, int type)
		{
			const string __id = "getTrafficInfo.(JJI)J";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (startTime);
				__args [1] = new JniArgumentValue (endTime);
				__args [2] = new JniArgumentValue (type);
				var __rm = _members.InstanceMethods.InvokeVirtualInt64Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_hasPackageName_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetHasPackageName_Ljava_lang_String_Handler ()
		{
			if (cb_hasPackageName_Ljava_lang_String_ == null)
				cb_hasPackageName_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_HasPackageName_Ljava_lang_String_);
			return cb_hasPackageName_Ljava_lang_String_;
		}

		static bool n_HasPackageName_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.HasPackageName (packageName);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='hasPackageName' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("hasPackageName", "(Ljava/lang/String;)Z", "GetHasPackageName_Ljava_lang_String_Handler")]
		public virtual unsafe bool HasPackageName (string packageName)
		{
			const string __id = "hasPackageName.(Ljava/lang/String;)Z";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packageName);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_insertToWifiWhiteList_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetInsertToWifiWhiteList_Ljava_lang_String_Handler ()
		{
			if (cb_insertToWifiWhiteList_Ljava_lang_String_ == null)
				cb_insertToWifiWhiteList_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_InsertToWifiWhiteList_Ljava_lang_String_);
			return cb_insertToWifiWhiteList_Ljava_lang_String_;
		}

		static bool n_InsertToWifiWhiteList_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_ssid)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ssid = JNIEnv.GetString (native_ssid, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.InsertToWifiWhiteList (ssid);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='insertToWifiWhiteList' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("insertToWifiWhiteList", "(Ljava/lang/String;)Z", "GetInsertToWifiWhiteList_Ljava_lang_String_Handler")]
		public virtual unsafe bool InsertToWifiWhiteList (string ssid)
		{
			const string __id = "insertToWifiWhiteList.(Ljava/lang/String;)Z";
			IntPtr native_ssid = JNIEnv.NewString (ssid);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_ssid);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_ssid);
			}
		}

		static Delegate cb_installApplication_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetInstallApplication_Ljava_lang_String_Handler ()
		{
			if (cb_installApplication_Ljava_lang_String_ == null)
				cb_installApplication_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_InstallApplication_Ljava_lang_String_);
			return cb_installApplication_Ljava_lang_String_;
		}

		static bool n_InstallApplication_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_apkFilePath)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var apkFilePath = JNIEnv.GetString (native_apkFilePath, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.InstallApplication (apkFilePath);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='installApplication' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("installApplication", "(Ljava/lang/String;)Z", "GetInstallApplication_Ljava_lang_String_Handler")]
		public virtual unsafe bool InstallApplication (string apkFilePath)
		{
			const string __id = "installApplication.(Ljava/lang/String;)Z";
			IntPtr native_apkFilePath = JNIEnv.NewString (apkFilePath);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_apkFilePath);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_apkFilePath);
			}
		}

		static Delegate cb_installApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageInstallObserver_;
#pragma warning disable 0169
		static Delegate GetInstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageInstallObserver_Handler ()
		{
			if (cb_installApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageInstallObserver_ == null)
				cb_installApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageInstallObserver_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLZL_Z) n_InstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageInstallObserver_);
			return cb_installApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageInstallObserver_;
		}

		static bool n_InstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageInstallObserver_ (IntPtr jnienv, IntPtr native__this, IntPtr native_apkFilePath, bool installOnSDCard, IntPtr native_observer)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var apkFilePath = JNIEnv.GetString (native_apkFilePath, JniHandleOwnership.DoNotTransfer);
			var observer = (global::Android.Content.PM.IPackageInstallObserver)global::Java.Lang.Object.GetObject<global::Android.Content.PM.IPackageInstallObserver> (native_observer, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.InstallApplication (apkFilePath, installOnSDCard, observer);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='installApplication' and count(parameter)=3 and parameter[1][@type='java.lang.String'] and parameter[2][@type='boolean'] and parameter[3][@type='android.content.pm.IPackageInstallObserver']]"
		[Register ("installApplication", "(Ljava/lang/String;ZLandroid/content/pm/IPackageInstallObserver;)Z", "GetInstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageInstallObserver_Handler")]
		public virtual unsafe bool InstallApplication (string apkFilePath, bool installOnSDCard, global::Android.Content.PM.IPackageInstallObserver observer)
		{
			const string __id = "installApplication.(Ljava/lang/String;ZLandroid/content/pm/IPackageInstallObserver;)Z";
			IntPtr native_apkFilePath = JNIEnv.NewString (apkFilePath);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (native_apkFilePath);
				__args [1] = new JniArgumentValue (installOnSDCard);
				__args [2] = new JniArgumentValue ((observer == null) ? IntPtr.Zero : ((global::Java.Lang.Object) observer).Handle);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_apkFilePath);
				global::System.GC.KeepAlive (observer);
			}
		}

		static Delegate cb_isCCZCAllowBTOthers;
#pragma warning disable 0169
		static Delegate GetIsCCZCAllowBTOthersHandler ()
		{
			if (cb_isCCZCAllowBTOthers == null)
				cb_isCCZCAllowBTOthers = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_V) n_IsCCZCAllowBTOthers);
			return cb_isCCZCAllowBTOthers;
		}

		static void n_IsCCZCAllowBTOthers (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.IsCCZCAllowBTOthers ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='isCCZCAllowBTOthers' and count(parameter)=0]"
		[Register ("isCCZCAllowBTOthers", "()V", "GetIsCCZCAllowBTOthersHandler")]
		public virtual unsafe void IsCCZCAllowBTOthers ()
		{
			const string __id = "isCCZCAllowBTOthers.()V";
			try {
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, null);
			} finally {
			}
		}

		static Delegate cb_isCCZCNotAllowBTOthers;
#pragma warning disable 0169
		static Delegate GetIsCCZCNotAllowBTOthersHandler ()
		{
			if (cb_isCCZCNotAllowBTOthers == null)
				cb_isCCZCNotAllowBTOthers = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_V) n_IsCCZCNotAllowBTOthers);
			return cb_isCCZCNotAllowBTOthers;
		}

		static void n_IsCCZCNotAllowBTOthers (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.IsCCZCNotAllowBTOthers ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='isCCZCNotAllowBTOthers' and count(parameter)=0]"
		[Register ("isCCZCNotAllowBTOthers", "()V", "GetIsCCZCNotAllowBTOthersHandler")]
		public virtual unsafe void IsCCZCNotAllowBTOthers ()
		{
			const string __id = "isCCZCNotAllowBTOthers.()V";
			try {
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, null);
			} finally {
			}
		}

		static Delegate cb_isDeviceOwner_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetIsDeviceOwner_Ljava_lang_String_Handler ()
		{
			if (cb_isDeviceOwner_Ljava_lang_String_ == null)
				cb_isDeviceOwner_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_IsDeviceOwner_Ljava_lang_String_);
			return cb_isDeviceOwner_Ljava_lang_String_;
		}

		static bool n_IsDeviceOwner_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_name)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var name = JNIEnv.GetString (native_name, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.IsDeviceOwner (name);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='isDeviceOwner' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("isDeviceOwner", "(Ljava/lang/String;)Z", "GetIsDeviceOwner_Ljava_lang_String_Handler")]
		public virtual unsafe bool IsDeviceOwner (string name)
		{
			const string __id = "isDeviceOwner.(Ljava/lang/String;)Z";
			IntPtr native_name = JNIEnv.NewString (name);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_name);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_name);
			}
		}

		static Delegate cb_isFeatureSupport_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetIsFeatureSupport_Ljava_lang_String_Handler ()
		{
			if (cb_isFeatureSupport_Ljava_lang_String_ == null)
				cb_isFeatureSupport_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_IsFeatureSupport_Ljava_lang_String_);
			return cb_isFeatureSupport_Ljava_lang_String_;
		}

		static bool n_IsFeatureSupport_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_methodName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var methodName = JNIEnv.GetString (native_methodName, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.IsFeatureSupport (methodName);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='isFeatureSupport' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("isFeatureSupport", "(Ljava/lang/String;)Z", "GetIsFeatureSupport_Ljava_lang_String_Handler")]
		public virtual unsafe bool IsFeatureSupport (string methodName)
		{
			const string __id = "isFeatureSupport.(Ljava/lang/String;)Z";
			IntPtr native_methodName = JNIEnv.NewString (methodName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_methodName);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_methodName);
			}
		}

		static Delegate cb_queryAPN_Ljava_lang_String_arrayLjava_lang_String_;
#pragma warning disable 0169
		static Delegate GetQueryAPN_Ljava_lang_String_arrayLjava_lang_String_Handler ()
		{
			if (cb_queryAPN_Ljava_lang_String_arrayLjava_lang_String_ == null)
				cb_queryAPN_Ljava_lang_String_arrayLjava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_L) n_QueryAPN_Ljava_lang_String_arrayLjava_lang_String_);
			return cb_queryAPN_Ljava_lang_String_arrayLjava_lang_String_;
		}

		static IntPtr n_QueryAPN_Ljava_lang_String_arrayLjava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_selection, IntPtr native_selectionArgs)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var selection = JNIEnv.GetString (native_selection, JniHandleOwnership.DoNotTransfer);
			var selectionArgs = (string[]) JNIEnv.GetArray (native_selectionArgs, JniHandleOwnership.DoNotTransfer, typeof (string));
			IntPtr __ret = JNIEnv.NewString (__this.QueryAPN (selection, selectionArgs));
			if (selectionArgs != null)
				JNIEnv.CopyArray (selectionArgs, native_selectionArgs);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='queryAPN' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='java.lang.String[]']]"
		[Register ("queryAPN", "(Ljava/lang/String;[Ljava/lang/String;)Ljava/lang/String;", "GetQueryAPN_Ljava_lang_String_arrayLjava_lang_String_Handler")]
		public virtual unsafe string QueryAPN (string selection, string[] selectionArgs)
		{
			const string __id = "queryAPN.(Ljava/lang/String;[Ljava/lang/String;)Ljava/lang/String;";
			IntPtr native_selection = JNIEnv.NewString (selection);
			IntPtr native_selectionArgs = JNIEnv.NewArray (selectionArgs);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_selection);
				__args [1] = new JniArgumentValue (native_selectionArgs);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
			} finally {
				JNIEnv.DeleteLocalRef (native_selection);
				if (selectionArgs != null) {
					JNIEnv.CopyArray (native_selectionArgs, selectionArgs);
					JNIEnv.DeleteLocalRef (native_selectionArgs);
				}
				global::System.GC.KeepAlive (selectionArgs);
			}
		}

		static Delegate cb_removeCCZCBTWhiteList_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetRemoveCCZCBTWhiteList_Ljava_lang_String_Handler ()
		{
			if (cb_removeCCZCBTWhiteList_Ljava_lang_String_ == null)
				cb_removeCCZCBTWhiteList_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_RemoveCCZCBTWhiteList_Ljava_lang_String_);
			return cb_removeCCZCBTWhiteList_Ljava_lang_String_;
		}

		static bool n_RemoveCCZCBTWhiteList_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_mac)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var mac = JNIEnv.GetString (native_mac, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.RemoveCCZCBTWhiteList (mac);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='removeCCZCBTWhiteList' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("removeCCZCBTWhiteList", "(Ljava/lang/String;)Z", "GetRemoveCCZCBTWhiteList_Ljava_lang_String_Handler")]
		public virtual unsafe bool RemoveCCZCBTWhiteList (string mac)
		{
			const string __id = "removeCCZCBTWhiteList.(Ljava/lang/String;)Z";
			IntPtr native_mac = JNIEnv.NewString (mac);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_mac);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_mac);
			}
		}

		static Delegate cb_removeCCZCPkgWhiteList_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetRemoveCCZCPkgWhiteList_Ljava_lang_String_Handler ()
		{
			if (cb_removeCCZCPkgWhiteList_Ljava_lang_String_ == null)
				cb_removeCCZCPkgWhiteList_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_RemoveCCZCPkgWhiteList_Ljava_lang_String_);
			return cb_removeCCZCPkgWhiteList_Ljava_lang_String_;
		}

		static bool n_RemoveCCZCPkgWhiteList_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_pkg)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pkg = JNIEnv.GetString (native_pkg, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.RemoveCCZCPkgWhiteList (pkg);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='removeCCZCPkgWhiteList' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("removeCCZCPkgWhiteList", "(Ljava/lang/String;)Z", "GetRemoveCCZCPkgWhiteList_Ljava_lang_String_Handler")]
		public virtual unsafe bool RemoveCCZCPkgWhiteList (string pkg)
		{
			const string __id = "removeCCZCPkgWhiteList.(Ljava/lang/String;)Z";
			IntPtr native_pkg = JNIEnv.NewString (pkg);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_pkg);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_pkg);
			}
		}

		static Delegate cb_removeDefaultLauncher_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetRemoveDefaultLauncher_Ljava_lang_String_Handler ()
		{
			if (cb_removeDefaultLauncher_Ljava_lang_String_ == null)
				cb_removeDefaultLauncher_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_RemoveDefaultLauncher_Ljava_lang_String_);
			return cb_removeDefaultLauncher_Ljava_lang_String_;
		}

		static bool n_RemoveDefaultLauncher_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.RemoveDefaultLauncher (packageName);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='removeDefaultLauncher' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("removeDefaultLauncher", "(Ljava/lang/String;)Z", "GetRemoveDefaultLauncher_Ljava_lang_String_Handler")]
		public virtual unsafe bool RemoveDefaultLauncher (string packageName)
		{
			const string __id = "removeDefaultLauncher.(Ljava/lang/String;)Z";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packageName);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_removeFromWifiWhiteList_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetRemoveFromWifiWhiteList_Ljava_lang_String_Handler ()
		{
			if (cb_removeFromWifiWhiteList_Ljava_lang_String_ == null)
				cb_removeFromWifiWhiteList_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_RemoveFromWifiWhiteList_Ljava_lang_String_);
			return cb_removeFromWifiWhiteList_Ljava_lang_String_;
		}

		static bool n_RemoveFromWifiWhiteList_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_ssid)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var ssid = JNIEnv.GetString (native_ssid, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.RemoveFromWifiWhiteList (ssid);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='removeFromWifiWhiteList' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("removeFromWifiWhiteList", "(Ljava/lang/String;)Z", "GetRemoveFromWifiWhiteList_Ljava_lang_String_Handler")]
		public virtual unsafe bool RemoveFromWifiWhiteList (string ssid)
		{
			const string __id = "removeFromWifiWhiteList.(Ljava/lang/String;)Z";
			IntPtr native_ssid = JNIEnv.NewString (ssid);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_ssid);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_ssid);
			}
		}

		static Delegate cb_resetPassword;
#pragma warning disable 0169
		static Delegate GetResetPasswordHandler ()
		{
			if (cb_resetPassword == null)
				cb_resetPassword = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_V) n_ResetPassword);
			return cb_resetPassword;
		}

		static void n_ResetPassword (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.ResetPassword ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='resetPassword' and count(parameter)=0]"
		[Register ("resetPassword", "()V", "GetResetPasswordHandler")]
		public virtual unsafe void ResetPassword ()
		{
			const string __id = "resetPassword.()V";
			try {
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, null);
			} finally {
			}
		}

		static Delegate cb_saveLockPassword_Ljava_lang_String_I;
#pragma warning disable 0169
		static Delegate GetSaveLockPassword_Ljava_lang_String_IHandler ()
		{
			if (cb_saveLockPassword_Ljava_lang_String_I == null)
				cb_saveLockPassword_Ljava_lang_String_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLI_V) n_SaveLockPassword_Ljava_lang_String_I);
			return cb_saveLockPassword_Ljava_lang_String_I;
		}

		static void n_SaveLockPassword_Ljava_lang_String_I (IntPtr jnienv, IntPtr native__this, IntPtr native_password, int quality)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var password = JNIEnv.GetString (native_password, JniHandleOwnership.DoNotTransfer);
			__this.SaveLockPassword (password, quality);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='saveLockPassword' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int']]"
		[Register ("saveLockPassword", "(Ljava/lang/String;I)V", "GetSaveLockPassword_Ljava_lang_String_IHandler")]
		public virtual unsafe void SaveLockPassword (string password, int quality)
		{
			const string __id = "saveLockPassword.(Ljava/lang/String;I)V";
			IntPtr native_password = JNIEnv.NewString (password);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_password);
				__args [1] = new JniArgumentValue (quality);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_password);
			}
		}

		static Delegate cb_saveLockPattern_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSaveLockPattern_Ljava_lang_String_Handler ()
		{
			if (cb_saveLockPattern_Ljava_lang_String_ == null)
				cb_saveLockPattern_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_SaveLockPattern_Ljava_lang_String_);
			return cb_saveLockPattern_Ljava_lang_String_;
		}

		static void n_SaveLockPattern_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_pattern)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pattern = JNIEnv.GetString (native_pattern, JniHandleOwnership.DoNotTransfer);
			__this.SaveLockPattern (pattern);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='saveLockPattern' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("saveLockPattern", "(Ljava/lang/String;)V", "GetSaveLockPattern_Ljava_lang_String_Handler")]
		public virtual unsafe void SaveLockPattern (string pattern)
		{
			const string __id = "saveLockPattern.(Ljava/lang/String;)V";
			IntPtr native_pattern = JNIEnv.NewString (pattern);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_pattern);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_pattern);
			}
		}

		static Delegate cb_setAPN_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_IILjava_lang_String_Ljava_lang_String_ILjava_lang_String_Z;
#pragma warning disable 0169
		static Delegate GetSetAPN_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_IILjava_lang_String_Ljava_lang_String_ILjava_lang_String_ZHandler ()
		{
			if (cb_setAPN_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_IILjava_lang_String_Ljava_lang_String_ILjava_lang_String_Z == null)
				cb_setAPN_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_IILjava_lang_String_Ljava_lang_String_ILjava_lang_String_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLLLILLLLLLLIILLILZ_Z) n_SetAPN_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_IILjava_lang_String_Ljava_lang_String_ILjava_lang_String_Z);
			return cb_setAPN_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_IILjava_lang_String_Ljava_lang_String_ILjava_lang_String_Z;
		}

		static bool n_SetAPN_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_IILjava_lang_String_Ljava_lang_String_ILjava_lang_String_Z (IntPtr jnienv, IntPtr native__this, IntPtr native_name, IntPtr native_apn, IntPtr native_proxy, int port, IntPtr native_user, IntPtr native_server, IntPtr native_password, IntPtr native_mmsc, IntPtr native_mcc, IntPtr native_mnc, IntPtr native_mmsproxy, int mmsport, int authtype, IntPtr native_type, IntPtr native_protocol, int bearer, IntPtr native_roamingprotocol, bool current)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var name = JNIEnv.GetString (native_name, JniHandleOwnership.DoNotTransfer);
			var apn = JNIEnv.GetString (native_apn, JniHandleOwnership.DoNotTransfer);
			var proxy = JNIEnv.GetString (native_proxy, JniHandleOwnership.DoNotTransfer);
			var user = JNIEnv.GetString (native_user, JniHandleOwnership.DoNotTransfer);
			var server = JNIEnv.GetString (native_server, JniHandleOwnership.DoNotTransfer);
			var password = JNIEnv.GetString (native_password, JniHandleOwnership.DoNotTransfer);
			var mmsc = JNIEnv.GetString (native_mmsc, JniHandleOwnership.DoNotTransfer);
			var mcc = JNIEnv.GetString (native_mcc, JniHandleOwnership.DoNotTransfer);
			var mnc = JNIEnv.GetString (native_mnc, JniHandleOwnership.DoNotTransfer);
			var mmsproxy = JNIEnv.GetString (native_mmsproxy, JniHandleOwnership.DoNotTransfer);
			var type = JNIEnv.GetString (native_type, JniHandleOwnership.DoNotTransfer);
			var protocol = JNIEnv.GetString (native_protocol, JniHandleOwnership.DoNotTransfer);
			var roamingprotocol = JNIEnv.GetString (native_roamingprotocol, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.SetAPN (name, apn, proxy, port, user, server, password, mmsc, mcc, mnc, mmsproxy, mmsport, authtype, type, protocol, bearer, roamingprotocol, current);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setAPN' and count(parameter)=18 and parameter[1][@type='java.lang.String'] and parameter[2][@type='java.lang.String'] and parameter[3][@type='java.lang.String'] and parameter[4][@type='int'] and parameter[5][@type='java.lang.String'] and parameter[6][@type='java.lang.String'] and parameter[7][@type='java.lang.String'] and parameter[8][@type='java.lang.String'] and parameter[9][@type='java.lang.String'] and parameter[10][@type='java.lang.String'] and parameter[11][@type='java.lang.String'] and parameter[12][@type='int'] and parameter[13][@type='int'] and parameter[14][@type='java.lang.String'] and parameter[15][@type='java.lang.String'] and parameter[16][@type='int'] and parameter[17][@type='java.lang.String'] and parameter[18][@type='boolean']]"
		[Register ("setAPN", "(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IILjava/lang/String;Ljava/lang/String;ILjava/lang/String;Z)Z", "GetSetAPN_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_Ljava_lang_String_IILjava_lang_String_Ljava_lang_String_ILjava_lang_String_ZHandler")]
		public virtual unsafe bool SetAPN (string name, string apn, string proxy, int port, string user, string server, string password, string mmsc, string mcc, string mnc, string mmsproxy, int mmsport, int authtype, string type, string protocol, int bearer, string roamingprotocol, bool current)
		{
			const string __id = "setAPN.(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IILjava/lang/String;Ljava/lang/String;ILjava/lang/String;Z)Z";
			IntPtr native_name = JNIEnv.NewString (name);
			IntPtr native_apn = JNIEnv.NewString (apn);
			IntPtr native_proxy = JNIEnv.NewString (proxy);
			IntPtr native_user = JNIEnv.NewString (user);
			IntPtr native_server = JNIEnv.NewString (server);
			IntPtr native_password = JNIEnv.NewString (password);
			IntPtr native_mmsc = JNIEnv.NewString (mmsc);
			IntPtr native_mcc = JNIEnv.NewString (mcc);
			IntPtr native_mnc = JNIEnv.NewString (mnc);
			IntPtr native_mmsproxy = JNIEnv.NewString (mmsproxy);
			IntPtr native_type = JNIEnv.NewString (type);
			IntPtr native_protocol = JNIEnv.NewString (protocol);
			IntPtr native_roamingprotocol = JNIEnv.NewString (roamingprotocol);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [18];
				__args [0] = new JniArgumentValue (native_name);
				__args [1] = new JniArgumentValue (native_apn);
				__args [2] = new JniArgumentValue (native_proxy);
				__args [3] = new JniArgumentValue (port);
				__args [4] = new JniArgumentValue (native_user);
				__args [5] = new JniArgumentValue (native_server);
				__args [6] = new JniArgumentValue (native_password);
				__args [7] = new JniArgumentValue (native_mmsc);
				__args [8] = new JniArgumentValue (native_mcc);
				__args [9] = new JniArgumentValue (native_mnc);
				__args [10] = new JniArgumentValue (native_mmsproxy);
				__args [11] = new JniArgumentValue (mmsport);
				__args [12] = new JniArgumentValue (authtype);
				__args [13] = new JniArgumentValue (native_type);
				__args [14] = new JniArgumentValue (native_protocol);
				__args [15] = new JniArgumentValue (bearer);
				__args [16] = new JniArgumentValue (native_roamingprotocol);
				__args [17] = new JniArgumentValue (current);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_name);
				JNIEnv.DeleteLocalRef (native_apn);
				JNIEnv.DeleteLocalRef (native_proxy);
				JNIEnv.DeleteLocalRef (native_user);
				JNIEnv.DeleteLocalRef (native_server);
				JNIEnv.DeleteLocalRef (native_password);
				JNIEnv.DeleteLocalRef (native_mmsc);
				JNIEnv.DeleteLocalRef (native_mcc);
				JNIEnv.DeleteLocalRef (native_mnc);
				JNIEnv.DeleteLocalRef (native_mmsproxy);
				JNIEnv.DeleteLocalRef (native_type);
				JNIEnv.DeleteLocalRef (native_protocol);
				JNIEnv.DeleteLocalRef (native_roamingprotocol);
			}
		}

		static Delegate cb_setAirplaneMode_Z;
#pragma warning disable 0169
		static Delegate GetSetAirplaneMode_ZHandler ()
		{
			if (cb_setAirplaneMode_Z == null)
				cb_setAirplaneMode_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetAirplaneMode_Z);
			return cb_setAirplaneMode_Z;
		}

		static void n_SetAirplaneMode_Z (IntPtr jnienv, IntPtr native__this, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.SetAirplaneMode (enable);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setAirplaneMode' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("setAirplaneMode", "(Z)V", "GetSetAirplaneMode_ZHandler")]
		public virtual unsafe void SetAirplaneMode (bool enable)
		{
			const string __id = "setAirplaneMode.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (enable);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_setAllowInstallApps_Ljava_lang_String_II;
#pragma warning disable 0169
		static Delegate GetSetAllowInstallApps_Ljava_lang_String_IIHandler ()
		{
			if (cb_setAllowInstallApps_Ljava_lang_String_II == null)
				cb_setAllowInstallApps_Ljava_lang_String_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLII_V) n_SetAllowInstallApps_Ljava_lang_String_II);
			return cb_setAllowInstallApps_Ljava_lang_String_II;
		}

		static void n_SetAllowInstallApps_Ljava_lang_String_II (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName, int mode, int action)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			__this.SetAllowInstallApps (packageName, mode, action);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setAllowInstallApps' and count(parameter)=3 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int'] and parameter[3][@type='int']]"
		[Register ("setAllowInstallApps", "(Ljava/lang/String;II)V", "GetSetAllowInstallApps_Ljava_lang_String_IIHandler")]
		public virtual unsafe void SetAllowInstallApps (string packageName, int mode, int action)
		{
			const string __id = "setAllowInstallApps.(Ljava/lang/String;II)V";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (native_packageName);
				__args [1] = new JniArgumentValue (mode);
				__args [2] = new JniArgumentValue (action);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_setApplicationEnabledSetting_Ljava_lang_String_Z;
#pragma warning disable 0169
		static Delegate GetSetApplicationEnabledSetting_Ljava_lang_String_ZHandler ()
		{
			if (cb_setApplicationEnabledSetting_Ljava_lang_String_Z == null)
				cb_setApplicationEnabledSetting_Ljava_lang_String_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLZ_V) n_SetApplicationEnabledSetting_Ljava_lang_String_Z);
			return cb_setApplicationEnabledSetting_Ljava_lang_String_Z;
		}

		static void n_SetApplicationEnabledSetting_Ljava_lang_String_Z (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			__this.SetApplicationEnabledSetting (packageName, enable);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setApplicationEnabledSetting' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='boolean']]"
		[Register ("setApplicationEnabledSetting", "(Ljava/lang/String;Z)V", "GetSetApplicationEnabledSetting_Ljava_lang_String_ZHandler")]
		public virtual unsafe void SetApplicationEnabledSetting (string packageName, bool enable)
		{
			const string __id = "setApplicationEnabledSetting.(Ljava/lang/String;Z)V";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_packageName);
				__args [1] = new JniArgumentValue (enable);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_setAutoRunningApp_Landroid_content_ComponentName_I;
#pragma warning disable 0169
		static Delegate GetSetAutoRunningApp_Landroid_content_ComponentName_IHandler ()
		{
			if (cb_setAutoRunningApp_Landroid_content_ComponentName_I == null)
				cb_setAutoRunningApp_Landroid_content_ComponentName_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLI_V) n_SetAutoRunningApp_Landroid_content_ComponentName_I);
			return cb_setAutoRunningApp_Landroid_content_ComponentName_I;
		}

		static void n_SetAutoRunningApp_Landroid_content_ComponentName_I (IntPtr jnienv, IntPtr native__this, IntPtr native_componentName, int action)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var componentName = global::Java.Lang.Object.GetObject<global::Android.Content.ComponentName> (native_componentName, JniHandleOwnership.DoNotTransfer);
			__this.SetAutoRunningApp (componentName, action);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setAutoRunningApp' and count(parameter)=2 and parameter[1][@type='android.content.ComponentName'] and parameter[2][@type='int']]"
		[Register ("setAutoRunningApp", "(Landroid/content/ComponentName;I)V", "GetSetAutoRunningApp_Landroid_content_ComponentName_IHandler")]
		public virtual unsafe void SetAutoRunningApp (global::Android.Content.ComponentName componentName, int action)
		{
			const string __id = "setAutoRunningApp.(Landroid/content/ComponentName;I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue ((componentName == null) ? IntPtr.Zero : ((global::Java.Lang.Object) componentName).Handle);
				__args [1] = new JniArgumentValue (action);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				global::System.GC.KeepAlive (componentName);
			}
		}

		static Delegate cb_setCurrentTime_J;
#pragma warning disable 0169
		static Delegate GetSetCurrentTime_JHandler ()
		{
			if (cb_setCurrentTime_J == null)
				cb_setCurrentTime_J = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPJ_Z) n_SetCurrentTime_J);
			return cb_setCurrentTime_J;
		}

		static bool n_SetCurrentTime_J (IntPtr jnienv, IntPtr native__this, long when)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.SetCurrentTime (when);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setCurrentTime' and count(parameter)=1 and parameter[1][@type='long']]"
		[Register ("setCurrentTime", "(J)Z", "GetSetCurrentTime_JHandler")]
		public virtual unsafe bool SetCurrentTime (long when)
		{
			const string __id = "setCurrentTime.(J)Z";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (when);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_setDefaultLauncher_Landroid_content_ComponentName_;
#pragma warning disable 0169
		static Delegate GetSetDefaultLauncher_Landroid_content_ComponentName_Handler ()
		{
			if (cb_setDefaultLauncher_Landroid_content_ComponentName_ == null)
				cb_setDefaultLauncher_Landroid_content_ComponentName_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_SetDefaultLauncher_Landroid_content_ComponentName_);
			return cb_setDefaultLauncher_Landroid_content_ComponentName_;
		}

		static bool n_SetDefaultLauncher_Landroid_content_ComponentName_ (IntPtr jnienv, IntPtr native__this, IntPtr native_componentName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var componentName = global::Java.Lang.Object.GetObject<global::Android.Content.ComponentName> (native_componentName, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.SetDefaultLauncher (componentName);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setDefaultLauncher' and count(parameter)=1 and parameter[1][@type='android.content.ComponentName']]"
		[Register ("setDefaultLauncher", "(Landroid/content/ComponentName;)Z", "GetSetDefaultLauncher_Landroid_content_ComponentName_Handler")]
		public virtual unsafe bool SetDefaultLauncher (global::Android.Content.ComponentName componentName)
		{
			const string __id = "setDefaultLauncher.(Landroid/content/ComponentName;)Z";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue ((componentName == null) ? IntPtr.Zero : ((global::Java.Lang.Object) componentName).Handle);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				global::System.GC.KeepAlive (componentName);
			}
		}

		static Delegate cb_setDeviceOwner_Landroid_content_ComponentName_;
#pragma warning disable 0169
		static Delegate GetSetDeviceOwner_Landroid_content_ComponentName_Handler ()
		{
			if (cb_setDeviceOwner_Landroid_content_ComponentName_ == null)
				cb_setDeviceOwner_Landroid_content_ComponentName_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_SetDeviceOwner_Landroid_content_ComponentName_);
			return cb_setDeviceOwner_Landroid_content_ComponentName_;
		}

		static void n_SetDeviceOwner_Landroid_content_ComponentName_ (IntPtr jnienv, IntPtr native__this, IntPtr native_name)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var name = global::Java.Lang.Object.GetObject<global::Android.Content.ComponentName> (native_name, JniHandleOwnership.DoNotTransfer);
			__this.SetDeviceOwner (name);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setDeviceOwner' and count(parameter)=1 and parameter[1][@type='android.content.ComponentName']]"
		[Register ("setDeviceOwner", "(Landroid/content/ComponentName;)V", "GetSetDeviceOwner_Landroid_content_ComponentName_Handler")]
		public virtual unsafe void SetDeviceOwner (global::Android.Content.ComponentName name)
		{
			const string __id = "setDeviceOwner.(Landroid/content/ComponentName;)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue ((name == null) ? IntPtr.Zero : ((global::Java.Lang.Object) name).Handle);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				global::System.GC.KeepAlive (name);
			}
		}

		static Delegate cb_setHideApplicationIcon_Ljava_lang_String_I;
#pragma warning disable 0169
		static Delegate GetSetHideApplicationIcon_Ljava_lang_String_IHandler ()
		{
			if (cb_setHideApplicationIcon_Ljava_lang_String_I == null)
				cb_setHideApplicationIcon_Ljava_lang_String_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLI_V) n_SetHideApplicationIcon_Ljava_lang_String_I);
			return cb_setHideApplicationIcon_Ljava_lang_String_I;
		}

		static void n_SetHideApplicationIcon_Ljava_lang_String_I (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName, int action)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			__this.SetHideApplicationIcon (packageName, action);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setHideApplicationIcon' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int']]"
		[Register ("setHideApplicationIcon", "(Ljava/lang/String;I)V", "GetSetHideApplicationIcon_Ljava_lang_String_IHandler")]
		public virtual unsafe void SetHideApplicationIcon (string packageName, int action)
		{
			const string __id = "setHideApplicationIcon.(Ljava/lang/String;I)V";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_packageName);
				__args [1] = new JniArgumentValue (action);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_setLocationEnabled_Z;
#pragma warning disable 0169
		static Delegate GetSetLocationEnabled_ZHandler ()
		{
			if (cb_setLocationEnabled_Z == null)
				cb_setLocationEnabled_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetLocationEnabled_Z);
			return cb_setLocationEnabled_Z;
		}

		static void n_SetLocationEnabled_Z (IntPtr jnienv, IntPtr native__this, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.SetLocationEnabled (enable);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setLocationEnabled' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("setLocationEnabled", "(Z)V", "GetSetLocationEnabled_ZHandler")]
		public virtual unsafe void SetLocationEnabled (bool enable)
		{
			const string __id = "setLocationEnabled.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (enable);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_setLockScreenEnabled_Z;
#pragma warning disable 0169
		static Delegate GetSetLockScreenEnabled_ZHandler ()
		{
			if (cb_setLockScreenEnabled_Z == null)
				cb_setLockScreenEnabled_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetLockScreenEnabled_Z);
			return cb_setLockScreenEnabled_Z;
		}

		static void n_SetLockScreenEnabled_Z (IntPtr jnienv, IntPtr native__this, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.SetLockScreenEnabled (enable);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setLockScreenEnabled' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("setLockScreenEnabled", "(Z)V", "GetSetLockScreenEnabled_ZHandler")]
		public virtual unsafe void SetLockScreenEnabled (bool enable)
		{
			const string __id = "setLockScreenEnabled.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (enable);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_setLockSreenNon;
#pragma warning disable 0169
		static Delegate GetSetLockSreenNonHandler ()
		{
			if (cb_setLockSreenNon == null)
				cb_setLockSreenNon = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_V) n_SetLockSreenNon);
			return cb_setLockSreenNon;
		}

		static void n_SetLockSreenNon (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.SetLockSreenNon ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setLockSreenNon' and count(parameter)=0]"
		[Register ("setLockSreenNon", "()V", "GetSetLockSreenNonHandler")]
		public virtual unsafe void SetLockSreenNon ()
		{
			const string __id = "setLockSreenNon.()V";
			try {
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, null);
			} finally {
			}
		}

		static Delegate cb_setLockTaskMode_Ljava_lang_String_Z;
#pragma warning disable 0169
		static Delegate GetSetLockTaskMode_Ljava_lang_String_ZHandler ()
		{
			if (cb_setLockTaskMode_Ljava_lang_String_Z == null)
				cb_setLockTaskMode_Ljava_lang_String_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLZ_V) n_SetLockTaskMode_Ljava_lang_String_Z);
			return cb_setLockTaskMode_Ljava_lang_String_Z;
		}

		static void n_SetLockTaskMode_Ljava_lang_String_Z (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			__this.SetLockTaskMode (packageName, enable);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setLockTaskMode' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='boolean']]"
		[Register ("setLockTaskMode", "(Ljava/lang/String;Z)V", "GetSetLockTaskMode_Ljava_lang_String_ZHandler")]
		public virtual unsafe void SetLockTaskMode (string packageName, bool enable)
		{
			const string __id = "setLockTaskMode.(Ljava/lang/String;Z)V";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_packageName);
				__args [1] = new JniArgumentValue (enable);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_setLockTaskModePassword_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetLockTaskModePassword_Ljava_lang_String_Handler ()
		{
			if (cb_setLockTaskModePassword_Ljava_lang_String_ == null)
				cb_setLockTaskModePassword_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_V) n_SetLockTaskModePassword_Ljava_lang_String_);
			return cb_setLockTaskModePassword_Ljava_lang_String_;
		}

		static void n_SetLockTaskModePassword_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			__this.SetLockTaskModePassword (packageName);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setLockTaskModePassword' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("setLockTaskModePassword", "(Ljava/lang/String;)V", "GetSetLockTaskModePassword_Ljava_lang_String_Handler")]
		public virtual unsafe void SetLockTaskModePassword (string packageName)
		{
			const string __id = "setLockTaskModePassword.(Ljava/lang/String;)V";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packageName);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_setPackageInstaller_Ljava_lang_String_I;
#pragma warning disable 0169
		static Delegate GetSetPackageInstaller_Ljava_lang_String_IHandler ()
		{
			if (cb_setPackageInstaller_Ljava_lang_String_I == null)
				cb_setPackageInstaller_Ljava_lang_String_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLI_V) n_SetPackageInstaller_Ljava_lang_String_I);
			return cb_setPackageInstaller_Ljava_lang_String_I;
		}

		static void n_SetPackageInstaller_Ljava_lang_String_I (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName, int action)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			__this.SetPackageInstaller (packageName, action);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setPackageInstaller' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int']]"
		[Register ("setPackageInstaller", "(Ljava/lang/String;I)V", "GetSetPackageInstaller_Ljava_lang_String_IHandler")]
		public virtual unsafe void SetPackageInstaller (string packageName, int action)
		{
			const string __id = "setPackageInstaller.(Ljava/lang/String;I)V";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_packageName);
				__args [1] = new JniArgumentValue (action);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_setProximityScanEnabled_Z;
#pragma warning disable 0169
		static Delegate GetSetProximityScanEnabled_ZHandler ()
		{
			if (cb_setProximityScanEnabled_Z == null)
				cb_setProximityScanEnabled_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SetProximityScanEnabled_Z);
			return cb_setProximityScanEnabled_Z;
		}

		static void n_SetProximityScanEnabled_Z (IntPtr jnienv, IntPtr native__this, bool enabled)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.SetProximityScanEnabled (enabled);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setProximityScanEnabled' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("setProximityScanEnabled", "(Z)V", "GetSetProximityScanEnabled_ZHandler")]
		public virtual unsafe void SetProximityScanEnabled (bool enabled)
		{
			const string __id = "setProximityScanEnabled.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (enabled);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_setRestrictionPolicy_Ljava_lang_String_I;
#pragma warning disable 0169
		static Delegate GetSetRestrictionPolicy_Ljava_lang_String_IHandler ()
		{
			if (cb_setRestrictionPolicy_Ljava_lang_String_I == null)
				cb_setRestrictionPolicy_Ljava_lang_String_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLI_I) n_SetRestrictionPolicy_Ljava_lang_String_I);
			return cb_setRestrictionPolicy_Ljava_lang_String_I;
		}

		static int n_SetRestrictionPolicy_Ljava_lang_String_I (IntPtr jnienv, IntPtr native__this, IntPtr native_faction, int status)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var faction = JNIEnv.GetString (native_faction, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.SetRestrictionPolicy (faction, status);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setRestrictionPolicy' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int']]"
		[Register ("setRestrictionPolicy", "(Ljava/lang/String;I)I", "GetSetRestrictionPolicy_Ljava_lang_String_IHandler")]
		public virtual unsafe int SetRestrictionPolicy (string faction, int status)
		{
			const string __id = "setRestrictionPolicy.(Ljava/lang/String;I)I";
			IntPtr native_faction = JNIEnv.NewString (faction);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_faction);
				__args [1] = new JniArgumentValue (status);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_faction);
			}
		}

		static Delegate cb_setSettingProperty_Ljava_lang_String_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetSettingProperty_Ljava_lang_String_Ljava_lang_String_Handler ()
		{
			if (cb_setSettingProperty_Ljava_lang_String_Ljava_lang_String_ == null)
				cb_setSettingProperty_Ljava_lang_String_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_Z) n_SetSettingProperty_Ljava_lang_String_Ljava_lang_String_);
			return cb_setSettingProperty_Ljava_lang_String_Ljava_lang_String_;
		}

		static bool n_SetSettingProperty_Ljava_lang_String_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_keyName, IntPtr native_value)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var keyName = JNIEnv.GetString (native_keyName, JniHandleOwnership.DoNotTransfer);
			var value = JNIEnv.GetString (native_value, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.SetSettingProperty (keyName, value);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setSettingProperty' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='java.lang.String']]"
		[Register ("setSettingProperty", "(Ljava/lang/String;Ljava/lang/String;)Z", "GetSetSettingProperty_Ljava_lang_String_Ljava_lang_String_Handler")]
		public virtual unsafe bool SetSettingProperty (string keyName, string value)
		{
			const string __id = "setSettingProperty.(Ljava/lang/String;Ljava/lang/String;)Z";
			IntPtr native_keyName = JNIEnv.NewString (keyName);
			IntPtr native_value = JNIEnv.NewString (value);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_keyName);
				__args [1] = new JniArgumentValue (native_value);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_keyName);
				JNIEnv.DeleteLocalRef (native_value);
			}
		}

		static Delegate cb_setSysProperties_Ljava_lang_String_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetSetSysProperties_Ljava_lang_String_Ljava_lang_String_Handler ()
		{
			if (cb_setSysProperties_Ljava_lang_String_Ljava_lang_String_ == null)
				cb_setSysProperties_Ljava_lang_String_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLL_V) n_SetSysProperties_Ljava_lang_String_Ljava_lang_String_);
			return cb_setSysProperties_Ljava_lang_String_Ljava_lang_String_;
		}

		static void n_SetSysProperties_Ljava_lang_String_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_key, IntPtr native_value)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var key = JNIEnv.GetString (native_key, JniHandleOwnership.DoNotTransfer);
			var value = JNIEnv.GetString (native_value, JniHandleOwnership.DoNotTransfer);
			__this.SetSysProperties (key, value);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='setSysProperties' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='java.lang.String']]"
		[Register ("setSysProperties", "(Ljava/lang/String;Ljava/lang/String;)V", "GetSetSysProperties_Ljava_lang_String_Ljava_lang_String_Handler")]
		public virtual unsafe void SetSysProperties (string key, string value)
		{
			const string __id = "setSysProperties.(Ljava/lang/String;Ljava/lang/String;)V";
			IntPtr native_key = JNIEnv.NewString (key);
			IntPtr native_value = JNIEnv.NewString (value);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (native_key);
				__args [1] = new JniArgumentValue (native_value);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_key);
				JNIEnv.DeleteLocalRef (native_value);
			}
		}

		static Delegate cb_shutdown_Z;
#pragma warning disable 0169
		static Delegate GetShutdown_ZHandler ()
		{
			if (cb_shutdown_Z == null)
				cb_shutdown_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_Shutdown_Z);
			return cb_shutdown_Z;
		}

		static void n_Shutdown_Z (IntPtr jnienv, IntPtr native__this, bool reboot)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.Shutdown (reboot);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='shutdown' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("shutdown", "(Z)V", "GetShutdown_ZHandler")]
		public virtual unsafe void Shutdown (bool reboot)
		{
			const string __id = "shutdown.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (reboot);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_switchUSB_Z;
#pragma warning disable 0169
		static Delegate GetSwitchUSB_ZHandler ()
		{
			if (cb_switchUSB_Z == null)
				cb_switchUSB_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_SwitchUSB_Z);
			return cb_switchUSB_Z;
		}

		static void n_SwitchUSB_Z (IntPtr jnienv, IntPtr native__this, bool enable)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.SwitchUSB (enable);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='switchUSB' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("switchUSB", "(Z)V", "GetSwitchUSB_ZHandler")]
		public virtual unsafe void SwitchUSB (bool enable)
		{
			const string __id = "switchUSB.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (enable);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_uninstallApplication_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetUninstallApplication_Ljava_lang_String_Handler ()
		{
			if (cb_uninstallApplication_Ljava_lang_String_ == null)
				cb_uninstallApplication_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_UninstallApplication_Ljava_lang_String_);
			return cb_uninstallApplication_Ljava_lang_String_;
		}

		static bool n_UninstallApplication_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.UninstallApplication (packageName);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='uninstallApplication' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("uninstallApplication", "(Ljava/lang/String;)Z", "GetUninstallApplication_Ljava_lang_String_Handler")]
		public virtual unsafe bool UninstallApplication (string packageName)
		{
			const string __id = "uninstallApplication.(Ljava/lang/String;)Z";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packageName);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_uninstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageDeleteObserver_;
#pragma warning disable 0169
		static Delegate GetUninstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageDeleteObserver_Handler ()
		{
			if (cb_uninstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageDeleteObserver_ == null)
				cb_uninstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageDeleteObserver_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLZL_Z) n_UninstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageDeleteObserver_);
			return cb_uninstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageDeleteObserver_;
		}

		static bool n_UninstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageDeleteObserver_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName, bool keepDataAndCache, IntPtr native_observer)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			var observer = (global::Android.Content.PM.IPackageDeleteObserver)global::Java.Lang.Object.GetObject<global::Android.Content.PM.IPackageDeleteObserver> (native_observer, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.UninstallApplication (packageName, keepDataAndCache, observer);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='uninstallApplication' and count(parameter)=3 and parameter[1][@type='java.lang.String'] and parameter[2][@type='boolean'] and parameter[3][@type='android.content.pm.IPackageDeleteObserver']]"
		[Register ("uninstallApplication", "(Ljava/lang/String;ZLandroid/content/pm/IPackageDeleteObserver;)Z", "GetUninstallApplication_Ljava_lang_String_ZLandroid_content_pm_IPackageDeleteObserver_Handler")]
		public virtual unsafe bool UninstallApplication (string packageName, bool keepDataAndCache, global::Android.Content.PM.IPackageDeleteObserver observer)
		{
			const string __id = "uninstallApplication.(Ljava/lang/String;ZLandroid/content/pm/IPackageDeleteObserver;)Z";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue (native_packageName);
				__args [1] = new JniArgumentValue (keepDataAndCache);
				__args [2] = new JniArgumentValue ((observer == null) ? IntPtr.Zero : ((global::Java.Lang.Object) observer).Handle);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
				global::System.GC.KeepAlive (observer);
			}
		}

		static Delegate cb_whiteListAppRemove_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetWhiteListAppRemove_Ljava_lang_String_Handler ()
		{
			if (cb_whiteListAppRemove_Ljava_lang_String_ == null)
				cb_whiteListAppRemove_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_WhiteListAppRemove_Ljava_lang_String_);
			return cb_whiteListAppRemove_Ljava_lang_String_;
		}

		static int n_WhiteListAppRemove_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.WhiteListAppRemove (packageName);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='whiteListAppRemove' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("whiteListAppRemove", "(Ljava/lang/String;)I", "GetWhiteListAppRemove_Ljava_lang_String_Handler")]
		public virtual unsafe int WhiteListAppRemove (string packageName)
		{
			const string __id = "whiteListAppRemove.(Ljava/lang/String;)I";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packageName);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_whiteListReset;
#pragma warning disable 0169
		static Delegate GetWhiteListResetHandler ()
		{
			if (cb_whiteListReset == null)
				cb_whiteListReset = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_WhiteListReset);
			return cb_whiteListReset;
		}

		static bool n_WhiteListReset (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.WhiteListReset ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='whiteListReset' and count(parameter)=0]"
		[Register ("whiteListReset", "()Z", "GetWhiteListResetHandler")]
		public virtual unsafe bool WhiteListReset ()
		{
			const string __id = "whiteListReset.()Z";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_whiteListsAppInsert_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetWhiteListsAppInsert_Ljava_lang_String_Handler ()
		{
			if (cb_whiteListsAppInsert_Ljava_lang_String_ == null)
				cb_whiteListsAppInsert_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_I) n_WhiteListsAppInsert_Ljava_lang_String_);
			return cb_whiteListsAppInsert_Ljava_lang_String_;
		}

		static int n_WhiteListsAppInsert_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_packageName)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var packageName = JNIEnv.GetString (native_packageName, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.WhiteListsAppInsert (packageName);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='whiteListsAppInsert' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("whiteListsAppInsert", "(Ljava/lang/String;)I", "GetWhiteListsAppInsert_Ljava_lang_String_Handler")]
		public virtual unsafe int WhiteListsAppInsert (string packageName)
		{
			const string __id = "whiteListsAppInsert.(Ljava/lang/String;)I";
			IntPtr native_packageName = JNIEnv.NewString (packageName);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_packageName);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_packageName);
			}
		}

		static Delegate cb_wipeData;
#pragma warning disable 0169
		static Delegate GetWipeDataHandler ()
		{
			if (cb_wipeData == null)
				cb_wipeData = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_V) n_WipeData);
			return cb_wipeData;
		}

		static void n_WipeData (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.WipeData ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='wipeData' and count(parameter)=0]"
		[Register ("wipeData", "()V", "GetWipeDataHandler")]
		public virtual unsafe void WipeData ()
		{
			const string __id = "wipeData.()V";
			try {
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, null);
			} finally {
			}
		}

		static Delegate cb_wipeData_I;
#pragma warning disable 0169
		static Delegate GetWipeData_IHandler ()
		{
			if (cb_wipeData_I == null)
				cb_wipeData_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_WipeData_I);
			return cb_wipeData_I;
		}

		static void n_WipeData_I (IntPtr jnienv, IntPtr native__this, int flags)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.WipeData (flags);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='wipeData' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("wipeData", "(I)V", "GetWipeData_IHandler")]
		public virtual unsafe void WipeData (int flags)
		{
			const string __id = "wipeData.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (flags);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_writeCCZCBTWhiteList_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetWriteCCZCBTWhiteList_Ljava_lang_String_Handler ()
		{
			if (cb_writeCCZCBTWhiteList_Ljava_lang_String_ == null)
				cb_writeCCZCBTWhiteList_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_WriteCCZCBTWhiteList_Ljava_lang_String_);
			return cb_writeCCZCBTWhiteList_Ljava_lang_String_;
		}

		static bool n_WriteCCZCBTWhiteList_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_mac)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var mac = JNIEnv.GetString (native_mac, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.WriteCCZCBTWhiteList (mac);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='writeCCZCBTWhiteList' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("writeCCZCBTWhiteList", "(Ljava/lang/String;)Z", "GetWriteCCZCBTWhiteList_Ljava_lang_String_Handler")]
		public virtual unsafe bool WriteCCZCBTWhiteList (string mac)
		{
			const string __id = "writeCCZCBTWhiteList.(Ljava/lang/String;)Z";
			IntPtr native_mac = JNIEnv.NewString (mac);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_mac);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_mac);
			}
		}

		static Delegate cb_writeCCZCPkgWhiteList_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetWriteCCZCPkgWhiteList_Ljava_lang_String_Handler ()
		{
			if (cb_writeCCZCPkgWhiteList_Ljava_lang_String_ == null)
				cb_writeCCZCPkgWhiteList_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPL_Z) n_WriteCCZCPkgWhiteList_Ljava_lang_String_);
			return cb_writeCCZCPkgWhiteList_Ljava_lang_String_;
		}

		static bool n_WriteCCZCPkgWhiteList_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_pkg)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.DeviceManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pkg = JNIEnv.GetString (native_pkg, JniHandleOwnership.DoNotTransfer);
			bool __ret = __this.WriteCCZCPkgWhiteList (pkg);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='DeviceManager']/method[@name='writeCCZCPkgWhiteList' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("writeCCZCPkgWhiteList", "(Ljava/lang/String;)Z", "GetWriteCCZCPkgWhiteList_Ljava_lang_String_Handler")]
		public virtual unsafe bool WriteCCZCPkgWhiteList (string pkg)
		{
			const string __id = "writeCCZCPkgWhiteList.(Ljava/lang/String;)Z";
			IntPtr native_pkg = JNIEnv.NewString (pkg);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_pkg);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_pkg);
			}
		}

	}
}
