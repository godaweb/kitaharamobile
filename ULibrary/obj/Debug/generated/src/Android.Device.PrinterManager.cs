using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Android.Device {

	// Metadata.xml XPath class reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']"
	[global::Android.Runtime.Register ("android/device/PrinterManager", DoNotGenerateAcw=true)]
	public partial class PrinterManager : global::Java.Lang.Object {
		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/field[@name='PRNSTS_BUSY']"
		[Register ("PRNSTS_BUSY")]
		public const int PrnstsBusy = (int) -4;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/field[@name='PRNSTS_ERR']"
		[Register ("PRNSTS_ERR")]
		public const int PrnstsErr = (int) -256;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/field[@name='PRNSTS_ERR_DRIVER']"
		[Register ("PRNSTS_ERR_DRIVER")]
		public const int PrnstsErrDriver = (int) -257;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/field[@name='PRNSTS_OK']"
		[Register ("PRNSTS_OK")]
		public const int PrnstsOk = (int) 0;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/field[@name='PRNSTS_OUT_OF_PAPER']"
		[Register ("PRNSTS_OUT_OF_PAPER")]
		public const int PrnstsOutOfPaper = (int) -1;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/field[@name='PRNSTS_OVER_HEAT']"
		[Register ("PRNSTS_OVER_HEAT")]
		public const int PrnstsOverHeat = (int) -2;

		// Metadata.xml XPath field reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/field[@name='PRNSTS_UNDER_VOLTAGE']"
		[Register ("PRNSTS_UNDER_VOLTAGE")]
		public const int PrnstsUnderVoltage = (int) -3;

		static readonly JniPeerMembers _members = new XAPeerMembers ("android/device/PrinterManager", typeof (PrinterManager));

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

		protected PrinterManager (IntPtr javaReference, JniHandleOwnership transfer) : base (javaReference, transfer)
		{
		}

		// Metadata.xml XPath constructor reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/constructor[@name='PrinterManager' and count(parameter)=0]"
		[Register (".ctor", "()V", "")]
		public unsafe PrinterManager () : base (IntPtr.Zero, JniHandleOwnership.DoNotTransfer)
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

		static Delegate cb_getStatus;
#pragma warning disable 0169
		static Delegate GetGetStatusHandler ()
		{
			if (cb_getStatus == null)
				cb_getStatus = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetStatus);
			return cb_getStatus;
		}

		static int n_GetStatus (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Status;
		}
#pragma warning restore 0169

		public virtual unsafe int Status {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='getStatus' and count(parameter)=0]"
			[Register ("getStatus", "()I", "GetGetStatusHandler")]
			get {
				const string __id = "getStatus.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_getTemp;
#pragma warning disable 0169
		static Delegate GetGetTempHandler ()
		{
			if (cb_getTemp == null)
				cb_getTemp = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_GetTemp);
			return cb_getTemp;
		}

		static int n_GetTemp (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Temp;
		}
#pragma warning restore 0169

		public virtual unsafe int Temp {
			// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='getTemp' and count(parameter)=0]"
			[Register ("getTemp", "()I", "GetGetTempHandler")]
			get {
				const string __id = "getTemp.()I";
				try {
					var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
					return __rm;
				} finally {
				}
			}
		}

		static Delegate cb_clearPage;
#pragma warning disable 0169
		static Delegate GetClearPageHandler ()
		{
			if (cb_clearPage == null)
				cb_clearPage = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_ClearPage);
			return cb_clearPage;
		}

		static int n_ClearPage (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.ClearPage ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='clearPage' and count(parameter)=0]"
		[Register ("clearPage", "()I", "GetClearPageHandler")]
		public virtual unsafe int ClearPage ()
		{
			const string __id = "clearPage.()I";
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Close ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='close' and count(parameter)=0]"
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

		static Delegate cb_drawBarcode_Ljava_lang_String_IIIIII;
