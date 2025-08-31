namespace DesignPatterns.Core.Domains.StrategyModels;

public class Vehicle
{
    IDriveType _driveType;

    public Vehicle(IDriveType driveType)
    {
        _driveType = driveType;
    }


    public void DriveStrategy()
    {
        _driveType.DriveStrategy();
    }
}