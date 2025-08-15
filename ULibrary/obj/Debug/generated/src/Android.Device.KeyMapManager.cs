using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']"
	[global::Android.Runtime.Register ("android/device/KeyMapManager", DoNotGenerateAcw=true)]
	public partial class KeyMapManager : global::Java.Lang.Object {
		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/field[@name='KEY_TYPE_KEYCODE']"
		[Register ("KEY_TYPE_KEYCODE")]
		public const int KeyTypeKeycode = (int) 1;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/field[@name='KEY_TYPE_STARTAC']"
		[Register ("KEY_TYPE_STARTAC")]
		public const int KeyTypeStartac = (int) 3;

		// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager.KeyEntry']"
		[global::Android.Runtime.Register ("android/device/KeyMapManager$KeyEntry", DoNotGenerateAcw=true)]
		public partial class KeyEntry : global::Java.Lang.Object {

			// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager.KeyEntry']/field[@name='action']"
			[Register ("action")]
			public string Action {
				get {
					const string __id = "action.Ljava/lang/String;";

					var __v = _members.InstanceFields.GetObjectValue (__id, this);
					return JNIEnv.GetString (__v.Handle, JniHandleOwnership.TransferLocalRef);
				}
				set {
					const string __id = "action.Ljava/lang/String;";

					IntPtr native_value = JNIEnv.NewString (value);
					try {
						_members.InstanceFields.SetValue (__id, this, new JniObjectReference (native_value));
					} finally {
						JNIEnv.DeleteLocalRef (native_value);
					}
				}
			}


			// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager.KeyEntry']/field[@name='keycode']"
			[Register ("keycode")]
			public int Keycode {
				get {
					const string __id = "keycode.I";

					var __v = _members.InstanceFields.GetInt32Value (__id, this);
					return __v;
				}
				set {
					const string __id = "keycode.I";

					try {
						_members.InstanceFields.SetValue (__id, this, value);
					} finally {
					}
				}
			}


			// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager.KeyEntry']/field[@name='keycode_meta']"
			[Register ("keycode_meta")]
			public int KeycodeMeta {
				get {
					const string __id = "keycode_meta.I";

					var __v = _members.InstanceFields.GetInt32Value (__id, this);
					return __v;
				}
				set {
					const string __id = "keycode_meta.I";

					try {
						_members.InstanceFields.SetValue (__id, this, value);
					} finally {
					}
				}
			}


			// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager.KeyEntry']/field[@name='scancode']"
			[Register ("scancode")]
			public int Scancode {
				get {
					const string __id = "scancode.I";

					var __v = _members.InstanceFields.GetInt32Value (__id, this);
					return __v;
				}
				set {
					const string __id = "scancode.I";

					try {
						_members.InstanceFields.SetValue (__id, this, value);
					} finally {
					}
				}
			}


			// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager.KeyEntry']/field[@name='type']"
			[Register ("type")]
			public int Type {
				get {
					const string __id = "type.I";

					var __v = _members.InstanceFields.GetInt32Value (__id, this);
					return __v;
				}
				set {
					const string __id = "type.I";

					try {
						_members.InstanceFields.SetValue (__id, this, value);
					} finally {
					}
				}
			}

			static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/KeyMapManager$KeyEntry", typeof (KeyEntry));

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

			protected KeyEntry (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
			{
			}

			// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager.KeyEntry']/constructor[@name='KeyMapManager.KeyEntry' and count(parameter)=1 and parameter[1][@type='android.device.KeyMapManager']]"
			[Register (".ctor", "(Landroid/device/KeyMapManager;)V", "")]
			public unsafe KeyEntry (global::Android.Device.KeyMapManager __self) : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
			{
				string __id = "(L" + global::Android.Runtime.JNIEnv.GetJniName (GetType ().DeclaringType) + ";)V";

				if (((global::Java.Lang.Object) this).Handle != IntPtr.Zero)
					return;

				try {
					JniArgumentValue* __args = stackalloc JniArgumentValue [1];
					__args [0] = new JniArgumentValue ((__self == null) ? IntPtr.Zero : ((global::Java.Lang.Object) __self).Handle);
					var __r = _members.InstanceMethods.StartCreateInstance (__id, ((object) this).GetType (), __args);
					SetHandle (__r.Handle, JniHandleOwnership.TransferLocalRef);
					_members.InstanceMethods.FinishCreateInstance (__id, this, __args);
				} finally {
					global::System.GC.KeepAlive (__self);
				}
			}

		}

		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/KeyMapManager", typeof (KeyMapManager));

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

		protected KeyMapManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/constructor[@name='KeyMapManager' and count(parameter)=1 and parameter[1][@type='android.content.Context']]"
		[Register (".ctor", "(Landroid/content/Context;)V", "")]
		public unsafe KeyMapManager (global::Android.Content.Context context) : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
		{
			const string __id = "(Landroid/content/Context;)V";

			if (((global::Java.Lang.Object) this).Handle != IntPtr.Zero)
				return;

			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue ((context == null) ? IntPtr.Zero : ((global::Java.Lang.Object) context).Handle);
				var __r = _members.InstanceMethods.StartCreateInstance (__id, ((object) this).GetType (), __args);
				SetHandle (__r.Handle, JniHandleOwnership.TransferLocalRef);
				_members.InstanceMethods.FinishCreateInstance (__id, this, __args);
			} finally {
				global::System.GC.KeepAlive (context);
			}
		}

		static Delegate cb_isInterception;
#pragma warning disable 0169
		static Delegate GetIsInterceptionHandler ()
		{
			if (cb_isInterception == null)
				cb_isInterception = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_Z) n_IsInterception);
			return cb_isInterception;
		}

		static bool n_IsInterception (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.IsInterception;
		}
