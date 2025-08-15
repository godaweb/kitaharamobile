package md5b4ba7c2a1a8b7730ac5f65b7680a3456;


public class NavigatablePageRenderer
	extends md58432a647068b097f9637064b8985a5e0.NavigationPageRenderer
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onViewAdded:(Landroid/view/View;)V:GetOnViewAdded_Landroid_view_View_Handler\n" +
			"";
		mono.android.Runtime.register ("GoDaMobile.Droid.Controls.NavigatablePageRenderer, GoDaMobile.Android", NavigatablePageRenderer.class, __md_methods);
	}


	public NavigatablePageRenderer (android.content.Context p0, android.util.AttributeSet p1, int p2)
	{
		super (p0, p1, p2);
		if (getClass () == NavigatablePageRenderer.class)
			mono.android.TypeManager.Activate ("GoDaMobile.Droid.Controls.NavigatablePageRenderer, GoDaMobile.Android", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, mscorlib", this, new java.lang.Object[] { p0, p1, p2 });
	}


	public NavigatablePageRenderer (android.content.Context p0, android.util.AttributeSet p1)
	{
		super (p0, p1);
		if (getClass () == NavigatablePageRenderer.class)
			mono.android.TypeManager.Activate ("GoDaMobile.Droid.Controls.NavigatablePageRenderer, GoDaMobile.Android", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new java.lang.Object[] { p0, p1 });
	}


	public NavigatablePageRenderer (android.content.Context p0)
	{
		super (p0);
		if (getClass () == NavigatablePageRenderer.class)
			mono.android.TypeManager.Activate ("GoDaMobile.Droid.Controls.NavigatablePageRenderer, GoDaMobile.Android", "Android.Content.Context, Mono.Android", this, new java.lang.Object[] { p0 });
	}


	public void onViewAdded (android.view.View p0)
	{
		n_onViewAdded (p0);
	}

	private native void n_onViewAdded (android.view.View p0);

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
