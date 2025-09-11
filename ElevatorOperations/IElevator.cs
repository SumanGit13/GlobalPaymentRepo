namespace ElevatorOperations
{
    public interface IElevator
    {
        int CurrentFloor { get; }
        Elevator.ElevatorStatus Status { get; }

        int RequestFloor(int floor);

        int GetCurrentfloor();
    }
}