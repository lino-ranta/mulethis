using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public interface WorldObjectMatcher
{
    bool IsMatch(WorldObject wo);
}

public class ObjectClassWorldObjectMatcher : WorldObjectMatcher
{
    private ObjectClass objectClass;
    public ObjectClassWorldObjectMatcher(ObjectClass oc)
    {
        this.objectClass = oc;
    }

    public bool IsMatch(WorldObject wo)
    {
        return wo.ObjectClass == this.objectClass;
    }
}

public class EquipableSlotWorldObjectMatcher : WorldObjectMatcher
{

    private List<int> Includes;
    public EquipableSlotWorldObjectMatcher(string accsSelector)
    {
        this.Includes = new List<int>();

        bool all = accsSelector.Equals("<any>");
        bool allJewels = all || Regex.IsMatch(accsSelector, "jewel", RegexOptions.IgnoreCase);
        bool allUnderwear = all || Regex.IsMatch(accsSelector, "underwear", RegexOptions.IgnoreCase) || Regex.IsMatch(accsSelector, "undies", RegexOptions.IgnoreCase);

        if (allJewels || Regex.IsMatch(accsSelector, "brace", RegexOptions.IgnoreCase))
        {
            this.Includes.Add(196608);
        }
        if (allJewels || Regex.IsMatch(accsSelector, "neck", RegexOptions.IgnoreCase))
        {
            this.Includes.Add(32768);
        }
        if (allJewels || Regex.IsMatch(accsSelector, "ring", RegexOptions.IgnoreCase))
        {
            this.Includes.Add(786432);
        }
        if (allJewels || Regex.IsMatch(accsSelector, "trinket", RegexOptions.IgnoreCase))
        {
            this.Includes.Add(67108864); 
        }
        if (allUnderwear || Regex.IsMatch(accsSelector, "pants", RegexOptions.IgnoreCase))
        {
            this.Includes.Add(196);
        }
        if (allUnderwear || Regex.IsMatch(accsSelector, "shirt", RegexOptions.IgnoreCase))
        {
            this.Includes.Add(26);
            this.Includes.Add(30);
        }
    }

    public bool IsMatch(WorldObject wo)
    {
        if (this.Includes.Count == 0) { return false; }

        return this.Includes.Contains(wo.Values(LongValueKey.EquipableSlots, 0));
    }

}