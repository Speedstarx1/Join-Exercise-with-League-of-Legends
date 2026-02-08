using System;
namespace JoinSample
{
     public class Program
    {
        public static void Main(String[] args)
        {
            var legendsList = new List<Legend>();
            
            var legend1 = new Legend(1, "Garen", Legend.Category.Warrior, "The Might of Demacia", 1);
            var legend2 = new Legend(2, "Lux", Legend.Category.Mage, "The Lady of Luminosity", 2);
            var legend3 = new Legend(3, "Jinx", Legend.Category.Rogue, "The Loose Cannon", 5);
            var legend4 = new Legend(4, "Aatrox", Legend.Category.Darkin, "The Darkin Blade", 1);
            var legend5 = new Legend(5, "Ashe", Legend.Category.Archer, "The Frost Archer", 4);
            var legend6 = new Legend(6, "Kayle", Legend.Category.Celestial, "The Righteous", 3);
            var legend7 = new Legend(7, "Braum", Legend.Category.Tank, "The Heart Of The Freljord", 6);
            var legend8 = new Legend(8, "Katarina", Legend.Category.Assassin, "The Sinister Blade", 8);
            var legend9 = new Legend(9, "Pantheon", Legend.Category.Warrior, "The Unbreakable Spear", 7);
            var legend10 = new Legend(10, "Akali", Legend.Category.Assassin, "The Rogue Assassin", 8);
                       
            legendsList.Add(legend1);
            legendsList.Add(legend2);
            legendsList.Add(legend3);
            legendsList.Add(legend4);
            legendsList.Add(legend5);
            legendsList.Add(legend6);
            legendsList.Add(legend7);
            legendsList.Add(legend8);
            legendsList.Add(legend9);
            legendsList.Add(legend10);
            


            var weaponsList = new List<WeaponType>();

            var weapon1 = new WeaponType(1, "GreatSword");
            weapon1.Possess(legend1);
            weapon1.Possess(legend4);
            
            var weapon2 = new WeaponType(2, "Staff");
            weapon2.Possess(legend2);

            var weapon3 = new WeaponType(3, "Sword");
            weapon3.Possess(legend6);

            var weapon4 = new WeaponType(4, "Bow");
            weapon4.Possess(legend5);

            var weapon5 = new WeaponType(5, "Artillery");
            weapon5.Possess(legend3);

            var weapon6 = new WeaponType(6, "Shield");
            weapon6.Possess(legend7);

            var weapon7 = new WeaponType(7, "Spear");
            weapon7.Possess(legend9);

            var weapon8 = new WeaponType(8, "Daggers");
            weapon8.Possess(legend8);
            weapon8.Possess(legend10);


            weaponsList.Add(weapon1);
            weaponsList.Add(weapon2);
            weaponsList.Add(weapon3);
            weaponsList.Add(weapon4);
            weaponsList.Add(weapon5);
            weaponsList.Add(weapon6);
            weaponsList.Add(weapon7);
            weaponsList.Add(weapon8);

            

            var innerJoinResult = Admin.InnerJoin(legendsList, weaponsList);
            Console.WriteLine("Inner Join Results:");
            
            foreach (var item in innerJoinResult)
            {
                Console.WriteLine($"{item.LegendName}, {item.LegendTitle} → {item.WeaponType ?? "No Weapon"}");
            }

            Console.WriteLine("\n-----------------------------\n");

            var leftJoinResult = Admin.LeftJoin(legendsList, weaponsList);
            Console.WriteLine("\nLeft Join Result:");
            foreach (var item in leftJoinResult)
            {
                Console.WriteLine($"{item.LegendName}, {item.LegendTitle} → {item.WeaponType ?? "No Weapon"}");
            }

 

            Console.WriteLine("\n-----------------------------\n");

            var rightJoinResult = Admin.RightJoin(legendsList, weaponsList);
            Console.WriteLine("\nRight Join Result:");
            foreach (var item in rightJoinResult)
            {
                Console.WriteLine($"{item.LegendName}, {item.LegendTitle} → {item.WeaponType ?? "No Weapon"}");
            }

            Console.WriteLine("\n-----------------------------\n");

            var fullOuterJoinResult = Admin.FullOuterJoin(legendsList, weaponsList);
            Console.WriteLine("\nFull Outer Join Result:");
            foreach (var item in fullOuterJoinResult)
            {
                Console.WriteLine($"{item.LegendName}, {item.LegendTitle} → {item.WeaponType ?? "No Weapon"}");
            }

        }
    }

}

            