#pragma warning disable 0169
		static Delegate GetDrawBarcode_Ljava_lang_String_IIIIIIHandler ()
		{
			if (cb_drawBarcode_Ljava_lang_String_IIIIII == null)
				cb_drawBarcode_Ljava_lang_String_IIIIII = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIIIIII_I) n_DrawBarcode_Ljava_lang_String_IIIIII);
			return cb_drawBarcode_Ljava_lang_String_IIIIII;
		}

		static int n_DrawBarcode_Ljava_lang_String_IIIIII (IntPtr jnienv, IntPtr native__this, IntPtr native_data, int x, int y, int barcodetype, int width, int height, int rotate)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = JNIEnv.GetString (native_data, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.DrawBarcode (data, x, y, barcodetype, width, height, rotate);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='drawBarcode' and count(parameter)=7 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='int'] and parameter[6][@type='int'] and parameter[7][@type='int']]"
		[Register ("drawBarcode", "(Ljava/lang/String;IIIIII)I", "GetDrawBarcode_Ljava_lang_String_IIIIIIHandler")]
		public virtual unsafe int DrawBarcode (string data, int x, int y, int barcodetype, int width, int height, int rotate)
		{
			const string __id = "drawBarcode.(Ljava/lang/String;IIIIII)I";
			IntPtr native_data = JNIEnv.NewString (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [7];
				__args [0] = new JniArgumentValue (native_data);
				__args [1] = new JniArgumentValue (x);
				__args [2] = new JniArgumentValue (y);
				__args [3] = new JniArgumentValue (barcodetype);
				__args [4] = new JniArgumentValue (width);
				__args [5] = new JniArgumentValue (height);
				__args [6] = new JniArgumentValue (rotate);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_data);
			}
		}

		static Delegate cb_drawBitmap_Landroid_graphics_Bitmap_II;
#pragma warning disable 0169
		static Delegate GetDrawBitmap_Landroid_graphics_Bitmap_IIHandler ()
		{
			if (cb_drawBitmap_Landroid_graphics_Bitmap_II == null)
				cb_drawBitmap_Landroid_graphics_Bitmap_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLII_I) n_DrawBitmap_Landroid_graphics_Bitmap_II);
			return cb_drawBitmap_Landroid_graphics_Bitmap_II;
		}

		static int n_DrawBitmap_Landroid_graphics_Bitmap_II (IntPtr jnienv, IntPtr native__this, IntPtr native_bmp, int xDest, int yDest)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bmp = global::Java.Lang.Object.GetObject<global::Android.Graphics.Bitmap> (native_bmp, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.DrawBitmap (bmp, xDest, yDest);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='drawBitmap' and count(parameter)=3 and parameter[1][@type='android.graphics.Bitmap'] and parameter[2][@type='int'] and parameter[3][@type='int']]"
		[Register ("drawBitmap", "(Landroid/graphics/Bitmap;II)I", "GetDrawBitmap_Landroid_graphics_Bitmap_IIHandler")]
		public virtual unsafe int DrawBitmap (global::Android.Graphics.Bitmap bmp, int xDest, int yDest)
		{
			const string __id = "drawBitmap.(Landroid/graphics/Bitmap;II)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue ((bmp == null) ? IntPtr.Zero : ((global::Java.Lang.Object) bmp).Handle);
				__args [1] = new JniArgumentValue (xDest);
				__args [2] = new JniArgumentValue (yDest);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				global::System.GC.KeepAlive (bmp);
			}
		}

		static Delegate cb_drawBitmapEx_arrayBIIII;
#pragma warning disable 0169
		static Delegate GetDrawBitmapEx_arrayBIIIIHandler ()
		{
			if (cb_drawBitmapEx_arrayBIIII == null)
				cb_drawBitmapEx_arrayBIIII = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIIII_I) n_DrawBitmapEx_arrayBIIII);
			return cb_drawBitmapEx_arrayBIIII;
		}

		static int n_DrawBitmapEx_arrayBIIII (IntPtr jnienv, IntPtr native__this, IntPtr native_pbmp, int xDest, int yDest, int widthDest, int heightDest)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var pbmp = (byte[]) JNIEnv.GetArray (native_pbmp, JniHandleOwnership.DoNotTransfer, typeof (byte));
			int __ret = __this.DrawBitmapEx (pbmp, xDest, yDest, widthDest, heightDest);
			if (pbmp != null)
				JNIEnv.CopyArray (pbmp, native_pbmp);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='drawBitmapEx' and count(parameter)=5 and parameter[1][@type='byte[]'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='int']]"
		[Register ("drawBitmapEx", "([BIIII)I", "GetDrawBitmapEx_arrayBIIIIHandler")]
		public virtual unsafe int DrawBitmapEx (byte[] pbmp, int xDest, int yDest, int widthDest, int heightDest)
		{
			const string __id = "drawBitmapEx.([BIIII)I";
			IntPtr native_pbmp = JNIEnv.NewArray (pbmp);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (native_pbmp);
				__args [1] = new JniArgumentValue (xDest);
				__args [2] = new JniArgumentValue (yDest);
				__args [3] = new JniArgumentValue (widthDest);
				__args [4] = new JniArgumentValue (heightDest);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				if (pbmp != null) {
					JNIEnv.CopyArray (native_pbmp, pbmp);
					JNIEnv.DeleteLocalRef (native_pbmp);
				}
				global::System.GC.KeepAlive (pbmp);
			}
		}

		static Delegate cb_drawLine_IIIII;
