using System;
using System.Collections.Generic;
using Android.Runtime;

namespace Java.Interop {

	partial class __TypeRegistrations {

		public static void RegisterPackages ()
		{
#if MONODROID_TIMING
			var start = DateTime.Now;
			Android.Util.Log.Info ("MonoDroid-Timing", "RegisterPackages start: " + (start - new DateTime (1970, 1, 1)).TotalMilliseconds);
#endif // def MONODROID_TIMING
			Java.Interop.TypeManager.RegisterPackages (
					new string[]{
						"android/content/pm",
						"android/os",
					},
					new Converter<string, Type>[]{
						lookup_android_content_pm_package,
						lookup_android_os_package,
					});
#if MONODROID_TIMING
			var end = DateTime.Now;
			Android.Util.Log.Info ("MonoDroid-Timing", "RegisterPackages time: " + (end - new DateTime (1970, 1, 1)).TotalMilliseconds + " [elapsed: " + (end - start).TotalMilliseconds + " ms]");
#endif // def MONODROID_TIMING
		}

		static Type Lookup (string[] mappings, string javaType)
		{
			var managedType = Java.Interop.TypeManager.LookupTypeMapping (mappings, javaType);
			if (managedType == null)
				return null;
			return Type.GetType (managedType);
		}

		static string[] package_android_content_pm_mappings;
		static Type lookup_android_content_pm_package (string klass)
		{
			if (package_android_content_pm_mappings == null) {
				package_android_content_pm_mappings = new string[]{
					"android/content/pm/IPackageDeleteObserver$Stub:Android.Content.PM.PackageDeleteObserverStub",
					"android/content/pm/IPackageInstallObserver$Stub:Android.Content.PM.PackageInstallObserverStub",
				};
			}

			return Lookup (package_android_content_pm_mappings, klass);
		}

		static string[] package_android_os_mappings;
		static Type lookup_android_os_package (string klass)
		{
			if (package_android_os_mappings == null) {
				package_android_os_mappings = new string[]{
					"android/os/IInputActionListener$Stub:Android.OS.InputActionListenerStub",
				};
			}

			return Lookup (package_android_os_mappings, klass);
		}
	}
}
