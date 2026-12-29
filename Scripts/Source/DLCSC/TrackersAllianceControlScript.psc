ScriptName DLCSC:TrackersAllianceControlScript Extends DLCSC:StartControlScript
{ DLC Start Control - Trackers Alliance. Trackers Alliance has no start condition to gate: its first quest,
  SFBGS003_MiscPointer ("The Trackers Alliance"), runs from the first moment of every new game, and its script moves
  the tracker Inevitable to the spaceport of each city you arrive at, where she calls out to you.
  While the switch is set to Disable, this script hides Inevitable, so she can't wait for you anywhere. Enable shows
  her again; she then turns up as usual. Once the Trackers Alliance has begun (she has called out to you, or you found
  their HQ in Akila or Agent No. 1 on your own), she is shown for good and the switch no longer matters.
  No game records are changed. The vanilla quest keeps running the whole time. Log prefix [DLCSC]. }

ReferenceAlias Property InevitableAlias Auto Const Mandatory
{ SFBGS003_MiscPointer's Inevitable alias (alias 7) }
Quest Property BountyQuest Auto Const Mandatory
{ SFTA00 "Bounty: The Starjacker", started by SFBGS003_MiscPointer stage 1000 }

; SFBGS003_MiscPointer stages that mean the Trackers Alliance has begun for the player:
; 100 her attract scene ended (she called out to you, objective shown), 200 you spoke to her,
; 301 you went to the HQ without her, 400 you met Agent No. 1 (set by SFBGS003_DialogueTAHQ stage 100).
Int[] Function BegunStages()
  Int[] stages = new Int[4]
  stages[0] = 100
  stages[1] = 200
  stages[2] = 301
  stages[3] = 400
  Return stages
EndFunction

Int Function BegunStage()
  { The first "begun" stage that is done, or 0 if none. }
  If !FirstQuest
    Return 0
  EndIf
  Int[] stages = BegunStages()
  Int i = 0
  While i < stages.Length
    If FirstQuest.GetStageDone(stages[i])
      Return stages[i]
    EndIf
    i += 1
  EndWhile
  If FirstQuest.IsCompleted() || BountyQuest.IsRunning() || BountyQuest.IsCompleted()
    Return 1000
  EndIf
  Return 0
EndFunction

Bool Function HasBegun()
  { SFBGS003_MiscPointer always runs, so "running" means nothing here: only a "begun" stage counts. }
  Return BegunStage() > 0
EndFunction

; Called by the base script at new game, on every load and on every option change.
Function Sync(String asReason)
  Parent.Sync(asReason)
  If FirstQuest
    RegisterForRemoteEvent(FirstQuest, "OnStageSet")
  EndIf
  Apply(asReason)
EndFunction

Event Quest.OnStageSet(Quest akSender, Int auiStageID, Int auiItemID)
  If akSender == FirstQuest && BegunStages().Find(auiStageID) >= 0
    Apply("The Trackers Alliance stage " + auiStageID)
  EndIf
EndEvent

Function Apply(String asReason)
  Actor inevitable = InevitableAlias.GetActorRef()
  If !inevitable
    Log(asReason + ": Inevitable's alias is empty, nothing to do (Trackers Alliance changed?)")
    Return
  EndIf
  Int begun = BegunStage()
  If begun > 0
    If inevitable.IsDisabled()
      inevitable.Enable()
      Log(asReason + ": the Trackers Alliance has begun (stage " + begun + "), Inevitable shown for good")
    EndIf
    UnregisterForRemoteEvent(FirstQuest, "OnStageSet")
    Return
  EndIf
  If EnabledGlobal.GetValueInt() == 1
    If inevitable.IsDisabled()
      inevitable.Enable()
      Log(asReason + ": Inevitable shown; she waits for you at the next city spaceport you arrive at")
      MoveToPlayerCity()
    EndIf
  ElseIf !inevitable.IsDisabled()
    inevitable.Disable()
    Log(asReason + ": Inevitable hidden until you switch Trackers Alliance on")
  EndIf
EndFunction

; If you set Enable while standing in one of her cities, bring her there now (vanilla's own move), instead of at the
; next arrival. Vanilla moves her only while stage 300 isn't done; same here.
Function MoveToPlayerCity()
  SFBGS003MiscPointerQuestScript pointer = FirstQuest as SFBGS003MiscPointerQuestScript
  Location here = Game.GetPlayer().GetCurrentLocation()
  If !pointer || !here || FirstQuest.GetStageDone(300)
    Return
  EndIf
  Int i = 0
  While i < pointer.InevitableLocs.Length
    Location city = pointer.InevitableLocs[i]
    If city && (city == here || city.IsChild(here))
      pointer.MoveInevitable()
      Log("you're in one of her cities: moved Inevitable here")
      Return
    EndIf
    i += 1
  EndWhile
EndFunction

String Function QuestState()
  { Replaces the base text: SFBGS003_MiscPointer is always running, so "running" says nothing here. }
  If !FirstQuest
    Return "first quest not set"
  EndIf
  Int begun = BegunStage()
  If begun > 0
    Return "The Trackers Alliance has begun (stage " + begun + "), the switch no longer matters"
  EndIf
  Return "The Trackers Alliance not begun yet (stage " + FirstQuest.GetStage() + ")"
EndFunction
