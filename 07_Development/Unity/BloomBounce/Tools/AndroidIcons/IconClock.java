package com.bloombounce.icons;

import java.util.Calendar;

// Pure local-clock policy, shared by launch and the background receiver.
public final class IconClock {
    public static final long AWAY_AFTER_MS = 48 * 60 * 60 * 1000L;
    private IconClock() {}
    public static String theme(int hour) {
        if (hour < 0 || hour > 23) throw new IllegalArgumentException("Invalid local hour");
        return hour >= 6 && hour < 12 ? "Morning" : hour >= 12 && hour < 19 ? "Afternoon" : "Night";
    }
    public static String theme(int hour, long awayMillis) {
        return awayMillis > AWAY_AFTER_MS ? "Missing" : theme(hour);
    }
    // Monotonic time prevents changing the phone clock from making Pip sad early.
    // After a reboot (or unavailable boot counter), fall back to the saved UTC time.
    public static long awayMillis(long wall, long elapsed, int boot, long lastWall, long lastElapsed, int lastBoot) {
        if (lastWall <= 0) return 0; // Upgrade from the original three-icon release.
        long age = boot >= 0 && boot == lastBoot && elapsed >= lastElapsed
                ? elapsed - lastElapsed : wall - lastWall;
        return Math.max(0, Math.min(AWAY_AFTER_MS + 1, age));
    }
    public static long nextDelay(Calendar now, long awayMillis) {
        if (awayMillis > AWAY_AFTER_MS) return -1; // No daily wakeups while Pip is waiting.
        return Math.min(nextBoundary(now) - now.getTimeInMillis(), AWAY_AFTER_MS + 1 - awayMillis);
    }
    public static long nextBoundary(Calendar now) {
        for (int hour : new int[] {6, 12, 19}) {
            Calendar next = (Calendar) now.clone();
            next.set(Calendar.HOUR_OF_DAY, hour); next.set(Calendar.MINUTE, 0);
            next.set(Calendar.SECOND, 0); next.set(Calendar.MILLISECOND, 0);
            if (next.after(now)) return next.getTimeInMillis();
        }
        Calendar next = (Calendar) now.clone();
        next.add(Calendar.DAY_OF_YEAR, 1); next.set(Calendar.HOUR_OF_DAY, 6);
        next.set(Calendar.MINUTE, 0); next.set(Calendar.SECOND, 0); next.set(Calendar.MILLISECOND, 0);
        return next.getTimeInMillis();
    }
}
