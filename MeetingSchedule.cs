namespace ExceptionsTask
{
    public class MeetingSchedule
    {
        Meeting[] Meetings;
        private static int count = 0;

        public MeetingSchedule()
        {
            Meetings = new Meeting[10];
        }

        public void SetMeeting(string fullname, DateTime fromdate, DateTime todate)
        {
            foreach (var meet in Meetings)
            {

                if ((meet?.FromDate >= fromdate && meet?.ToDate <= todate) ||
                    (meet?.FromDate <= fromdate && meet?.ToDate >= fromdate) ||
                    (meet?.FromDate <= todate && todate <= meet?.ToDate))
                {
                    throw new ReservedDateIntervalException("Bu tarixde gorus var");
                }
            }
            if (fromdate > todate) 
            {
                throw new WrongDateIntervalException("FromDAte Todateden boyuk olmamilidir.");
            }
            Meetings[count++] = new Meeting(fullname, fromdate, todate);
        }
        public void ShowAllInfo() 
        {
            foreach (var meet in Meetings) 
            {
                if (meet!= null)
                {
                    meet.ShowInfo();
                    
                }
            }
        }

    }
}
