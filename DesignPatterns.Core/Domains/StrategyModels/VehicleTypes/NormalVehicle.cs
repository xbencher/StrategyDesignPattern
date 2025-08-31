using DesignPatterns.Core.Domains.StrategyModels.DriverTypes;
using DesignPatterns.Core.Domains.StrategyModels.VehicleTypes.Interface;

namespace DesignPatterns.Core.Domains.StrategyModels.VehicleTypes;

public class NormalVehicle : Vehicle, INormalVehicle
{
    public NormalVehicle() : base(new NormalType())
    {
        
    }
}