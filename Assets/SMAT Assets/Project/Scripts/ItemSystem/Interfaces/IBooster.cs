namespace ItemsSystem
{
    public interface IBooster
    {
        void Boost();
    }
    public interface IConsumable
    {
        void Add(int quantity);
        void Set(int quantity);
        bool TryConsume(int quantity);
        int GetQuantity();
    }
    public interface IUpgradeable
    {
        bool TryUpgrade(int levels);
        int GetCurrentLevel();
        int GetMaximumLevel();
    }
    public interface IUseable
    {
        bool TryUse();
    }
}