#pragma warning disable 0169
		static Delegate GetDrawLine_IIIIIHandler ()
		{
			if (cb_drawLine_IIIII == null)
				cb_drawLine_IIIII = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIII_I) n_DrawLine_IIIII);
			return cb_drawLine_IIIII;
		}

		static int n_DrawLine_IIIII (IntPtr jnienv, IntPtr native__this, int x0, int y0, int x1, int y1, int lineWidth)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.DrawLine (x0, y0, x1, y1, lineWidth);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='drawLine' and count(parameter)=5 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='int']]"
		[Register ("drawLine", "(IIIII)I", "GetDrawLine_IIIIIHandler")]
		public virtual unsafe int DrawLine (int x0, int y0, int x1, int y1, int lineWidth)
		{
			const string __id = "drawLine.(IIIII)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (x0);
				__args [1] = new JniArgumentValue (y0);
				__args [2] = new JniArgumentValue (x1);
				__args [3] = new JniArgumentValue (y1);
				__args [4] = new JniArgumentValue (lineWidth);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_drawText_Ljava_lang_String_IILjava_lang_String_IZZI;
#pragma warning disable 0169
		static Delegate GetDrawText_Ljava_lang_String_IILjava_lang_String_IZZIHandler ()
		{
			if (cb_drawText_Ljava_lang_String_IILjava_lang_String_IZZI == null)
				cb_drawText_Ljava_lang_String_IILjava_lang_String_IZZI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIILIZZI_I) n_DrawText_Ljava_lang_String_IILjava_lang_String_IZZI);
			return cb_drawText_Ljava_lang_String_IILjava_lang_String_IZZI;
		}

		static int n_DrawText_Ljava_lang_String_IILjava_lang_String_IZZI (IntPtr jnienv, IntPtr native__this, IntPtr native_data, int x, int y, IntPtr native_fontname, int fontsize, bool bold, bool italic, int rotate)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = JNIEnv.GetString (native_data, JniHandleOwnership.DoNotTransfer);
			var fontname = JNIEnv.GetString (native_fontname, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.DrawText (data, x, y, fontname, fontsize, bold, italic, rotate);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='drawText' and count(parameter)=8 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='java.lang.String'] and parameter[5][@type='int'] and parameter[6][@type='boolean'] and parameter[7][@type='boolean'] and parameter[8][@type='int']]"
		[Register ("drawText", "(Ljava/lang/String;IILjava/lang/String;IZZI)I", "GetDrawText_Ljava_lang_String_IILjava_lang_String_IZZIHandler")]
		public virtual unsafe int DrawText (string data, int x, int y, string fontname, int fontsize, bool bold, bool italic, int rotate)
		{
			const string __id = "drawText.(Ljava/lang/String;IILjava/lang/String;IZZI)I";
			IntPtr native_data = JNIEnv.NewString (data);
			IntPtr native_fontname = JNIEnv.NewString (fontname);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [8];
				__args [0] = new JniArgumentValue (native_data);
				__args [1] = new JniArgumentValue (x);
				__args [2] = new JniArgumentValue (y);
				__args [3] = new JniArgumentValue (native_fontname);
				__args [4] = new JniArgumentValue (fontsize);
				__args [5] = new JniArgumentValue (bold);
				__args [6] = new JniArgumentValue (italic);
				__args [7] = new JniArgumentValue (rotate);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_data);
				JNIEnv.DeleteLocalRef (native_fontname);
			}
		}

		static Delegate cb_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII;
