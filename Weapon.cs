namespace JoinSample
{
    public class WeaponType
    {
        public int WeaponId{get; set;}
        
        public string Name{get; set;}
        

        public enum Category
        {
            GreatSword,
            Bow,
            Daggers,
            Shield,
            Spear,
            Staff,
            Sword,
            Artillery
        }

        public WeaponType(int weaponid, string name)
        {
            WeaponId = weaponid;
            Name = name;
        }
        public void Possess(Legend legend)
        {
            WeaponId = legend.LegendId;
            
        }

    }
}
        
        