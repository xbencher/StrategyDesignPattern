using DesignPatterns.Core.Domains.StrategyModels.DriverTypes;
using DesignPatterns.Core.Domains.StrategyModels.VehicleTypes.Interface;

namespace DesignPatterns.Core.Domains.StrategyModels.VehicleTypes;

public class SportsVehicle : Vehicle, ISportVehicle
{
   
     public SportsVehicle() : base(new SportType())
    {
    }
    
}