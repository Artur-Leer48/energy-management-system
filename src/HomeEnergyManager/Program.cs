int currentPvPowerInWatts = 5000;

int currentExportPowerInWatts = 2000;

var currentHouseholdConsumptionInWatts = currentPvPowerInWatts - currentExportPowerInWatts;

Console.WriteLine($"Current household consumption: {currentHouseholdConsumptionInWatts} W");