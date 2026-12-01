using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace MuleThis
{
    public partial class PluginCore
    {
        delegate void FillItemList();

        void handItemTimer_Tick(object sender, EventArgs e)
        {
            bool abort = false;

            List<int> rmv = new List<int>();
            foreach (int id in itemsToHand)
            {
                if (!itemIsInInventory(Core.WorldFilter[id]))
                {
                    rmv.Add(id);
                }
            }
            foreach (int id in rmv)
            {
                itemsToHand.Remove(id);
            }
            if (itemsToHand.Count < 1)
            {
                WriteToChat("Nothing left to hand.");
                abort = true;
            }

            WorldObject woTarget = currentTarget == null ? null : Core.WorldFilter[currentTarget.Id];
            if (woTarget == null)
            {
                WriteToChat("Stopped.");
                abort = true;
            }

            if (abort)
            {
                tm.stopTimer(TIMER_HANDITEMS);
                return;
            }
            else if (Host.Actions.BusyState == 0)
            {
                Host.Actions.MoveItem(itemsToHand[0], currentTarget.Id);
            }
        }

        void onTargetChange(MuleTarget oldTarget)
        {
            if (oldTarget.Equals(currentTarget))
            {
                currentTarget = null;
            }
            ViewUpdateTexts();
        }

        MuleTarget FindTargetByName(string name)
        {
            if (!String.IsNullOrEmpty(name))
            {
                WorldObject found = null;

                WorldObjectCollection directMatches = Core.WorldFilter.GetByName(name);
                if (directMatches != null && directMatches.Count > 0)
                {
                    found = directMatches.Current;
                }

                if (found == null)
                {
                    foreach (WorldObject wo in Core.WorldFilter.GetByObjectClass(ObjectClass.Player))
                    {
                        if (wo.Name == name || Regex.IsMatch(wo.Name, name))
                        {
                            found = wo;
                            break;
                        }
                    }
                }

                if (found != null)
                {
                    return new MuleTarget(MuleTargetType.CliTarget, found.Id, found.Name);
                }
            }
            
            return new MuleTarget();
        }

        int levelWieldReq(WorldObject wo)
        {
            const LongValueKey WieldReqType2 = (LongValueKey)270;
            //const LongValueKey WieldReqAttribute2 = (LongValueKey)270;
            const LongValueKey WieldReqValue2 = (LongValueKey)270;

            if (wo != null)
            {
                if (wo.Values(LongValueKey.WieldReqType, 0) == 7)
                {
                    return wo.Values(LongValueKey.WieldReqValue, 0);
                }
                if (wo.Values(WieldReqType2, 0) == 7)
                {
                    return wo.Values(WieldReqValue2, 0);
                }
            }

            return 0;
        }

        void handItems(MuleTarget t, FillItemList fillItemList)
        {
            WorldObject wo = Core.WorldFilter[t.Id];

            if (Core.CharacterFilter.Name.Equals(wo?.Name))
            {
                return;
            }

            tm.stopTimer(TIMER_HANDITEMS);
            
            //WriteToChat(String.Format("handItems called for {0} {1}", t.Name, t.IsEmpty()));

            if (wo != null && t != null && !t.IsEmpty())
            {
                currentTarget = t;
                fillItemList();
                tm.startTimer(TIMER_HANDITEMS, wo.ObjectClass == ObjectClass.Npc ? 2000 : 500, new EventHandler(handItemTimer_Tick));
            }
        }

        void prepareHandScrolls()
        {
            List<string> added = new List<string>();

            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (wo.ObjectClass == ObjectClass.Scroll)
                {
                    if (ItemCanBeMuled(wo))
                    {
                        if (!added.Contains(wo.Name))
                        {
                            added.Add(wo.Name);
                            itemsToHand.Add(wo.Id);
                        }
                    }
                }
            }
        }

        void prepareHandMoney()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (itemIsMoney(wo))
                {
                    if (ItemCanBeMuled(wo))
                    {
                        itemsToHand.Add(wo.Id);
                    }
                }
            }
        }

        void prepareHandFull()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (wo.ObjectClass == ObjectClass.Salvage && wo.Values(LongValueKey.UsesRemaining, 100) == 100)
                {
                    if (ItemCanBeMuled(wo))
                    {
                        itemsToHand.Add(wo.Id);
                    }
                }
            }
        }

        void prepareHandPartial()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (wo.ObjectClass == ObjectClass.Salvage && wo.Values(LongValueKey.UsesRemaining, 100) != 100)
                {
                    if (ItemCanBeMuled(wo))
                    {
                        itemsToHand.Add(wo.Id);
                    }
                }
            }
        }

        void prepareHandKeys()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (itemIsLootKey(wo))
                {
                    if (ItemCanBeMuled(wo))
                    {
                        itemsToHand.Add(wo.Id);
                    }
                }
            }
        }

        void prepareHandTokens()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (itemIsColoToken(wo))
                {
                    if (ItemCanBeMuled(wo))
                    {
                        itemsToHand.Add(wo.Id);
                    }
                }
            }
        }

        void prepareHandTrophies()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (itemIsColoTrophy(wo))
                {
                    if (ItemCanBeMuled(wo))
                    {
                        if (itemIsGiveable(wo, currentTarget)) itemsToHand.Add(wo.Id);
                    }
                }
            }
        }

        void prepareHandDITrophies()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (itemIsDITrophy(wo))
                {
                    if (ItemCanBeMuled(wo))
                    {
                        itemsToHand.Add(wo.Id);
                    }
                }
            }
        }

        void prepareHandRares()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (itemIsRare(wo) && !itemIsProtected(wo))
                {
                    if (ItemCanBeMuled(wo))
                    {
                        itemsToHand.Add(wo.Id);
                    }
                }
            }
        }

        void prepareHandComps()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (itemIsLevel8Comp(wo))
                {
                    if (ItemCanBeMuled(wo))
                    {
                        itemsToHand.Add(wo.Id);
                    }
                }
            }
        }

        void prepareByName(string search, string exclude = null)
        {
            itemsToHand.Clear();

            if (String.IsNullOrEmpty(search))
            {
                WriteToChat("Please enter a string to match item names against.");
                return;
            }
            try
            {
                Regex p = new Regex(search, RegexOptions.IgnoreCase);
                try
                {
                    Regex n = String.IsNullOrEmpty(exclude) ? null : new Regex(exclude, RegexOptions.IgnoreCase);
                    foreach (WorldObject wo in Core.WorldFilter.GetInventory())
                    {
                        if (p.IsMatch(wo.Name) && (n == null || !n.IsMatch(wo.Name)))
                        {
                            if (ItemCanBeMuled(wo))
                            {
                                itemsToHand.Add(wo.Id);
                            }
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    WriteToChat(String.Format("Could not convert {0} to a regular expression.", byNameNoMatchTxt.Text));
                }
            }
            catch (ArgumentException ex)
            {
                WriteToChat(String.Format("Could not convert {0} to a regular expression.", byNameMatchTxt.Text));
            }
        }

        void prepareHandWeapons()
        {
            itemsToHand.Clear();

            int skill = weaponSkillCho.Selected > 0 ? getWSkillID(weaponSkillCho.Text[weaponSkillCho.Selected]) : 0;
            int dmg = weaponDmgCho.Selected > 0 ? getDamageID(weaponDmgCho.Text[weaponDmgCho.Selected]) : 0;

            // WriteToChat(string.Format("{0} {1} {2} {3}", weaponSkillCho.Text[weaponSkillCho.Selected], skill, weaponDmgCho.Text[weaponDmgCho.Selected], dmg)); 

            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (itemIsWeapon(wo, skill, dmg) && !itemIsRare(wo))
                {
                    if (ItemCanBeMuled(wo))
                    {
                        if (!weaponUntinkedOnlyChk.Checked || wo.Values(LongValueKey.NumberTimesTinkered, 0) < 1)
                        {
                            itemsToHand.Add(wo.Id);
                        }
                    }
                }
            }

        }

        void prepareHandArmor()
        {
            itemsToHand.Clear();

            string armorStyleKey = armorStyleCho.Text[armorStyleCho.Selected];
            Regex matcher = armorStyleRegex.ContainsKey(armorStyleKey) ? armorStyleRegex[armorStyleKey] : new Regex(".*");

            //WriteToChat(string.Format("{0} {1} {2}", armorStyleCho.Selected, armorStyleKey, matcher));

            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (itemIsArmor(wo))
                {
                    if (ItemCanBeMuled(wo))
                    {
                        if (!armorUntinkedOnlyChk.Checked || wo.Values(LongValueKey.NumberTimesTinkered, 0) < 1)
                        {
                            if (matcher.IsMatch(wo.Name))
                            {
                                int wieldReq = levelWieldReq(wo);
                                
                                if (wieldReq >= armorMinWieldSld.Position && wieldReq <= armorMaxWieldSld.Position)
                                {
                                    itemsToHand.Add(wo.Id);
                                }
                            }
                        }
                    }
                }
            }
        }

        void prepareHandBySlot(string slotDescription)
        {
            itemsToHand.Clear();

            WorldObjectMatcher matcher = new EquipableSlotWorldObjectMatcher(slotDescription);

            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (ItemCanBeMuled(wo))
                {
                    if (wo.Values(LongValueKey.NumberTimesTinkered, 0) <= globalFilter.maxTinks)
                    {
                        if (matcher.IsMatch(wo))
                        {
                            int wieldReq = levelWieldReq(wo);

                            if (wieldReq >= globalFilter.minWield && wieldReq <= globalFilter.maxWield)
                            {
                                itemsToHand.Add(wo.Id);
                            }
                        }
                    }
                }
            }
        }

        void prepareHandSalvage()
        {
            itemsToHand.Clear();
            foreach (WorldObject wo in Core.WorldFilter.GetInventory())
            {
                if (wo.ObjectClass == ObjectClass.Salvage && wo.Values(LongValueKey.UsesRemaining, 100) == 100)
                {
                    if (ItemCanBeMuled(wo))
                    {
                        if (wo.Values(LongValueKey.Material, 0) == globalFilter.materialId)
                        {
                            double work = Math.Floor(wo.Values(DoubleValueKey.SalvageWorkmanship, 0));
                            if (work >= minworkSld.Position && work <= maxworkSld.Position) itemsToHand.Add(wo.Id);
                        }
                    }
                }
            }
        }

        private bool ItemIsInscribedBySelf(WorldObject wo)
        {
            string inscribedBy = (wo.Values(StringValueKey.InscribedBy, String.Empty));

            return !string.IsNullOrEmpty(inscribedBy) && inscribedBy.Equals(Core.CharacterFilter.Name);
        }

        private bool ItemCanBeMuled(WorldObject wo)
        {
            return wo != null
                && wo.ObjectClass != ObjectClass.Foci
                && wo.ObjectClass != ObjectClass.Container
                && wo.Values(LongValueKey.EquippedSlots, 0) == 0
                && wo.Values(LongValueKey.Attuned, 0) < 1
                && (globalFilter.mainOnly ? itemContainerIsChar(wo) : true)
                && (pluginSettings.moveItemsInscribedBySelf || !ItemIsInscribedBySelf(wo));
        }

        void ExecuteCommand(string text)
        {
            try
            {
                Match matches = Regex.Match(text, @"^(/mule[ ])?
                    (?<item>[a-zA-Z0-9.'<>!-]+)
                    (?<byslot>[ ]as[ ]slot)?
                    (?<mainpack>[ ]from[ ]main)?
                    ([ ]work=(?<workmanship>[0-9]{1,2}))?
                    ([ ]minwield=(?<minWield>[0-9]{1,3}))?
                    ([ ]maxwield=(?<maxWield>[0-9]{1,3}))?
                    ([ ]maxtinks=(?<maxTinks>[0-9]{1,2}))?
                    ([ ]to[ ](?<target>[ a-zA-Z0-9.'-]+))?$", RegexOptions.IgnorePatternWhitespace);

                string item = matches?.Groups["item"]?.Value;

                if (String.IsNullOrEmpty(item))
                {
                    WriteToChat("No valid item selector specified");
                    return;
                }

                string commandTarget = matches?.Groups["target"]?.Value;

                MuleTarget target = (new List<MuleTarget>() { FindTargetByName(matches?.Groups["target"]?.Value), targetT, targetS }).FirstOrDefault(t => !t.IsEmpty());

                if (target == null)
                {
                    WriteToChat("No valid target, not handing items.");
                    return;
                }

                globalFilter.Reset();
                globalFilter.mainOnly = !String.IsNullOrEmpty(matches?.Groups["mainpack"]?.Value);
                globalFilter.ParseMaxTinks(matches?.Groups["maxTinks"]?.Value ?? "9999");
                globalFilter.ParseMinWield(matches?.Groups["minWield"]?.Value ?? "9999");
                globalFilter.ParseMaxWield(matches?.Groups["maxWield"]?.Value ?? "9999");

                //WriteToChat(String.Format("ExecuteCommand called for {0} {1} with {2}", target.Name, target.IsEmpty(), item));

                string workmanship = matches?.Groups["workmanship"]?.Value;

                if (!String.IsNullOrEmpty(matches?.Groups["byslot"]?.Value))
                {
                    handItems(target, () => prepareHandBySlot(item));
                }
                else if (item.Equals("comps!"))
                {
                    handItems(target, prepareHandComps);
                }
                else if (item.Equals("full!"))
                {
                    handItems(target, prepareHandFull);
                }
                else if (item.Equals("keys!"))
                {
                    handItems(target, prepareHandKeys);
                }
                else if (item.Equals("money!") || item.Equals("mmd!") || item.Equals("pyreal!"))
                {
                    handItems(target, prepareHandKeys);
                }
                else if (item.Equals("partial!"))
                {
                    handItems(target, prepareHandPartial);
                }
                else if (item.Equals("rares!"))
                {
                    handItems(target, prepareHandRares);
                }
                else if (item.Equals("scrolls!"))
                {
                    handItems(target, prepareHandScrolls);
                }
                else if (item.Equals("jewels!") || item.Equals("undies!"))
                {
                    handItems(target, () => prepareHandBySlot(item));
                }
                else if (!String.IsNullOrEmpty(workmanship))
                {
                    globalFilter.materialId = BestMatchingMaterialID(item);

                    globalFilter.ParseMinWork(workmanship);
                    globalFilter.ParseMaxWork(workmanship);

                    if (globalFilter.materialId > 0)
                    {
                        handItems(target, prepareHandSalvage);
                    }
                    else
                    {
                        WriteToChat(String.Format("Unknown material {0}", item));
                    }
                }
                else
                {
                    handItems(target, () => prepareByName(item));
                }
            }
            catch (Exception ex)
            {
                WriteToChat(ex.Message);
            }

        }

    }
}