using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Content.PM {

	// Metadata.xml XPath interface reference: path="/api/package[@name='android.content.pm']/interface[@name='OnFinishObserver']"
	[Register ("android/content/pm/OnFinishObserver", "", "Android.Content.PM.IOnFinishObserverInvoker")]
	public partial interface IOnFinishObserver : IJavaObject, IJavaPeerable {
		// Metadata.xml XPath method reference: path="/api/package[@name='android.content.pm']/interface[@name='OnFinishObserver']/method[@name='packageDeleted' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int']]"
		[Register ("packageDeleted", "(Ljava/lang/String;I)V", "GetPackageDeleted_Ljava_lang_String_IHandler:Android.Content.PM.IOnFinishObserverInvoker, ULibrary")]
		void PackageDeleted (string p0, int p1);

		// Metadata.xml XPath method reference: path="/api/package[@name='android.content.pm']/interface[@name='OnFinishObserver']/method[@name='packageInstalled' and count(parameter)=2 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int']]"
		[Register ("packageInstalled", "(Ljava/lang/String;I)V", "GetPackageInstalled_Ljava_lang_String_IHandler:Android.Content.PM.IOnFinishObserverInvoker, ULibrary")]
		void PackageInstalled (string p0, int p1);

	}

	[global::Android.Runtime.Register ("android/content/pm/OnFinishObserver", DoNotGenerateAcw=true)]
	internal partial class IOnFinishObserverInvoker : global::Java.Lang.Object, IOnFinishObserver {
		static readonly JniPeerMembers _members = new XAPeerMembers ("android/content/pm/OnFinishObserver", typeof (IOnFinishObserverInvoker));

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

		public static IOnFinishObserver GetObject (IntPtr handle, JniHandleOwnership transfer)
		{
			return global::Java.Lang.Object.GetObject<IOnFinishObserver> (handle, transfer);
		}

		static IntPtr Validate (IntPtr handle)
		{
			if (!JNIEnv.IsInstanceOf (handle, java_class_ref))
				throw new InvalidCastException ($"Unable to convert instance of type '{JNIEnv.GetClassNameFromInstance (handle)}' to type 'android.content.pm.OnFinishObserver'.");
			return handle;
		}

		protected override void Dispose (bool disposing)
		{
			if (this.class_ref != IntPtr.Zero)
				JNIEnv.DeleteGlobalRef (this.class_ref);
			this.class_ref = IntPtr.Zero;
			base.Dispose (disposing);
		}

		public IOnFinishObserverInvoker (IntPtr handle, JniHandleOwnership transfer) : base (Validate (handle), transfer)
		{
			IntPtr local_ref = JNIEnv.GetObjectClass (((global::Java.Lang.Object) this).Handle);
			this.class_ref = JNIEnv.NewGlobalRef (local_ref);
			JNIEnv.DeleteLocalRef (local_ref);
		}

		static Delegate cb_packageDeleted_Ljava_lang_String_I;
#pragma warning disable 0169
		static Delegate GetPackageDeleted_Ljava_lang_String_IHandler ()
		{
			if (cb_packageDeleted_Ljava_lang_String_I == null)
				cb_packageDeleted_Ljava_lang_String_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLI_V) n_PackageDeleted_Ljava_lang_String_I);
			return cb_packageDeleted_Ljava_lang_String_I;
		}

		static void n_PackageDeleted_Ljava_lang_String_I (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Content.PM.IOnFinishObserver> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var p0 = JNIEnv.GetString (native_p0, JniHandleOwnership.DoNotTransfer);
			__this.PackageDeleted (p0, p1);
		}
#pragma warning restore 0169

		IntPtr id_packageDeleted_Ljava_lang_String_I;
		public unsafe void PackageDeleted (string p0, int p1)
		{
			if (id_packageDeleted_Ljava_lang_String_I == IntPtr.Zero)
				id_packageDeleted_Ljava_lang_String_I = JNIEnv.GetMethodID (class_ref, "packageDeleted", "(Ljava/lang/String;I)V");
			IntPtr native_p0 = JNIEnv.NewString (p0);
			JValue* __args = stackalloc JValue [2];
			__args [0] = new JValue (native_p0);
			__args [1] = new JValue (p1);
			JNIEnv.CallVoidMethod (((global::Java.Lang.Object) this).Handle, id_packageDeleted_Ljava_lang_String_I, __args);
			JNIEnv.DeleteLocalRef (native_p0);
		}

		static Delegate cb_packageInstalled_Ljava_lang_String_I;
#pragma warning disable 0169
		static Delegate GetPackageInstalled_Ljava_lang_String_IHandler ()
		{
			if (cb_packageInstalled_Ljava_lang_String_I == null)
				cb_packageInstalled_Ljava_lang_String_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLI_V) n_PackageInstalled_Ljava_lang_String_I);
			return cb_packageInstalled_Ljava_lang_String_I;
		}

		static void n_PackageInstalled_Ljava_lang_String_I (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Content.PM.IOnFinishObserver> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var p0 = JNIEnv.GetString (native_p0, JniHandleOwnership.DoNotTransfer);
			__this.PackageInstalled (p0, p1);
		}
#pragma warning restore 0169

		IntPtr id_packageInstalled_Ljava_lang_String_I;
		public unsafe void PackageInstalled (string p0, int p1)
		{
			if (id_packageInstalled_Ljava_lang_String_I == IntPtr.Zero)
				id_packageInstalled_Ljava_lang_String_I = JNIEnv.GetMethodID (class_ref, "packageInstalled", "(Ljava/lang/String;I)V");
			IntPtr native_p0 = JNIEnv.NewString (p0);
			JValue* __args = stackalloc JValue [2];
			__args [0] = new JValue (native_p0);
			__args [1] = new JValue (p1);
			JNIEnv.CallVoidMethod (((global::Java.Lang.Object) this).Handle, id_packageInstalled_Ljava_lang_String_I, __args);
			JNIEnv.DeleteLocalRef (native_p0);
		}

	}
}
