package com.genexus.farmacia.menufarmacia;

import com.genexus.android.core.providers.EntityDataProvider;

public class AppEntityDataProvider extends EntityDataProvider
{
	public AppEntityDataProvider()
	{
		EntityDataProvider.AUTHORITY = "com.genexus.farmacia.menufarmacia.appentityprovider";
		EntityDataProvider.URI_MATCHER = buildUriMatcher();
	}
}
