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
        long limit = IconClock.AWAY_AFTER_MS, wall = 1800000000000L, uptime = 500000000L;
        for (int hour=0;hour<24;hour++) {
            require(IconClock.theme(hour,limit).equals(IconClock.theme(hour)), "Exactly two days keeps the normal icon");
            require(IconClock.theme(hour,limit+1).equals("Missing"), "More than two days is sad at every hour");
            require(IconClock.theme(hour,0).equals(IconClock.theme(hour)), "Reopening resets the icon");
        }
        require(IconClock.awayMillis(wall,uptime,4,wall-limit,uptime-limit,4)==limit,"48-hour monotonic boundary");
        require(IconClock.awayMillis(wall+7*limit,uptime,4,wall-1000,uptime-1000,4)==1000,"Forward clock edit ignored");
        require(IconClock.awayMillis(wall-7*limit,uptime,4,wall-1000,uptime-1000,4)==1000,"Backward clock edit ignored");
        require(IconClock.awayMillis(wall,100,5,wall-limit-1,uptime,4)==limit+1,"Reboot uses saved UTC age");
        require(IconClock.awayMillis(wall,100,-1,wall-500,50,-1)==500,"Unavailable boot count uses UTC");
        require(IconClock.awayMillis(wall,uptime,4,0,0,-1)==0,"Upgraded install with unknown age stays cheerful");
        require(IconClock.awayMillis(wall,uptime,4,wall+1000,0,3)==0,"Reboot clock rollback never makes negative age");
        // Receiver re-anchoring must preserve age, including an anchor before this boot.
        long age=100000;
        require(IconClock.awayMillis(wall+500,600,5,wall-age,100-age,5)==age+500,"Re-anchoring is not activity");
        Calendar now=Calendar.getInstance(); now.setTimeInMillis(wall);
        require(IconClock.nextDelay(now,limit)==1,"Schedule the strict >48h boundary");
        require(IconClock.nextDelay(now,limit+1)==-1,"No repeated alarms for a sad icon");
        require(IconClock.nextDelay(now,0)==IconClock.nextBoundary(now)-wall,"Active player schedules the next local scene");
        System.out.println("PASS: " + checks + " time-zone/DST assertions, 24 local hours, 72 inactivity transitions, clock edits, reboot, upgrade and alarm scheduling.");
    }
    static void require(boolean ok,String text) { if(!ok)throw new AssertionError(text); }
}
