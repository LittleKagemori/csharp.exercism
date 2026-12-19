// won't convert them into a express bodied method this time

static class QuestLogic
{
    public static bool CanFastAttack(bool knightIsAwake)
    {
        // if (knightIsAwake)
        // {
        //     return false;
        // }
        // else
        // {
        //     return true;
        // }
        return !knightIsAwake; // simple alternative
    }

    public static bool CanSpy(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake)
    {
        // if (knightIsAwake || archerIsAwake || prisonerIsAwake)
        // {
        //     return true;
        // }
        // else
        // {
        //     return false;
        // }
        return knightIsAwake || archerIsAwake || prisonerIsAwake;
        // Can spy if at least one is asleep
        // This means, can spy if at least one is true
    }

    public static bool CanSignalPrisoner(bool archerIsAwake, bool prisonerIsAwake)
    {
        // if (archerIsAwake == false && prisonerIsAwake == true)
        // {
        //     return true;
        // }
        // else
        // {
        //     return false;
        // }
        return !archerIsAwake && prisonerIsAwake;
    }

    public static bool CanFreePrisoner(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake, bool petDogIsPresent)
    {
        bool canFreeWithDog = petDogIsPresent && ((!archerIsAwake && knightIsAwake) || (!prisonerIsAwake && !knightIsAwake && !archerIsAwake));
        bool canFreeWithoutDog = prisonerIsAwake && !knightIsAwake && !archerIsAwake;
        return canFreeWithDog || canFreeWithoutDog;
    }
}
