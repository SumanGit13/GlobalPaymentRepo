using ElevatorOperations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Xunit;


namespace ElevatorOperations
{

public class Elevator:IElevator
{
    public int CurrentFloor { get; private set; } = 1;
    public ElevatorStatus Status { get; private set; } = ElevatorStatus.Stopped;
    private List<int> requests = new List<int>();
    private int topFloor;

    public enum ElevatorStatus
    {
        Stopped, MovingUp, MovingDown
    }

    public Elevator(int numberOfFloors)
    {
        topFloor = numberOfFloors;
    }

     
    public int RequestFloor(int floor)
    {
        if (floor >= 1 && floor <= topFloor && !requests.Contains(floor))
        {
            requests.Add(floor);
            requests.Sort(); // Keep requests sorted for efficient processing
            Console.WriteLine($"Floor {floor} requested.");
            ProcessRequests();
               // return GetCurrentfloor();
         }
         return CurrentFloor;
    }

  
    private void ProcessRequests()
    {
        if (requests.Count == 0)
        {
            Status = ElevatorStatus.Stopped;
            Console.WriteLine("Elevator is idle.");
            return;
        }

        int nextDestination = requests[0];
         
        if (nextDestination > CurrentFloor)
        {
            Console.WriteLine($"Current floor is:{CurrentFloor}. Doors opening.");
      
            Status = ElevatorStatus.MovingUp;
            Console.WriteLine($"Destination floor {nextDestination}");
            Console.WriteLine("Elevator Doord is Closed. Elevator is Moving Up");
            while (CurrentFloor < nextDestination)
            {
                CurrentFloor++;
                Console.WriteLine($"Reached to floor: {CurrentFloor}");
                //Thread.Sleep(500); 
            }
        }
        else if (nextDestination < CurrentFloor)
        {
             Console.WriteLine($"Current floor is:{CurrentFloor}");
             Status = ElevatorStatus.MovingDown;
                Console.WriteLine($"Destination floor {nextDestination}");
                Console.WriteLine("Elevator Doord is Closed. Elevator Moving Down");
             while (CurrentFloor > nextDestination)
            {
                CurrentFloor--;
                Console.WriteLine($"Reached to floor: {CurrentFloor}");
                //Thread.Sleep(500); 
            }
        }

       
        Console.WriteLine($"Arrived at floor {CurrentFloor}. Doors opening...");
       // Thread.Sleep(1000); 
        requests.RemoveAt(0);
        Console.WriteLine("Doors closing.");
        Console.WriteLine("Elevator is Idle.");
            // Thread.Sleep(1000); 

            ProcessRequests();

      
    }
    
     public int GetCurrentfloor()
        {
            return CurrentFloor;
        }
}

    public class ElevatorClass : IElevatorClass
    {
        private string _floornumber;
        
        public void MainMethod()
        {
            //by default given five floors
            Elevator elevator = new Elevator(5); 

            while (true)
            {
                Console.WriteLine("\nEnter a floor to request (1-5) or 'e' to exit:");
                string input = Console.ReadLine();


                //for closing the application
                if (input.ToLower() == "e")
                {
                    break;
                }
                if (int.TryParse(input, out int floor))
                {
                    elevator.RequestFloor(floor);
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number or 'e'.");
                }

                _floornumber = input;
            }
            Console.WriteLine("Exiting elevator application.");
        }

        //public string GetEnteredFloorNumber(string floornumber)
        //{
        //    return floornumber;
        //}


    }


}
