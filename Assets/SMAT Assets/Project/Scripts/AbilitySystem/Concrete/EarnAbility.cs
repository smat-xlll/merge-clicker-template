namespace AbilitySystem
{
    public class EarnAbility : Ability
    {
        private EarnControl earnControl;

        public EarnAbility(string id, EarnControl earn) : base(id)
        {
            earnControl = earn;
        }

        private void Upgrade(float multiplier)
            => earnControl.AddMultiplier(multiplier);           
        private void Downgrade(float multiplier)
            => earnControl.SubtractMultiplier(multiplier);

        protected override bool OnPermanentUpgraded(float multiplier)
        {
            base.OnPermanentUpgraded(multiplier);
            Upgrade(multiplier);
            return true;
        }
        protected override bool OnTimeUpgradeStarted(float multiplier)
        {
            base.OnTimeUpgradeStarted(multiplier);
            Upgrade(multiplier);
            return true;
        }
        protected override bool OnTimeUpgradeExpired(float multiplier)
        {
            base.OnTimeUpgradeExpired(multiplier);
            Downgrade(multiplier);
            return true;
        }
    }
}