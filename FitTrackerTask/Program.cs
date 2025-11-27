using FitTrackerTask;

class Program
{
    static void Main()
    {
        FitnessTracker basic = new FitnessTracker("Basic Tracker");
        basic.AddUser("Elvin");
        basic.TrackSteps(25643);
        basic.PrintInfo();

        FitTrackPro pro = new FitTrackPro("Pro Tracker");
        pro.AddUser("Kamran");
        pro.AddUser("Ibrahim");
        pro.TrackSteps(87332);
        pro.PrintInfo();

        Activity run = new Running("Morning Run", 30);
        Activity cycle = new Cycling("Evening Ride", 45);

        run.CalculateCalories();
        cycle.CalculateCalories();

        pro.SetCurrentActivity(run);
        pro.PrintInfo();
    }
}
