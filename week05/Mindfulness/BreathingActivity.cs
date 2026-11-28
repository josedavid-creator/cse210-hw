using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        _name = "Breathing Activity";
        _description = "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.";
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            int remainingIn = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (remainingIn <= 0) break;

            int breatheInTime = Math.Min(4, remainingIn);
            Console.Write("\nBreathe in...");
            ShowCountDown(breatheInTime);

            int remainingOut = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (remainingOut <= 0) break;

            int breatheOutTime = Math.Min(6, remainingOut);
            Console.Write("\nNow breathe out...");
            ShowCountDown(breatheOutTime);
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}