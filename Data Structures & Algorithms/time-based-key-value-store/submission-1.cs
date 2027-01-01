public class TimeMap {
    private Dictionary<string, SortedList<int, string>> timeMap;
    public TimeMap() {
        timeMap = new();
    }
    
    public void Set(string key, string value, int timestamp) {
        if (timeMap.ContainsKey(key)) {
            timeMap[key].Add(timestamp, value);
        }
        else {
            timeMap.Add(key, new SortedList<int, string>() { { timestamp , value } });
        }
    }
    
    public string Get(string key, int timestamp) {
        if (!timeMap.ContainsKey(key)) {
            return "";
        }

        string value = "";
        foreach(var element in timeMap[key]) {
            if (element.Key <= timestamp) {
                value = element.Value;
            }
        }

        return value;
    }
}
