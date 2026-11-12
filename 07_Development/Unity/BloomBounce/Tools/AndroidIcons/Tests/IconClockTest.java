package com.bloombounce.icons;
import java.util.Calendar;
import java.util.TimeZone;
public final class IconClockTest {
    public static void main(String[] args) {
        int checks = 0;
        for (String zone : new String[] {"Asia/Kolkata", "America/New_York", "Europe/London", "Pacific/Auckland"})
            for (int[] date : new int[][] {{2026,0,1}, {2026,2,8}, {2026,10,1}, {2026,11,31}})
                for (int hour=0; hour<24; hour++) for (int minute : new int[] {0, 59}) {
                    Calendar now=Calendar.getInstance(TimeZone.getTimeZone(zone));now.clear();now.set(date[0],date[1],date[2],hour,minute,0);
                    long boundary=IconClock.nextBoundary(now);
                    Calendar next=(Calendar)now.clone();next.setTimeInMillis(boundary);
                    require(boundary>now.getTimeInMillis() && boundary-now.getTimeInMillis()<=12*3600000L,"Future nearby boundary " + zone);
                    int nextHour=next.get(Calendar.HOUR_OF_DAY);
                    require((nextHour==6||nextHour==12||nextHour==19) && next.get(Calendar.MINUTE)==0,"Local wall-clock boundary " + zone);
                    require(!IconClock.theme(now.get(Calendar.HOUR_OF_DAY)).equals(IconClock.theme(nextHour)),"Boundary changes theme " + zone);
                    checks+=3;
                }
        for (int hour=0;hour<24;hour++) require(IconClock.theme(hour).equals(hour<6||hour>=19?"Night":hour<12?"Morning":"Afternoon"),"Hour " + hour);
        System.out.println("PASS: " + checks + " boundary assertions across four time zones, DST/year changes, plus all 24 local hours.");
    }
    static void require(boolean ok,String text) { if(!ok)throw new AssertionError(text); }
}
