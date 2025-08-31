using DesignPatterns.Core.Domains.StrategyModels.VehicleTypes.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DesiPattern.API.Controllers;

public class StrategyDesignPatternController : Controller
{
    private readonly  INormalVehicle _normalVehicle;
    private readonly  ISportVehicle _sportVehicle;
    
    public StrategyDesignPatternController(INormalVehicle normalVehicle, ISportVehicle sportVehicle)
    {   
        _normalVehicle = normalVehicle;
        _sportVehicle = sportVehicle;
    }
    
    [HttpGet("vehicle")]
    public IActionResult GetVehicle([FromQuery] string type)
    {
        if (string.IsNullOrWhiteSpace(type))
            return BadRequest("Please provide a valid type: 'sport' or 'normal'");

        switch (type.ToLower())
        {
            case "sport":
                _sportVehicle.DriveStrategy();
                return Ok("Sport vehicle strategy executed successfully.");

            case "normal":
                _normalVehicle.DriveStrategy();
                return Ok("Normal vehicle strategy executed successfully.");

            default:
                return BadRequest("Invalid type. Allowed values: 'sport', 'normal'");
        }
    }
    
}