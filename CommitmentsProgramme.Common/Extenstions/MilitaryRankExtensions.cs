namespace CommitmentsProgramme.Common.Extenstions
{
    public static class MilitaryRankExtensions
    {

        public static string GetDisplayName(this MilitaryRank rank)
        {
            return rank switch
            {
                MilitaryRank.Lewaa => "لواء",
                MilitaryRank.Amid => "عميد",
                MilitaryRank.Aqid => "عقيد",
                MilitaryRank.Moqadim => "مقدم",
                MilitaryRank.Raid => "رائد",
                MilitaryRank.Naqib => "نقيب",
                MilitaryRank.MolazenA => "ملازم أول",
                MilitaryRank.Molazen => "ملازم",
                MilitaryRank.MosaeedA => "مساعد أول",
                MilitaryRank.Mosaeed => "مساعد",
                MilitaryRank.RaqeebA => "رقيب أول",
                MilitaryRank.Raqeeb => "رقيب",
                _ => ""
            };
        }
    }
}
