namespace Data.User
{
    public class User: IAbstractData
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Code { get; set; }
        public bool IsStatsActive { get; set; }

        public User()
        {
        }

        public void SetValuesAsFromStart()
        {
            ID = null;
            Name = null;
            Email = null;
            Code = null;
            IsStatsActive = false;
        }
    }
}