#pragma warning disable 0169
		static Delegate GetDrawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIIIHandler ()
		{
			if (cb_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII == null)
				cb_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIIIILIIII_I) n_DrawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII);
			return cb_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII;
		}

		static int n_DrawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII (IntPtr jnienv, IntPtr native__this, IntPtr native_data, int x, int y, int width, int height, IntPtr native_fontname, int fontsize, int rotate, int style, int format)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = JNIEnv.GetString (native_data, JniHandleOwnership.DoNotTransfer);
			var fontname = JNIEnv.GetString (native_fontname, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.DrawTextEx (data, x, y, width, height, fontname, fontsize, rotate, style, format);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='drawTextEx' and count(parameter)=10 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='int'] and parameter[6][@type='java.lang.String'] and parameter[7][@type='int'] and parameter[8][@type='int'] and parameter[9][@type='int'] and parameter[10][@type='int']]"
		[Register ("drawTextEx", "(Ljava/lang/String;IIIILjava/lang/String;IIII)I", "GetDrawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIIIHandler")]
		public virtual unsafe int DrawTextEx (string data, int x, int y, int width, int height, string fontname, int fontsize, int rotate, int style, int format)
		{
			const string __id = "drawTextEx.(Ljava/lang/String;IIIILjava/lang/String;IIII)I";
			IntPtr native_data = JNIEnv.NewString (data);
			IntPtr native_fontname = JNIEnv.NewString (fontname);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [10];
				__args [0] = new JniArgumentValue (native_data);
				__args [1] = new JniArgumentValue (x);
				__args [2] = new JniArgumentValue (y);
				__args [3] = new JniArgumentValue (width);
				__args [4] = new JniArgumentValue (height);
				__args [5] = new JniArgumentValue (native_fontname);
				__args [6] = new JniArgumentValue (fontsize);
				__args [7] = new JniArgumentValue (rotate);
				__args [8] = new JniArgumentValue (style);
				__args [9] = new JniArgumentValue (format);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_data);
				JNIEnv.DeleteLocalRef (native_fontname);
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
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Open ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='open' and count(parameter)=0]"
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

		static Delegate cb_paperFeed_I;
#pragma warning disable 0169
		static Delegate GetPaperFeed_IHandler ()
		{
			if (cb_paperFeed_I == null)
				cb_paperFeed_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_PaperFeed_I);
			return cb_paperFeed_I;
		}

		static void n_PaperFeed_I (IntPtr jnienv, IntPtr native__this, int len)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.PaperFeed (len);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='paperFeed' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("paperFeed", "(I)V", "GetPaperFeed_IHandler")]
		public virtual unsafe void PaperFeed (int len)
		{
			const string __id = "paperFeed.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (len);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_printCachedPage;
#pragma warning disable 0169
		static Delegate GetPrintCachedPageHandler ()
		{
			if (cb_printCachedPage == null)
				cb_printCachedPage = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_PrintCachedPage);
			return cb_printCachedPage;
		}

		static int n_PrintCachedPage (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.PrintCachedPage ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='printCachedPage' and count(parameter)=0]"
		[Register ("printCachedPage", "()I", "GetPrintCachedPageHandler")]
		public virtual unsafe int PrintCachedPage ()
		{
			const string __id = "printCachedPage.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_printPage_I;
#pragma warning disable 0169
		static Delegate GetPrintPage_IHandler ()
		{
			if (cb_printPage_I == null)
				cb_printPage_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_PrintPage_I);
			return cb_printPage_I;
		}

		static int n_PrintPage_I (IntPtr jnienv, IntPtr native__this, int rotate)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.PrintPage (rotate);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='printPage' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("printPage", "(I)I", "GetPrintPage_IHandler")]
		public virtual unsafe int PrintPage (int rotate)
		{
			const string __id = "printPage.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (rotate);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_prn_clearPage;
#pragma warning disable 0169
		static Delegate GetPrn_clearPageHandler ()
		{
			if (cb_prn_clearPage == null)
				cb_prn_clearPage = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Prn_clearPage);
			return cb_prn_clearPage;
		}

		static int n_Prn_clearPage (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Prn_clearPage ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_clearPage' and count(parameter)=0]"
		[Register ("prn_clearPage", "()I", "GetPrn_clearPageHandler")]
		public virtual unsafe int Prn_clearPage ()
		{
			const string __id = "prn_clearPage.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_prn_close;
#pragma warning disable 0169
		static Delegate GetPrn_closeHandler ()
		{
			if (cb_prn_close == null)
				cb_prn_close = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_V) n_Prn_close);
			return cb_prn_close;
		}

		static void n_Prn_close (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.Prn_close ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_close' and count(parameter)=0]"
		[Register ("prn_close", "()V", "GetPrn_closeHandler")]
		public virtual unsafe void Prn_close ()
		{
			const string __id = "prn_close.()V";
			try {
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, null);
			} finally {
			}
		}

		static Delegate cb_prn_drawBarcode_Ljava_lang_String_IIIIII;
