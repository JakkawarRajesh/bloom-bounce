package com.bloombounce.icons;

import android.app.AlarmManager;
import android.app.PendingIntent;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.content.pm.PackageManager;
import android.os.Build;
import android.os.SystemClock;
import android.provider.Settings;
import android.util.Log;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.List;

public final class LauncherIcon {
    private static final String[] THEMES = {"Morning", "Afternoon", "Night", "Missing"};
    private LauncherIcon() {}
    public static synchronized void refresh(Context context) {
        Context app = context.getApplicationContext();
        app.getSharedPreferences("bloom_launcher", 0).edit().putBoolean("started", true)
                .putLong("last_wall", System.currentTimeMillis()).putLong("last_elapsed", SystemClock.elapsedRealtime())
                .putInt("last_boot", bootCount(app)).apply();
        update(app);
    }
    static synchronized void onBroadcast(Context context) {
        if (context.getSharedPreferences("bloom_launcher", 0).getBoolean("started", false)) update(context);
    }
    private static void update(Context context) {
        Calendar now = Calendar.getInstance();
        long elapsed = SystemClock.elapsedRealtime();
        int boot = bootCount(context);
        SharedPreferences prefs = context.getSharedPreferences("bloom_launcher", 0);
        long age = IconClock.awayMillis(now.getTimeInMillis(), elapsed, boot,
                prefs.getLong("last_wall", 0), prefs.getLong("last_elapsed", 0), prefs.getInt("last_boot", -1));
        // Re-anchor after clock edits/reboots without treating a receiver as a player visit.
        prefs.edit().putLong("last_wall", now.getTimeInMillis() - age)
                .putLong("last_elapsed", elapsed - age).putInt("last_boot", boot).apply();
        try { apply(context, IconClock.theme(now.get(Calendar.HOUR_OF_DAY), age)); }
        catch (RuntimeException ex) { Log.w("BloomIcon", "Icon update postponed", ex); }
        try {
            Intent intent = new Intent(context, IconReceiver.class).setAction(context.getPackageName() + ".ICON_TIME");
            PendingIntent pending = PendingIntent.getBroadcast(context, 1906, intent, PendingIntent.FLAG_UPDATE_CURRENT | PendingIntent.FLAG_IMMUTABLE);
            AlarmManager alarms = (AlarmManager) context.getSystemService(Context.ALARM_SERVICE);
            // Cosmetic update: never wake the phone or request exact-alarm access. Reconciled on resume.
            if (alarms != null) {
                long delay = IconClock.nextDelay(now, age);
                if (delay < 0) alarms.cancel(pending);
                else alarms.setWindow(AlarmManager.ELAPSED_REALTIME, elapsed + delay, 10 * 60 * 1000L, pending);
            }
        } catch (RuntimeException ex) { Log.w("BloomIcon", "Next update will run on app resume", ex); }
    }
    private static int bootCount(Context context) {
        try { return Settings.Global.getInt(context.getContentResolver(), Settings.Global.BOOT_COUNT, -1); }
        catch (RuntimeException ignored) { return -1; }
    }
    private static void apply(Context context, String selected) {
        PackageManager pm = context.getPackageManager();
        boolean change = false;
        for (String theme : THEMES) {
            ComponentName component = component(context, theme);
            int current = pm.getComponentEnabledSetting(component);
            boolean enabled = current == PackageManager.COMPONENT_ENABLED_STATE_ENABLED ||
                    (current == PackageManager.COMPONENT_ENABLED_STATE_DEFAULT && theme.equals("Morning"));
            if (enabled != theme.equals(selected)) change = true;
        }
        if (!change) return;
        if (Build.VERSION.SDK_INT >= 33) {
            Api33.apply(context, pm, selected);
        } else {
            // Enable the replacement first. Never leave the launcher without an entry.
            pm.setComponentEnabledSetting(component(context, selected), PackageManager.COMPONENT_ENABLED_STATE_ENABLED, PackageManager.DONT_KILL_APP);
            for (String theme : THEMES) if (!theme.equals(selected))
                pm.setComponentEnabledSetting(component(context, theme), PackageManager.COMPONENT_ENABLED_STATE_DISABLED, PackageManager.DONT_KILL_APP);
        }
    }
    private static ComponentName component(Context context, String theme) {
        return new ComponentName(context.getPackageName(), context.getPackageName() + ".launcher." + theme);
    }
    // Isolate the API 33 type from class loading on older Android versions.
    private static final class Api33 {
        static void apply(Context context, PackageManager pm, String selected) {
            List<PackageManager.ComponentEnabledSetting> settings = new ArrayList<>();
            for (String theme : THEMES) settings.add(new PackageManager.ComponentEnabledSetting(component(context, theme),
                    theme.equals(selected) ? PackageManager.COMPONENT_ENABLED_STATE_ENABLED : PackageManager.COMPONENT_ENABLED_STATE_DISABLED,
                    PackageManager.DONT_KILL_APP));
            pm.setComponentEnabledSettings(settings);
        }
    }
}
