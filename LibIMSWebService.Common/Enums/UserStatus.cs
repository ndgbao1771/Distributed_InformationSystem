namespace LibIMSWebService.Common.Enums
{
    public enum UserStatus
    {
        Active = 1,
        Inactive = 2,
        Suspended = 3,
        Pending = 4,
        Deleted = 5
    }

    public enum CacheType
    {
        String = 1,
        Hash = 2,
        List = 3,
        Set = 4,
        SortedSet = 5
    }
}