package md5b4ba7c2a1a8b7730ac5f65b7680a3456;


public class DataGridJanEntryRenderer
	extends md5b4ba7c2a1a8b7730ac5f65b7680a3456.DataGridEntryRenderer
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"";
		mono.android.Runtime.register ("GoDaMobile.Droid.Controls.DataGridJanEntryRenderer, GoDaMobile.Android", DataGridJanEntryRenderer.class, __md_methods);
	}


	public DataGridJanEntryRenderer (android.content.Context p0, android.util.AttributeSet p1, int p2)
	{
		super (p0, p1, p2);
		if (getClass () == DataGridJanEntryRenderer.class)
			mono.android.TypeManager.Activate ("GoDaMobile.Droid.Controls.DataGridJanEntryRenderer, GoDaMobile.Android", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, mscorlib", this, new java.lang.Object[] { p0, p1, p2 });
	}


	public DataGridJanEntryRenderer (android.content.Context p0, android.util.AttributeSet p1)
	{
		super (p0, p1);
		if (getClass () == DataGridJanEntryRenderer.class)
			mono.android.TypeManager.Activate ("GoDaMobile.Droid.Controls.DataGridJanEntryRenderer, GoDaMobile.Android", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new java.lang.Object[] { p0, p1 });
	}


	public DataGridJanEntryRenderer (android.content.Context p0)
	{
		super (p0);
		if (getClass () == DataGridJanEntryRenderer.class)
			mono.android.TypeManager.Activate ("GoDaMobile.Droid.Controls.DataGridJanEntryRenderer, GoDaMobile.Android", "Android.Content.Context, Mono.Android", this, new java.lang.Object[] { p0 });
	}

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
