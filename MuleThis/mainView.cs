using Decal.Adapter;
using Decal.Adapter.Wrappers;
using MyClasses.MetaViewWrappers;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MuleThis
{

    public partial class PluginCore
    {
        #region Auto-generated view code
        static MyClasses.MetaViewWrappers.IView View;
        static MyClasses.MetaViewWrappers.IButton targetBtn;
        static MyClasses.MetaViewWrappers.IStaticText target;
        static MyClasses.MetaViewWrappers.IStaticText quicktargetLbl;
        static MyClasses.MetaViewWrappers.IStaticText quicktarget;
        static MyClasses.MetaViewWrappers.IButton CancelAllBtn;
        static MyClasses.MetaViewWrappers.ICheckBox fromMainOnlyChk;
        static MyClasses.MetaViewWrappers.IStaticText scrollsLbl;
        static MyClasses.MetaViewWrappers.IButton scrollsSBtn;
        static MyClasses.MetaViewWrappers.IButton scrollsTBtn;
        static MyClasses.MetaViewWrappers.IStaticText moneyLbl;
        static MyClasses.MetaViewWrappers.IButton moneySBtn;
        static MyClasses.MetaViewWrappers.IButton moneyTBtn;
        static MyClasses.MetaViewWrappers.IStaticText partialLbl;
        static MyClasses.MetaViewWrappers.IButton partialSBtn;
        static MyClasses.MetaViewWrappers.IButton partialTBtn;
        static MyClasses.MetaViewWrappers.IStaticText fullLbl;
        static MyClasses.MetaViewWrappers.IButton fullSBtn;
        static MyClasses.MetaViewWrappers.IButton fullTBtn;
        static MyClasses.MetaViewWrappers.IStaticText raresLbl;
        static MyClasses.MetaViewWrappers.IButton raresSBtn;
        static MyClasses.MetaViewWrappers.IButton raresTBtn;
        static MyClasses.MetaViewWrappers.IStaticText level8Lbl;
        static MyClasses.MetaViewWrappers.IButton level8SBtn;
        static MyClasses.MetaViewWrappers.IButton level8TBtn;
        static MyClasses.MetaViewWrappers.IStaticText diLbl;
        static MyClasses.MetaViewWrappers.IButton diSBtn;
        static MyClasses.MetaViewWrappers.IButton diTBtn;
        static MyClasses.MetaViewWrappers.IStaticText tokensLbl;
        static MyClasses.MetaViewWrappers.IButton tokensSBtn;
        static MyClasses.MetaViewWrappers.IStaticText trophiesLbl;
        static MyClasses.MetaViewWrappers.IButton trophiesSBtn;
        static MyClasses.MetaViewWrappers.IStaticText materialLbl;
        static MyClasses.MetaViewWrappers.ICombo materialCho;
        static MyClasses.MetaViewWrappers.IStaticText minworkLbl;
        static MyClasses.MetaViewWrappers.IStaticText minwork;
        static MyClasses.MetaViewWrappers.ISlider minworkSld;
        static MyClasses.MetaViewWrappers.IStaticText maxworkLbl;
        static MyClasses.MetaViewWrappers.IStaticText maxwork;
        static MyClasses.MetaViewWrappers.ISlider maxworkSld;
        static MyClasses.MetaViewWrappers.IButton slvgSBtn;
        static MyClasses.MetaViewWrappers.IButton slvgTBtn;
        static MyClasses.MetaViewWrappers.IStaticText weaponSkillLbl;
        static MyClasses.MetaViewWrappers.ICombo weaponSkillCho;
        static MyClasses.MetaViewWrappers.IStaticText weaponDmgLbl;
        static MyClasses.MetaViewWrappers.ICombo weaponDmgCho;
        static MyClasses.MetaViewWrappers.ICheckBox weaponUntinkedOnlyChk;
        static MyClasses.MetaViewWrappers.IButton weaponSBtn;
        static MyClasses.MetaViewWrappers.IButton weaponTBtn;
        static MyClasses.MetaViewWrappers.IStaticText accsStyleLbl;
        static MyClasses.MetaViewWrappers.ICombo accsStyleCho;
        static MyClasses.MetaViewWrappers.IStaticText accsMinWieldLbl;
        static MyClasses.MetaViewWrappers.IStaticText accsMinWield;
        static MyClasses.MetaViewWrappers.ISlider accsMinWieldSld;
        static MyClasses.MetaViewWrappers.IStaticText accsMaxWieldLbl;
        static MyClasses.MetaViewWrappers.IStaticText accsMaxWield;
        static MyClasses.MetaViewWrappers.ISlider accsMaxWieldSld;
        static MyClasses.MetaViewWrappers.ICheckBox accsUntinkedOnlyChk;
        static MyClasses.MetaViewWrappers.IButton accsSBtn;
        static MyClasses.MetaViewWrappers.IButton accsTBtn;
        static MyClasses.MetaViewWrappers.IStaticText armorStyleLbl;
        static MyClasses.MetaViewWrappers.ICombo armorStyleCho;
        static MyClasses.MetaViewWrappers.IStaticText armorMinWieldLbl;
        static MyClasses.MetaViewWrappers.IStaticText armorMinWield;
        static MyClasses.MetaViewWrappers.ISlider armorMinWieldSld;
        static MyClasses.MetaViewWrappers.IStaticText armorMaxWieldLbl;
        static MyClasses.MetaViewWrappers.IStaticText armorMaxWield;
        static MyClasses.MetaViewWrappers.ISlider armorMaxWieldSld;
        static MyClasses.MetaViewWrappers.ICheckBox armorUntinkedOnlyChk;
        static MyClasses.MetaViewWrappers.IButton armorSBtn;
        static MyClasses.MetaViewWrappers.IButton armorTBtn;
        static MyClasses.MetaViewWrappers.IStaticText byNameMatchLbl;
        static MyClasses.MetaViewWrappers.ITextBox byNameMatchTxt;
        static MyClasses.MetaViewWrappers.IStaticText byNameNoMatchLbl;
        static MyClasses.MetaViewWrappers.ITextBox byNameNoMatchTxt;
        static MyClasses.MetaViewWrappers.IButton byNameSBtn;
        static MyClasses.MetaViewWrappers.IButton byNameTBtn;
        static MyClasses.MetaViewWrappers.IStaticText AboutText1;
        static MyClasses.MetaViewWrappers.IStaticText AboutText2;
        static MyClasses.MetaViewWrappers.IStaticText UseAtOwnRisk;
        static MyClasses.MetaViewWrappers.INotebook nbkMain;

        void ViewInit()
        {
            //Create view here
            View = MyClasses.MetaViewWrappers.ViewSystemSelector.CreateViewResource(Host, "MuleThis.ViewXML.mainView.xml");
            targetBtn = (MyClasses.MetaViewWrappers.IButton)View["targetBtn"];
            target = (MyClasses.MetaViewWrappers.IStaticText)View["target"];
            quicktargetLbl = (MyClasses.MetaViewWrappers.IStaticText)View["quicktargetLbl"];
            quicktarget = (MyClasses.MetaViewWrappers.IStaticText)View["quicktarget"];
            CancelAllBtn = (MyClasses.MetaViewWrappers.IButton)View["CancelAllBtn"];
            fromMainOnlyChk = (MyClasses.MetaViewWrappers.ICheckBox)View["fromMainOnlyChk"];
            scrollsLbl = (MyClasses.MetaViewWrappers.IStaticText)View["scrollsLbl"];
            scrollsSBtn = (MyClasses.MetaViewWrappers.IButton)View["scrollsSBtn"];
            scrollsTBtn = (MyClasses.MetaViewWrappers.IButton)View["scrollsTBtn"];
            moneyLbl = (MyClasses.MetaViewWrappers.IStaticText)View["moneyLbl"];
            moneySBtn = (MyClasses.MetaViewWrappers.IButton)View["moneySBtn"];
            moneyTBtn = (MyClasses.MetaViewWrappers.IButton)View["moneyTBtn"];
            partialLbl = (MyClasses.MetaViewWrappers.IStaticText)View["partialLbl"];
            partialSBtn = (MyClasses.MetaViewWrappers.IButton)View["partialSBtn"];
            partialTBtn = (MyClasses.MetaViewWrappers.IButton)View["partialTBtn"];
            fullLbl = (MyClasses.MetaViewWrappers.IStaticText)View["fullLbl"];
            fullSBtn = (MyClasses.MetaViewWrappers.IButton)View["fullSBtn"];
            fullTBtn = (MyClasses.MetaViewWrappers.IButton)View["fullTBtn"];
            raresLbl = (MyClasses.MetaViewWrappers.IStaticText)View["raresLbl"];
            raresSBtn = (MyClasses.MetaViewWrappers.IButton)View["raresSBtn"];
            raresTBtn = (MyClasses.MetaViewWrappers.IButton)View["raresTBtn"];
            level8Lbl = (MyClasses.MetaViewWrappers.IStaticText)View["level8Lbl"];
            level8SBtn = (MyClasses.MetaViewWrappers.IButton)View["level8SBtn"];
            level8TBtn = (MyClasses.MetaViewWrappers.IButton)View["level8TBtn"];
            diLbl = (MyClasses.MetaViewWrappers.IStaticText)View["diLbl"];
            diSBtn = (MyClasses.MetaViewWrappers.IButton)View["diSBtn"];
            diTBtn = (MyClasses.MetaViewWrappers.IButton)View["diTBtn"];
            tokensLbl = (MyClasses.MetaViewWrappers.IStaticText)View["tokensLbl"];
            tokensSBtn = (MyClasses.MetaViewWrappers.IButton)View["tokensSBtn"];
            trophiesLbl = (MyClasses.MetaViewWrappers.IStaticText)View["trophiesLbl"];
            trophiesSBtn = (MyClasses.MetaViewWrappers.IButton)View["trophiesSBtn"];
            materialLbl = (MyClasses.MetaViewWrappers.IStaticText)View["materialLbl"];
            materialCho = (MyClasses.MetaViewWrappers.ICombo)View["materialCho"];
            minworkLbl = (MyClasses.MetaViewWrappers.IStaticText)View["minworkLbl"];
            minwork = (MyClasses.MetaViewWrappers.IStaticText)View["minwork"];
            minworkSld = (MyClasses.MetaViewWrappers.ISlider)View["minworkSld"];
            maxworkLbl = (MyClasses.MetaViewWrappers.IStaticText)View["maxworkLbl"];
            maxwork = (MyClasses.MetaViewWrappers.IStaticText)View["maxwork"];
            maxworkSld = (MyClasses.MetaViewWrappers.ISlider)View["maxworkSld"];
            slvgSBtn = (MyClasses.MetaViewWrappers.IButton)View["slvgSBtn"];
            slvgTBtn = (MyClasses.MetaViewWrappers.IButton)View["slvgTBtn"];
            weaponSkillLbl = (MyClasses.MetaViewWrappers.IStaticText)View["weaponSkillLbl"];
            weaponSkillCho = (MyClasses.MetaViewWrappers.ICombo)View["weaponSkillCho"];
            weaponDmgLbl = (MyClasses.MetaViewWrappers.IStaticText)View["weaponDmgLbl"];
            weaponDmgCho = (MyClasses.MetaViewWrappers.ICombo)View["weaponDmgCho"];
            weaponUntinkedOnlyChk = (MyClasses.MetaViewWrappers.ICheckBox)View["weaponUntinkedOnlyChk"];
            weaponSBtn = (MyClasses.MetaViewWrappers.IButton)View["weaponSBtn"];
            weaponTBtn = (MyClasses.MetaViewWrappers.IButton)View["weaponTBtn"];
            accsStyleLbl = (MyClasses.MetaViewWrappers.IStaticText)View["accsStyleLbl"];
            accsStyleCho = (MyClasses.MetaViewWrappers.ICombo)View["accsStyleCho"];
            accsMinWieldLbl = (MyClasses.MetaViewWrappers.IStaticText)View["accsMinWieldLbl"];
            accsMinWield = (MyClasses.MetaViewWrappers.IStaticText)View["accsMinWield"];
            accsMinWieldSld = (MyClasses.MetaViewWrappers.ISlider)View["accsMinWieldSld"];
            accsMaxWieldLbl = (MyClasses.MetaViewWrappers.IStaticText)View["accsMaxWieldLbl"];
            accsMaxWield = (MyClasses.MetaViewWrappers.IStaticText)View["accsMaxWield"];
            accsMaxWieldSld = (MyClasses.MetaViewWrappers.ISlider)View["accsMaxWieldSld"];
            accsUntinkedOnlyChk = (MyClasses.MetaViewWrappers.ICheckBox)View["accsUntinkedOnlyChk"];
            accsSBtn = (MyClasses.MetaViewWrappers.IButton)View["accsSBtn"];
            accsTBtn = (MyClasses.MetaViewWrappers.IButton)View["accsTBtn"];
            armorStyleLbl = (MyClasses.MetaViewWrappers.IStaticText)View["armorStyleLbl"];
            armorStyleCho = (MyClasses.MetaViewWrappers.ICombo)View["armorStyleCho"];
            armorMinWieldLbl = (MyClasses.MetaViewWrappers.IStaticText)View["armorMinWieldLbl"];
            armorMinWield = (MyClasses.MetaViewWrappers.IStaticText)View["armorMinWield"];
            armorMinWieldSld = (MyClasses.MetaViewWrappers.ISlider)View["armorMinWieldSld"];
            armorMaxWieldLbl = (MyClasses.MetaViewWrappers.IStaticText)View["armorMaxWieldLbl"];
            armorMaxWield = (MyClasses.MetaViewWrappers.IStaticText)View["armorMaxWield"];
            armorMaxWieldSld = (MyClasses.MetaViewWrappers.ISlider)View["armorMaxWieldSld"];
            armorUntinkedOnlyChk = (MyClasses.MetaViewWrappers.ICheckBox)View["armorUntinkedOnlyChk"];
            armorSBtn = (MyClasses.MetaViewWrappers.IButton)View["armorSBtn"];
            armorTBtn = (MyClasses.MetaViewWrappers.IButton)View["armorTBtn"];
            byNameMatchLbl = (MyClasses.MetaViewWrappers.IStaticText)View["byNameMatchLbl"];
            byNameMatchTxt = (MyClasses.MetaViewWrappers.ITextBox)View["byNameMatchTxt"];
            byNameNoMatchLbl = (MyClasses.MetaViewWrappers.IStaticText)View["byNameNoMatchLbl"];
            byNameNoMatchTxt = (MyClasses.MetaViewWrappers.ITextBox)View["byNameNoMatchTxt"];
            byNameSBtn = (MyClasses.MetaViewWrappers.IButton)View["byNameSBtn"];
            byNameTBtn = (MyClasses.MetaViewWrappers.IButton)View["byNameTBtn"];
            AboutText1 = (MyClasses.MetaViewWrappers.IStaticText)View["AboutText1"];
            AboutText2 = (MyClasses.MetaViewWrappers.IStaticText)View["AboutText2"];
            UseAtOwnRisk = (MyClasses.MetaViewWrappers.IStaticText)View["UseAtOwnRisk"];
            nbkMain = (MyClasses.MetaViewWrappers.INotebook)View["nbkMain"];
        }

        void ViewDestroy()
        {
            targetBtn = null;
            target = null;
            quicktargetLbl = null;
            quicktarget = null;
            CancelAllBtn = null;
            fromMainOnlyChk = null;
            scrollsLbl = null;
            scrollsSBtn = null;
            scrollsTBtn = null;
            moneyLbl = null;
            moneySBtn = null;
            moneyTBtn = null;
            partialLbl = null;
            partialSBtn = null;
            partialTBtn = null;
            fullLbl = null;
            fullSBtn = null;
            fullTBtn = null;
            raresLbl = null;
            raresSBtn = null;
            raresTBtn = null;
            level8Lbl = null;
            level8SBtn = null;
            level8TBtn = null;
            diLbl = null;
            diSBtn = null;
            diTBtn = null;
            tokensLbl = null;
            tokensSBtn = null;
            trophiesLbl = null;
            trophiesSBtn = null;
            materialLbl = null;
            materialCho = null;
            minworkLbl = null;
            minwork = null;
            minworkSld = null;
            maxworkLbl = null;
            maxwork = null;
            maxworkSld = null;
            slvgSBtn = null;
            slvgTBtn = null;
            weaponSkillLbl = null;
            weaponSkillCho = null;
            weaponDmgLbl = null;
            weaponDmgCho = null;
            weaponUntinkedOnlyChk = null;
            weaponSBtn = null;
            weaponTBtn = null;
            armorStyleLbl = null;
            armorStyleCho = null;
            armorMinWieldLbl = null;
            armorMinWield = null;
            armorMinWieldSld = null;
            armorMaxWieldLbl = null;
            armorMaxWield = null;
            armorMaxWieldSld = null;
            armorUntinkedOnlyChk = null;
            armorSBtn = null;
            armorTBtn = null;
            accsStyleLbl = null;
            accsStyleCho = null;
            accsMinWieldLbl = null;
            accsMinWield = null;
            accsMinWieldSld = null;
            accsMaxWieldLbl = null;
            accsMaxWield = null;
            accsMaxWieldSld = null;
            accsUntinkedOnlyChk = null;
            accsSBtn = null;
            accsTBtn = null;
            byNameMatchLbl = null;
            byNameMatchTxt = null;
            byNameNoMatchLbl = null;
            byNameNoMatchTxt = null;
            byNameSBtn = null;
            byNameTBtn = null;
            AboutText1 = null;
            AboutText2 = null;
            UseAtOwnRisk = null;
            nbkMain = null;
            View.Dispose();
        }
        #endregion Auto-generated view code

        void ViewPostInit()
        {
            GenerateDamageInfo();
            weaponDmgCho.Clear();
            weaponDmgCho.Add("All");
            foreach (KeyValuePair<string, int> kv in dmgIds)
            {
                weaponDmgCho.Add(kv.Key);
            }

            GenerateWSkillInfo();
            weaponSkillCho.Clear();
            weaponSkillCho.Add("All");
            foreach (KeyValuePair<string, int> kv in wSkillIds)
            {
                weaponSkillCho.Add(kv.Key);
            }

            GenerateMaterialInfo();
            materialCho.Clear();
            foreach (KeyValuePair<string, int> kv in matIds)
            {
                materialCho.Add(kv.Key);
            }

            GenerateArmorStyleInfo();
            armorStyleCho.Clear();
            foreach (KeyValuePair<string, Regex> kv in armorStyleRegex)
            {
                armorStyleCho.Add(kv.Key);
            }

            GenerateAccsStyleChoices();
            accsStyleCho.Clear();
            foreach (string accsStyleChoice in accsStyleChoices)
            {
                accsStyleCho.Add(accsStyleChoice);
            }

            foreach (IButton btn in (new List<IButton> { scrollsSBtn, moneySBtn, partialSBtn, fullSBtn, diSBtn, raresSBtn, level8SBtn }))
            {
                btn.Hit += new EventHandler(btn_Hit);
            }

            foreach (IButton btn in (new List<IButton> { scrollsTBtn, moneyTBtn, partialTBtn, fullTBtn, diTBtn, raresTBtn, level8TBtn }))
            {
                btn.Hit += new EventHandler(btn_Hit);
            }

            tokensSBtn.Hit += new EventHandler(btn_Hit);
            trophiesSBtn.Hit += new EventHandler(btn_Hit);

            slvgSBtn.Hit += new EventHandler(slvgBtn_Hit);
            slvgTBtn.Hit += new EventHandler(slvgBtn_Hit);

            weaponSBtn.Hit += new EventHandler(weaponBtn_Hit);
            weaponTBtn.Hit += new EventHandler(weaponBtn_Hit);

            armorMinWieldSld.Change += new EventHandler<MVIndexChangeEventArgs>(workSld_Change);
            armorMaxWieldSld.Change += new EventHandler<MVIndexChangeEventArgs>(workSld_Change);
            armorMaxWieldSld.Position = 275;

            armorSBtn.Hit += new EventHandler(armorBtn_Hit);
            armorTBtn.Hit += new EventHandler(armorBtn_Hit);

            accsMinWieldSld.Change += new EventHandler<MVIndexChangeEventArgs>(workSld_Change);
            accsMaxWieldSld.Change += new EventHandler<MVIndexChangeEventArgs>(workSld_Change);
            accsMaxWieldSld.Position = 275;

            accsSBtn.Hit += new EventHandler(accsBtn_Hit);
            accsTBtn.Hit += new EventHandler(accsBtn_Hit);

            byNameSBtn.Hit += new EventHandler(byNameBtn_Hit);
            byNameTBtn.Hit += new EventHandler(byNameBtn_Hit);

            minworkSld.Change += new EventHandler<MVIndexChangeEventArgs>(workSld_Change);
            maxworkSld.Change += new EventHandler<MVIndexChangeEventArgs>(workSld_Change);
            maxworkSld.Position = 10;

            fromMainOnlyChk.Change += new EventHandler<MVCheckBoxChangeEventArgs>(fromMainOnlyChk_Change);

            accsUntinkedOnlyChk.Change += new EventHandler<MVCheckBoxChangeEventArgs>(accsUntinkedOnlyChk_Change);
            armorUntinkedOnlyChk.Change += new EventHandler<MVCheckBoxChangeEventArgs>(armorUntinkedOnlyChk_Change);
            weaponUntinkedOnlyChk.Change += new EventHandler<MVCheckBoxChangeEventArgs>(weaponUntinkedOnlyChk_Change);

            targetBtn.Hit += new EventHandler(targetBtn_Hit);

            CancelAllBtn.Hit += new EventHandler(CancelAllBtn_Hit);

            ViewUpdateTexts();
        }

        void weaponUntinkedOnlyChk_Change(object sender, MVCheckBoxChangeEventArgs e)
        {
            if (pluginSettings != null)
            {
                pluginSettings.weaponUntinkedOnlyChk = weaponUntinkedOnlyChk.Checked;
                saveSettings();
            }
        }

        void armorUntinkedOnlyChk_Change(object sender, MVCheckBoxChangeEventArgs e)
        {
            if (pluginSettings != null)
            {
                pluginSettings.armorUntinkedOnlyChk = armorUntinkedOnlyChk.Checked;
                saveSettings();
            }
        }

        void accsUntinkedOnlyChk_Change(object sender, MVCheckBoxChangeEventArgs e)
        {
            if (pluginSettings != null)
            {
                pluginSettings.accsUntinkedOnlyChk = accsUntinkedOnlyChk.Checked;
                saveSettings();
            }
        }

        void fromMainOnlyChk_Change(object sender, MVCheckBoxChangeEventArgs e)
        {
            if (pluginSettings != null)
            {
                pluginSettings.fromMainOnlyChk = fromMainOnlyChk.Checked;
                saveSettings();
            }
        }

        void byNameBtn_Hit(object sender, EventArgs e)
        {
            MuleTarget t = ((IButton)sender).Id == byNameSBtn.Id ? targetS : targetT;

            UpdateGlobalFilter(null, null, null);
            handItems(t, () => prepareByName(byNameMatchTxt.Text, byNameNoMatchTxt.Text));
        }

        void weaponBtn_Hit(object sender, EventArgs e)
        {
            MuleTarget t = ((IButton)sender).Id == weaponSBtn.Id ? targetS : targetT;

            UpdateGlobalFilter(null, null, weaponUntinkedOnlyChk);
            handItems(t, prepareHandWeapons);
        }

        void armorBtn_Hit(object sender, EventArgs e)
        {
            MuleTarget t = ((IButton)sender).Id == armorSBtn.Id ? targetS : targetT;

            UpdateGlobalFilter(armorMinWieldSld, armorMaxWieldSld, armorUntinkedOnlyChk);
            handItems(t, prepareHandArmor);
        }

        void accsBtn_Hit(object sender, EventArgs e)
        {
            MuleTarget t = ((IButton)sender).Id == accsSBtn.Id ? targetS : targetT;

            UpdateGlobalFilter(accsMinWieldSld, accsMaxWieldSld, accsUntinkedOnlyChk);
            handItems(t, () => prepareHandBySlot(accsStyleCho.Text[accsStyleCho.Selected]));
        }

        void workSld_Change(object sender, MVIndexChangeEventArgs e)
        {
            ViewUpdateTexts();
        }

        void slvgBtn_Hit(object sender, EventArgs e)
        {
            MuleTarget t = ((IButton)sender).Id == slvgSBtn.Id ? targetS : targetT;

            UpdateGlobalFilterForSalvage();
            handItems(t, prepareHandSalvage);
        }

        void targetBtn_Hit(object sender, EventArgs e)
        {
            WorldObject wo = Core.WorldFilter[Host.Actions.CurrentSelection];
            if (itemIsNpcOrPlayer(wo) && wo.Id != Core.CharacterFilter.Id)
            {
                MuleTarget oldTarget = targetS;
                targetT = new MuleTarget(MuleTargetType.ManualTarget, wo.Id, wo.Name);
                onTargetChange(oldTarget);
            }
        }

        void CancelAllBtn_Hit(object sender, EventArgs e)
        {
            currentTarget = null;
        }

        void btn_Hit(object sender, EventArgs e)
        {
            globalFilter.Reset();
            globalFilter.mainOnly = fromMainOnlyChk.Checked;

            IButton btn = (IButton)sender;

            MuleTarget target = btn.Name.EndsWith("SBtn") ? targetS : targetT;

            if (btn.Id == scrollsSBtn.Id || btn.Id == scrollsTBtn.Id)
            {
                handItems(target, prepareHandScrolls);
            }
            else if (btn.Id == moneySBtn.Id || btn.Id == moneyTBtn.Id)
            {
                handItems(target, prepareHandMoney);
            }
            else if (btn.Id == partialSBtn.Id || btn.Id == partialTBtn.Id)
            {
                handItems(target, prepareHandPartial);
            }
            else if (btn.Id == fullSBtn.Id || btn.Id == fullTBtn.Id)
            {
                handItems(target, prepareHandFull);
            }
            else if (btn.Id == raresSBtn.Id || btn.Id == raresTBtn.Id)
            {
                handItems(target, prepareHandRares);
            }
            else if (btn.Id == level8SBtn.Id || btn.Id == level8TBtn.Id)
            {
                handItems(target, prepareHandComps);
            }
            else if (btn.Id == diSBtn.Id || btn.Id == diTBtn.Id)
            {
                handItems(target, prepareHandDITrophies);
            }
            else if (btn.Id == tokensSBtn.Id)
            {
                handItems(getArbitrator(), prepareHandTokens);
            }
            else if (btn.Id == trophiesSBtn.Id)
            {
                handItems(getGarbage(), prepareHandTrophies);
            }
        }

        void UpdateGlobalFilterForSalvage()
        {
            globalFilter.Reset();
            globalFilter.mainOnly = fromMainOnlyChk.Checked;

            globalFilter.minWork = minworkSld.Position;
            globalFilter.maxWork = maxworkSld.Position;

            globalFilter.materialId = getMaterialID(materialCho.Text[materialCho.Selected]);
        }

        void UpdateGlobalFilter(ISlider minWieldSld, ISlider maxWieldSld, ICheckBox untinkedChk)
        {
            globalFilter.Reset();

            globalFilter.mainOnly = fromMainOnlyChk.Checked;

            if (minWieldSld != null)
            {
                globalFilter.minWield = minWieldSld.Position;
            }

            if (maxWieldSld != null)
            {
                globalFilter.maxWield = maxWieldSld.Position;
            }

            if (untinkedChk != null)
            {
                globalFilter.maxTinks = untinkedChk.Checked ? 0 : 10;
            }
        }

        void ViewUpdateTexts()
        {
            target.Text = targetT == null ? NOTARGET : targetT.Name;
            quicktarget.Text = targetS == null ? NOTARGET : targetS.Name;

            accsMinWield.Text = String.Format("{0}", accsMinWieldSld.Position);
            accsMaxWield.Text = String.Format("{0}", accsMaxWieldSld.Position);

            armorMinWield.Text = String.Format("{0}", armorMinWieldSld.Position);
            armorMaxWield.Text = String.Format("{0}", armorMaxWieldSld.Position);

            minwork.Text = String.Format("{0}", minworkSld.Position);
            maxwork.Text = String.Format("{0}", maxworkSld.Position);
        }
    }
}