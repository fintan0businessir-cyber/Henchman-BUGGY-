using Rewired;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CupheadModdingTemplate;

internal class Mugman
{
    public void Init()
    {
        On.CupheadInput.AnyPlayerInput.GetActionButtonDown += GetActionButtonDown;
        On.CupheadInput.AnyPlayerInput.GetAnyButtonDown += GetAnyButtonDown;
        On.CupheadInput.AnyPlayerInput.GetAnyButtonHeld += GetAnyButtonHeld;
        On.CupheadInput.AnyPlayerInput.GetButton += GetButton;
        On.CupheadInput.AnyPlayerInput.GetButtonDown += GetButtonDown;
        On.CupheadInput.AnyPlayerInput.GetButtonUp += GetButtonUp;
        On.CupheadInput.AnyPlayerInput.IsDead += IsDead;
    }

    public bool GetActionButtonDown(On.CupheadInput.AnyPlayerInput.orig_GetActionButtonDown orig, CupheadInput.AnyPlayerInput self)
    {
        if (InterruptingPrompt.IsInterrupting())
        {
            return false;
        }
        foreach (Player player in self.players)
        {
            Player realplayer = self.players[0];
            if ((realplayer.GetButtonDown(13) || realplayer.GetButtonDown(14) || realplayer.GetButtonDown(7) || realplayer.GetButtonDown(15) || realplayer.GetButtonDown(2) || realplayer.GetButtonDown(6) || realplayer.GetButtonDown(8) || realplayer.GetButtonDown(3) || realplayer.GetButtonDown(4) || realplayer.GetButtonDown(5)) && (!self.checkIfDead))
            {
                return true;
            }
        }
        return false;
    }

    public bool GetAnyButtonDown(On.CupheadInput.AnyPlayerInput.orig_GetAnyButtonDown orig, CupheadInput.AnyPlayerInput self)
    {
        if (InterruptingPrompt.IsInterrupting())
        {
            return false;
        }
        foreach (Player player in self.players)
        {
            Player realplayer = self.players[0];
            foreach (Controller controller in realplayer.controllers.Controllers)
            {
                if (controller.GetAnyButtonDown() && (!self.checkIfDead))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public bool GetAnyButtonHeld(On.CupheadInput.AnyPlayerInput.orig_GetAnyButtonHeld orig,  CupheadInput.AnyPlayerInput self)
    {
        if (InterruptingPrompt.IsInterrupting())
        {
            return false;
        }
        foreach (Player player in self.players)
        {
            Player realplayer = self.players[0];
            foreach (Controller controller in realplayer.controllers.Controllers)
            {
                if (controller.GetAnyButton() && (!self.checkIfDead))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public bool GetButton(On.CupheadInput.AnyPlayerInput.orig_GetButton orig,  CupheadInput.AnyPlayerInput self, CupheadButton button)
    {
        foreach (Player player in self.players)
        {
            Player realplayer = self.players[0];
            if (realplayer.GetButton((int)button) && (!self.checkIfDead))
            {
                return true;
            }
        }
        return false;
    }

    public bool GetButtonDown(On.CupheadInput.AnyPlayerInput.orig_GetButtonDown orig, CupheadInput.AnyPlayerInput self, CupheadButton button)
    {
        if (InterruptingPrompt.IsInterrupting())
        {
            return false;
        }
        foreach (Player player in self.players)
        {
            Player realplayer = self.players[0];
            if (realplayer.GetButtonDown((int)button) && (!self.checkIfDead))
            {
                return true;
            }
        }
        return false;
    }

    public bool GetButtonUp(On.CupheadInput.AnyPlayerInput.orig_GetButtonUp orig, CupheadInput.AnyPlayerInput self, CupheadButton button)
    {
        if (InterruptingPrompt.IsInterrupting())
        {
            return false;
        }
        foreach (Player player in self.players)
        {
            Player realplayer = self.players[0];
            if (realplayer.GetButtonUp((int)button) && (!self.checkIfDead))
            {
                return true;
            }
        }
        return false;
    }

    public bool IsDead(On.CupheadInput.AnyPlayerInput.orig_IsDead orig, CupheadInput.AnyPlayerInput self,  object player)
    {
        AbstractPlayerController realplayer = PlayerManager.GetPlayer(PlayerId.PlayerOne);
        return realplayer == null || realplayer.IsDead;
    }
}
