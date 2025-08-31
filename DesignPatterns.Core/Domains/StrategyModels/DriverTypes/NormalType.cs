namespace DesignPatterns.Core.Domains.StrategyModels.DriverTypes;

public class NormalType : IDriveType
{
    public void DriveStrategy()
    {
        System.Console.WriteLine("Normal Drive Strategy");
    }
}