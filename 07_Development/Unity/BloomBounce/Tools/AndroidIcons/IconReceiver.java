package com.bloombounce.icons;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
public final class IconReceiver extends BroadcastReceiver {
    @Override public void onReceive(Context context, Intent intent) { LauncherIcon.onBroadcast(context); }
}
