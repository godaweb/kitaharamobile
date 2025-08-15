package mono.android.device;


public class SEManager_PedInputListenerImplementor
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer,
		android.device.SEManager.PedInputListener
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onChanged:(II[B)V:GetOnChanged_IIarrayBHandler:Android.Device.SEManager/IPedInputListenerInvoker, ULibrary\n" +
			"";
		mono.android.Runtime.register ("Android.Device.SEManager+IPedInputListenerImplementor, ULibrary", SEManager_PedInputListenerImplementor.class, __md_methods);
	}


	public SEManager_PedInputListenerImplementor ()
	{
		super ();
		if (getClass () == SEManager_PedInputListenerImplementor.class)
			mono.android.TypeManager.Activate ("Android.Device.SEManager+IPedInputListenerImplementor, ULibrary", "", this, new java.lang.Object[] {  });
	}


	public void onChanged (int p0, int p1, byte[] p2)
	{
		n_onChanged (p0, p1, p2);
	}

	private native void n_onChanged (int p0, int p1, byte[] p2);

	private java.util.ArrayList refList;
	public void monodroidAddReference (java.lang.Object obj)
	{
		if (refList == null)
			refList = new java.util.ArrayList ();
		refList.add (obj);
	}

	public void monodroidClearReferences ()
	{
		if (refList != null)
			refList.clear ();
	}
}
