using ExceptionsTask;
MeetingSchedule meetingSchedule = new();

try
{
    meetingSchedule.SetMeeting("Elnur Nesirli", new DateTime(2023, 7, 12), new DateTime(2025, 8, 15));
    meetingSchedule.SetMeeting("Behlul", new DateTime(2024, 6, 10), new DateTime(2025, 7, 30));
    


}
catch (ReservedDateIntervalException ex)
{
    Console.WriteLine(ex.Message);
}
catch (WrongDateIntervalException ex)
{
    Console.WriteLine(ex.Message);
}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}
meetingSchedule.ShowAllInfo();



