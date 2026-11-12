package com.bloombounce.icons;

import java.util.Calendar;

// Pure local-clock policy, shared by launch and the background receiver.
public final class IconClock {
    private IconClock() {}
    public static String theme(int hour) {
        if (hour < 0 || hour > 23) throw new IllegalArgumentException("Invalid local hour");
        return hour >= 6 && hour < 12 ? "Morning" : hour >= 12 && hour < 19 ? "Afternoon" : "Night";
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