#pragma warning disable 0169
		static Delegate GetPrn_drawBarcode_Ljava_lang_String_IIIIIIHandler ()
		{
			if (cb_prn_drawBarcode_Ljava_lang_String_IIIIII == null)
				cb_prn_drawBarcode_Ljava_lang_String_IIIIII = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIIIIII_I) n_Prn_drawBarcode_Ljava_lang_String_IIIIII);
			return cb_prn_drawBarcode_Ljava_lang_String_IIIIII;
		}

		static int n_Prn_drawBarcode_Ljava_lang_String_IIIIII (IntPtr jnienv, IntPtr native__this, IntPtr native_data, int x, int y, int barcodetype, int width, int height, int rotate)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = JNIEnv.GetString (native_data, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.Prn_drawBarcode (data, x, y, barcodetype, width, height, rotate);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_drawBarcode' and count(parameter)=7 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='int'] and parameter[6][@type='int'] and parameter[7][@type='int']]"
		[Register ("prn_drawBarcode", "(Ljava/lang/String;IIIIII)I", "GetPrn_drawBarcode_Ljava_lang_String_IIIIIIHandler")]
		public virtual unsafe int Prn_drawBarcode (string data, int x, int y, int barcodetype, int width, int height, int rotate)
		{
			const string __id = "prn_drawBarcode.(Ljava/lang/String;IIIIII)I";
			IntPtr native_data = JNIEnv.NewString (data);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [7];
				__args [0] = new JniArgumentValue (native_data);
				__args [1] = new JniArgumentValue (x);
				__args [2] = new JniArgumentValue (y);
				__args [3] = new JniArgumentValue (barcodetype);
				__args [4] = new JniArgumentValue (width);
				__args [5] = new JniArgumentValue (height);
				__args [6] = new JniArgumentValue (rotate);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_data);
			}
		}

		static Delegate cb_prn_drawBitmap_Landroid_graphics_Bitmap_II;
#pragma warning disable 0169
		static Delegate GetPrn_drawBitmap_Landroid_graphics_Bitmap_IIHandler ()
		{
			if (cb_prn_drawBitmap_Landroid_graphics_Bitmap_II == null)
				cb_prn_drawBitmap_Landroid_graphics_Bitmap_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLII_I) n_Prn_drawBitmap_Landroid_graphics_Bitmap_II);
			return cb_prn_drawBitmap_Landroid_graphics_Bitmap_II;
		}

		static int n_Prn_drawBitmap_Landroid_graphics_Bitmap_II (IntPtr jnienv, IntPtr native__this, IntPtr native_bmp, int xDest, int yDest)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var bmp = global::Java.Lang.Object.GetObject<global::Android.Graphics.Bitmap> (native_bmp, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.Prn_drawBitmap (bmp, xDest, yDest);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_drawBitmap' and count(parameter)=3 and parameter[1][@type='android.graphics.Bitmap'] and parameter[2][@type='int'] and parameter[3][@type='int']]"
		[Register ("prn_drawBitmap", "(Landroid/graphics/Bitmap;II)I", "GetPrn_drawBitmap_Landroid_graphics_Bitmap_IIHandler")]
		public virtual unsafe int Prn_drawBitmap (global::Android.Graphics.Bitmap bmp, int xDest, int yDest)
		{
			const string __id = "prn_drawBitmap.(Landroid/graphics/Bitmap;II)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [3];
				__args [0] = new JniArgumentValue ((bmp == null) ? IntPtr.Zero : ((global::Java.Lang.Object) bmp).Handle);
				__args [1] = new JniArgumentValue (xDest);
				__args [2] = new JniArgumentValue (yDest);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				global::System.GC.KeepAlive (bmp);
			}
		}

		static Delegate cb_prn_drawLine_IIIII;
