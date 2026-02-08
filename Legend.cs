namespace JoinSample
{
    public class Legend
    {
        public int LegendId{get; set;}
        public string Name{get; set;}
        public Category Rank{get; set;}
        public string Title{get; set;}
        public int WeaponId{get; set;}
                 
        public enum Category 
        { Warrior,
         Rogue,
         Mage,
         Tank,
         Archer,
         Darkin,
         Celestial,
         Assassin
        }

        public Legend(int legendid, string name, Category rank, string title, int weaponid)
        {
            LegendId = legendid;
            Name = name;
            Rank = rank;
            Title = title;
            WeaponId = weaponid;

        }
    }
}