#pragma warning restore 0169

		public virtual unsafe bool IsInterception {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='isInterception' and count(parameter)=0]"
			[Register ("isInterception", "()Z", "GetIsInterceptionHandler")]
			get {
				const string __id = "isInterception.()Z";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getKeyList;
#pragma warning disable 0169
		static Delegate GetGetKeyListHandler ()
		{
			if (cb_getKeyList == null)
				cb_getKeyList = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_L) n_GetKeyList);
			return cb_getKeyList;
		}

		static IntPtr n_GetKeyList (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return global::Android.Runtime.JavaList<global::Android.Device.KeyMapManager.KeyEntry>.ToLocalJniHandle (__this.KeyList);
		}
#pragma warning restore 0169

		public virtual unsafe global::System.Collections.Generic.IList<global::Android.Device.KeyMapManager.KeyEntry> KeyList {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='getKeyList' and count(parameter)=0]"
			[Register ("getKeyList", "()Ljava/util/List;", "GetGetKeyListHandler")]
			get {
				const string __id = "getKeyList.()Ljava/util/List;";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, null);
					return global::Android.Runtime.JavaList<global::Android.Device.KeyMapManager.KeyEntry>.FromJniHandle (__rm.Handle, JniHandleOwnership.TransferLocalRef);
				} finally {
				}
			}
		}

		static Delegate cb_delKeyEntry_I;
#pragma warning disable 0169
		static Delegate GetDelKeyEntry_IHandler ()
		{
			if (cb_delKeyEntry_I == null)
				cb_delKeyEntry_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_DelKeyEntry_I);
			return cb_delKeyEntry_I;
		}

		static void n_DelKeyEntry_I (IntPtr jnienv, IntPtr native__this, int scancode)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.DelKeyEntry (scancode);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='delKeyEntry' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("delKeyEntry", "(I)V", "GetDelKeyEntry_IHandler")]
		public virtual unsafe void DelKeyEntry (int scancode)
		{
			const string __id = "delKeyEntry.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (scancode);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_disableInterception_Z;
#pragma warning disable 0169
		static Delegate GetDisableInterception_ZHandler ()
		{
			if (cb_disableInterception_Z == null)
				cb_disableInterception_Z = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPZ_V) n_DisableInterception_Z);
			return cb_disableInterception_Z;
		}

		static void n_DisableInterception_Z (IntPtr jnienv, IntPtr native__this, bool interception)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.DisableInterception (interception);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='disableInterception' and count(parameter)=1 and parameter[1][@type='boolean']]"
		[Register ("disableInterception", "(Z)V", "GetDisableInterception_ZHandler")]
		public virtual unsafe void DisableInterception (bool interception)
		{
			const string __id = "disableInterception.(Z)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (interception);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_getKeyAction_I;
#pragma warning disable 0169
		static Delegate GetGetKeyAction_IHandler ()
		{
			if (cb_getKeyAction_I == null)
				cb_getKeyAction_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_L) n_GetKeyAction_I);
			return cb_getKeyAction_I;
		}

		static IntPtr n_GetKeyAction_I (IntPtr jnienv, IntPtr native__this, int scancode)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return JNIEnv.NewString (__this.GetKeyAction (scancode));
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='getKeyAction' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getKeyAction", "(I)Ljava/lang/String;", "GetGetKeyAction_IHandler")]
		public virtual unsafe string GetKeyAction (int scancode)
		{
			const string __id = "getKeyAction.(I)Ljava/lang/String;";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (scancode);
				var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod (__id, this, __args);
				return JNIEnv.GetString (__rm.Handle, JniHandleOwnership.TransferLocalRef);
			} finally {
			}
		}

		static Delegate cb_getKeyCode_I;