#pragma warning disable 0169
		static Delegate GetPrn_drawLine_IIIIIHandler ()
		{
			if (cb_prn_drawLine_IIIII == null)
				cb_prn_drawLine_IIIII = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPIIIII_I) n_Prn_drawLine_IIIII);
			return cb_prn_drawLine_IIIII;
		}

		static int n_Prn_drawLine_IIIII (IntPtr jnienv, IntPtr native__this, int x0, int y0, int x1, int y1, int lineWidth)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Prn_drawLine (x0, y0, x1, y1, lineWidth);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_drawLine' and count(parameter)=5 and parameter[1][@type='int'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='int']]"
		[Register ("prn_drawLine", "(IIIII)I", "GetPrn_drawLine_IIIIIHandler")]
		public virtual unsafe int Prn_drawLine (int x0, int y0, int x1, int y1, int lineWidth)
		{
			const string __id = "prn_drawLine.(IIIII)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [5];
				__args [0] = new JniArgumentValue (x0);
				__args [1] = new JniArgumentValue (y0);
				__args [2] = new JniArgumentValue (x1);
				__args [3] = new JniArgumentValue (y1);
				__args [4] = new JniArgumentValue (lineWidth);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_prn_drawText_Ljava_lang_String_IILjava_lang_String_IZZI;
#pragma warning disable 0169
		static Delegate GetPrn_drawText_Ljava_lang_String_IILjava_lang_String_IZZIHandler ()
		{
			if (cb_prn_drawText_Ljava_lang_String_IILjava_lang_String_IZZI == null)
				cb_prn_drawText_Ljava_lang_String_IILjava_lang_String_IZZI = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIILIZZI_I) n_Prn_drawText_Ljava_lang_String_IILjava_lang_String_IZZI);
			return cb_prn_drawText_Ljava_lang_String_IILjava_lang_String_IZZI;
		}

		static int n_Prn_drawText_Ljava_lang_String_IILjava_lang_String_IZZI (IntPtr jnienv, IntPtr native__this, IntPtr native_data, int x, int y, IntPtr native_fontname, int fontsize, bool bold, bool italic, int rotate)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = JNIEnv.GetString (native_data, JniHandleOwnership.DoNotTransfer);
			var fontname = JNIEnv.GetString (native_fontname, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.Prn_drawText (data, x, y, fontname, fontsize, bold, italic, rotate);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_drawText' and count(parameter)=8 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='java.lang.String'] and parameter[5][@type='int'] and parameter[6][@type='boolean'] and parameter[7][@type='boolean'] and parameter[8][@type='int']]"
		[Register ("prn_drawText", "(Ljava/lang/String;IILjava/lang/String;IZZI)I", "GetPrn_drawText_Ljava_lang_String_IILjava_lang_String_IZZIHandler")]
		public virtual unsafe int Prn_drawText (string data, int x, int y, string fontname, int fontsize, bool bold, bool italic, int rotate)
		{
			const string __id = "prn_drawText.(Ljava/lang/String;IILjava/lang/String;IZZI)I";
			IntPtr native_data = JNIEnv.NewString (data);
			IntPtr native_fontname = JNIEnv.NewString (fontname);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [8];
				__args [0] = new JniArgumentValue (native_data);
				__args [1] = new JniArgumentValue (x);
				__args [2] = new JniArgumentValue (y);
				__args [3] = new JniArgumentValue (native_fontname);
				__args [4] = new JniArgumentValue (fontsize);
				__args [5] = new JniArgumentValue (bold);
				__args [6] = new JniArgumentValue (italic);
				__args [7] = new JniArgumentValue (rotate);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_data);
				JNIEnv.DeleteLocalRef (native_fontname);
			}
		}

		static Delegate cb_prn_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII;
#pragma warning disable 0169
		static Delegate GetPrn_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIIIHandler ()
		{
			if (cb_prn_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII == null)
				cb_prn_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPLIIIILIIII_I) n_Prn_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII);
			return cb_prn_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII;
		}

		static int n_Prn_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIII (IntPtr jnienv, IntPtr native__this, IntPtr native_data, int x, int y, int width, int height, IntPtr native_fontname, int fontsize, int rotate, int style, int format)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			var data = JNIEnv.GetString (native_data, JniHandleOwnership.DoNotTransfer);
			var fontname = JNIEnv.GetString (native_fontname, JniHandleOwnership.DoNotTransfer);
			int __ret = __this.Prn_drawTextEx (data, x, y, width, height, fontname, fontsize, rotate, style, format);
			return __ret;
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_drawTextEx' and count(parameter)=10 and parameter[1][@type='java.lang.String'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='int'] and parameter[6][@type='java.lang.String'] and parameter[7][@type='int'] and parameter[8][@type='int'] and parameter[9][@type='int'] and parameter[10][@type='int']]"
		[Register ("prn_drawTextEx", "(Ljava/lang/String;IIIILjava/lang/String;IIII)I", "GetPrn_drawTextEx_Ljava_lang_String_IIIILjava_lang_String_IIIIHandler")]
		public virtual unsafe int Prn_drawTextEx (string data, int x, int y, int width, int height, string fontname, int fontsize, int rotate, int style, int format)
		{
			const string __id = "prn_drawTextEx.(Ljava/lang/String;IIIILjava/lang/String;IIII)I";
			IntPtr native_data = JNIEnv.NewString (data);
			IntPtr native_fontname = JNIEnv.NewString (fontname);
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [10];
				__args [0] = new JniArgumentValue (native_data);
				__args [1] = new JniArgumentValue (x);
				__args [2] = new JniArgumentValue (y);
				__args [3] = new JniArgumentValue (width);
				__args [4] = new JniArgumentValue (height);
				__args [5] = new JniArgumentValue (native_fontname);
				__args [6] = new JniArgumentValue (fontsize);
				__args [7] = new JniArgumentValue (rotate);
				__args [8] = new JniArgumentValue (style);
				__args [9] = new JniArgumentValue (format);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
				JNIEnv.DeleteLocalRef (native_data);
				JNIEnv.DeleteLocalRef (native_fontname);
			}
		}

		static Delegate cb_prn_getStatus;
