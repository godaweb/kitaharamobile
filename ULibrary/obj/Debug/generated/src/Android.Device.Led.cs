using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='Led']"
	[global::Android.Runtime.Register ("android/device/Led", DoNotGenerateAcw=true)]
	public sealed partial class Led : global::Java.Lang.Enum {

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='Led']/field[@name='LED_1']"
		[Register ("LED_1")]
		public static global::Android.Device.Led Led1 {
			get {
				const string __id = "LED_1.Landroid/device/Led;";

				var __v = _members.StaticFields.GetObjectValue (__id);
				return global::Java.Lang.Object.GetObject<global::Android.Device.Led> (__v.Handle, JniHandleOwnership.TransferLocalRef);
			}
		}


		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='Led']/field[@name='LED_2']"
		[Register ("LED_2")]
		public static global::Android.Device.Led Led2 {
			get {
				const string __id = "LED_2.Landroid/device/Led;";

				var __v = _members.StaticFields.GetObjectValue (__id);
				return global::Java.Lang.Object.GetObject<global::Android.Device.Led> (__v.Handle, JniHandleOwnership.TransferLocalRef);
			}
		}


		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='Led']/field[@name='LED_3']"
		[Register ("LED_3")]
		public static global::Android.Device.Led Led3 {
			get {
				const string __id = "LED_3.Landroid/device/Led;";

				var __v = _members.StaticFields.GetObjectValue (__id);
				return global::Java.Lang.Object.GetObject<global::Android.Device.Led> (__v.Handle, JniHandleOwnership.TransferLocalRef);
			}
		}


		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='Led']/field[@name='LED_4']"
		[Register ("LED_4")]
		public static global::Android.Device.Led Led4 {
			get {
				const string __id = "LED_4.Landroid/device/Led;";

				var __v = _members.StaticFields.GetObjectValue (__id);
				return global::Java.Lang.Object.GetObject<global::Android.Device.Led> (__v.Handle, JniHandleOwnership.TransferLocalRef);
			}
		}


		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='Led']/field[@name='LED_5']"
		[Register ("LED_5")]
		public static global::Android.Device.Led Led5 {
			get {
				const string __id = "LED_5.Landroid/device/Led;";

				var __v = _members.StaticFields.GetObjectValue (__id);
				return global::Java.Lang.Object.GetObject<global::Android.Device.Led> (__v.Handle, JniHandleOwnership.TransferLocalRef);
			}
		}


		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='Led']/field[@name='LED_6']"
		[Register ("LED_6")]
		public static global::Android.Device.Led Led6 {
			get {
				const string __id = "LED_6.Landroid/device/Led;";

				var __v = _members.StaticFields.GetObjectValue (__id);
				return global::Java.Lang.Object.GetObject<global::Android.Device.Led> (__v.Handle, JniHandleOwnership.TransferLocalRef);
			}
		}


		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='Led']/field[@name='LED_7']"
		[Register ("LED_7")]
		public static global::Android.Device.Led Led7 {
			get {
				const string __id = "LED_7.Landroid/device/Led;";

				var __v = _members.StaticFields.GetObjectValue (__id);
				return global::Java.Lang.Object.GetObject<global::Android.Device.Led> (__v.Handle, JniHandleOwnership.TransferLocalRef);
			}
		}


		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='Led']/field[@name='LED_8']"
		[Register ("LED_8")]
		public static global::Android.Device.Led Led8 {
			get {
				const string __id = "LED_8.Landroid/device/Led;";

				var __v = _members.StaticFields.GetObjectValue (__id);
				return global::Java.Lang.Object.GetObject<global::Android.Device.Led> (__v.Handle, JniHandleOwnership.TransferLocalRef);
			}
		}

		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/Led", typeof (Led));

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

		internal Led (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='Led']/method[@name='toInt' and count(parameter)=0]"
		[Register ("toInt", "()I", "")]
		public unsafe int ToInt ()
		{
			const string __id = "toInt.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeAbstractInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='Led']/method[@name='valueOf' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("valueOf", "(Ljava/lang/String;)Landroid/device/Led;", "")]
		public static unsafe global::Android.Device.Led ValueOf (string name)
		{
			const string __id = "valueOf.(Ljava/lang/String;)Landroid/device/Led;";
			IntPtr native_name = JNIEnv.NewString (name);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (native_name);
				var __rm = _members.StaticMethods.InvokeObjectMethod (__id, __args);
				return global::Java.Lang.Object.GetObject<global::Android.Device.Led> (__rm.Handle, JniHandleOwnership.TransferLocalRef);
			} finally {
				JNIEnv.DeleteLocalRef (native_name);
			}
		}

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='Led']/method[@name='values' and count(parameter)=0]"
		[Register ("values", "()[Landroid/device/Led;", "")]
		public static unsafe global::Android.Device.Led[] Values ()
		{
			const string __id = "values.()[Landroid/device/Led;";
			try {
				var __rm = _members.StaticMethods.InvokeObjectMethod (__id, null);
				return (global::Android.Device.Led[]) JNIEnv.GetArray (__rm.Handle, JniHandleOwnership.TransferLocalRef, typeof (global::Android.Device.Led));
			} finally {
			}
		}

	}
}
