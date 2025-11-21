package com.genexus.farmacia.supermercado;

import com.genexus.android.core.providers.EntityDataProvider;

public class AppEntityDataProvider extends EntityDataProvider
{
	public AppEntityDataProvider()
	{
		EntityDataProvider.AUTHORITY = "com.genexus.farmacia.supermercado.appentityprovider";
		EntityDataProvider.URI_MATCHER = buildUriMatcher();
	}
}
