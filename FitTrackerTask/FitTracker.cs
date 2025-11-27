using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrackerTask
{
    public abstract class Activity
    {
        public string ActivityName { get; set; }
        public int Duration { get; set; }
        public int CaloriesBurned { get; protected set; }

        public Activity(string name, int duration)
        {
            ActivityName = name;
            Duration = duration;
        }

        public abstract void CalculateCalories();
    }

    public class Running : Activity
    {
        public Running(string name, int duration) : base(name, duration) { }

        public override void CalculateCalories()
        {
            CaloriesBurned = Duration * 10;
            Console.WriteLine($"Running '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
        }
    }

    public class Cycling : Activity
    {
        public Cycling(string name, int duration) : base(name, duration) { }

        public override void CalculateCalories()
        {
            CaloriesBurned = Duration * 8;
            Console.WriteLine($"Cycling '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
        }
    }
    public class FitnessTracker
    {
        public string DeviceName { get; set; }
        public int BatteryLife { get; protected set; } = 24;
        public int TotalSteps { get; protected set; }
        public List<string> Users { get; set; } = new List<string>();
        public Activity CurrentActivity { get; private set; }

        public FitnessTracker(string name)
        {
            DeviceName = name;
        }

        public virtual void TrackSteps(int steps)
        {
            if (steps < 1 || steps > 50000)
            {
                Console.WriteLine("Invalid number of steps. Please enter a value between 1 and 50,000.");
                return;
            }

            TotalSteps += steps;
            Console.WriteLine($"Tracked {steps} steps. Total steps: {TotalSteps}.");
        }

        public void AddUser(string user)
        {
            if (Users.Count >= 3)
            {
                Console.WriteLine("Cannot add more users. The limit of 3 users has been reached.");
                return;
            }

            Users.Add(user);
            Console.WriteLine($"User {user} has been added.");
        }

        public void DeleteUser(string user)
        {
            if (Users.Remove(user))
                Console.WriteLine($"User {user} has been deleted.");
            else
                Console.WriteLine("User not found. No user was deleted.");
        }

        public void SetCurrentActivity(Activity activity)
        {
            CurrentActivity = activity;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"{DeviceName} has {BatteryLife} hours battery, {TotalSteps} steps, {Users.Count} users.");

            if (CurrentActivity != null)
            {
                Console.WriteLine($"Current activity: {CurrentActivity.ActivityName}, Duration: {CurrentActivity.Duration} min");
            }
        }
    }
    public class FitTrackPro : FitnessTracker
    {
        public FitTrackPro(string name) : base(name)
        {
            BatteryLife = 48;
        }

        public override void TrackSteps(int steps)
        {
            if (steps < 1 || steps > 100000)
            {
                Console.WriteLine("Invalid number of steps. Please enter a value between 1 and 100,000.");
                return;
            }

            TotalSteps += steps;
            Console.WriteLine($"Tracked {steps} steps. Total steps: {TotalSteps}.");
        }

        public new void AddUser(string user)
        {
            if (Users.Count >= 5)
            {
                Console.WriteLine("Cannot add more users. The limit of 5 users has been reached.");
                return;
            }

            Users.Add(user);
            Console.WriteLine($"User {user} has been added.");
        }
    }




}
