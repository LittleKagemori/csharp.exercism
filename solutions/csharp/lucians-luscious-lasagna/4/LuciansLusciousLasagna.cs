class Lasagna
{
    // DONE: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven() => 40;
    
    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int _passedTime) => ExpectedMinutesInOven() - _passedTime;
    
    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int _layerNums) => _layerNums * 2; 
    
    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int _layerPreparationTime, int _ovenPreparationTime)
    {
        return PreparationTimeInMinutes(_layerPreparationTime) + _ovenPreparationTime;
    }
}