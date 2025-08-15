package md5b4ba7c2a1a8b7730ac5f65b7680a3456;


public class GodaMobileActivity
	extends android.app.Activity
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onUserLeaveHint:()V:GetOnUserLeaveHintHandler\n" +
			"n_startActivity:(Landroid/content/Intent;)V:GetStartActivity_Landroid_content_Intent_Handler\n" +
			"n_startActivityForResult:(Landroid/content/Intent;I)V:GetStartActivityForResult_Landroid_content_Intent_IHandler\n" +
			"";
		mono.android.Runtime.register ("GoDaMobile.Droid.Controls.GodaMobileActivity, GoDaMobile.Android", GodaMobileActivity.class, __md_methods);
	}


	public GodaMobileActivity ()
	{
		super ();
		if (getClass () == GodaMobileActivity.class)
			mono.android.TypeManager.Activate ("GoDaMobile.Droid.Controls.GodaMobileActivity, GoDaMobile.Android", "", this, new java.lang.Object[] {  });
	}


	public void onUserLeaveHint ()
	{
		n_onUserLeaveHint ();
	}

	private native void n_onUserLeaveHint ();


	public void startActivity (android.content.Intent p0)
	{
		n_startActivity (p0);
	}

	private native void n_startActivity (android.content.Intent p0);


	public void startActivityForResult (android.content.Intent p0, int p1)
	{
		n_startActivityForResult (p0, p1);
	}

	private native void n_startActivityForResult (android.content.Intent p0, int p1);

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