#pragma warning disable 0169
		static Delegate GetPrn_getStatusHandler ()
		{
			if (cb_prn_getStatus == null)
				cb_prn_getStatus = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Prn_getStatus);
			return cb_prn_getStatus;
		}

		static int n_Prn_getStatus (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Prn_getStatus ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_getStatus' and count(parameter)=0]"
		[Register ("prn_getStatus", "()I", "GetPrn_getStatusHandler")]
		public virtual unsafe int Prn_getStatus ()
		{
			const string __id = "prn_getStatus.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_prn_getTemp;
#pragma warning disable 0169
		static Delegate GetPrn_getTempHandler ()
		{
			if (cb_prn_getTemp == null)
				cb_prn_getTemp = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Prn_getTemp);
			return cb_prn_getTemp;
		}

		static int n_Prn_getTemp (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Prn_getTemp ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_getTemp' and count(parameter)=0]"
		[Register ("prn_getTemp", "()I", "GetPrn_getTempHandler")]
		public virtual unsafe int Prn_getTemp ()
		{
			const string __id = "prn_getTemp.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_prn_open;
#pragma warning disable 0169
		static Delegate GetPrn_openHandler ()
		{
			if (cb_prn_open == null)
				cb_prn_open = JNINativeWrapper.CreateDelegate ((_JniMarshal_PP_I) n_Prn_open);
			return cb_prn_open;
		}

		static int n_Prn_open (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Prn_open ();
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_open' and count(parameter)=0]"
		[Register ("prn_open", "()I", "GetPrn_openHandler")]
		public virtual unsafe int Prn_open ()
		{
			const string __id = "prn_open.()I";
			try {
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, null);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_prn_paperBack_I;
#pragma warning disable 0169
		static Delegate GetPrn_paperBack_IHandler ()
		{
			if (cb_prn_paperBack_I == null)
				cb_prn_paperBack_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_Prn_paperBack_I);
			return cb_prn_paperBack_I;
		}

		static void n_Prn_paperBack_I (IntPtr jnienv, IntPtr native__this, int len)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.Prn_paperBack (len);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_paperBack' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("prn_paperBack", "(I)V", "GetPrn_paperBack_IHandler")]
		public virtual unsafe void Prn_paperBack (int len)
		{
			const string __id = "prn_paperBack.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (len);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_prn_paperForWard_I;
#pragma warning disable 0169
		static Delegate GetPrn_paperForWard_IHandler ()
		{
			if (cb_prn_paperForWard_I == null)
				cb_prn_paperForWard_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_Prn_paperForWard_I);
			return cb_prn_paperForWard_I;
		}

		static void n_Prn_paperForWard_I (IntPtr jnienv, IntPtr native__this, int len)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.Prn_paperForWard (len);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_paperForWard' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("prn_paperForWard", "(I)V", "GetPrn_paperForWard_IHandler")]
		public virtual unsafe void Prn_paperForWard (int len)
		{
			const string __id = "prn_paperForWard.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (len);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_prn_printPage_I;
#pragma warning disable 0169
		static Delegate GetPrn_printPage_IHandler ()
		{
			if (cb_prn_printPage_I == null)
				cb_prn_printPage_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_Prn_printPage_I);
			return cb_prn_printPage_I;
		}

		static int n_Prn_printPage_I (IntPtr jnienv, IntPtr native__this, int rotate)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Prn_printPage (rotate);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_printPage' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("prn_printPage", "(I)I", "GetPrn_printPage_IHandler")]
		public virtual unsafe int Prn_printPage (int rotate)
		{
			const string __id = "prn_printPage.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (rotate);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_prn_setBlack_I;
#pragma warning disable 0169
		static Delegate GetPrn_setBlack_IHandler ()
		{
			if (cb_prn_setBlack_I == null)
				cb_prn_setBlack_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_Prn_setBlack_I);
			return cb_prn_setBlack_I;
		}

		static int n_Prn_setBlack_I (IntPtr jnienv, IntPtr native__this, int level)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Prn_setBlack (level);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_setBlack' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("prn_setBlack", "(I)I", "GetPrn_setBlack_IHandler")]
		public virtual unsafe int Prn_setBlack (int level)
		{
			const string __id = "prn_setBlack.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (level);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_prn_setSpeed_I;
#pragma warning disable 0169
		static Delegate GetPrn_setSpeed_IHandler ()
		{
			if (cb_prn_setSpeed_I == null)
				cb_prn_setSpeed_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_I) n_Prn_setSpeed_I);
			return cb_prn_setSpeed_I;
		}

		static int n_Prn_setSpeed_I (IntPtr jnienv, IntPtr native__this, int level)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Prn_setSpeed (level);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_setSpeed' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("prn_setSpeed", "(I)I", "GetPrn_setSpeed_IHandler")]
		public virtual unsafe int Prn_setSpeed (int level)
		{
			const string __id = "prn_setSpeed.(I)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (level);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_prn_setupPage_II;
#pragma warning disable 0169
		static Delegate GetPrn_setupPage_IIHandler ()
		{
			if (cb_prn_setupPage_II == null)
				cb_prn_setupPage_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_I) n_Prn_setupPage_II);
			return cb_prn_setupPage_II;
		}

		static int n_Prn_setupPage_II (IntPtr jnienv, IntPtr native__this, int width, int height)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.Prn_setupPage (width, height);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='prn_setupPage' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("prn_setupPage", "(II)I", "GetPrn_setupPage_IIHandler")]
		public virtual unsafe int Prn_setupPage (int width, int height)
		{
			const string __id = "prn_setupPage.(II)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (width);
				__args [1] = new JniArgumentValue (height);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

		static Delegate cb_setGrayLevel_I;
#pragma warning disable 0169
		static Delegate GetSetGrayLevel_IHandler ()
		{
			if (cb_setGrayLevel_I == null)
				cb_setGrayLevel_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_SetGrayLevel_I);
			return cb_setGrayLevel_I;
		}

		static void n_SetGrayLevel_I (IntPtr jnienv, IntPtr native__this, int level)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.SetGrayLevel (level);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='setGrayLevel' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("setGrayLevel", "(I)V", "GetSetGrayLevel_IHandler")]
		public virtual unsafe void SetGrayLevel (int level)
		{
			const string __id = "setGrayLevel.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (level);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_setSpeedLevel_I;
#pragma warning disable 0169
		static Delegate GetSetSpeedLevel_IHandler ()
		{
			if (cb_setSpeedLevel_I == null)
				cb_setSpeedLevel_I = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPI_V) n_SetSpeedLevel_I);
			return cb_setSpeedLevel_I;
		}

		static void n_SetSpeedLevel_I (IntPtr jnienv, IntPtr native__this, int level)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			__this.SetSpeedLevel (level);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='setSpeedLevel' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("setSpeedLevel", "(I)V", "GetSetSpeedLevel_IHandler")]
		public virtual unsafe void SetSpeedLevel (int level)
		{
			const string __id = "setSpeedLevel.(I)V";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [1];
				__args [0] = new JniArgumentValue (level);
				_members.InstanceMethods.InvokeVirtualVoidMethod (__id, this, __args);
			} finally {
			}
		}

		static Delegate cb_setupPage_II;
#pragma warning disable 0169
		static Delegate GetSetupPage_IIHandler ()
		{
			if (cb_setupPage_II == null)
				cb_setupPage_II = JNINativeWrapper.CreateDelegate ((_JniMarshal_PPII_I) n_SetupPage_II);
			return cb_setupPage_II;
		}

		static int n_SetupPage_II (IntPtr jnienv, IntPtr native__this, int width, int height)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Android.Device.PrinterManager> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
			return __this.SetupPage (width, height);
		}
#pragma warning restore 0169

		// Metadata.xml XPath method reference: path="/api/package[@name='android.device']/class[@name='PrinterManager']/method[@name='setupPage' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int']]"
		[Register ("setupPage", "(II)I", "GetSetupPage_IIHandler")]
		public virtual unsafe int SetupPage (int width, int height)
		{
			const string __id = "setupPage.(II)I";
			try {
				JniArgumentValue* __args = stackalloc JniArgumentValue [2];
				__args [0] = new JniArgumentValue (width);
				__args [1] = new JniArgumentValue (height);
				var __rm = _members.InstanceMethods.InvokeVirtualInt32Method (__id, this, __args);
				return __rm;
			} finally {
			}
		}

	}
}
