; Hearthfire Dolls Quest Markers
; Copyright (C) 2027 LINDECKER Charles
;
; This program is free software: you can redistribute it and/or modify it under the terms of the GNU General
; Public License as published by the Free Software Foundation, either version 3 of the License, or (at your
; option) any later version. This program is distributed in the hope that it will be useful, but WITHOUT ANY
; WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
; GNU General Public License for more details: <https://www.gnu.org/licenses/>.

Scriptname HFDQM_PlayerAlias extends ReferenceAlias
{Player alias of the tracker quest: reports the dolls picked up and the save loads to HFDQM_Tracker.}

FormList Property DollList Auto

Event OnInit()
	AddInventoryEventFilter(DollList)
EndEvent

; A filter set twice is the same filter: a save made before the first one was registered gets it here.
Event OnPlayerLoadGame()
	AddInventoryEventFilter(DollList)
	(GetOwningQuest() As HFDQM_Tracker).OnGameLoaded()
EndEvent

; The item tells which doll it is, wherever it comes from: a doll moved by another mod, taken from a chest or given by
; an actor counts as well.
Event OnItemAdded(Form akBaseItem, Int aiItemCount, ObjectReference akItemReference, ObjectReference akSourceContainer)
	Int doll = DollList.Find(akBaseItem)
	If doll >= 0
		(GetOwningQuest() As HFDQM_Tracker).OnDollTaken(doll)
	EndIf
EndEvent
