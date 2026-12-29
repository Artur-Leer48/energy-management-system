int currentPvPowerInWatts = 5000;

int currentGridPowerInWatts = 2000;

var currentHouseholdConsumptionInWatts = currentPvPowerInWatts + currentGridPowerInWatts;

Console.WriteLine($"Current household consumption: {currentHouseholdConsumptionInWatts} W");
