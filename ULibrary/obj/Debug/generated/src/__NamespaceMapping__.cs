using System;

[assembly:global::Android.Runtime.NamespaceMapping (Java = "android.os", Managed="Android.OS")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "android.content.pm", Managed="Android.Content.PM")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "android.device", Managed="Android.Device")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "android.device.scanner.configuration", Managed="Android.Device.Scanner.Configuration")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "android.device.sdk", Managed="Android.Device.Sdk")]

delegate double _JniMarshal_PP_D (IntPtr jnienv, IntPtr klass);
delegate int _JniMarshal_PP_I (IntPtr jnienv, IntPtr klass);
delegate long _JniMarshal_PP_J (IntPtr jnienv, IntPtr klass);
delegate IntPtr _JniMarshal_PP_L (IntPtr jnienv, IntPtr klass);
delegate void _JniMarshal_PP_V (IntPtr jnienv, IntPtr klass);
delegate bool _JniMarshal_PP_Z (IntPtr jnienv, IntPtr klass);
delegate int _JniMarshal_PPB_I (IntPtr jnienv, IntPtr klass, sbyte p0);
delegate int _JniMarshal_PPBBB_I (IntPtr jnienv, IntPtr klass, sbyte p0, sbyte p1, sbyte p2);
delegate void _JniMarshal_PPBBBBLIL_V (IntPtr jnienv, IntPtr klass, sbyte p0, sbyte p1, sbyte p2, sbyte p3, IntPtr p4, int p5, IntPtr p6);
delegate int _JniMarshal_PPBBILLL_I (IntPtr jnienv, IntPtr klass, sbyte p0, sbyte p1, int p2, IntPtr p3, IntPtr p4, IntPtr p5);
delegate int _JniMarshal_PPBI_I (IntPtr jnienv, IntPtr klass, sbyte p0, int p1);
delegate int _JniMarshal_PPBILLB_I (IntPtr jnienv, IntPtr klass, sbyte p0, int p1, IntPtr p2, IntPtr p3, sbyte p4);
delegate int _JniMarshal_PPBL_I (IntPtr jnienv, IntPtr klass, sbyte p0, IntPtr p1);
delegate int _JniMarshal_PPBLILL_I (IntPtr jnienv, IntPtr klass, sbyte p0, IntPtr p1, int p2, IntPtr p3, IntPtr p4);
delegate int _JniMarshal_PPBLL_I (IntPtr jnienv, IntPtr klass, sbyte p0, IntPtr p1, IntPtr p2);
delegate int _JniMarshal_PPC_I (IntPtr jnienv, IntPtr klass, char p0);
delegate IntPtr _JniMarshal_PPC_L (IntPtr jnienv, IntPtr klass, char p0);
delegate int _JniMarshal_PPI_I (IntPtr jnienv, IntPtr klass, int p0);
delegate IntPtr _JniMarshal_PPI_L (IntPtr jnienv, IntPtr klass, int p0);
delegate void _JniMarshal_PPI_V (IntPtr jnienv, IntPtr klass, int p0);
delegate bool _JniMarshal_PPI_Z (IntPtr jnienv, IntPtr klass, int p0);
delegate int _JniMarshal_PPIBBBBLLL_I (IntPtr jnienv, IntPtr klass, int p0, sbyte p1, sbyte p2, sbyte p3, sbyte p4, IntPtr p5, IntPtr p6, IntPtr p7);
delegate int _JniMarshal_PPIBBBLLBB_I (IntPtr jnienv, IntPtr klass, int p0, sbyte p1, sbyte p2, sbyte p3, IntPtr p4, IntPtr p5, sbyte p6, sbyte p7);
delegate int _JniMarshal_PPII_I (IntPtr jnienv, IntPtr klass, int p0, int p1);
delegate IntPtr _JniMarshal_PPII_L (IntPtr jnienv, IntPtr klass, int p0, int p1);
delegate bool _JniMarshal_PPII_Z (IntPtr jnienv, IntPtr klass, int p0, int p1);
delegate int _JniMarshal_PPIII_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2);
delegate bool _JniMarshal_PPIII_Z (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2);
delegate int _JniMarshal_PPIIIII_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, int p3, int p4);
delegate int _JniMarshal_PPIIIIILIILILL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, int p3, int p4, IntPtr p5, int p6, int p7, IntPtr p8, int p9, IntPtr p10, IntPtr p11);
delegate int _JniMarshal_PPIIIIILILL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, int p3, int p4, IntPtr p5, int p6, IntPtr p7, IntPtr p8);
delegate int _JniMarshal_PPIIIILILL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, int p3, IntPtr p4, int p5, IntPtr p6, IntPtr p7);
delegate int _JniMarshal_PPIIIL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, IntPtr p3);
delegate bool _JniMarshal_PPIIIL_Z (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, IntPtr p3);
delegate int _JniMarshal_PPIIILI_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, IntPtr p3, int p4);
delegate int _JniMarshal_PPIIILIILILL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, IntPtr p3, int p4, int p5, IntPtr p6, int p7, IntPtr p8, IntPtr p9);
delegate int _JniMarshal_PPIIILIL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, IntPtr p3, int p4, IntPtr p5);
delegate int _JniMarshal_PPIIILILILLLL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, IntPtr p3, int p4, IntPtr p5, int p6, IntPtr p7, IntPtr p8, IntPtr p9, IntPtr p10);
delegate int _JniMarshal_PPIIILILL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, IntPtr p3, int p4, IntPtr p5, IntPtr p6);
delegate int _JniMarshal_PPIIILL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, IntPtr p3, IntPtr p4);
delegate int _JniMarshal_PPIIILLLL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, int p2, IntPtr p3, IntPtr p4, IntPtr p5, IntPtr p6);
delegate int _JniMarshal_PPIIL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2);
delegate void _JniMarshal_PPIIL_V (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2);
delegate bool _JniMarshal_PPIIL_Z (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2);
delegate int _JniMarshal_PPIILI_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2, int p3);
delegate int _JniMarshal_PPIILIILILL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2, int p3, int p4, IntPtr p5, int p6, IntPtr p7, IntPtr p8);
delegate int _JniMarshal_PPIILIL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2, int p3, IntPtr p4);
delegate int _JniMarshal_PPIILILJL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2, int p3, IntPtr p4, long p5, IntPtr p6);
delegate int _JniMarshal_PPIILILJLL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2, int p3, IntPtr p4, long p5, IntPtr p6, IntPtr p7);
delegate int _JniMarshal_PPIILILL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2, int p3, IntPtr p4, IntPtr p5);
delegate int _JniMarshal_PPIILILLLL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2, int p3, IntPtr p4, IntPtr p5, IntPtr p6, IntPtr p7);
delegate int _JniMarshal_PPIILL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2, IntPtr p3);
delegate int _JniMarshal_PPIILLL_I (IntPtr jnienv, IntPtr klass, int p0, int p1, IntPtr p2, IntPtr p3, IntPtr p4);
delegate int _JniMarshal_PPIL_I (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1);
delegate bool _JniMarshal_PPIL_Z (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1);
delegate int _JniMarshal_PPILI_I (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1, int p2);
delegate int _JniMarshal_PPILILILI_I (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1, int p2, IntPtr p3, int p4, IntPtr p5, int p6);
delegate int _JniMarshal_PPILILLLL_I (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1, int p2, IntPtr p3, IntPtr p4, IntPtr p5, IntPtr p6);
delegate int _JniMarshal_PPILL_I (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1, IntPtr p2);
delegate IntPtr _JniMarshal_PPILL_L (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1, IntPtr p2);
delegate bool _JniMarshal_PPILLI_Z (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1, IntPtr p2, int p3);
delegate bool _JniMarshal_PPJ_Z (IntPtr jnienv, IntPtr klass, long p0);
delegate long _JniMarshal_PPJJI_J (IntPtr jnienv, IntPtr klass, long p0, long p1, int p2);
delegate double _JniMarshal_PPL_D (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate int _JniMarshal_PPL_I (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate long _JniMarshal_PPL_J (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate IntPtr _JniMarshal_PPL_L (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate void _JniMarshal_PPL_V (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate bool _JniMarshal_PPL_Z (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate IntPtr _JniMarshal_PPLC_L (IntPtr jnienv, IntPtr klass, IntPtr p0, char p1);
delegate int _JniMarshal_PPLI_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1);
delegate void _JniMarshal_PPLI_V (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1);
delegate int _JniMarshal_PPLII_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, int p2);
delegate IntPtr _JniMarshal_PPLII_L (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, int p2);
delegate void _JniMarshal_PPLII_V (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, int p2);
delegate int _JniMarshal_PPLIIII_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, int p2, int p3, int p4);
delegate int _JniMarshal_PPLIIIIII_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, int p2, int p3, int p4, int p5, int p6);
delegate int _JniMarshal_PPLIIIILIIII_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, int p2, int p3, int p4, IntPtr p5, int p6, int p7, int p8, int p9);
delegate int _JniMarshal_PPLIILIZZI_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, int p2, IntPtr p3, int p4, bool p5, bool p6, int p7);
delegate int _JniMarshal_PPLIL_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, IntPtr p2);
delegate void _JniMarshal_PPLIL_V (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, IntPtr p2);
delegate int _JniMarshal_PPLILI_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, IntPtr p2, int p3);
delegate int _JniMarshal_PPLILII_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, IntPtr p2, int p3, int p4);
delegate int _JniMarshal_PPLILILI_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, IntPtr p2, int p3, IntPtr p4, int p5);
delegate int _JniMarshal_PPLILL_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, IntPtr p2, IntPtr p3);
delegate int _JniMarshal_PPLILLLL_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, IntPtr p2, IntPtr p3, IntPtr p4, IntPtr p5);
delegate void _JniMarshal_PPLILLLLLLZLLLLLL_V (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, IntPtr p2, IntPtr p3, IntPtr p4, IntPtr p5, IntPtr p6, IntPtr p7, bool p8, IntPtr p9, IntPtr p10, IntPtr p11, IntPtr p12, IntPtr p13, IntPtr p14);
delegate int _JniMarshal_PPLL_I (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1);
delegate IntPtr _JniMarshal_PPLL_L (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1);
delegate void _JniMarshal_PPLL_V (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1);
delegate bool _JniMarshal_PPLL_Z (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1);
delegate bool _JniMarshal_PPLLLILLLLLLLIILLILZ_Z (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1, IntPtr p2, int p3, IntPtr p4, IntPtr p5, IntPtr p6, IntPtr p7, IntPtr p8, IntPtr p9, IntPtr p10, int p11, int p12, IntPtr p13, IntPtr p14, int p15, IntPtr p16, bool p17);
delegate void _JniMarshal_PPLZ_V (IntPtr jnienv, IntPtr klass, IntPtr p0, bool p1);
delegate bool _JniMarshal_PPLZL_Z (IntPtr jnienv, IntPtr klass, IntPtr p0, bool p1, IntPtr p2);
delegate void _JniMarshal_PPZ_V (IntPtr jnienv, IntPtr klass, bool p0);
#if !NET
namespace System.Runtime.Versioning {
    [System.Diagnostics.Conditional("NEVER")]
    [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Event | AttributeTargets.Method | AttributeTargets.Module | AttributeTargets.Property | AttributeTargets.Struct, AllowMultiple = true, Inherited = false)]
    internal sealed class SupportedOSPlatformAttribute : Attribute {
        public SupportedOSPlatformAttribute (string platformName) { }
    }
}
#endif

