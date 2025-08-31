namespace DesignPatterns.Core.Domains.StrategyModels.DriverTypes;

public class SportType :  IDriveType
{
    public void DriveStrategy()
    {
        System.Console.WriteLine("Sport Drive Strategy");
    }
}