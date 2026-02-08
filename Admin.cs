namespace JoinSample
{
    public class Admin
    {
        public static List<JoinResult> InnerJoin(List<Legend> legends, List<WeaponType> weapons)
        {
            return (from legend in legends join weapon in weapons on legend.WeaponId equals weapon.WeaponId
            select new JoinResult
            {
                LegendName = legend.Name,
                LegendTitle = legend.Title,
                WeaponType = weapon.Name
            }
            ).ToList();
        }



        

        public static List<JoinResult> LeftJoin( List<Legend> legends, List<WeaponType> weapons)
        {
            return (from legend in legends join weapon in weapons on legend.WeaponId equals weapon.WeaponId into lw
            from weapon in lw.DefaultIfEmpty()
            select new JoinResult
            {
                LegendName = legend.Name,
                LegendTitle = legend.Title,
                WeaponType = weapon?.Name
            }
            ).ToList();
        }
    

        

        public static List<JoinResult> RightJoin(List<Legend> legends, List<WeaponType> weapons)
        {
            return (from weapon in weapons join legend in legends on weapon.WeaponId equals legend.WeaponId into wl
            from legend in wl.DefaultIfEmpty()
            select new JoinResult
            {
                LegendName = legend?.Name,
                LegendTitle = legend?.Title,
                WeaponType = weapon.Name
            }
            ).ToList();
        }

        public static List<JoinResult> FullOuterJoin(List<Legend> legends, List<WeaponType> weapons)
        {       
            var left = LeftJoin(legends, weapons);

            var rightOnly =
            from weapon in weapons
            where !legends.Any(l => l.WeaponId == weapon.WeaponId)
            select new JoinResult
            {
                LegendName = null,
                LegendTitle = null,
                WeaponType = weapon.Name
            };

            return left.Concat(rightOnly).ToList();
        }




    }
}