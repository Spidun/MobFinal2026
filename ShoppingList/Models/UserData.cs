namespace ShoppingList.Models;

public class UserDataCollection
{
    public List<UserData> UserDataItems { get; set; }
}

public class UserData
{
    public string dataID { get; set; }
    public string dataValue { get; set; }
    public string userKey { get; set; }

    public UserData(string dataID, string dataValue, string userKey)
    {
        this.dataID = dataID;
        this.dataValue = dataValue;
        this.userKey = userKey;
    }
}