#pragma warning disable 0169
		static Delegate GetGetKeyCode_IHandler ()
		{
			if (cb_getKeyCode_I == null)
				cb_getKeyCode_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_GetKeyCode_I);
			return cb_getKeyCode_I;
		}

		static int n_GetKeyCode_I (IntPtr jnienv, IntPtr native__this, int scancode)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.GetKeyCode (scancode);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='getKeyCode' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getKeyCode", "(I)I", "GetGetKeyCode_IHandler")]
		public virtual unsafe int GetKeyCode (int scancode)
		{
			const string __id = "getKeyCode.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (scancode);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_getKeyMeta_I;
#pragma warning disable 0169
		static Delegate GetGetKeyMeta_IHandler ()
		{
			if (cb_getKeyMeta_I == null)
				cb_getKeyMeta_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_GetKeyMeta_I);
			return cb_getKeyMeta_I;
		}

		static int n_GetKeyMeta_I (IntPtr jnienv, IntPtr native__this, int scancode)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.GetKeyMeta (scancode);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='getKeyMeta' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getKeyMeta", "(I)I", "GetGetKeyMeta_IHandler")]
		public virtual unsafe int GetKeyMeta (int scancode)
		{
			const string __id = "getKeyMeta.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (scancode);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_getKeytype_I;
#pragma warning disable 0169
		static Delegate GetGetKeytype_IHandler ()
		{
			if (cb_getKeytype_I == null)
				cb_getKeytype_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_GetKeytype_I);
			return cb_getKeytype_I;
		}

		static int n_GetKeytype_I (IntPtr jnienv, IntPtr native__this, int scancode)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.GetKeytype (scancode);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='getKeytype' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getKeytype", "(I)I", "GetGetKeytype_IHandler")]
		public virtual unsafe int GetKeytype (int scancode)
		{
			const string __id = "getKeytype.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (scancode);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_hasKeyEntry_I;
#pragma warning disable 0169
		static Delegate GetHasKeyEntry_IHandler ()
		{
			if (cb_hasKeyEntry_I == null)
				cb_hasKeyEntry_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_Z) n_HasKeyEntry_I);
			return cb_hasKeyEntry_I;
		}

		static bool n_HasKeyEntry_I (IntPtr jnienv, IntPtr native__this, int scancode)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.HasKeyEntry (scancode);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='hasKeyEntry' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("hasKeyEntry", "(I)Z", "GetHasKeyEntry_IHandler")]
		public virtual unsafe bool HasKeyEntry (int scancode)
		{
			const string __id = "hasKeyEntry.(I)Z";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (scancode);
				var __rm = _members.InstanceMethods.InvokeVirtualBooleanMethod (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_mapKeyEntry_Landroid_view_KeyEvent_ILjava_lang_String_;
#pragma warning disable 0169
		static Delegate GetMapKeyEntry_Landroid_view_KeyEvent_ILjava_lang_String_Handler ()
		{
			if (cb_mapKeyEntry_Landroid_view_KeyEvent_ILjava_lang_String_ == null)
				cb_mapKeyEntry_Landroid_view_KeyEvent_ILjava_lang_String_ = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIL_V) n_MapKeyEntry_Landroid_view_KeyEvent_ILjava_lang_String_);
			return cb_mapKeyEntry_Landroid_view_KeyEvent_ILjava_lang_String_;
		}

		static void n_MapKeyEntry_Landroid_view_KeyEvent_ILjava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_e, int keytype, IntPtr native_meta)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.KeyMapManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var e = global::Java.Lang.Object.GetObject<global::Android.Views.KeyEvent> (native_e, JniHandleOwnership.DoNotTransfer);
			var meta = JNIEnv.GetString (native_meta, JniHandleOwnership.DoNotTransfer);
			__this.MapKeyEntry (e, keytype, meta);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='KeyMapManager']/method[@name='mapKeyEntry' and count(parameter)=3 and parameter[1][@type='android.view.KeyEvent'] and parameter[2][@type='int'] and parameter[3][@type='java.lang.String']]"
		[Register ("mapKeyEntry", "(Landroid/view/KeyEvent;ILjava/lang/String;)V", "GetMapKeyEntry_Landroid_view_KeyEvent_ILjava_lang_String_Handler")]
		public virtual unsafe void MapKeyEntry (global::Android.Views.KeyEvent e, int keytype, string meta)
		{
			const string __id = "mapKeyEntry.(Landroid/view/KeyEvent;ILjava/lang/String;)V";
			IntPtr native_meta = JNIEnv.NewString (meta);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue ((e == null) ? IntPtr.Zero : ((global::Java.Lang.Object) e).Handle);
				__args [1] = new JniArgumentValue (keytype);
				__args [2] = new JniArgumentValue (native_meta);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
				JNIEnv.DeleteLocalRef (native_meta);
				global::System.GC.KeepAlive (e);
			}
		}

	}
}
