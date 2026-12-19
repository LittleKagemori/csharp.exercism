class Lasagna
{
    // DONE: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven() 
    {
        int maxMinutes = 40;
        return maxMinutes;
    }
    
    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int _passedTime)
    {
        int elapsedTime = ExpectedMinutesInOven() - _passedTime;
        return elapsedTime;
    }
    
    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int _layerNums)
    {
        int totalTime = _layerNums * 2; 
        return totalTime;
    }
    
    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int _layerPreparationTime, int _ovenPreparationTime)
    {
        int totalTimeToCook = PreparationTimeInMinutes(_layerPreparationTime) + _ovenPreparationTime;
        return totalTimeToCook;
    }
}
